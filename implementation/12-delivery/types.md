# Delivery types

# 1. Requests

| Record | Properties |
| --- | --- |
| `ClientRequest` | `TokenPrincipal Token`, `string ProjectKey`, `string EnvironmentKey`, `string? InstanceId`, `string? Sdk`, `string? IfNoneMatch` |
| `WriteBlockRequest` | `ClientRequest Client`, `string BlockKey`, `string? IfMatch`, `JsonObject Values`, `string? Reason` |
| `LiveRequest` | `TokenPrincipal Token`, `string? InstanceId`, `IReadOnlyList<EnvironmentKeys> Environments`, `Guid? LastEventId` |
| `EnvironmentKeys` | `string ProjectKey`, `string EnvironmentKey` |

# 2. Results

| Record | Properties |
| --- | --- |
| `BlockResponse` | `string ETag`, `bool NotModified`, `bool IsStale`, `Guid? ShadowId`, `ResolvedBlock? Block` |
| `BlockSetResponse` | `string ETag`, `bool NotModified`, `ResolvedSet? Set` |
| `ResolvedBlock` | `string Block`, `string Version`, `Guid? Shadow`, `bool Stale`, `JsonObject Values` |
| `ResolvedSet` | `IReadOnlyList<ResolvedBlock> Blocks`, `IReadOnlyList<string> Missing`, `IReadOnlyList<BlockFailure> Failed` |
| `BlockFailure` | `string Block`, `string Code`, `string Message` |
| `WriteOutcome` | `string? Version`, `Guid? ChangeRequestId` |
| `InstanceSighting` | `Guid EnvironmentId`, `string InstanceId`, `Guid TokenId`, `string? Sdk`, `DateTimeOffset SeenAt`, `bool Connected`, `IReadOnlyDictionary<Guid, string> VersionsByBlock` |
| `InstanceDto` | `string InstanceId`, `string? Sdk`, `DateTimeOffset FirstSeenAt`, `DateTimeOffset LastSeenAt`, `bool Connected`, `IReadOnlyList<InstanceBlockDto> Blocks` |
| `InstanceBlockDto` | `Guid BlockId`, `string? VersionHeld`, `Guid? ShadowId`, `bool Pinned` |
