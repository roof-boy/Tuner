using Microsoft.AspNetCore.Antiforgery;
using Tuner.SharedKernel;

namespace Tuner.Api.Security
{
    internal static class SecurityMiddleware
    {
        // Blazor needs wasm-unsafe-eval. Nothing may come from another origin.
        private const string DashboardPolicy =
            "default-src 'self'; script-src 'self' 'wasm-unsafe-eval'; object-src 'none'; base-uri 'self'; "
            + "form-action 'self'; frame-ancestors 'none'";

        // The API reference starts itself with an inline script and styles.
        private const string ScalarPolicy =
            "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; "
            + "object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

        private static readonly Error AntiforgeryFailed = new(
            ErrorKind.ValidationFailed, "security.antiforgery", "The antiforgery header is missing or no longer valid.");

        /// <summary>The order matters: first who is really calling, then what they may do.</summary>
        public static void UseTunerSecurity(this WebApplication app)
        {
            app.UseForwardedHeaders();
            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
            }

            app.Use(AddHeaders);
            app.UseExceptionHandler();
            app.UseStatusCodePages();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            // After the authorization, which is what reads the API token. The limit counts per token.
            app.UseRateLimiter();
            app.Use(CheckAntiforgeryAsync);
        }

        private static Task AddHeaders(HttpContext context, RequestDelegate next)
        {
            // Set as late as possible, because the exception handler clears the headers.
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers.XContentTypeOptions = "nosniff";
                headers.ContentSecurityPolicy = context.Request.Path.StartsWithSegments("/scalar") ? ScalarPolicy : DashboardPolicy;
                return Task.CompletedTask;
            });

            return next(context);
        }

        private static async Task CheckAntiforgeryAsync(HttpContext context, RequestDelegate next)
        {
            var request = context.Request;
            var isSafe = HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method)
                || HttpMethods.IsOptions(request.Method) || HttpMethods.IsTrace(request.Method);

            if (!isSafe
                && request.Path.StartsWithSegments("/api/manage")
                && !await context.RequestServices.GetRequiredService<IAntiforgery>().IsRequestValidAsync(context))
            {
                await EndpointExtensions.ToProblem(AntiforgeryFailed).ExecuteAsync(context);
                return;
            }

            await next(context);
        }
    }
}
