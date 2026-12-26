# .NET SDK signatures

# 1. TunerClient

`public class`, `IAsyncDisposable`

| Property | Type |
| --- | --- |
| `Changed` | `EventHandler<BlockChange>?` (event) |

| Method | Parameters | Returns |
| --- | --- | --- |
| constructor | `TunerClientOptions options`, `HttpClient? httpClient = null` | |
| `StartAsync` | `CancellationToken ct = default` | `Task` |
| `Get` | `string block` | `BlockSnapshot` |
| `TryGet` | `string block`, `out BlockSnapshot? snapshot` | `bool` |
| `DisposeAsync` | none | `ValueTask` |

# 2. TunerClientOptions

`public class`

| Property | Type |
| --- | --- |
| `ServerUrl` | `Uri?`, settable |
| `Token` | `string?`, settable |
| `Project` | `string?`, settable |
| `Environment` | `string?`, settable |
| `Blocks` | `IList<string>`, settable |
| `UpdateStrategy` | `UpdateStrategy`, settable |
| `PollingInterval` | `TimeSpan`, settable |
| `InstanceId` | `string?`, settable |
| `CacheDirectory` | `string?`, settable |
| `CacheSecrets` | `bool`, settable |
| `AllowEmptyStart` | `bool`, settable |

# 3. Records and enums

| Enum | Values |
| --- | --- |
| `UpdateStrategy` | `Live`, `Polling`, `StartupOnly` |

| Record | Properties |
| --- | --- |
| `BlockSnapshot` | `string Block`, `string Version`, `Guid? ShadowId`, `bool IsStale`, `JsonElement Values` |
| `BlockChange` | `string Block`, `BlockSnapshot? Old`, `BlockSnapshot New` |
