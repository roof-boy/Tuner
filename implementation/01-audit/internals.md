# Audit internals

# 1. AuditEntry

`internal class`, `Entity`

| Property | Type |
| --- | --- |
| `OccurredAt` | `DateTimeOffset` |
| `Actor` | `ActorRef` |
| `Action` | `string` |
| `TargetKind` | `string` |
| `TargetId` | `string` |
| `TargetName` | `string` |
| `ProjectId` | `Guid?` |
| `EnvironmentId` | `Guid?` |
| `Before` | `JsonNode?` |
| `After` | `JsonNode?` |
| `SourceIp` | `IPAddress?` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `DateTimeOffset now`, `ActorRef actor`, `IPAddress? sourceIp`, `string action`, `string targetKind`, `string targetId`, `string targetName`, `Guid? projectId`, `Guid? environmentId`, `JsonNode? before`, `JsonNode? after` | `AuditEntry` |

# 2. IAuditRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Add` | `AuditEntry entry` | `void` |
| `SearchAsync` | `AuditFilter filter`, `PageRequest page`, `CancellationToken ct` | `Task<Page<AuditEntryDto>>` |
| `StreamAsync` | `AuditFilter filter`, `CancellationToken ct` | `IAsyncEnumerable<AuditEntryDto>` |
| `GetRetentionMonthsAsync` | `CancellationToken ct` | `Task<int>` |
| `SetRetentionMonthsAsync` | `int months`, `CancellationToken ct` | `Task` |
