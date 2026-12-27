namespace Tuner.Infrastructure.Outbox
{
    internal static class OutboxSchema
    {
        public const string Name = "outbox";
        public const string Channel = "tuner_outbox";

        /// <summary>Postgres sends a notification only on commit, and sends equal ones in a transaction once.</summary>
        public const string NotifySql = $"notify {Channel}";
    }
}
