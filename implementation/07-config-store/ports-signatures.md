# ConfigStore repository and internal classes

# 1. IConfigBlockRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid projectId`, `Guid blockId`, `CancellationToken ct` | `Task<ConfigBlock?>` |
| `FindAsync` | `Guid environmentId`, `string blockKey`, `CancellationToken ct` | `Task<ConfigBlock?>` |
| `GetVersionAsync` | `Guid blockId`, `Guid versionId`, `CancellationToken ct` | `Task<BlockVersion?>` |
| `ListAsync` | `Guid environmentId`, `CancellationToken ct` | `Task<IReadOnlyList<BlockSummaryDto>>` |
| `ListForProjectAsync` | `Guid projectId`, `CancellationToken ct` | `Task<IReadOnlyList<ConfigBlock>>` |
| `ListForEnvironmentAsync` | `Guid environmentId`, `CancellationToken ct` | `Task<IReadOnlyList<ConfigBlock>>` |
| `ListBySchemaAsync` | `Guid schemaId`, `CancellationToken ct` | `Task<IReadOnlyList<ConfigBlock>>` |
| `GetHistoryAsync` | `Guid blockId`, `PageRequest page`, `CancellationToken ct` | `Task<Page<BlockHistoryDto>>` |
| `GetIndexAsync` | `Guid environmentId`, `Guid? parentEnvironmentId`, `CancellationToken ct` | `Task<IReadOnlyList<BlockIndexEntry>>` |
| `ListVersionsBeyondAsync` | `Guid blockId`, `int keepNewest`, `CancellationToken ct` | `Task<IReadOnlyList<BlockVersion>>` |
| `FindUnusedSecretIdsAsync` | `Guid blockId`, `IReadOnlyCollection<Guid> removedVersionIds`, `CancellationToken ct` | `Task<IReadOnlySet<Guid>>` |
| `Add` | `ConfigBlock block` | `void` |
| `AddVersion` | `BlockVersion version` | `void` |
| `DeleteVersionsAsync` | `IReadOnlyCollection<Guid> versionIds`, `CancellationToken ct` | `Task<int>` |

# 2. BlockEventMapper

`internal class`, `IDomainEventHandler<BlockVersionPublished>`, `IDomainEventHandler<BlockMigrated>`, `IDomainEventHandler<BlockUndone>`, `IDomainEventHandler<BlockRedone>`, `IDomainEventHandler<BlockRestored>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `HandleAsync` | `BlockVersionPublished domainEvent`, `CancellationToken ct` | `Task` |
| `HandleAsync` | `BlockMigrated domainEvent`, `CancellationToken ct` | `Task` |
| `HandleAsync` | `BlockUndone domainEvent`, `CancellationToken ct` | `Task` |
| `HandleAsync` | `BlockRedone domainEvent`, `CancellationToken ct` | `Task` |
| `HandleAsync` | `BlockRestored domainEvent`, `CancellationToken ct` | `Task` |
