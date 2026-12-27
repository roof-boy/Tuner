# Sources internals

# 1. SourceDefinition

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `ProjectId` | `Guid` |
| `BlockId` | `Guid` |
| `Kind` | `SourceKind` |
| `Settings` | `SourceSettings` |
| `Mapping` | `IReadOnlyList<FieldMap>` |
| `Refresh` | `RefreshSettings` |
| `FailurePolicy` | `FailurePolicy` |
| `SecretIds` | `IReadOnlyDictionary<string, Guid>` |
| `NextRunAt` | `DateTimeOffset?` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Update` | `SourceSettings settings`, `IReadOnlyList<FieldMap> mapping`, `RefreshSettings refresh`, `FailurePolicy failurePolicy`, `IReadOnlyDictionary<string, Guid> secretIds` | `Result` |
| `ScheduleNext` | `DateTimeOffset nextRunAt` | `void` |

# 2. DynamicValue

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `BlockId` | `Guid` |
| `Values` | `JsonObject?` |
| `Revision` | `long` |
| `FetchedAt` | `DateTimeOffset?` |
| `FailuresInARow` | `int` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Accept` | `JsonObject values`, `DateTimeOffset now` | `void` |
| `Fail` | `string error`, `DateTimeOffset now` | `void` |

# 3. ISourceRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid sourceId`, `CancellationToken ct` | `Task<SourceDefinition?>` |
| `GetByBlockAsync` | `Guid blockId`, `CancellationToken ct` | `Task<SourceDefinition?>` |
| `ListDueAsync` | `DateTimeOffset now`, `int limit`, `CancellationToken ct` | `Task<IReadOnlyList<SourceDefinition>>` |
| `ListReferencingAsync` | `Guid blockId`, `CancellationToken ct` | `Task<IReadOnlyList<SourceDefinition>>` |
| `GetValueAsync` | `Guid blockId`, `CancellationToken ct` | `Task<DynamicValue>` |
| `Add` | `SourceDefinition source` | `void` |
| `RemoveAsync` | `Guid sourceId`, `CancellationToken ct` | `Task` |

# 4. IFetchLogRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `AddAsync` | `Guid blockId`, `FetchLogEntryDto entry`, `CancellationToken ct` | `Task` |
| `ListAsync` | `Guid blockId`, `CancellationToken ct` | `Task<IReadOnlyList<FetchLogEntryDto>>` |
| `TrimAsync` | `Guid blockId`, `int keep`, `CancellationToken ct` | `Task` |

# 5. ISourceRefresher

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `FetchAndStoreAsync` | `Guid blockId`, `CancellationToken ct` | `Task<Result<DynamicResult>>` |

# 6. Records

| Record | Properties |
| --- | --- |
| `FetchContext` | `SourceSettings Settings`, `Guid ProjectId`, `Guid BlockId`, `IReadOnlyDictionary<string, SecretValue> Secrets`, `JsonObject? PreviousValues` |
| `FetchOutcome` | `JsonNode? Raw`, `string? Error`, `IReadOnlyList<string> Logs`, `TimeSpan Duration` |

# 7. Domain events

| Record | Properties |
| --- | --- |
| `DynamicValueChanged` | `DateTimeOffset OccurredAt`, `Guid BlockId`, `long Revision` |
| `SourceFailing` | `DateTimeOffset OccurredAt`, `Guid BlockId`, `string Error` |
| `SourceRecovered` | `DateTimeOffset OccurredAt`, `Guid BlockId` |

# 8. SourceEventMapper

`internal class`, `IDomainEventHandler<DynamicValueChanged>`, `IDomainEventHandler<SourceFailing>`, `IDomainEventHandler<SourceRecovered>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `HandleAsync` | `DynamicValueChanged domainEvent`, `CancellationToken ct` | `Task` |
| `HandleAsync` | `SourceFailing domainEvent`, `CancellationToken ct` | `Task` |
| `HandleAsync` | `SourceRecovered domainEvent`, `CancellationToken ct` | `Task` |

# 9. ReferenceChangeConsumer

`internal class`, `IIntegrationEventConsumer<ChangeNotice>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ConsumeAsync` | `ChangeNotice integrationEvent`, `CancellationToken ct` | `Task` |
