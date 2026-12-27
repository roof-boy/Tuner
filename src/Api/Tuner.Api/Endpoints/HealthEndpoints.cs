using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Tuner.Infrastructure;

namespace Tuner.Api.Endpoints
{
    internal static class HealthEndpoints
    {
        /// <summary>In every role, because a worker is probed too.</summary>
        public static void MapTunerHealth(this IEndpointRouteBuilder app)
        {
            // Runs no checks: a broken database is no reason to restart the server.
            app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
            app.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains(InfrastructureRegistration.ReadyTag)
            });
        }
    }
}
