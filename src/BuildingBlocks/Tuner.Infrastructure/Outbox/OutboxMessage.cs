namespace Tuner.Infrastructure.Outbox
{
    internal sealed class OutboxMessage
    {
        public required Guid Id { get; init; }
        public required DateTimeOffset OccurredAt { get; init; }

        /// <summary>The name of the event class, without its namespace, so the class can move.</summary>
        public required string Type { get; init; }

        public required string Payload { get; init; }

        /// <summary>The W3C traceparent of the operation that wrote the message.</summary>
        public string? TraceContext { get; init; }

        public DateTimeOffset? DispatchedAt { get; init; }
        public int Attempts { get; init; }
        public DateTimeOffset? NextAttemptAt { get; init; }
        public DateTimeOffset? ParkedAt { get; init; }
    }

    /// <summary>Says that a consumer is done with a message.</summary>
    internal sealed class OutboxReceipt
    {
        public required Guid MessageId { get; init; }
        public required string Consumer { get; init; }
        public required DateTimeOffset ConsumedAt { get; init; }
    }

    internal sealed class OutboxLease
    {
        public required string Name { get; init; }
        public Guid? Owner { get; init; }
        public required DateTimeOffset ExpiresAt { get; init; }
    }
}
