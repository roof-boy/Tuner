# IConfigBlockService: undo, redo, restore

Request and result types: [types](types.md).

The rules are in [domain](domain.md), section 3.

# 1. Register IConfigBlockService (part 2)

| Method | Parameters | Returns |
| --- | --- | --- |
| `UndoAsync` | `MoveLiveVersionRequest request`, `CancellationToken ct` | `Task<Result<BlockVersionDto>>` |
| `RedoAsync` | `MoveLiveVersionRequest request`, `CancellationToken ct` | `Task<Result<BlockVersionDto>>` |
| `RestoreAsync` | `RestoreVersionRequest request`, `CancellationToken ct` | `Task<Result<BlockVersionDto>>` |

# 2. Implement IConfigBlockService (part 2)

Calls: `IConfigBlockRepository`, `IValueValidator`, `IEnvironmentService`, `IAuditWriter`

**All three**

- Should refuse with `Conflict` when the expected version isn't live. Two people clicking undo must not undo twice.
- Should validate the target against the **current** schema and inheriting children. Old values may no longer fit. Return the field errors.

## 2.1 UndoAsync

- Should call `ConfigBlock.Undo`, which raises `BlockUndone`.
- The event's version is the one that became live.

## 2.2 RedoAsync

- Should call `ConfigBlock.Redo`, which raises `BlockRedone`.

## 2.3 RestoreAsync

- Should refuse with `NotFound` when the version isn't in this block.
- Should create a new version with source `Restore`. `ConfigBlock.Restore` raises `BlockRestored`.
- Can reuse the same secret references, since the block is the same.

# 3. Tests

- Undo across a schema change gives field errors, not broken config

