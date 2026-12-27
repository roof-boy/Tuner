# Dashboard internals

# 1. IAlertRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ListOpenAsync` | `IReadOnlyCollection<Guid>? projectIds`, `bool includeInstance`, `CancellationToken ct` | `Task<IReadOnlyList<AlertDto>>` |
| `GetAsync` | `Guid alertId`, `CancellationToken ct` | `Task<AlertDto?>` |
| `RaiseAsync` | `AlertKind kind`, `string causeKey`, `Guid? projectId`, `string message`, `DateTimeOffset now`, `CancellationToken ct` | `Task` |
| `ClearAsync` | `AlertKind kind`, `string causeKey`, `CancellationToken ct` | `Task` |
| `DismissAsync` | `Guid alertId`, `CancellationToken ct` | `Task` |

# 2. IReviewQueueRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ListAsync` | `IReadOnlyCollection<Guid>? projectIds`, `CancellationToken ct` | `Task<IReadOnlyList<ReviewQueueItemDto>>` |
| `IsEmptyAsync` | `CancellationToken ct` | `Task<bool>` |
| `Add` | `ReviewQueueItemDto item` | `void` |
| `RemoveAsync` | `Guid requestId`, `CancellationToken ct` | `Task` |

# 3. IPreferenceRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid userId`, `CancellationToken ct` | `Task<PreferencesDto?>` |
| `SaveAsync` | `Guid userId`, `PreferencesDto preferences`, `CancellationToken ct` | `Task` |

# 4. ReviewQueueConsumer

`internal class`, `IIntegrationEventConsumer<ChangeRequestOpenedEvent>`, `IIntegrationEventConsumer<ChangeRequestApprovedEvent>`, `IIntegrationEventConsumer<ChangeRequestDeniedEvent>`, `IIntegrationEventConsumer<ChangeRequestWithdrawnEvent>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ConsumeAsync` | `ChangeRequestOpenedEvent integrationEvent`, `CancellationToken ct` | `Task` |
| `ConsumeAsync` | `ChangeRequestApprovedEvent integrationEvent`, `CancellationToken ct` | `Task` |
| `ConsumeAsync` | `ChangeRequestDeniedEvent integrationEvent`, `CancellationToken ct` | `Task` |
| `ConsumeAsync` | `ChangeRequestWithdrawnEvent integrationEvent`, `CancellationToken ct` | `Task` |

# 5. AlertConsumer

`internal class`, `IIntegrationEventConsumer<OutboxMessageParkedEvent>`, `IIntegrationEventConsumer<BreakGlassUsedEvent>`, `IIntegrationEventConsumer<SourceFailingEvent>`, `IIntegrationEventConsumer<SourceRecoveredEvent>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ConsumeAsync` | `OutboxMessageParkedEvent integrationEvent`, `CancellationToken ct` | `Task` |
| `ConsumeAsync` | `BreakGlassUsedEvent integrationEvent`, `CancellationToken ct` | `Task` |
| `ConsumeAsync` | `SourceFailingEvent integrationEvent`, `CancellationToken ct` | `Task` |
| `ConsumeAsync` | `SourceRecoveredEvent integrationEvent`, `CancellationToken ct` | `Task` |
