namespace Tuner.SharedKernel.Tests;

public class EntityTests
{
    private static readonly Guid FirstId = Guid.Parse("01980000-0000-7000-8000-000000000001");
    private static readonly Guid SecondId = Guid.Parse("01980000-0000-7000-8000-000000000002");

    [Fact]
    public void SameIdIsEqual()
    {
        var left = new TestEntity(FirstId);
        var right = new TestEntity(FirstId);

        Assert.True(left.Equals(right));
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void DifferentIdIsNotEqual()
    {
        Assert.False(new TestEntity(FirstId).Equals(new TestEntity(SecondId)));
    }

    [Fact]
    public void NullOrAnotherTypeIsNotEqual()
    {
        var entity = new TestEntity(FirstId);

        Assert.False(entity.Equals(null));
        Assert.False(entity.Equals(FirstId));
    }

    private sealed class TestEntity : Entity
    {
        // Entity offers no way to set Id yet, so this uses reflection.
        // Once it has a protected constructor, use ": base(id)" instead.
        public TestEntity(Guid id)
        {
            typeof(Entity).GetProperty(nameof(Id))!.SetValue(this, id);
        }
    }
}
