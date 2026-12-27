using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Tuner.Application.Common.Contracts;
using Tuner.Infrastructure.Hosting;
using Tuner.Infrastructure.Jobs;
using Tuner.SharedKernel;

namespace Tuner.Infrastructure.Tests;

public class PeriodicJobTests
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);

    private readonly FakeTimeProvider _time = new();
    private readonly TestLeases _leases = new();

    [Fact]
    public async Task AFailedRunIsFollowedByTheNextOne()
    {
        var ct = TestContext.Current.CancellationToken;
        using var job = CreateJob();
        job.FailNext = true;

        await job.StartAsync(ct);
        Assert.Equal(ActorKind.System, await job.Runs.Reader.ReadAsync(ct));
        await AdvanceUntilNextRunAsync(job, ct);
        await job.StopAsync(ct);

        Assert.True(_leases.Released);
    }

    [Fact]
    public async Task WaitsWhileAnotherWorkerHoldsTheLease()
    {
        var ct = TestContext.Current.CancellationToken;
        using var job = CreateJob();
        _leases.HeldElsewhere = true;

        await job.StartAsync(ct);
        await _leases.Asked.Reader.ReadAsync(ct);
        Assert.False(job.Runs.Reader.TryPeek(out _));

        _leases.HeldElsewhere = false;
        await AdvanceUntilNextRunAsync(job, ct);
        await job.StopAsync(ct);
    }

    // The job may not have reached its delay yet, so one step forward is not always enough.
    private async Task AdvanceUntilNextRunAsync(TestJob job, CancellationToken ct)
    {
        while (!job.Runs.Reader.TryRead(out _))
        {
            _time.Advance(Interval);
            await Task.Delay(10, ct);
        }
    }

    private TestJob CreateJob()
    {
        var services = new ServiceCollection().AddLogging().AddScoped<IActorContext, SystemActorContext>().BuildServiceProvider();
        return new TestJob(services.GetRequiredService<IServiceScopeFactory>(), _leases, _time);
    }

    private sealed class TestJob(IServiceScopeFactory scopes, ILeaseManager leases, TimeProvider time)
        : PeriodicJob(scopes, leases, time, "test", Interval)
    {
        public Channel<ActorKind> Runs { get; } = Channel.CreateUnbounded<ActorKind>();

        public bool FailNext { get; set; }

        protected override Task RunOnceAsync(IServiceProvider services, CancellationToken ct)
        {
            Runs.Writer.TryWrite(services.GetRequiredService<IActorContext>().Kind);
            if (FailNext)
            {
                FailNext = false;
                throw new InvalidOperationException("Fails on purpose.");
            }

            return Task.CompletedTask;
        }
    }

    private sealed class TestLeases : ILeaseManager
    {
        public bool HeldElsewhere { get; set; }
        public bool Released { get; set; }
        public Channel<string> Asked { get; } = Channel.CreateUnbounded<string>();

        public Task<ILease?> TryAcquireAsync(string name, TimeSpan duration, CancellationToken ct)
        {
            Asked.Writer.TryWrite(name);
            return Task.FromResult<ILease?>(HeldElsewhere ? null : new TestLease(this));
        }
    }

    private sealed class TestLease(TestLeases leases) : ILease
    {
        public string Name => "test";
        public CancellationToken Lost => CancellationToken.None;

        public ValueTask DisposeAsync()
        {
            leases.Released = true;
            return ValueTask.CompletedTask;
        }
    }
}
