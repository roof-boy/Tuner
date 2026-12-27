using Microsoft.Extensions.Logging;
using Npgsql;
using Tuner.Application.Common.Contracts;

namespace Tuner.Infrastructure.Jobs
{
    /// <summary>Uses the clock of the database, because the clocks of two workers never agree exactly.</summary>
    internal sealed class PostgresLeaseManager(NpgsqlDataSource dataSource, ILogger<PostgresLeaseManager> logger) : ILeaseManager
    {
        public async Task<ILease?> TryAcquireAsync(string name, TimeSpan duration, CancellationToken ct)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duration, TimeSpan.Zero);

            // Before the query, so this side always thinks the lease ends earlier than the database does.
            var acquiredAt = TimeProvider.System.GetTimestamp();
            var owner = Guid.CreateVersion7();

            await using var connection = await dataSource.OpenConnectionAsync(ct);
            await using (var create = new NpgsqlCommand(
                "insert into outbox.leases (name, expires_at) values ($1, now()) on conflict (name) do nothing", connection))
            {
                create.Parameters.AddWithValue(name);
                await create.ExecuteNonQueryAsync(ct);
            }

            await using var take = new NpgsqlCommand(
                """
                update outbox.leases set owner = $2, expires_at = now() + $3
                where name = (select name from outbox.leases where name = $1 and expires_at <= now() for update skip locked)
                """,
                connection);
            take.Parameters.AddWithValue(name);
            take.Parameters.AddWithValue(owner);
            take.Parameters.AddWithValue(duration);

            return await take.ExecuteNonQueryAsync(ct) == 1
                ? new PostgresLease(dataSource, name, owner, duration, acquiredAt, logger)
                : null;
        }
    }
}
