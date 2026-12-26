# IConfigBlockService: undo, redo, restore

The rules are in [domain](domain.md), section 3.

# 1. Register IConfigBlockService (part 2)

| Method | Takes | Returns |
| --- | --- | --- |
| `UndoAsync` | block id, expected live version id | `BlockVersionDto` |
| `RedoAsync` | block id, expected live version id | `BlockVersionDto` |
| `RestoreAsync` | block id, expected live version id, version id, reason | `BlockVersionDto` |

# 2. Implement IConfigBlockService (part 2)

Calls: `IConfigBlockRepository`, `IValueValidator`, `IEnvironmentService`, `IAuditWriter`

**All three**

- Should refuse with `Conflict` when the expected version isn't live. Two people clicking undo must not undo twice.
- Should validate the target against the **current** schema and inheriting children. Old values may no longer fit. Return the field errors.

## 2.1 UndoAsync

- Should call `ConfigBlock.Undo` and emit `BlockUndone`.
- The event's version is the one that became live.

## 2.2 RedoAsync

- Should call `ConfigBlock.Redo` and emit `BlockRedone`.

## 2.3 RestoreAsync

- Should refuse with `NotFound` when the version isn't in this block.
- Should create a new version with source `Restore`, and emit `BlockRestored`.
- Can reuse the same secret references, since the block is the same.

# 3. Tests

- Undo across a schema change gives field errors, not broken config

