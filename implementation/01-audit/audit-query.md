# IAuditQueryService

Request and result types: [types](types.md).

# 1. Register IAuditQueryService

| Method | Parameters | Returns |
| --- | --- | --- |
| `SearchAsync` *(read)* | `AuditFilter filter`, `PageRequest page`, `CancellationToken ct` | `Task<Result<Page<AuditEntryDto>>>` |
| `ExportAsync` *(read)* | `AuditFilter filter`, `AuditExportFormat format`, `CancellationToken ct` | `Task<Result<AuditExport>>` |
| `GetRetentionAsync` *(read)* | `CancellationToken ct` | `Task<Result<int>>` |
| `SetRetentionAsync` | `SetAuditRetentionRequest request`, `CancellationToken ct` | `Task<Result>` |

`AuditFilter`: project, environment, actor, action, from, to. All optional.

# 2. Implement IAuditQueryService

Calls: `IAuditRepository`, `IAuditWriter`

## 2.1 SearchAsync

- Should always limit the time range (default the last 30 days), so partitions can be skipped.

## 2.2 ExportAsync

- Should stream, never build the file in memory.
- CSV cells starting with `=`, `+`, `-` or `@` should be escaped, since people open these in Excel.

## 2.3 GetRetentionAsync

- Default: 12 months.

## 2.4 SetRetentionAsync

- Should refuse less than 1 month.
- Should not drop anything itself. The nightly job does that.

