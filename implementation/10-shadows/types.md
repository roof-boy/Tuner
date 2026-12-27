# Shadows types

# 1. Enums

| Enum | Values |
| --- | --- |
| `ShadowScope` | `Block`, `Project` |
| `ShadowStatus` | `Running`, `Committed`, `RolledBack` |

# 2. Requests

| Record | Properties |
| --- | --- |
| `StartShadowRequest` | `Guid ProjectId`, `Guid EnvironmentId`, `ShadowScope Scope`, `decimal Percentage`, `IReadOnlyList<ShadowItem> Items`, `ActorRef Author`, `string? Reason` |
| `ShadowItem` | `Guid BlockId`, `Guid? BaseVersionId`, `PreparedValues Values` |
| `ResizeShadowRequest` | `Guid ProjectId`, `Guid ShadowId`, `decimal Percentage` |
| `PinInstanceRequest` | `Guid ProjectId`, `Guid ShadowId`, `string InstanceId` |
| `RollBackShadowRequest` | `Guid ProjectId`, `Guid ShadowId`, `string? Reason` |

# 3. Results

| Record | Properties |
| --- | --- |
| `ShadowDto` | `Guid Id`, `Guid EnvironmentId`, `ShadowScope Scope`, `decimal Percentage`, `ShadowStatus Status`, `IReadOnlyList<ShadowCandidateDto> Candidates`, `IReadOnlyList<string> Pins`, `ActorRef StartedBy`, `DateTimeOffset StartedAt`, `DateTimeOffset? EndedAt` |
| `ShadowCandidateDto` | `Guid BlockId`, `Guid? BaseVersionId`, `Guid CandidateVersionId`, `int CandidateSeq` |
| `RunningShadow` | `Guid Id`, `ShadowScope Scope`, `decimal Percentage`, `IReadOnlySet<string> Pins`, `IReadOnlyDictionary<Guid, ShadowCandidateDto> CandidatesByBlock` |
| `ShadowAssignment` | `Guid ShadowId`, `Guid CandidateVersionId`, `int CandidateSeq` |
| `BlockCoverage` | `Guid BlockId`, `Guid ShadowId`, `ShadowScope Scope` |
