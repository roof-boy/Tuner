using Npgsql;

namespace Tuner.Infrastructure.Persistence
{
    /// <summary>
    /// The two Postgres roles. Neither can log in: the server's own login is made a member of <c>tuner_app</c>.
    /// </summary>
    internal static class DatabaseRoles
    {
        public const string App = "tuner_app";
        public const string Maintenance = "tuner_maintenance";

        private const string AuditSchema = "audit";

        /// <summary>Returns false when the roles are missing and this login may not create them.</summary>
        public static async Task<bool> TryCreateAsync(NpgsqlConnection connection, CancellationToken ct)
        {
            foreach (var role in new[] { App, Maintenance })
            {
                await using var exists = new NpgsqlCommand("select exists (select from pg_roles where rolname = $1)", connection);
                exists.Parameters.AddWithValue(role);
                if (await exists.ExecuteScalarAsync(ct) is true)
                {
                    continue;
                }

                try
                {
                    await using var create = new NpgsqlCommand($"create role {role} nologin", connection);
                    await create.ExecuteNonQueryAsync(ct);
                }
                catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.InsufficientPrivilege)
                {
                    return false;
                }
                catch (PostgresException exception) when (
                    exception.SqlState is PostgresErrorCodes.DuplicateObject or PostgresErrorCodes.UniqueViolation)
                {
                    // Roles belong to the whole server. Another Tuner on it was faster.
                }
            }

            return true;
        }

        /// <summary>Gives <c>tuner_app</c> normal access, but only reading and adding in the audit log.</summary>
        public static async Task GrantAsync(NpgsqlConnection connection, string schema, CancellationToken ct)
        {
            var rights = schema == AuditSchema ? "select, insert" : "select, insert, update, delete";
            var name = new NpgsqlCommandBuilder().QuoteIdentifier(schema);

            await using var command = new NpgsqlCommand(
                $"""
                grant usage on schema {name} to {App};
                grant {rights} on all tables in schema {name} to {App};
                grant usage, select on all sequences in schema {name} to {App};
                """,
                connection);
            await command.ExecuteNonQueryAsync(ct);
        }
    }
}
