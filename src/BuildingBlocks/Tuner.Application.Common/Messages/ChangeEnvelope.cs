namespace Tuner.Application.Common.Messages
{
    /// <summary>What clients see of a <see cref="ChangeNotice"/>: keys only, no internal ids.</summary>
    public sealed record ChangeEnvelope(
        Guid Id,
        string Type,
        DateTimeOffset OccurredAt,
        string Project,
        string Environment,
        string Block,
        string Version,
        EnvelopeActor Actor,
        string Kind);

    public sealed record EnvelopeActor(string Kind, Guid? Id);
}
