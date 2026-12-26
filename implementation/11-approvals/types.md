# Approvals types

# 1. Enums

| Enum | Values |
| --- | --- |
| `ChangeAction` | `Publish`, `Shadow`, `Undo`, `Redo`, `Restore` |
| `ChangeRequestStatus` | `Open`, `OutOfDate`, `Approved`, `Denied`, `Withdrawn` |
| `ReviewDecision` | `Approved`, `Denied` |

# 2. Requests

| Record | Properties |
| --- | --- |
| `ChangeSubmission` | `Guid ProjectId`, `Guid EnvironmentId`, `ChangeAction Action`, `IReadOnlyList<ChangeSubmissionItem> Items`, `ShadowOptions? Shadow`, `string? Reason` |
| `ChangeSubmissionItem` | `Guid BlockId`, `Guid? ExpectedLiveVersionId`, `JsonObject? Values`, `Guid? RestoreVersionId` |
| `ShadowOptions` | `bool WholeProject`, `decimal Percentage` |
| `ReviewRequest` | `Guid ProjectId`, `Guid RequestId`, `string? Comment` |
| `ChangeRequestFilter` | `Guid? ProjectId`, `Guid? EnvironmentId`, `ChangeRequestStatus? Status` |

# 3. Results

| Record | Properties |
| --- | --- |
| `ChangeOutcome` | `AppliedChange? Applied`, `Guid? ChangeRequestId` |
| `AppliedChange` | `IReadOnlyList<BlockVersionDto> Versions`, `ShadowDto? Shadow` |
| `ChangeRequestSummaryDto` | `Guid Id`, `Guid ProjectId`, `Guid EnvironmentId`, `ChangeAction Action`, `ActorRef Author`, `string? Reason`, `ChangeRequestStatus Status`, `DateTimeOffset CreatedAt` |
| `ChangeRequestDto` | `ChangeRequestSummaryDto Summary`, `ShadowOptions? Shadow`, `IReadOnlyList<ChangeItemDto> Items`, `IReadOnlyList<ReviewDto> Reviews` |
| `ChangeItemDto` | `Guid BlockId`, `string BlockName`, `Guid? BaseVersionId`, `IReadOnlyList<FieldChangeDto> Changes` |
| `ReviewDto` | `ActorRef Reviewer`, `ReviewDecision Decision`, `string? Comment`, `DateTimeOffset At` |

# 4. Integration events

| Record | Properties |
| --- | --- |
| `ChangeRequestOpenedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid RequestId`, `Guid ProjectId`, `Guid EnvironmentId`, `ProjectRole ReviewerRole`, `ActorRef Author` |
| `ChangeRequestApprovedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid RequestId` |
| `ChangeRequestDeniedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid RequestId` |
| `ChangeRequestWithdrawnEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid RequestId` |
| `BreakGlassUsedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid ProjectId`, `Guid EnvironmentId`, `ProjectRole ReviewerRole`, `ActorRef Actor`, `string? Reason` |
