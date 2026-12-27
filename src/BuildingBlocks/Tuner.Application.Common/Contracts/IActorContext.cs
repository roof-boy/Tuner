using System.Net;
using Tuner.SharedKernel;

namespace Tuner.Application.Common.Contracts
{
    public interface IActorContext
    {
        ActorKind Kind { get; }
        Guid? Id { get; }
        string DisplayName { get; }

        /// <summary>Null for <see cref="ActorKind.System"/>.</summary>
        IPAddress? SourceIp { get; }

        ChangeSource ChangeSource { get; }

        ActorRef ToRef();
    }
}
