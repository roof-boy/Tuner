namespace Tuner.SharedKernel
{
    public class Entity
    {
        public Guid Id { get; private set; }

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
