using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Tuner.Application.Common.Contracts;
using Tuner.Infrastructure.Persistence;
using Tuner.SharedKernel;

namespace Tuner.IntegrationTests.Support;

// Two small modules, because M0 has no real one yet.

internal sealed record OrderPlaced(DateTimeOffset OccurredAt, string Name) : IDomainEvent;

internal sealed record OrderPlacedEvent(Guid Id, DateTimeOffset OccurredAt, string Name) : IIntegrationEvent;

internal sealed class Order : AggregateRoot
{
    private readonly List<OrderLine> _lines = [];

    private Order()
    {
        Name = "";
    }

    public Order(Guid id, string name, DateTimeOffset now) : base(id)
    {
        Name = name;
        PlacedAt = now;
        Raise(new OrderPlaced(now, name));
    }

    public string Name { get; private set; }
    public DateTimeOffset PlacedAt { get; private set; }
    public IReadOnlyList<OrderLine> Lines => _lines;

    public void Rename(string name) => Name = name;

    public void AddLine(Guid id) => _lines.Add(new OrderLine(id));

    public void RaiseAgain(DateTimeOffset now) => Raise(new OrderPlaced(now, Name));
}

internal sealed class OrderLine(Guid id) : Entity(id);

internal sealed class OrdersDbContext(DbContextOptions<OrdersDbContext> options) : ModuleDbContext(options, "orders")
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Order>().HasIndex(order => order.Name).IsUnique();
        modelBuilder.Entity<Order>().HasMany(order => order.Lines).WithOne();
    }
}

internal sealed class Invoice(Guid id, string name) : AggregateRoot(id)
{
    public string Name { get; private set; } = name;
}

internal sealed class InvoicesDbContext(DbContextOptions<InvoicesDbContext> options) : ModuleDbContext(options, "invoices")
{
    public DbSet<Invoice> Invoices => Set<Invoice>();
}

internal sealed record PlaceOrder(string Name);

internal sealed class PlaceOrderValidator : AbstractValidator<PlaceOrder>
{
    public PlaceOrderValidator()
    {
        RuleFor(request => request.Name).NotEmpty();
    }
}

/// <summary>What a module's event mapper does: turns a domain event into an integration event.</summary>
internal sealed class OrderEventMapper(IOutbox outbox) : IDomainEventHandler<OrderPlaced>
{
    public Task HandleAsync(OrderPlaced domainEvent, CancellationToken ct)
    {
        outbox.Append(new OrderPlacedEvent(Guid.CreateVersion7(), domainEvent.OccurredAt, domainEvent.Name));
        return Task.CompletedTask;
    }
}
