using System.Net;
using System.Security.Claims;
using Tuner.Application.Common.Contracts;
using Tuner.SharedKernel;

namespace Tuner.Api.Security
{
    /// <summary>
    /// The person or API token behind a request. Someone who isn't signed in is a <see cref="ActorKind.User"/> without an id.
    /// </summary>
    internal sealed class HttpActorContext(HttpContext context) : IActorContext
    {
        public ActorKind Kind => IsToken ? ActorKind.Token : ActorKind.User;

        public Guid? Id => Guid.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        public string DisplayName => context.User.Identity?.Name ?? "Anonymous";

        // UseForwardedHeaders has already put the real client here, but only for a trusted proxy.
        public IPAddress? SourceIp => context.Connection.RemoteIpAddress is { IsIPv4MappedToIPv6: true } address
            ? address.MapToIPv4()
            : context.Connection.RemoteIpAddress;

        public ChangeSource ChangeSource => IsToken ? ChangeSource.Api : ChangeSource.Dashboard;

        private bool IsToken => context.User.Identity?.AuthenticationType == AuthSchemes.Token;

        public ActorRef ToRef() => new(Kind, Id, DisplayName);
    }
}
