# IChangeService: submit

# 1. Register IChangeService

| Method | Takes | Returns | File |
| --- | --- | --- | --- |
| `SubmitAsync` | `ChangeSubmission` | applied result, or change request id | here |
| `BreakGlassAsync` | `ChangeSubmission` | applied result | here |
| `ApproveAsync` | request id, comment | applied result | [reviews](review-methods.md) |
| `DenyAsync` | request id, comment | nothing | [reviews](review-methods.md) |
| `RebaseAsync` | request id | `ChangeRequestDto` | [reviews](review-methods.md) |
| `WithdrawAsync` | request id | nothing | [reviews](review-methods.md) |
| `GetAsync` *(read)* | request id | `ChangeRequestDto` with diff | [reviews](review-methods.md) |
| `ListAsync` *(read)* | project, environment, status | page of requests | [reviews](review-methods.md) |

# 2. ChangeSubmission

- Project, environment, reason
- Action: `Publish`, `Shadow`, `Undo`, `Redo` or `Restore`
- Items: block id, expected live version, and values (or the version to restore)
- For `Shadow`: scope and percentage
- Only a project shadow may have more than one item

# 3. Implement IChangeService

Calls: `IEnvironmentService`, `IShadowService`, `IConfigBlockService`, `ChangeApplier`, `IChangeRequestRepository`, `IAuditWriter`

## 3.1 SubmitAsync

1. Check that environment and blocks belong to the project.
2. Refuse with `Conflict` when a running shadow covers a block. One exception: starting a shadow of the other scope, since a block shadow and a project shadow may overlap.
3. For new values, call `IConfigBlockService.PrepareAsync`. From here on, no plain secrets.
4. Environment doesn't require approval: call `ChangeApplier.ApplyAsync`.
5. Otherwise: open a change request and emit `ChangeRequestOpened`.

- In M2, build steps 1, 3 and 4 only.
- Works the same for users and tokens.

## 3.2 BreakGlassAsync

- Admin only, and only people. Tokens are refused with `Forbidden`.
- Should follow the same steps, but always apply.
- Should refuse when the environment doesn't require approval. Nothing to break there.
- Should not bypass validation or the shadow check.
- Should set the break-glass flag on the version, audit it, and emit `BreakGlassUsed`.
- The reason is optional.

# 4. ChangeApplier (internal)

| Action | Calls |
| --- | --- |
| `Publish` | `IConfigBlockService.PublishAsync` |
| `Shadow` | `IShadowService.StartAsync` |
| `Undo` | `IConfigBlockService.UndoAsync` |
| `Redo` | `IConfigBlockService.RedoAsync` |
| `Restore` | `IConfigBlockService.RestoreAsync` |

- Should pass on the original author, also when a reviewer triggers it.

# 5. Tests

- Every action, with approval on and off
- A plain secret never reaches `approvals.change_requests`

