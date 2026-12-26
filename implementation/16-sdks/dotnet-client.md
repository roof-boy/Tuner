# Tuner.Client (.NET)

Exact signatures: [dotnet-signatures](dotnet-signatures.md), [dotnet-internals-signatures](dotnet-internals-signatures.md).

`sdks/dotnet/Tuner.Client`. Targets net8.0 and net10.0. Uses only Microsoft.Extensions packages.

# 1. TunerClient (public)

| Member | Does |
| --- | --- |
| `StartAsync` | first fetch, then the update loop |
| `Get(block)` | current `BlockSnapshot`: values, version, shadow, stale |
| `Changed` | event with `BlockChange` |
| `DisposeAsync` | stops everything |

- Safe to use from many threads. Readers never wait for an update.

# 2. TunerClientOptions (public)

`ServerUrl`, `Token`, `Project`, `Environment`, `Blocks`, `UpdateStrategy`, `PollingInterval`, `InstanceId`, `CacheDirectory`, `CacheSecrets`, `AllowEmptyStart`

- Should be checked in the constructor, with messages that name the option.

# 3. Internal classes

| Class | Exposes | Does |
| --- | --- | --- |
| `TunerHttp` | `FetchAsync`, `OpenLiveAsync` | headers, ETags, Problem Details |
| `LiveListener` | `RunAsync` | SSE with `System.Net.ServerSentEvents`, reconnects |
| `Poller` | `RunAsync` | timed fetches |
| `UpdateLoop` | `RunAsync`, `Signal` | picks listener or poller, joins events, applies |
| `DiskCache` | `LoadAsync`, `SaveAsync` | file per environment |
| `BlockStore` | `Get`, `Replace` | swaps immutable snapshots |

- The live stream needs its own `HttpClient` without a timeout. A 45 second silence means it is dead, since heartbeats come every 15.

# 4. Tests

- Conformance runner
- A slow callback doesn't hold up readers

