using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Tuner.Infrastructure.Persistence
{
    /// <summary>
    /// Migrates every module, in order. Uses the connection string <c>tuner-migrations</c> when there is one,
    /// so the server itself can connect as a member of <c>tuner_app</c>.
    /// </summary>
    public partial class MigrationRunner(
        IServiceScopeFactory scopes,
        NpgsqlDataSource dataSource,
        IConfiguration configuration,
        ILogger<MigrationRunner> logger)
    {
        public const string ConnectionName = "tuner-migrations";

        // Any fixed number does. It spells "tuner" in ASCII.
        private const long AdvisoryLockKey = 0x74756E6572;

        public async Task RunAsync(CancellationToken ct)
        {
            await using var scope = scopes.CreateAsyncScope();

            // The lock belongs to this connection, and goes away with it.
            await using var connection = CreateConnection();
            await connection.OpenAsync(ct);
            await ExecuteAsync(connection, $"select pg_advisory_lock({AdvisoryLockKey})", ct);

            try
            {
                var modules = GetModules(scope.ServiceProvider);
                var hasRoles = await DatabaseRoles.TryCreateAsync(connection, ct);

                foreach (var module in modules)
                {
                    var context = (DbContext)scope.ServiceProvider.GetRequiredService(module.ContextType);
                    context.Database.SetDbConnection(connection, contextOwnsConnection: false);

                    var pending = (await context.Database.GetPendingMigrationsAsync(ct)).ToList();
                    if (pending.Count > 0)
                    {
                        LogMigrating(logger, pending.Count, module.Schema);
                        await context.Database.MigrateAsync(ct);
                    }

                    if (hasRoles)
                    {
                        await DatabaseRoles.GrantAsync(connection, module.Schema, ct);
                    }
                }

                if (!hasRoles)
                {
                    LogNoRoles(logger, DatabaseRoles.App, DatabaseRoles.Maintenance);
                }
            }
            finally
            {
                // Without this, a pooled connection would keep the lock until someone reuses it.
                await ExecuteAsync(connection, $"select pg_advisory_unlock({AdvisoryLockKey})", CancellationToken.None);
            }
        }

        public async Task<bool> HasPendingAsync(CancellationToken ct)
        {
            await using var scope = scopes.CreateAsyncScope();
            foreach (var module in GetModules(scope.ServiceProvider))
            {
                var context = (DbContext)scope.ServiceProvider.GetRequiredService(module.ContextType);
                if ((await context.Database.GetPendingMigrationsAsync(ct)).Any())
                {
                    return true;
                }
            }

            return false;
        }

        private static List<ModuleDbContextRegistration> GetModules(IServiceProvider services) =>
            [.. services.GetServices<ModuleDbContextRegistration>().OrderBy(module => module.MigrationOrder)];

        private NpgsqlConnection CreateConnection()
        {
            var connectionString = configuration.GetConnectionString(ConnectionName);
            return string.IsNullOrWhiteSpace(connectionString)
                ? dataSource.CreateConnection()
                : new NpgsqlConnection(connectionString);
        }

        private static async Task ExecuteAsync(NpgsqlConnection connection, string sql, CancellationToken ct)
        {
            await using var command = new NpgsqlCommand(sql, connection);

            // Another replica may hold the lock for as long as its migrations take.
            command.CommandTimeout = 0;
            await command.ExecuteNonQueryAsync(ct);
        }

        [LoggerMessage(LogLevel.Information, "Applying {Count} migrations to schema {Schema}")]
        private static partial void LogMigrating(ILogger logger, int count, string schema);

        [LoggerMessage(LogLevel.Warning, "The roles {App} and {Maintenance} don't exist, and this login may not create them. "
            + "Tuner works without them, but the audit log is then not protected by the database.")]
        private static partial void LogNoRoles(ILogger logger, string app, string maintenance);
    }
}
