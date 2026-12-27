using Microsoft.EntityFrameworkCore;

namespace Tuner.Infrastructure.Persistence
{
    /// <summary>
    /// Base of every module's DbContext. A context that overrides <see cref="OnModelCreating"/> or
    /// <see cref="ConfigureConventions"/> should call the base method too.
    /// </summary>
    public abstract class ModuleDbContext : DbContext
    {
        internal const string MigrationsHistoryTable = "__ef_migrations_history";

        protected ModuleDbContext(DbContextOptions options, string schema) : base(options)
        {
            Schema = schema;
        }

        public string Schema { get; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSnakeCaseNamingConvention();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(Schema);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<DateTimeOffset>().HaveConversion<UtcDateTimeOffsetConverter>();
            configurationBuilder.Conventions.Add(_ => new EntityConvention());
        }
    }
}
