namespace Tuner.Infrastructure.Outbox
{
    internal static class OutboxMetrics
    {
        private static long _pending;

        static OutboxMetrics()
        {
            TunerTelemetry.Meter.CreateObservableGauge(
                "tuner_outbox_pending", () => Volatile.Read(ref _pending), description: "Outbox messages waiting to be dispatched");
        }

        public static void SetPending(long count) => Volatile.Write(ref _pending, count);
    }
}
