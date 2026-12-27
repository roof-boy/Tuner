# .NET SDK internal signatures

# 1. TunerHttp

`internal class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `FetchAsync` | `IReadOnlyList<string> blocks`, `string? etag`, `CancellationToken ct` | `Task<FetchResult>` |
| `OpenLiveAsync` | `Guid? lastEventId`, `CancellationToken ct` | `Task<Stream>` |

# 2. LiveListener

`internal class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `RunAsync` | `Action<LiveSignal> onSignal`, `CancellationToken ct` | `Task` |

# 3. Poller

`internal class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `RunAsync` | `Action<LiveSignal> onSignal`, `CancellationToken ct` | `Task` |

# 4. UpdateLoop

`internal class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `RunAsync` | `CancellationToken ct` | `Task` |
| `Signal` | `LiveSignal signal` | `void` |

# 5. DiskCache

`internal class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `LoadAsync` | `CancellationToken ct` | `Task<IReadOnlyList<BlockSnapshot>?>` |
| `SaveAsync` | `IReadOnlyList<BlockSnapshot> blocks`, `CancellationToken ct` | `Task` |

# 6. BlockStore

`internal class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Get` | `string block` | `BlockSnapshot?` |
| `Replace` | `BlockSnapshot snapshot` | `BlockSnapshot?` |

# 7. Records

| Record | Properties |
| --- | --- |
| `FetchResult` | `bool NotModified`, `string? ETag`, `IReadOnlyList<BlockSnapshot> Blocks`, `IReadOnlyList<string> Missing` |
| `LiveSignal` | `string? Block`, `string? Version`, `string? Kind`, `bool RefetchAll` |
