namespace Tuner.SharedKernel.Tests;

public class AggregateRootTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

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

    [Fact]
    public void KeepsItsId()
    {
        var id = Guid.Parse("01980000-0000-7000-8000-000000000001");

        Assert.Equal(id, new TestAggregate(id).Id);
    }

    private sealed class TestAggregate : AggregateRoot
    {
        public TestAggregate()
        {
        }

        public TestAggregate(Guid id) : base(id)
        {
        }

        public void Do(IDomainEvent domainEvent) => Raise(domainEvent);
    }

    private sealed record TestEvent(DateTimeOffset OccurredAt) : IDomainEvent;
}
