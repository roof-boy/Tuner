namespace Tuner.Application.Common.Contracts
{
    public interface IIntegrationEvent
    {
        Guid Id { get; }
        DateTimeOffset OccurredAt { get; }
    }
}
