# Projects types

# 1. Requests

| Record | Properties |
| --- | --- |
| `CreateProjectRequest` | `string Name`, `string? Key`, `string? Description` |
| `UpdateProjectRequest` | `Guid ProjectId`, `string Name`, `string? Description` |
| `SetRetentionRequest` | `Guid ProjectId`, `int VersionsToKeep` |
| `CreateEnvironmentRequest` | `Guid ProjectId`, `string Name`, `string? Key`, `EnvironmentMode Mode`, `Guid? SourceEnvironmentId` |
| `SetApprovalPolicyRequest` | `Guid ProjectId`, `Guid EnvironmentId`, `bool RequireApproval`, `ProjectRole ReviewerRole` |

# 2. Results

| Record | Properties |
| --- | --- |
| `ProjectDto` | `Guid Id`, `string Name`, `string Key`, `string? Description`, `int VersionsToKeep` |
| `EnvironmentDto` | `Guid Id`, `Guid ProjectId`, `string Name`, `string Key`, `Guid? ParentId`, `bool RequireApproval`, `ProjectRole ReviewerRole` |
| `ResolvedEnvironment` | `Guid ProjectId`, `string ProjectKey`, `EnvironmentDto Environment` |

# 3. Enums and events

| Enum | Values |
| --- | --- |
| `EnvironmentMode` | `Empty`, `Copy`, `Inherit` |

| Record | Properties |
| --- | --- |
| `EnvironmentCreatedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid ProjectId`, `Guid EnvironmentId` |
| `ApprovalPolicyChangedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid ProjectId`, `Guid EnvironmentId`, `bool RequireApproval`, `ProjectRole ReviewerRole` |
