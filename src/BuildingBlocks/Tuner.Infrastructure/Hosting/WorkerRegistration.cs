using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Tuner.Infrastructure.Hosting
{
    public static class WorkerRegistration
    {
        /// <summary>Registers a job or other background service that runs only in the <c>worker</c> role.</summary>
        public static IServiceCollection AddWorkerService<TService>(this IServiceCollection services, IConfiguration configuration)
            where TService : class, IHostedService
        {
            if (configuration.GetTunerRoles().HasFlag(TunerRoles.Worker))
            {
                services.AddHostedService<TService>();
            }

            return services;
        }
    }
}
