# Sources types

# 1. Enums and settings

| Enum | Values |
| --- | --- |
| `SourceKind` | `Http`, `Sql`, `Reference`, `Script` |
| `FetchMode` | `OnRead`, `Scheduled` |
| `FailurePolicy` | `ServeLastGood`, `Error` |
| `SqlEngine` | `PostgreSql`, `SqlServer` |

| Record | Properties |
| --- | --- |
| `SourceSettings` *(abstract)* | none |
| `HttpSourceSettings` : `SourceSettings` | `string Method`, `Uri Url`, `IReadOnlyDictionary<string, string> Headers`, `string? Body` |
| `SqlSourceSettings` : `SourceSettings` | `SqlEngine Engine`, `string ConnectionSecretName`, `string Query` |
| `ReferenceSourceSettings` : `SourceSettings` | `Guid EnvironmentId`, `Guid BlockId` |
| `ScriptSourceSettings` : `SourceSettings` | `string Script`, `IReadOnlyList<string> AllowedHosts`, `ScriptLimits Limits` |
| `ScriptLimits` | `int TimeoutMs`, `int MemoryMb`, `int MaxStatements` |
| `FieldMap` | `string From`, `string ToField` |
| `RefreshSettings` | `FetchMode Mode`, `int? CacheSeconds`, `TimeSpan? Interval`, `string? Cron` |

# 2. Requests and results

| Record | Properties |
| --- | --- |
| `SaveSourceRequest` | `Guid ProjectId`, `Guid BlockId`, `SourceSettings Settings`, `IReadOnlyList<FieldMap> Mapping`, `RefreshSettings Refresh`, `FailurePolicy FailurePolicy`, `IReadOnlyDictionary<string, string> Secrets` |
| `SourceDto` | `Guid Id`, `Guid BlockId`, `SourceKind Kind`, `SourceSettings Settings`, `IReadOnlyList<FieldMap> Mapping`, `RefreshSettings Refresh`, `FailurePolicy FailurePolicy`, `IReadOnlyList<string> SecretNames`, `DateTimeOffset? NextRunAt` |
| `DynamicResult` | `JsonObject Values`, `long Revision`, `bool IsStale`, `DateTimeOffset FetchedAt` |
| `TestRunDto` | `JsonNode? RawOutput`, `JsonObject? MappedValues`, `IReadOnlyList<FieldError> Errors`, `IReadOnlyList<string> Logs`, `string? Error`, `TimeSpan Duration` |
| `FetchLogEntryDto` | `DateTimeOffset At`, `bool Succeeded`, `TimeSpan Duration`, `string? Error` |
| `ScriptRunRequest` | `string Script`, `JsonObject Input`, `IReadOnlyDictionary<string, SecretValue> Secrets`, `IReadOnlyList<string> AllowedHosts`, `ScriptLimits Limits` |
| `ScriptRunResult` | `JsonObject? Output`, `IReadOnlyList<string> Logs`, `TimeSpan Duration`, `ScriptFailure? Failure`, `string? Error` |

| Enum | Values |
| --- | --- |
| `ScriptFailure` | `Timeout`, `Memory`, `Error`, `Unavailable` |

# 3. Integration events

| Record | Properties |
| --- | --- |
| `SourceFailingEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid ProjectId`, `Guid BlockId`, `string Error` |
| `SourceRecoveredEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid ProjectId`, `Guid BlockId` |
