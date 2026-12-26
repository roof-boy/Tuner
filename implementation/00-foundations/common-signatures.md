# Application.Common signatures

# 1. `IDomainEventHandler<in TEvent>`

`public interface`, `where TEvent : IDomainEvent`

| Method | Parameters | Returns |
| --- | --- | --- |
| `HandleAsync` | `TEvent domainEvent`, `CancellationToken ct` | `Task` |

# 2. IIntegrationEvent

`public interface`

| Property | Type |
| --- | --- |
| `Id` | `Guid` |
| `OccurredAt` | `DateTimeOffset` |

# 3. IOutbox

`public interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Append<TEvent> where TEvent : IIntegrationEvent` | `TEvent integrationEvent` | `void` |

# 4. `IIntegrationEventConsumer<in TEvent>`

`public interface`, `where TEvent : IIntegrationEvent`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ConsumeAsync` | `TEvent integrationEvent`, `CancellationToken ct` | `Task` |

# 5. IOutboxReader

`public interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ReadSinceAsync` | `Guid messageId`, `CancellationToken ct` | `Task<OutboxReplay>` |

# 6. ILeaseManager

`public interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `TryAcquireAsync` | `string name`, `TimeSpan duration`, `CancellationToken ct` | `Task<ILease?>` |

# 7. ILease

`public interface`, `IAsyncDisposable`

| Property | Type |
| --- | --- |
| `Name` | `string` |
| `Lost` | `CancellationToken` |

# 8. IActorContext

`public interface`

| Property | Type |
| --- | --- |
| `Kind` | `ActorKind` |
| `Id` | `Guid?` |
| `DisplayName` | `string` |
| `SourceIp` | `IPAddress?` |
| `ChangeSource` | `ChangeSource` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `ToRef` | none | `ActorRef` |
