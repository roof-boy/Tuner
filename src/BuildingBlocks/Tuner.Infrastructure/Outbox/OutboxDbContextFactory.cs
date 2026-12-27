using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Tuner.Infrastructure.Persistence;

namespace Tuner.Infrastructure.Outbox
{
    /// <summary>Only for <c>dotnet ef migrations add</c>. It never connects.</summary>
    internal sealed class OutboxDbContextFactory : IDesignTimeDbContextFactory<OutboxDbContext>
    {
        public OutboxDbContext CreateDbContext(string[] args) => new(new DbContextOptionsBuilder<OutboxDbContext>()
            .UseNpgsql("Host=design-time", npgsql =>
                npgsql.MigrationsHistoryTable(ModuleDbContext.MigrationsHistoryTable, OutboxSchema.Name))
            .Options);
    }
}
