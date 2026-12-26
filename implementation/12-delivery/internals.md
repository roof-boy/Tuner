# Delivery internals

# 1. ISnapshotCache

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetEnvironmentAsync` | `string projectKey`, `string environmentKey`, `Func<CancellationToken, Task<Result<ResolvedEnvironment>>> load`, `CancellationToken ct` | `Task<Result<ResolvedEnvironment>>` |
| `GetIndexAsync` | `Guid environmentId`, `Func<CancellationToken, Task<Result<DeliveryIndex>>> load`, `CancellationToken ct` | `Task<Result<DeliveryIndex>>` |
| `GetSnapshotAsync` | `Guid environmentId`, `Guid blockId`, `string version`, `Func<CancellationToken, Task<Result<ResolvedValues>>> load`, `CancellationToken ct` | `Task<Result<ResolvedValues>>` |
| `EvictEnvironmentAsync` | `Guid environmentId`, `CancellationToken ct` | `Task` |
| `EvictAllAsync` | `CancellationToken ct` | `Task` |

# 2. IInstanceRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `UpsertManyAsync` | `IReadOnlyCollection<InstanceSighting> sightings`, `CancellationToken ct` | `Task` |
| `ListAsync` | `Guid environmentId`, `CancellationToken ct` | `Task<IReadOnlyList<InstanceSighting>>` |
| `TrimAsync` | `DateTimeOffset notSeenSince`, `CancellationToken ct` | `Task<int>` |

# 3. CacheInvalidator

`internal class`, `IIntegrationEventConsumer<ChangeNotice>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ConsumeAsync` | `ChangeNotice integrationEvent`, `CancellationToken ct` | `Task` |

# 4. Records

| Record | Properties |
| --- | --- |
| `DeliveryIndex` | `EnvironmentIndex Blocks`, `IReadOnlyList<RunningShadow> Shadows` |
