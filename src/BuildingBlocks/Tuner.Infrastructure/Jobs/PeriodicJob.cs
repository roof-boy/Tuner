using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Tuner.Application.Common.Contracts;

namespace Tuner.Infrastructure.Jobs
{
    /// <summary>
    /// Base of all scheduled jobs. Register one with <c>AddWorkerService</c>.
    /// <para>
    /// A worker keeps the lease between runs. Otherwise every worker would do the job once per interval, one after the
    /// other. When the worker stops, another one takes over and runs the job at once, so a job must be safe to run early.
    /// </para>
    /// </summary>
    public abstract partial class PeriodicJob : BackgroundService
    {
        private static readonly TimeSpan LeaseDuration = TimeSpan.FromMinutes(1);

        private readonly IServiceScopeFactory _scopes;
        private readonly ILeaseManager _leases;
        private readonly TimeProvider _time;
        private readonly string _name;
        private readonly TimeSpan _interval;

        protected PeriodicJob(IServiceScopeFactory scopes, ILeaseManager leases, TimeProvider time, string name, TimeSpan interval)
        {
            _scopes = scopes;
            _leases = leases;
            _time = time;
            _name = name;
            _interval = interval;
        }

        /// <summary>Should call one Application method. It runs in its own scope, where the actor is the system.</summary>
        protected abstract Task RunOnceAsync(IServiceProvider services, CancellationToken ct);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var retry = _interval < LeaseDuration ? _interval : LeaseDuration;
            try
            {
                while (true)
                {
                    try
                    {
                        await using var lease = await _leases.TryAcquireAsync(_name, LeaseDuration, stoppingToken);
                        if (lease is not null)
                        {
                            await RunWhileHeldAsync(lease, stoppingToken);
                        }
                    }
                    catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                    {
                        LogFailure(exception);
                    }

                    await Task.Delay(retry, _time, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // The server is stopping.
            }
        }

        private async Task RunWhileHeldAsync(ILease lease, CancellationToken stoppingToken)
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken, lease.Lost);
            while (!linked.IsCancellationRequested)
            {
                try
                {
                    await using var scope = _scopes.CreateAsyncScope();
                    await RunOnceAsync(scope.ServiceProvider, linked.Token);
                }
                catch (Exception exception) when (!linked.IsCancellationRequested)
                {
                    LogFailure(exception);
                }

                await Task.Delay(_interval, _time, linked.Token);
            }
        }

        private void LogFailure(Exception exception)
        {
            using var scope = _scopes.CreateScope();
            LogFailed(scope.ServiceProvider.GetRequiredService<ILogger<PeriodicJob>>(), exception, _name);
        }

        [LoggerMessage(LogLevel.Error, "The job {Job} failed. It runs again at the next interval")]
        private static partial void LogFailed(ILogger logger, Exception exception, string job);
    }
}
