# ConfigStore domain

Exact signatures: [internals](internals.md), [types](types.md).

# 1. ConfigBlock (aggregate)

| Member | Does |
| --- | --- |
| `ProjectId`, `EnvironmentId`, `Name`, `Key`, `SchemaId`, `Kind` | Kind is static or dynamic |
| `LiveVersionId`, `RedoStack` | the only state that changes |
| `Publish(version)` | live = new version, redo stack cleared |
| `AddCandidate(version)` | stores a version without making it live |
| `Promote(versionId)` | makes a candidate live, clears the redo stack |
| `Undo()` | live = parent of live, old live goes on the redo stack |
| `Redo()` | live = top of the redo stack |
| `Restore(version)` | publishes a copy of an old version |

# 2. BlockVersion

- `Seq` counts up per block and shows as `v42`. Candidates use up numbers too.
- Holds parent version, values, schema version, actor, source, reason, break-glass flag, time.
- Never changes after it is created.

# 3. Undo and redo, by example

| Step | Live | Redo stack |
| --- | --- | --- |
| Publish v1, v2, v3 | v3 | empty |
| Undo | v2 | v3 |
| Undo | v1 | v2, v3 |
| Redo | v2 | v3 |
| Publish v4 (parent v2) | v4 | empty |
| Restore v3 | v5, a copy of v3 with parent v4 | empty |

- Undo should be refused with `Conflict` when live has no parent, or the parent was cleaned up.
- Redo should be refused with `Conflict` when the stack is empty.

# 4. ValueMerger

- `Merge(defaults, parent, child)` returns values plus the origin of each field: `Default`, `Inherited` or `Own`.
- Merges objects field by field. Lists are replaced whole.

# 5. ValueDiff

- `Compare(a, b)` returns added, removed and changed fields by path.
- Secret fields only say *changed* or *same*, by comparing references.

# 6. Tests

- The table above, as one test
- Merge with nested objects and lists

