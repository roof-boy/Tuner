namespace Tuner.Application.Common.Contracts
{
    public interface IOutbox
    {
        void Append<TEvent>(TEvent integrationEvent) where TEvent : IIntegrationEvent;
    }
}
