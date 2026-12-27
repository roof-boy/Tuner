using System.Buffers.Binary;
using Npgsql;
using Tuner.Application.Common.Contracts;
using Tuner.Application.Common.Messages;

namespace Tuner.Infrastructure.Outbox
{
    internal sealed class OutboxReader(NpgsqlDataSource dataSource, TimeProvider time) : IOutboxReader
    {
        // Ids are made before the commit, so a slow transaction can land behind a faster one.
        private static readonly TimeSpan Overlap = TimeSpan.FromSeconds(10);

        public async Task<OutboxReplay> ReadSinceAsync(Guid messageId, CancellationToken ct)
        {
            if (GetTime(messageId) is not { } since || since - Overlap < time.GetUtcNow() - OutboxCleanupJob.Retention)
            {
                return new OutboxReplay(HasGap: true, []);
            }

            await using var command = dataSource.CreateCommand(
                "select payload from outbox.messages where type = $1 and id >= $2 and id <> $3 order by id");
            command.Parameters.AddWithValue(OutboxSerializer.GetTypeName(typeof(ChangeNotice)));
            command.Parameters.AddWithValue(GetFirstId(since - Overlap));
            command.Parameters.AddWithValue(messageId);

            var notices = new List<ChangeNotice>();
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                notices.Add((ChangeNotice)OutboxSerializer.ToEvent(reader.GetString(0), typeof(ChangeNotice)));
            }

            return new OutboxReplay(HasGap: false, notices);
        }

        /// <summary>Null when the id is not a UUIDv7, which only happens when a client made it up.</summary>
        private static DateTimeOffset? GetTime(Guid id)
        {
            if (id.Version != 7)
            {
                return null;
            }

            Span<byte> bytes = stackalloc byte[16];
            id.TryWriteBytes(bytes, bigEndian: true, out _);
            var milliseconds = BinaryPrimitives.ReadInt64BigEndian(bytes) >> 16;
            return milliseconds <= DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()
                ? DateTimeOffset.FromUnixTimeMilliseconds(milliseconds)
                : null;
        }

        /// <summary>The lowest id that could be made at this time.</summary>
        private static Guid GetFirstId(DateTimeOffset at)
        {
            Span<byte> bytes = stackalloc byte[16];
            bytes.Clear();
            BinaryPrimitives.WriteInt64BigEndian(bytes, at.ToUnixTimeMilliseconds() << 16);
            return new Guid(bytes, bigEndian: true);
        }
    }
}
