using Microsoft.Extensions.Logging;
using Npgsql;
using Tuner.Application.Common.Contracts;

namespace Tuner.Infrastructure.Jobs
{
    internal sealed partial class PostgresLease : ILease
    {
        private readonly NpgsqlDataSource _dataSource;
        private readonly Guid _owner;
        private readonly TimeSpan _duration;
        private readonly ILogger _logger;
        private readonly CancellationTokenSource _lost = new();
        private readonly CancellationTokenSource _disposing = new();
        private readonly Task _renewing;
        private bool _disposed;

        public PostgresLease(
            NpgsqlDataSource dataSource, string name, Guid owner, TimeSpan duration, long acquiredAt, ILogger logger)
        {
            _dataSource = dataSource;
            _owner = owner;
            _duration = duration;
            _logger = logger;
            Name = name;
            Lost = _lost.Token;
            _renewing = RenewAsync(acquiredAt);
        }

        public string Name { get; }

        public CancellationToken Lost { get; }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            await _disposing.CancelAsync();
            await _renewing;

            try
            {
                await using var release = _dataSource.CreateCommand(
                    "update outbox.leases set owner = null, expires_at = now() where name = $1 and owner = $2");
                release.Parameters.AddWithValue(Name);
                release.Parameters.AddWithValue(_owner);
                await release.ExecuteNonQueryAsync();
            }
            catch (NpgsqlException exception)
            {
                // Not worth failing a finished job. The lease runs out by itself.
                LogReleaseFailed(_logger, exception, Name);
            }

            _disposing.Dispose();
            _lost.Dispose();
        }

        private async Task RenewAsync(long renewedAt)
        {
            var pause = _duration / 3;
            try
            {
                while (true)
                {
                    await Task.Delay(pause, _disposing.Token);

                    var left = _duration - TimeProvider.System.GetElapsedTime(renewedAt);
                    if (left <= TimeSpan.Zero)
                    {
                        break;
                    }

                    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(_disposing.Token);
                    timeout.CancelAfter(left);

                    var startedAt = TimeProvider.System.GetTimestamp();
                    try
                    {
                        if (!await TryRenewAsync(timeout.Token))
                        {
                            break;
                        }

                        renewedAt = startedAt;
                        pause = _duration / 3;
                    }
                    catch (Exception exception) when (!_disposing.IsCancellationRequested)
                    {
                        // The database may be back before the lease ends.
                        LogRenewFailed(_logger, exception, Name);
                        pause = _duration / 10;
                    }
                }
            }
            catch (OperationCanceledException) when (_disposing.IsCancellationRequested)
            {
                return;
            }

            LogLost(_logger, Name);
            await _lost.CancelAsync();
        }

        private async Task<bool> TryRenewAsync(CancellationToken ct)
        {
            await using var renew = _dataSource.CreateCommand(
                "update outbox.leases set expires_at = now() + $3 where name = $1 and owner = $2");
            renew.Parameters.AddWithValue(Name);
            renew.Parameters.AddWithValue(_owner);
            renew.Parameters.AddWithValue(_duration);
            return await renew.ExecuteNonQueryAsync(ct) == 1;
        }

        [LoggerMessage(LogLevel.Warning, "Could not renew the lease {Name}")]
        private static partial void LogRenewFailed(ILogger logger, Exception exception, string name);

        [LoggerMessage(LogLevel.Warning, "Could not release the lease {Name}")]
        private static partial void LogReleaseFailed(ILogger logger, Exception exception, string name);

        [LoggerMessage(LogLevel.Warning, "Lost the lease {Name}")]
        private static partial void LogLost(ILogger logger, string name);
    }
}
