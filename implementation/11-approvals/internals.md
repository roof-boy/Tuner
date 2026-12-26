# Approvals internals

# 1. ChangeRequest

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `ProjectId` | `Guid` |
| `EnvironmentId` | `Guid` |
| `Action` | `ChangeAction` |
| `Items` | `IReadOnlyList<ChangeItem>` |
| `Shadow` | `ShadowPlan?` |
| `Author` | `ActorRef` |
| `Reason` | `string?` |
| `Status` | `ChangeRequestStatus` |
| `Reviews` | `IReadOnlyList<Review>` |
| `CreatedAt` | `DateTimeOffset` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Open` *(static)* | `Guid projectId`, `Guid environmentId`, `ChangeAction action`, `IReadOnlyList<ChangeItem> items`, `ShadowPlan? shadow`, `ActorRef author`, `string? reason`, `DateTimeOffset now` | `Result<ChangeRequest>` |
| `Approve` | `ActorRef reviewer`, `string? comment`, `DateTimeOffset now` | `Result` |
| `Deny` | `ActorRef reviewer`, `string? comment`, `DateTimeOffset now` | `Result` |
| `MarkOutOfDate` | none | `Result` |
| `Rebase` | `IReadOnlyList<ChangeItem> items`, `DateTimeOffset now` | `Result` |
| `Withdraw` | `ActorRef actor`, `DateTimeOffset now` | `Result` |

# 2. IChangeRequestRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid projectId`, `Guid requestId`, `CancellationToken ct` | `Task<ChangeRequest?>` |
| `ListAsync` | `ChangeRequestFilter filter`, `PageRequest page`, `CancellationToken ct` | `Task<Page<ChangeRequestSummaryDto>>` |
| `ListOpenForBlockAsync` | `Guid blockId`, `CancellationToken ct` | `Task<IReadOnlyList<ChangeRequest>>` |
| `Add` | `ChangeRequest request` | `void` |

# 3. ChangeApplier

`internal class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ApplyAsync` | `PreparedChange change`, `CancellationToken ct` | `Task<Result<AppliedChange>>` |

# 4. OutOfDateMarker

`internal class`, `IIntegrationEventConsumer<ChangeNotice>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ConsumeAsync` | `ChangeNotice integrationEvent`, `CancellationToken ct` | `Task` |

# 5. Records

| Record | Properties |
| --- | --- |
| `ChangeItem` | `Guid BlockId`, `Guid? BaseVersionId`, `JsonObject? Values`, `Guid? RestoreVersionId` |
| `ShadowPlan` | `bool WholeProject`, `decimal Percentage` |
| `Review` | `ActorRef Reviewer`, `ReviewDecision Decision`, `string? Comment`, `DateTimeOffset At` |
| `PreparedChange` | `Guid ProjectId`, `Guid EnvironmentId`, `ChangeAction Action`, `IReadOnlyList<ChangeItem> Items`, `ShadowPlan? Shadow`, `ActorRef Author`, `string? Reason`, `bool BreakGlass` |
