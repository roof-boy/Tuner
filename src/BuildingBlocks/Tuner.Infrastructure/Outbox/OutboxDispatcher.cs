using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Tuner.Application.Common.Contracts;
using Tuner.Application.Common.Messages;
using Tuner.SharedKernel;

namespace Tuner.Infrastructure.Outbox
{
    /// <summary>
    /// Brings committed messages to their consumers. The claimed rows stay locked until the batch is done, so two
    /// dispatchers never work on the same message, and the messages of one that crashes are free again at once.
    /// </summary>
    public partial class OutboxDispatcher(
        NpgsqlDataSource dataSource,
        IServiceScopeFactory scopes,
        IEnumerable<OutboxConsumerRegistration> registrations,
        TimeProvider time,
        ILogger<OutboxDispatcher> logger) : BackgroundService
    {
        internal const int MaxAttempts = 10;

        private const int BatchSize = 20;

        private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(1);
        private static readonly TimeSpan CountInterval = TimeSpan.FromSeconds(10);
        private static readonly TimeSpan MaxBackoff = TimeSpan.FromMinutes(5);

        private readonly ILookup<string, OutboxConsumerRegistration> _consumers =
            registrations.ToLookup(registration => OutboxSerializer.GetTypeName(registration.EventType));

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ListenAsync(stoppingToken);
                }
                catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                {
                    LogRestarting(logger, exception);
                    await Task.Delay(PollInterval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
        }

        /// <summary>Handles one batch and returns how many messages it held.</summary>
        protected async Task<int> DispatchBatchAsync(CancellationToken ct)
        {
            await using var connection = await dataSource.OpenConnectionAsync(ct);
            await using var transaction = await connection.BeginTransactionAsync(ct);

            var messages = await ClaimAsync(connection, ct);
            foreach (var message in messages)
            {
                await DispatchAsync(message, connection, ct);
            }

            await transaction.CommitAsync(ct);
            return messages.Count;
        }

        private async Task ListenAsync(CancellationToken ct)
        {
            await using var listener = await dataSource.OpenConnectionAsync(ct);
            await using (var listen = new NpgsqlCommand($"listen {OutboxSchema.Channel}", listener))
            {
                await listen.ExecuteNonQueryAsync(ct);
            }

            var lastCount = 0L;
            while (true)
            {
                while (await DispatchBatchAsync(ct) > 0)
                {
                }

                if (lastCount == 0 || time.GetElapsedTime(lastCount) >= CountInterval)
                {
                    lastCount = time.GetTimestamp();
                    OutboxMetrics.SetPending(await CountPendingAsync(ct));
                }

                // Wakes up on a notification. The timeout is the fallback, and picks up messages whose backoff is over.
                await listener.WaitAsync(PollInterval, ct);
            }
        }

        private async Task<List<ClaimedMessage>> ClaimAsync(NpgsqlConnection connection, CancellationToken ct)
        {
            await using var command = new NpgsqlCommand(
                """
                select id, type, payload, trace_context, attempts
                from outbox.messages
                where dispatched_at is null and parked_at is null and (next_attempt_at is null or next_attempt_at <= $1)
                order by id
                limit $2
                for update skip locked
                """,
                connection);
            command.Parameters.AddWithValue(time.GetUtcNow());
            command.Parameters.AddWithValue(BatchSize);

            var messages = new List<ClaimedMessage>();
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                messages.Add(new ClaimedMessage(
                    reader.GetGuid(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3),
                    reader.GetInt32(4)));
            }

            return messages;
        }

        private async Task DispatchAsync(ClaimedMessage message, NpgsqlConnection connection, CancellationToken ct)
        {
            var failures = new List<(string Consumer, Exception Exception)>();
            var consumers = _consumers[message.Type].ToList();
            if (consumers.Count > 0)
            {
                var done = await GetReceiptsAsync(message.Id, connection, ct);
                foreach (var consumer in consumers.Where(consumer => !done.Contains(consumer.Consumer)))
                {
                    try
                    {
                        await ConsumeAsync(message, consumer, ct);
                    }
                    catch (Exception exception) when (!ct.IsCancellationRequested)
                    {
                        LogConsumerFailed(logger, exception, consumer.Consumer, message.Type, message.Id, message.Attempts + 1);
                        failures.Add((consumer.Consumer, exception));
                    }
                }
            }

            if (failures.Count == 0)
            {
                await ExecuteAsync(connection, "update outbox.messages set dispatched_at = $2 where id = $1", ct,
                    message.Id, time.GetUtcNow());
                return;
            }

            var attempts = message.Attempts + 1;
            if (attempts < MaxAttempts)
            {
                await ExecuteAsync(connection, "update outbox.messages set attempts = $2, next_attempt_at = $3 where id = $1", ct,
                    message.Id, attempts, time.GetUtcNow() + GetBackoff(attempts));
                return;
            }

            await ParkAsync(message, attempts, failures, connection, ct);
        }

