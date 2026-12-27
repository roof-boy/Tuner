using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tuner.Application.Common.Contracts;
using Tuner.Infrastructure.Jobs;

namespace Tuner.Infrastructure.Outbox
{
    /// <summary>Deletes what was dispatched a day ago. Parked messages stay until someone looks at them.</summary>
    internal sealed class OutboxCleanupJob(IServiceScopeFactory scopes, ILeaseManager leases, TimeProvider time)
        : PeriodicJob(scopes, leases, time, "outbox-cleanup", TimeSpan.FromHours(1))
    {
        public static readonly TimeSpan Retention = TimeSpan.FromHours(24);

        private readonly TimeProvider _time = time;

        protected override async Task RunOnceAsync(IServiceProvider services, CancellationToken ct)
        {
            await using var command = services.GetRequiredService<NpgsqlDataSource>().CreateCommand(
                """
                with deleted as (delete from outbox.messages where dispatched_at < $1 returning id)
                delete from outbox.receipts where message_id in (select id from deleted)
                """);
            command.Parameters.AddWithValue(_time.GetUtcNow() - Retention);
            await command.ExecuteNonQueryAsync(ct);
        }
    }
}
