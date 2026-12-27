using System.Text.Json.Serialization;

namespace Tuner.Application.Common.Messages
{
    /// <summary>Sent between replicas on <see cref="Contracts.IChangeBus"/>.</summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(ChangeNoticeMessage), "change")]
    [JsonDerivedType(typeof(TokenRevokedMessage), "token_revoked")]
    [JsonDerivedType(typeof(IdentityProvidersChangedMessage), "identity_providers_changed")]
    public abstract record BusMessage;

    public sealed record ChangeNoticeMessage(ChangeNotice Notice) : BusMessage;

    public sealed record TokenRevokedMessage(Guid TokenId) : BusMessage;

    public sealed record IdentityProvidersChangedMessage : BusMessage;
}
