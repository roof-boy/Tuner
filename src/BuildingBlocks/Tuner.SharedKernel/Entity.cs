namespace Tuner.SharedKernel
{
    public abstract class Entity
    {
        public Guid Id { get; private set; }

        protected Entity(Guid id)
        {
            Id = id;
        }

        // For EF Core, which sets Id when it loads an entity.
        protected Entity()
        {
        }

        public override bool Equals(object? obj)
        {
            return Id == (obj as Entity)?.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
