using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Tuner.Application.Common.Contracts;

namespace Tuner.Infrastructure.Outbox
{
    /// <summary>How events look in the outbox and on the change bus.</summary>
    internal static class OutboxSerializer
    {
        public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        public static string GetTypeName(Type eventType) => eventType.Name;

        public static OutboxMessage ToMessage(IIntegrationEvent integrationEvent)
        {
            var type = integrationEvent.GetType();
            return new OutboxMessage
            {
                Id = integrationEvent.Id,
                OccurredAt = integrationEvent.OccurredAt,
                Type = GetTypeName(type),
                Payload = JsonSerializer.Serialize(integrationEvent, type, Options),
                TraceContext = Activity.Current?.Id
            };
        }

        public static IIntegrationEvent ToEvent(string payload, Type eventType) =>
            (IIntegrationEvent)(JsonSerializer.Deserialize(payload, eventType, Options)
                ?? throw new JsonException($"The payload of a {eventType.Name} is null."));
    }
}
