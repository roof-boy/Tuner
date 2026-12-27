using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Tuner.Infrastructure.Persistence
{
    public static class PersistenceRegistration
    {
        /// <param name="services">The services of the host.</param>
        /// <param name="schema">The module's own Postgres schema.</param>
        /// <param name="migrationOrder">The module's row in conventions.md. Lower numbers migrate first; 0 is the outbox.</param>
        public static IServiceCollection AddModuleDbContext<TContext>(this IServiceCollection services, string schema, int migrationOrder)
            where TContext : ModuleDbContext
        {
            services.AddSingleton(new ModuleDbContextRegistration(typeof(TContext), schema, migrationOrder));

            // Registered before AddDbContext, which then keeps this one: every context joins the session of its scope.
            services.AddScoped(provider =>
            {
                var context = ActivatorUtilities.CreateInstance<TContext>(provider);
                provider.GetRequiredService<IDbSession>().Enlist(context);
                return context;
            });

            return services.AddDbContext<TContext>((provider, options) => options.UseNpgsql(
                provider.GetRequiredService<NpgsqlDataSource>(),
                npgsql => npgsql.MigrationsHistoryTable(ModuleDbContext.MigrationsHistoryTable, schema)));
        }
    }

    internal sealed record ModuleDbContextRegistration(Type ContextType, string Schema, int MigrationOrder);
}
