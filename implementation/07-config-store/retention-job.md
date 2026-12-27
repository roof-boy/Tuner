# RetentionJob

Request and result types: [types](types.md).

Nightly `PeriodicJob`. Calls `IRetentionService.CollectAsync`.

# 1. Register IRetentionService

| Method | Parameters | Returns |
| --- | --- | --- |
| `CollectAsync` | `CancellationToken ct` | `Task<Result<int>>` |

# 2. Implement IRetentionService

Calls: `IProjectService`, `IConfigBlockRepository`, `IVersionPinSource`, `ISecretService`, `IAuditWriter`

## 2.1 CollectAsync

- Should go project by project, one operation each, so a failure doesn't lose the rest.
- Should keep the newest N versions of each block, where N is the project's `VersionsToKeep`.
- Should always keep: the live version, everything on the redo stack, and pinned versions.
- Should clear `parent_version_id` where the parent is removed.
- Should delete secrets that no remaining version uses.
- Should write one audit entry per project with the count. None when nothing was removed.

# 3. Tests

- With N = 2 and an undone version 5 steps back, live and redo survive
- A secret shared by two versions survives when one is removed

