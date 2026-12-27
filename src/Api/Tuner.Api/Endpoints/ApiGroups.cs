using Microsoft.AspNetCore.Antiforgery;
using Tuner.Api.Security;

namespace Tuner.Api.Endpoints
{
    internal static class ApiGroups
    {
        public const string ManagementPrefix = "/api/manage/v1";
        public const string DeliveryPrefix = "/api/v1";

        /// <summary>For the dashboard. Endpoints need a signed-in user unless they say <c>AllowAnonymous</c>.</summary>
        public static RouteGroupBuilder MapManagementApi(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup(ManagementPrefix).RequireAuthorization(AuthPolicies.User);

            // Each module maps its endpoints on this group.
            group.MapGet("/antiforgery", (HttpContext context, IAntiforgery antiforgery) =>
                {
                    var tokens = antiforgery.GetAndStoreTokens(context);
                    return TypedResults.Ok(new AntiforgeryTokenDto(tokens.HeaderName!, tokens.RequestToken!));
                })
                .AllowAnonymous()
                .WithTags("Security")
                .WithSummary("The header that every unsafe management request needs. Ask again after signing in or out.");

            return group;
        }

        /// <summary>For services that read config with an API token.</summary>
        public static RouteGroupBuilder MapDeliveryApi(this IEndpointRouteBuilder app) =>
            app.MapGroup(DeliveryPrefix)
                .RequireAuthorization(AuthPolicies.Token)
                .RequireRateLimiting(RateLimits.PerToken);

        /// <summary>The dashboard is a single page, so every unknown path outside the API gets its index.html.</summary>
        public static void MapDashboard(this WebApplication app)
        {
            app.Map("/api/{**path}", () => TypedResults.NotFound()).ExcludeFromDescription();
            app.MapFallbackToFile("index.html");
        }
    }

    internal sealed record AntiforgeryTokenDto(string HeaderName, string Token);
}
