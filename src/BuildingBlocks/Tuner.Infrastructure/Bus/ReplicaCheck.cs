using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tuner.Application.Common.Contracts;
using Tuner.Infrastructure.Hosting;

namespace Tuner.Infrastructure.Bus
{
    /// <summary>Several servers without Valkey would never hear about each other's changes.</summary>
    internal sealed partial class ReplicaCheck(IChangeBus bus, IOptions<TunerOptions> options, ILogger<ReplicaCheck> logger)
        : IHostedService
    {
        public Task StartAsync(CancellationToken cancellationToken)
        {
            if (options.Value.Replicas > 1 && bus is InMemoryChangeBus)
            {
                LogNoValkey(logger, options.Value.Replicas);
            }

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        [LoggerMessage(LogLevel.Warning, "Tuner:Replicas is {Replicas}, but there is no connection string 'valkey'. "
            + "Changes made on one server won't reach the clients of the others")]
        private static partial void LogNoValkey(ILogger logger, int replicas);
    }
}
