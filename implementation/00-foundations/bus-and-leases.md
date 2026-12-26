# Change bus and leases

Exact signatures: [common-signatures](common-signatures.md), [message-signatures](message-signatures.md), [infrastructure-signatures](infrastructure-signatures.md).

# 1. IChangeBus

Sends `ChangeNotice`s and token revocations between replicas.

| Method | Parameters | Returns |
| --- | --- | --- |
| `PublishAsync` | `BusMessage message`, `CancellationToken ct` | `Task` |
| `SubscribeAsync` | `Func<BusMessage, CancellationToken, Task> handler`, `Func<CancellationToken, Task> onReconnected`, `CancellationToken ct` | `Task<IAsyncDisposable>` |

## 1.1 ValkeyChangeBus

- Should use pub/sub on the channel `tuner:changes`.
- Should tell subscribers when the connection was lost and came back, so they can clear their caches. Pub/sub drops messages while disconnected.

## 1.2 InMemoryChangeBus

- Used when no Valkey is configured, and in tests.
- The server should log a warning if it starts with more than one replica configured and no Valkey.

# 2. ILeaseManager

Stops two workers from running the same job.

## 2.1 TryAcquireAsync

- Takes a job name and a duration. Returns a lease, or null when another worker holds it.
- Should use a row in `outbox.leases` with `FOR UPDATE SKIP LOCKED` and an expiry time.
- The lease should renew itself while held and release on dispose.

# 3. PeriodicJob

Base class for all scheduled jobs in modules.

- Takes a name and an interval. Runs only in the `worker` role.
- Should take the lease, open a DI scope, set the actor to `System`, and call one Application method.
- Should log a failure and carry on at the next interval.

