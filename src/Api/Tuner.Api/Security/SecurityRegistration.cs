using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Tuner.Api.Filters;
using Tuner.Application.Common.Contracts;
using Tuner.Infrastructure.Hosting;

namespace Tuner.Api.Security
{
    internal static class SecurityRegistration
    {
        // The __Host- prefix makes browsers insist on HTTPS, this exact host and the path "/".
        private const string SessionCookie = "__Host-tuner";
        private const string AntiforgeryCookie = "__Host-tuner-antiforgery";
        private const string AntiforgeryHeader = "X-Tuner-Antiforgery";

        private const int TokenRequestsPerMinute = 600;
        private const int SignInsPerMinute = 10;

        public static IServiceCollection AddTunerSecurity(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IActorContext>(provider =>
                provider.GetRequiredService<IHttpContextAccessor>().HttpContext is { } context
                    ? new HttpActorContext(context)
                    : new SystemActorContext());
            services.AddSingleton<IPermissionChecker, DenyAllPermissionChecker>();

            services.AddAuthentication(AuthSchemes.Cookie).AddCookie(AuthSchemes.Cookie, options =>
            {
                options.Cookie.Name = SessionCookie;
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Strict;

                // The dashboard shows its own sign-in page. An API answers with a status, not a redirect.
                options.Events = new CookieAuthenticationEvents
                {
                    OnRedirectToLogin = context => SetStatus(context.Response, StatusCodes.Status401Unauthorized),
                    OnRedirectToAccessDenied = context => SetStatus(context.Response, StatusCodes.Status403Forbidden)
                };
            });

            services.AddAuthorizationBuilder()
                .AddPolicy(AuthPolicies.User, policy => policy
                    .AddAuthenticationSchemes(AuthSchemes.Cookie)
                    .RequireAuthenticatedUser())
                .AddPolicy(AuthPolicies.Token, policy => policy
                    .AddAuthenticationSchemes(AuthSchemes.Token)
                    .RequireAuthenticatedUser());

            services.AddAntiforgery(options =>
            {
                options.HeaderName = AntiforgeryHeader;
                options.Cookie.Name = AntiforgeryCookie;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Strict;
            });

            services.AddRateLimiter(ConfigureRateLimits);
            services.AddForwardedHeaders(configuration);
            return services;
        }

        private static void ConfigureRateLimits(RateLimiterOptions options)
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = (context, _) =>
            {
                var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var wait) ? wait : TimeSpan.FromMinutes(1);
                context.HttpContext.Response.Headers.RetryAfter =
                    Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                return ValueTask.CompletedTask;
            };

            options.AddPolicy(RateLimits.PerToken, context => RateLimitPartition.GetSlidingWindowLimiter(
                context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? GetClientAddress(context),
                _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = TokenRequestsPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    SegmentsPerWindow = 6
                }));

            options.AddPolicy(RateLimits.SignIn, context => RateLimitPartition.GetFixedWindowLimiter(
                GetClientAddress(context),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = SignInsPerMinute,
                    Window = TimeSpan.FromMinutes(1)
                }));
        }

        private static void AddForwardedHeaders(this IServiceCollection services, IConfiguration configuration)
        {
            var proxies = configuration.GetSection("Tuner:TrustedProxies").Get<string[]>() ?? [];
            services.Configure<ForwardedHeadersOptions>(options =>
            {
                // By default ASP.NET Core trusts a proxy on the same machine. Here only the setting counts.
                options.KnownProxies.Clear();
                options.KnownIPNetworks.Clear();
                foreach (var proxy in proxies)
                {
                    options.KnownIPNetworks.Add(TunerOptions.ParseRange(proxy));
                }

                options.ForwardedHeaders = proxies.Length == 0
                    ? ForwardedHeaders.None
                    : ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

                // Goes back through all trusted proxies, and stops at the first address that isn't one.
                options.ForwardLimit = null;
            });
        }

        private static string GetClientAddress(HttpContext context) =>
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        private static Task SetStatus(HttpResponse response, int status)
        {
            response.StatusCode = status;
            return Task.CompletedTask;
        }
    }
}