        private async Task ConsumeAsync(ClaimedMessage message, OutboxConsumerRegistration registration, CancellationToken ct)
        {
            // Continues the trace of the click that caused the message.
            using var activity = TunerTelemetry.Source.StartActivity(
                $"consume {message.Type}", ActivityKind.Consumer, message.TraceContext);
            activity?.SetTag("tuner.consumer", registration.Consumer);

            var integrationEvent = OutboxSerializer.ToEvent(message.Payload, registration.EventType);

            await using var scope = scopes.CreateAsyncScope();
            var services = scope.ServiceProvider;
            var receipts = services.GetRequiredService<OutboxDbContext>().Receipts;

            // The receipt commits together with what the consumer changed.
            var result = await services.GetRequiredService<IUnitOfWork>().ExecuteAsync(
                new ConsumeOutboxMessage(message.Id, registration.Consumer),
                async token =>
                {
                    receipts.Add(new OutboxReceipt
                    {
                        MessageId = message.Id,
                        Consumer = registration.Consumer,
                        ConsumedAt = time.GetUtcNow()
                    });
                    await registration.ConsumeAsync(services, integrationEvent, token);
                    return Result.Success();
                },
                ct);

            if (result.IsFailure)
            {
                throw new InvalidOperationException($"{result.Error!.Code}: {result.Error.Message}");
            }
        }

        private async Task ParkAsync(
            ClaimedMessage message,
            int attempts,
            List<(string Consumer, Exception Exception)> failures,
            NpgsqlConnection connection,
            CancellationToken ct)
        {
            var now = time.GetUtcNow();
            LogParked(logger, message.Type, message.Id, attempts);
            await ExecuteAsync(connection, "update outbox.messages set attempts = $2, parked_at = $3 where id = $1", ct,
                message.Id, attempts, now);

            // A parked alert must not raise another alert, or this would never end.
            if (message.Type == OutboxSerializer.GetTypeName(typeof(OutboxMessageParkedEvent)))
            {
                return;
            }

            foreach (var (consumer, exception) in failures)
            {
                var parked = OutboxSerializer.ToMessage(new OutboxMessageParkedEvent(
                    Guid.CreateVersion7(now), now, message.Id, message.Type, consumer, exception.Message));

                await ExecuteAsync(connection,
                    "insert into outbox.messages (id, occurred_at, type, payload, attempts) values ($1, $2, $3, $4::jsonb, 0)", ct,
                    parked.Id, parked.OccurredAt, parked.Type, parked.Payload);
            }

            await ExecuteAsync(connection, OutboxSchema.NotifySql, ct);
        }

        private static async Task<HashSet<string>> GetReceiptsAsync(Guid messageId, NpgsqlConnection connection, CancellationToken ct)
        {
            await using var command = new NpgsqlCommand("select consumer from outbox.receipts where message_id = $1", connection);
            command.Parameters.AddWithValue(messageId);

            var consumers = new HashSet<string>(StringComparer.Ordinal);
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                consumers.Add(reader.GetString(0));
            }

            return consumers;
        }

        private async Task<long> CountPendingAsync(CancellationToken ct)
        {
            await using var command = dataSource.CreateCommand(
                "select count(*) from outbox.messages where dispatched_at is null and parked_at is null");
            return (long)(await command.ExecuteScalarAsync(ct))!;
        }

        private static async Task ExecuteAsync(
            NpgsqlConnection connection, string sql, CancellationToken ct, params object[] parameters)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(parameter);
            }

            await command.ExecuteNonQueryAsync(ct);
        }

        // 2, 4, 8 seconds and so on.
        private static TimeSpan GetBackoff(int attempts)
        {
            var backoff = TimeSpan.FromSeconds(Math.Pow(2, attempts));
            return backoff < MaxBackoff ? backoff : MaxBackoff;
        }

        [LoggerMessage(LogLevel.Error, "The outbox dispatcher lost its connection and starts again")]
        private static partial void LogRestarting(ILogger logger, Exception exception);

        [LoggerMessage(LogLevel.Warning, "{Consumer} failed on {MessageType} {MessageId}, attempt {Attempt}")]
        private static partial void LogConsumerFailed(
            ILogger logger, Exception exception, string consumer, string messageType, Guid messageId, int attempt);

        [LoggerMessage(LogLevel.Error, "Parked {MessageType} {MessageId} after {Attempts} attempts")]
        private static partial void LogParked(ILogger logger, string messageType, Guid messageId, int attempts);

        private sealed record ClaimedMessage(Guid Id, string Type, string Payload, string? TraceContext, int Attempts);
    }

    /// <summary>The operation that one consumer runs in.</summary>
    internal sealed record ConsumeOutboxMessage(Guid MessageId, string Consumer);
}
