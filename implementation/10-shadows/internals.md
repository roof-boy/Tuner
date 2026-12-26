# Shadows internals

# 1. Shadow

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `ProjectId` | `Guid` |
| `EnvironmentId` | `Guid` |
| `Scope` | `ShadowScope` |
| `Percentage` | `decimal` |
| `Status` | `ShadowStatus` |
| `Candidates` | `IReadOnlyList<ShadowCandidate>` |
| `Pins` | `IReadOnlySet<string>` |
| `StartedBy` | `ActorRef` |
| `StartedAt` | `DateTimeOffset` |
| `EndedAt` | `DateTimeOffset?` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Start` *(static)* | `Guid projectId`, `Guid environmentId`, `ShadowScope scope`, `decimal percentage`, `IReadOnlyList<ShadowCandidate> candidates`, `ActorRef startedBy`, `DateTimeOffset now` | `Result<Shadow>` |
| `Resize` | `decimal percentage`, `DateTimeOffset now` | `Result` |
| `Pin` | `string instanceId`, `DateTimeOffset now` | `Result` |
| `Unpin` | `string instanceId`, `DateTimeOffset now` | `Result` |
| `DropCandidate` | `Guid blockId` | `Result` |
| `Commit` | `DateTimeOffset now` | `Result` |
| `RollBack` | `DateTimeOffset now` | `Result` |

# 2. IShadowRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid projectId`, `Guid shadowId`, `CancellationToken ct` | `Task<Shadow?>` |
| `ListRunningAsync` | `Guid environmentId`, `CancellationToken ct` | `Task<IReadOnlyList<Shadow>>` |
| `ListRunningForBlocksAsync` | `IReadOnlyCollection<Guid> blockIds`, `CancellationToken ct` | `Task<IReadOnlyList<Shadow>>` |
| `ListAsync` | `Guid environmentId`, `ShadowStatus? status`, `CancellationToken ct` | `Task<IReadOnlyList<ShadowDto>>` |
| `Add` | `Shadow shadow` | `void` |

# 3. Records

| Record | Properties |
| --- | --- |
| `ShadowCandidate` | `Guid BlockId`, `Guid? BaseVersionId`, `Guid CandidateVersionId` |

# 4. Domain events

| Record | Properties |
| --- | --- |
| `ShadowStarted` | `DateTimeOffset OccurredAt`, `Guid ShadowId`, `Guid EnvironmentId` |
| `ShadowResized` | `DateTimeOffset OccurredAt`, `Guid ShadowId`, `Guid EnvironmentId` |
| `ShadowCommitted` | `DateTimeOffset OccurredAt`, `Guid ShadowId`, `Guid EnvironmentId` |
| `ShadowRolledBack` | `DateTimeOffset OccurredAt`, `Guid ShadowId`, `Guid EnvironmentId` |

# 5. ShadowEventMapper

`internal class`, `IDomainEventHandler<ShadowStarted>`, `IDomainEventHandler<ShadowResized>`, `IDomainEventHandler<ShadowCommitted>`, `IDomainEventHandler<ShadowRolledBack>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `HandleAsync` | `ShadowStarted domainEvent`, `CancellationToken ct` | `Task` |
| `HandleAsync` | `ShadowResized domainEvent`, `CancellationToken ct` | `Task` |
| `HandleAsync` | `ShadowCommitted domainEvent`, `CancellationToken ct` | `Task` |
| `HandleAsync` | `ShadowRolledBack domainEvent`, `CancellationToken ct` | `Task` |
