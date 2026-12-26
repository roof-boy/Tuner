namespace Tuner.SharedKernel
{
    public class AggregateRoot
    {
        private readonly List<IDomainEvent> _domainEvents;

        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected AggregateRoot()
        {
            _domainEvents = new List<IDomainEvent>();
        }

        protected void Raise(IDomainEvent raisedEvent)
        {
            _domainEvents.Add(raisedEvent);
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}
