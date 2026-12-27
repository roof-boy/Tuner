# Projects internals

# 1. Project

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `Name` | `string` |
| `Key` | `string` |
| `Description` | `string?` |
| `VersionsToKeep` | `int` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `string name`, `string? key`, `string? description`, `DateTimeOffset now` | `Result<Project>` |
| `Rename` | `string name`, `string? description` | `Result` |
| `SetVersionsToKeep` | `int count` | `Result` |

# 2. ProjectEnvironment

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `ProjectId` | `Guid` |
| `Name` | `string` |
| `Key` | `string` |
| `ParentId` | `Guid?` |
| `RequireApproval` | `bool` |
| `ReviewerRole` | `ProjectRole` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `Guid projectId`, `string name`, `string? key`, `ProjectEnvironment? parent`, `DateTimeOffset now` | `Result<ProjectEnvironment>` |
| `SetApprovalPolicy` | `bool requireApproval`, `ProjectRole reviewerRole`, `bool parentRequiresApproval`, `bool anyChildRequiresApproval`, `DateTimeOffset now` | `Result` |

# 3. KeyMaker

`internal static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `FromName` *(static)* | `string name` | `Result<string>` |
| `IsValid` *(static)* | `string key` | `bool` |

# 4. IProjectRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid projectId`, `CancellationToken ct` | `Task<Project?>` |
| `FindByKeyAsync` | `string key`, `CancellationToken ct` | `Task<Project?>` |
| `ListAsync` | `IReadOnlyCollection<Guid>? projectIds`, `CancellationToken ct` | `Task<IReadOnlyList<ProjectDto>>` |
| `Add` | `Project project` | `void` |

# 5. IEnvironmentRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid environmentId`, `CancellationToken ct` | `Task<ProjectEnvironment?>` |
| `FindByKeysAsync` | `string projectKey`, `string environmentKey`, `CancellationToken ct` | `Task<ResolvedEnvironment?>` |
| `ListAsync` | `Guid projectId`, `CancellationToken ct` | `Task<IReadOnlyList<EnvironmentDto>>` |
| `ListChildrenAsync` | `Guid environmentId`, `CancellationToken ct` | `Task<IReadOnlyList<EnvironmentDto>>` |
| `Add` | `ProjectEnvironment environment` | `void` |

# 6. Domain events

| Record | Properties |
| --- | --- |
| `ApprovalPolicyChanged` | `DateTimeOffset OccurredAt`, `Guid ProjectId`, `Guid EnvironmentId`, `bool RequireApproval`, `ProjectRole ReviewerRole` |

# 7. EnvironmentEventMapper

`internal class`, `IDomainEventHandler<ApprovalPolicyChanged>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `HandleAsync` | `ApprovalPolicyChanged domainEvent`, `CancellationToken ct` | `Task` |
