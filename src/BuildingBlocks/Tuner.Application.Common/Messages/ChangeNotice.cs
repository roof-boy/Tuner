using System.Text.Json;
using Tuner.Application.Common.Contracts;
using Tuner.SharedKernel;

namespace Tuner.Application.Common.Messages
{
    /// <summary>
    /// The one shape that feeds the live channel, webhooks and caches.
    /// Never add a property that can hold config values: secrets would leak through it.
    /// </summary>
    public sealed record ChangeNotice(
        Guid Id,
        DateTimeOffset OccurredAt,
        KeyedRef Project,
        KeyedRef Environment,
        KeyedRef Block,
        string Version,
        ChangeKind Kind,
        ActorRef Actor) : IIntegrationEvent
    {
        private const string ShadowPrefix = "shadow_";

        public ChangeEnvelope ToWire()
        {
            var kind = ToWireName(Kind.ToString());

            // published becomes block.published, and shadow_started becomes shadow.started.
            var type = kind.StartsWith(ShadowPrefix, StringComparison.Ordinal)
                ? $"shadow.{kind[ShadowPrefix.Length..]}"
                : $"block.{kind}";

            return new ChangeEnvelope(
                Id,
                type,
                OccurredAt,
                Project.Key,
                Environment.Key,
                Block.Key,
                Version,
                new EnvelopeActor(ToWireName(Actor.Kind.ToString()), Actor.Id),
                kind);
        }

        private static string ToWireName(string name) => JsonNamingPolicy.SnakeCaseLower.ConvertName(name);
    }
}
