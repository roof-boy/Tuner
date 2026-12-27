using Microsoft.AspNetCore.Http.Features;

namespace Tuner.Api
{
    internal static class ProblemDetailsMapping
    {
        /// <summary>For errors that don't come from a <c>Result</c>, such as an unknown route or an exception.</summary>
        public static IServiceCollection AddTunerProblemDetails(this IServiceCollection services)
        {
            // Otherwise a malformed body gives an exception page in development, and a 400 everywhere else.
            services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

            return services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            {
                var extensions = context.ProblemDetails.Extensions;
                extensions["traceId"] = System.Diagnostics.Activity.Current?.TraceId.ToString()
                    ?? context.HttpContext.Features.Get<IHttpRequestIdentifierFeature>()?.TraceIdentifier;
                extensions.TryAdd("code", context.ProblemDetails.Status switch
                {
                    StatusCodes.Status400BadRequest => "request.invalid",
                    StatusCodes.Status401Unauthorized => "auth.not_signed_in",
                    StatusCodes.Status403Forbidden => "auth.forbidden",
                    StatusCodes.Status404NotFound => "request.not_found",
                    StatusCodes.Status405MethodNotAllowed => "request.method_not_allowed",
                    StatusCodes.Status415UnsupportedMediaType => "request.unsupported_media_type",
                    StatusCodes.Status429TooManyRequests => "request.rate_limited",
                    _ => "server.error"
                });
            });
        }
    }
}
