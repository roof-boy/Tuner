namespace Tuner.SharedKernel
{
    public interface IDomainEvent
    {
        public DateTime OccuredAt { get; }
    }
}
