using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Tuner.Infrastructure
{
    /// <summary>Tuner's own spans and metrics. Tuner.ServiceDefaults listens to this name.</summary>
    public static class TunerTelemetry
    {
        public const string Name = "Tuner";

        public static ActivitySource Source { get; } = new(Name);

        public static Meter Meter { get; } = new(Name);
    }
}
