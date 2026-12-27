using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Npgsql;
using StackExchange.Redis;
using Tuner.Application.Common.Contracts;
using Tuner.Infrastructure.Bus;
using Tuner.Infrastructure.Health;
using Tuner.Infrastructure.Hosting;
using Tuner.Infrastructure.Http;
using Tuner.Infrastructure.Jobs;
using Tuner.Infrastructure.Outbox;
using Tuner.Infrastructure.Persistence;

namespace Tuner.Infrastructure
{
    public static class InfrastructureRegistration
    {
        public const string DatabaseConnectionName = "tuner";
        public const string ValkeyConnectionName = "valkey";

        /// <summary>Health checks with this tag decide whether the server is ready for traffic.</summary>
        public const string ReadyTag = "ready";

        /// <summary>Everything that the modules share. Call it once, before the modules' own registrations.</summary>
        public static IServiceCollection AddTunerInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<TunerOptions>()
                .Bind(configuration.GetSection(TunerOptions.Section))
                .Validate(options => options.Replicas >= 1, "Tuner:Replicas must be at least 1.")
                .Validate(options => options.TrustedProxies.All(IsRange), "Tuner:TrustedProxies must hold addresses or CIDR ranges.")
                .Validate(options => options.AllowedPrivateRanges.All(IsRange), "Tuner:AllowedPrivateRanges must hold addresses or CIDR ranges.")
                .ValidateOnStart();

            services.TryAddSingleton(TimeProvider.System);
            services.TryAddScoped<IActorContext, SystemActorContext>();
            services.AddSingleton(new OutboundAddressPolicy(
                [.. (configuration.GetSection("Tuner:AllowedPrivateRanges").Get<string[]>() ?? []).Select(TunerOptions.ParseRange)]));

            services.AddPersistence(configuration);
            services.AddOutbox(configuration);
            services.AddChangeBus(configuration);
            services.AddSingleton<ILeaseManager, PostgresLeaseManager>();
            return services;
        }

        private static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString(DatabaseConnectionName);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"The connection string '{DatabaseConnectionName}' is missing. Start Tuner.AppHost, "
                    + $"or set ConnectionStrings__{DatabaseConnectionName}.");
            }

            services.AddSingleton(provider => new NpgsqlDataSourceBuilder(connectionString)
                .UseLoggerFactory(provider.GetRequiredService<ILoggerFactory>())
                .Build());

            services.AddScoped<DbSession>();
            services.AddScoped<IDbSession>(provider => provider.GetRequiredService<DbSession>());
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<MigrationRunner>();
            services.AddSingleton<DatabaseHealthCheck>();
            services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database", tags: [ReadyTag]);
        }

        private static void AddOutbox(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddModuleDbContext<OutboxDbContext>(OutboxSchema.Name, migrationOrder: 0);
            services.AddScoped<IOutbox, OutboxWriter>();
            services.AddSingleton<IOutboxReader, OutboxReader>();
            services.AddWorkerService<OutboxDispatcher>(configuration);
            services.AddWorkerService<OutboxCleanupJob>(configuration);
        }

        private static void AddChangeBus(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHostedService<ReplicaCheck>();

            var connectionString = configuration.GetConnectionString(ValkeyConnectionName);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                services.AddSingleton<IChangeBus, InMemoryChangeBus>();
                return;
            }

            services.AddSingleton<IConnectionMultiplexer>(_ =>
            {
                var options = ConfigurationOptions.Parse(connectionString);

                // Start anyway, and connect when Valkey is there. The readiness check tells about it.
                options.AbortOnConnectFail = false;
                return ConnectionMultiplexer.Connect(options);
            });
            services.AddSingleton<IChangeBus, ValkeyChangeBus>();
            services.AddHealthChecks().AddCheck<ValkeyHealthCheck>("valkey", tags: [ReadyTag]);
        }

        private static bool IsRange(string text) => TunerOptions.TryParseRange(text, out _);
    }
}
