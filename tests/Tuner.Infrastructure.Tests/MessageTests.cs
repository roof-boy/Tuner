using System.Text.Json;
using Tuner.Application.Common.Messages;
using Tuner.Application.Common.Paging;
using Tuner.Infrastructure.Outbox;
using Tuner.SharedKernel;

namespace Tuner.Infrastructure.Tests;

public class MessageTests
{
    [Theory]
    [InlineData(ChangeKind.Published, "published", "block.published")]
    [InlineData(ChangeKind.DynamicChanged, "dynamic_changed", "block.dynamic_changed")]
    [InlineData(ChangeKind.ShadowRolledBack, "shadow_rolled_back", "shadow.rolled_back")]
    public void TheEnvelopeUsesWireNames(ChangeKind kind, string wireKind, string wireType)
    {
        var envelope = Create(kind).ToWire();

        Assert.Equal(wireKind, envelope.Kind);
        Assert.Equal(wireType, envelope.Type);
        Assert.Equal("user", envelope.Actor.Kind);
    }

    [Fact]
    public void TheEnvelopeHoldsKeysAndNoInternalIds()
    {
        var notice = Create(ChangeKind.Published);

        var json = JsonSerializer.Serialize(notice.ToWire(), JsonSerializerOptions.Web);

        Assert.Contains("\"project\":\"billing\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain(notice.Project.Id.ToString(), json, StringComparison.Ordinal);
        Assert.DoesNotContain(notice.Block.Id.ToString(), json, StringComparison.Ordinal);
    }

    [Fact]
    public void BusMessagesSurviveTheTrip()
    {
        BusMessage[] messages =
        [
            new ChangeNoticeMessage(Create(ChangeKind.ShadowStarted)),
            new TokenRevokedMessage(Guid.CreateVersion7()),
            new IdentityProvidersChangedMessage()
        ];

        foreach (var message in messages)
        {
            var json = JsonSerializer.Serialize(message, OutboxSerializer.Options);
            Assert.Equal(message, JsonSerializer.Deserialize<BusMessage>(json, OutboxSerializer.Options));
        }
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(50, 50)]
    [InlineData(1000, 200)]
    public void PagesHaveALimit(int asked, int given)
    {
        Assert.Equal(given, new PageRequest(Size: asked).Size);
    }

    private static ChangeNotice Create(ChangeKind kind) => new(
        Guid.CreateVersion7(),
        new DateTimeOffset(2026, 10, 28, 9, 14, 3, TimeSpan.Zero),
        new KeyedRef(Guid.CreateVersion7(), "billing"),
        new KeyedRef(Guid.CreateVersion7(), "production"),
        new KeyedRef(Guid.CreateVersion7(), "payments"),
        "v42",
        kind,
        new ActorRef(ActorKind.User, Guid.CreateVersion7(), "Sam"));
}
