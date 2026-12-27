# History and diff

# 1. HistoryPage

Route `/p/{project}/{env}/b/{block}/history`

- List of versions: number, author, time, reason, source, and marks for live, redo, candidate and break glass.
- *Undo* and *Redo* buttons should name the version they lead to.
- *Restore* on any other version, with a diff first.
- Every action should send the live version it was based on.

# 2. DiffView

| Parameter | Type |
| --- | --- |
| `Changes` | `IReadOnlyList<FieldChangeDto>` |
| `LeftTitle`, `RightTitle` | `string` |

- One row per changed field: path, before, after. Not colour alone: use added, removed and changed labels too.
- Used by history, the save dialog, reviews, shadows and environment compare.

# 3. ComparePage

- Two versions of a block, or one block in two environments.

