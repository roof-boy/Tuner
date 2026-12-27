using Microsoft.EntityFrameworkCore;
using Tuner.Infrastructure.Persistence;

namespace Tuner.Infrastructure.Outbox
{
    internal sealed class OutboxDbContext(DbContextOptions<OutboxDbContext> options) : ModuleDbContext(options, OutboxSchema.Name)
    {
        public DbSet<OutboxMessage> Messages => Set<OutboxMessage>();
        public DbSet<OutboxReceipt> Receipts => Set<OutboxReceipt>();
        public DbSet<OutboxLease> Leases => Set<OutboxLease>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OutboxMessage>(message =>
            {
                message.Property(m => m.Id).ValueGeneratedNever();
                message.Property(m => m.Payload).HasColumnType("jsonb");
                message.HasIndex(m => m.Id)
                    .HasDatabaseName("ix_messages_pending")
                    .HasFilter("dispatched_at is null and parked_at is null");
                message.HasIndex(m => m.DispatchedAt).HasFilter("dispatched_at is not null");
                message.HasIndex(m => new { m.Type, m.Id });
            });

            // No foreign key to messages. It would make a consumer wait for the row that the dispatcher keeps locked.
            modelBuilder.Entity<OutboxReceipt>().HasKey(r => new { r.MessageId, r.Consumer });

            modelBuilder.Entity<OutboxLease>().HasKey(l => l.Name);
        }
    }
}
