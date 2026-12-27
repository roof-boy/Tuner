using Tuner.Application.Common.Messages;

namespace Tuner.Application.Common.Contracts
{
    public sealed record OutboxReplay(bool HasGap, IReadOnlyList<ChangeNotice> Notices);

    public interface IOutboxReader
    {
        Task<OutboxReplay> ReadSinceAsync(Guid messageId, CancellationToken ct);
    }
}
