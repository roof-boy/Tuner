# ISourceService

Request and result types: [types](types.md).

# 1. Register ISourceService

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` *(read)* | `Guid projectId`, `Guid blockId`, `CancellationToken ct` | `Task<Result<SourceDto>>` |
| `SaveAsync` | `SaveSourceRequest request`, `CancellationToken ct` | `Task<Result<SourceDto>>` |
| `RemoveAsync` | `Guid projectId`, `Guid blockId`, `CancellationToken ct` | `Task<Result>` |
| `TestRunAsync` | `SaveSourceRequest request`, `CancellationToken ct` | `Task<Result<TestRunDto>>` |
| `RefreshNowAsync` | `Guid projectId`, `Guid blockId`, `CancellationToken ct` | `Task<Result<DynamicResult>>` |
| `GetFetchLogAsync` *(read)* | `Guid projectId`, `Guid blockId`, `CancellationToken ct` | `Task<Result<IReadOnlyList<FetchLogEntryDto>>>` |

# 2. Implement ISourceService

Calls: `ISourceRepository`, `ISourceFetcher`, `IConfigBlockService`, `IValueValidator`, `ISecretService`, `IAuditWriter`

## 2.1 GetAsync

- Plain lookup.

## 2.2 SaveAsync

- Should refuse a static block.
- Should check the mapping against the schema, and the cron text with Cronos.
- Should encrypt new secrets, and keep those sent as `***`.
- Admin only, no review ([B4](../decisions.md)).

## 2.3 RemoveAsync

- Should refuse when the block has required fields that only the source fills.

## 2.4 TestRunAsync

- Should use the real fetcher and validation, but store nothing.
- Should mask secret fields in the output.
- Should audit, since it can reach outside systems with real secrets.

## 2.5 RefreshNowAsync

- Should call `FetchAndStoreAsync`, whatever the mode.

## 2.6 GetFetchLogAsync

- Newest first.

