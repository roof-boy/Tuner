namespace Tuner.Application.Common.Contracts
{
    public interface IIntegrationEventConsumer<in TEvent> where TEvent : IIntegrationEvent
    {
        Task ConsumeAsync(TEvent integrationEvent, CancellationToken ct);
    }
}
