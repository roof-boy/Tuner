using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Tuner.SharedKernel;

namespace Tuner.Infrastructure.Persistence
{
    /// <summary>What every <see cref="Entity"/> and <see cref="AggregateRoot"/> needs, so no module has to repeat it.</summary>
    internal sealed class EntityConvention : IEntityTypeAddedConvention, IModelFinalizingConvention
    {
        public void ProcessEntityTypeAdded(
            IConventionEntityTypeBuilder entityTypeBuilder,
            IConventionContext<IConventionEntityTypeBuilder> context)
        {
            if (typeof(AggregateRoot).IsAssignableFrom(entityTypeBuilder.Metadata.ClrType))
            {
                entityTypeBuilder.Ignore(nameof(AggregateRoot.DomainEvents), fromDataAnnotation: true);
            }
        }

        public void ProcessModelFinalizing(IConventionModelBuilder modelBuilder, IConventionContext<IConventionModelBuilder> context)
        {
            foreach (var entityType in modelBuilder.Metadata.GetEntityTypes().Where(type => type.BaseType is null).ToList())
            {
                if (typeof(Entity).IsAssignableFrom(entityType.ClrType))
                {
                    // Ids are made in code. With a generated key, EF would take a new child of a loaded aggregate
                    // for an existing row, and send an UPDATE instead of an INSERT.
                    entityType.FindProperty(nameof(Entity.Id))?.Builder.ValueGenerated(ValueGenerated.Never, fromDataAnnotation: true);
                }

                if (typeof(AggregateRoot).IsAssignableFrom(entityType.ClrType))
                {
                    // Postgres changes this hidden column on every write.
                    var xmin = entityType.Builder.Property(typeof(uint), "xmin", fromDataAnnotation: true);
                    xmin?.HasColumnName("xmin", fromDataAnnotation: true);
                    xmin?.HasColumnType("xid", fromDataAnnotation: true);
                    xmin?.ValueGenerated(ValueGenerated.OnAddOrUpdate, fromDataAnnotation: true);
                    xmin?.IsConcurrencyToken(true, fromDataAnnotation: true);
                }
            }
        }
    }
}
