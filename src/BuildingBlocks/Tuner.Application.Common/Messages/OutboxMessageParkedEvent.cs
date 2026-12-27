using Tuner.Application.Common.Contracts;

namespace Tuner.Application.Common.Messages
{
    /// <summary>A consumer kept failing, so the outbox gave up on a message. The dashboard turns this into an alert.</summary>
    public sealed record OutboxMessageParkedEvent(
        Guid Id,
        DateTimeOffset OccurredAt,
        Guid MessageId,
        string MessageType,
        string Consumer,
        string LastError) : IIntegrationEvent;
}
