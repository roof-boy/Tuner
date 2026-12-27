# Application.Common contracts

Exact signatures: [common-signatures](common-signatures.md), [message-signatures](message-signatures.md).

Project `Tuner.Application.Common`. Interfaces only; the implementations are in `Tuner.Infrastructure` or `Tuner.Api`.

# 1. Declare the contracts

| Contract | Methods | Built in |
| --- | --- | --- |
| `IUnitOfWork` | `ExecuteAsync` | [unit-of-work](unit-of-work.md) |
| `IDomainEventHandler<T>` | `HandleAsync` | each module |
| `IOutbox` | `Append` | [outbox](outbox.md) |
| `IOutboxReader` | `ReadSinceAsync` | [outbox](outbox.md) |
| `IIntegrationEventConsumer<T>` | `ConsumeAsync` | consuming modules |
| `IChangeBus` | `PublishAsync`, `SubscribeAsync` | [bus-and-leases](bus-and-leases.md) |
| `ILeaseManager` | `TryAcquireAsync` | [bus-and-leases](bus-and-leases.md) |
| `IActorContext` | properties only, see 2 | [api-host](api-host.md) |

# 2. IActorContext

| Property | Meaning |
| --- | --- |
| `Kind` | `User`, `Token` or `System` |
| `Id`, `DisplayName` | who |
| `SourceIp` | null for `System` |
| `ChangeSource` | `Dashboard` or `Api` |

- Background jobs and outbox consumers run as `System`.

# 3. Permission

| Value | Lowest role |
| --- | --- |
| `ViewValues` | Viewer |
| `EditValues` | Editor |
| `Review` | Reviewer |
| `Admin` | Admin |
| `RevealSecrets` | granted separately |
| `InstanceAdmin` | instance role |

# 4. ChangeNotice

The one shape that feeds SSE, webhooks and caches.

- Holds: event id, type, time, project, environment and block (id and key of each), version, kind, actor.
- `Kind` is one of `published`, `undone`, `redone`, `restored`, `migrated`, `dynamic_changed`, `shadow_started`, `shadow_resized`, `shadow_committed`, `shadow_rolled_back`.
- Must never have a property that can hold values.
- `ToWire()` gives the public envelope from design 7.2: keys only, no internal ids.

# 5. Paging

- `PageRequest` (cursor, size up to 200) and `Page<T>` (items, next cursor).
- Cursors are the last id. UUIDv7 keeps them in time order.

