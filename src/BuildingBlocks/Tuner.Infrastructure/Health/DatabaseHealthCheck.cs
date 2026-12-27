using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;
using Tuner.Infrastructure.Persistence;

namespace Tuner.Infrastructure.Health
{
    /// <summary>A singleton, because it remembers that the migrations are done. They never become undone.</summary>
    internal sealed class DatabaseHealthCheck(NpgsqlDataSource dataSource, MigrationRunner migrations) : IHealthCheck
    {
        private volatile bool _migrated;

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            await using var command = dataSource.CreateCommand("select 1");
            await command.ExecuteScalarAsync(cancellationToken);

            if (!_migrated)
            {
                if (await migrations.HasPendingAsync(cancellationToken))
                {
                    return HealthCheckResult.Unhealthy("Some migrations haven't run yet.");
                }

                _migrated = true;
            }

            return HealthCheckResult.Healthy();
        }
    }
}
