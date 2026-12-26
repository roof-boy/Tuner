namespace Tuner.SharedKernel.Tests;

public class AggregateRootTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void StartsWithoutEvents()
    {
        Assert.Empty(new TestAggregate().DomainEvents);
    }

    [Fact]
    public void RaisedEventsKeepTheirOrder()
    {
        var aggregate = new TestAggregate();
        var first = new TestEvent(Now);
        var second = new TestEvent(Now.AddMinutes(1));

        aggregate.Do(first);
        aggregate.Do(second);

        Assert.Equal([first, second], aggregate.DomainEvents);
    }

    [Fact]
    public void ClearRemovesAllEvents()
    {
        var aggregate = new TestAggregate();
        aggregate.Do(new TestEvent(Now));

        aggregate.ClearDomainEvents();

        Assert.Empty(aggregate.DomainEvents);
    }

    private sealed class TestAggregate : AggregateRoot
    {
        public void Do(IDomainEvent domainEvent) => Raise(domainEvent);
    }

    private sealed record TestEvent(DateTime OccuredAt) : IDomainEvent;
}
