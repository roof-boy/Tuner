using System.Net;
using Tuner.Application.Common.Contracts;
using Tuner.SharedKernel;

namespace Tuner.Infrastructure.Hosting
{
    /// <summary>The actor of background jobs and outbox consumers.</summary>
    public sealed class SystemActorContext : IActorContext
    {
        public ActorKind Kind => ActorKind.System;

        public Guid? Id => null;

        public string DisplayName => "Tuner";

        public IPAddress? SourceIp => null;

        public ChangeSource ChangeSource => ChangeSource.Api;

        public ActorRef ToRef() => new(Kind, Id, DisplayName);
    }
}
