namespace Tuner.SharedKernel
{
    public sealed record ActorRef(ActorKind Kind, Guid? Id, string DisplayName);
}
