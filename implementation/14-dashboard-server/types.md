# Dashboard types

# 1. Records and enums

| Enum | Values |
| --- | --- |
| `AlertKind` | `OutboxMessageParked`, `BreakGlassUsed`, `SourceFailing` |

| Record | Properties |
| --- | --- |
| `MyProjectDto` | `ProjectDto Project`, `ProjectRole Role` |
| `HomeDto` | `IReadOnlyList<ReviewQueueItemDto> ReviewQueue`, `IReadOnlyList<AlertDto> Alerts` |
| `ReviewQueueItemDto` | `Guid RequestId`, `Guid ProjectId`, `Guid EnvironmentId`, `ProjectRole ReviewerRole`, `ActorRef Author`, `DateTimeOffset OpenedAt` |
| `AlertDto` | `Guid Id`, `AlertKind Kind`, `Guid? ProjectId`, `string Message`, `int Count`, `DateTimeOffset FirstAt`, `DateTimeOffset LastAt` |
| `PreferencesDto` | `string Theme`, `int PageSize`, `Guid? LastProjectId` |
