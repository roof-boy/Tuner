namespace Tuner.Application.Common.Messages
{
    public enum ChangeKind
    {
        Published,
        Undone,
        Redone,
        Restored,
        Migrated,
        DynamicChanged,
        ShadowStarted,
        ShadowResized,
        ShadowCommitted,
        ShadowRolledBack
    }
}
