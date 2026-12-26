# IConfigBlockService: writes

Request and result types: [types](types.md).

# 1. Register IConfigBlockService (part 1)

| Method | Parameters | Returns |
| --- | --- | --- |
| `RegisterConfigBlockAsync` | `RegisterConfigBlockRequest request`, `CancellationToken ct` | `Task<Result<BlockDto>>` |
| `PrepareAsync` | `PrepareValuesRequest request`, `CancellationToken ct` | `Task<Result<PreparedValues>>` |
| `PublishAsync` | `PublishVersionRequest request`, `CancellationToken ct` | `Task<Result<BlockVersionDto>>` |
| `CreateCandidateAsync` | `PublishVersionRequest request`, `CancellationToken ct` | `Task<Result<BlockVersionDto>>` |
| `PromoteCandidateAsync` | `PromoteCandidateRequest request`, `CancellationToken ct` | `Task<Result<BlockVersionDto>>` |

# 2. Implement IConfigBlockService (part 1)

Calls: `IConfigBlockRepository`, `IValueValidator`, `ISecretService`, `IEnvironmentService`, `ISourcedFieldSource`, `IAuditWriter`

## 2.1 RegisterConfigBlockAsync

- Should check that environment and schema belong to the project.
- Should refuse with `Conflict` when the key exists in that environment.
- In an inheriting environment, a parent block with the same key should have the same schema.
- Creates no version. The block reads as not found for clients until the first publish.

## 2.2 PrepareAsync

Makes values safe to store. Approvals calls it before saving a change request.

1. Replace `***` with the current secret reference. Refuse if there is none.
2. Merge with the parent's live values, if the environment inherits.
3. Validate the merged result, allowing sourced fields to be missing.
4. Encrypt new plain secrets with `ISecretService.ProtectAsync`, owner = block id.

- Should return only the child's own fields, not the merged ones.
- `PreparedValues` can only be made here, so nothing unvalidated can be published.

## 2.3 PublishAsync

- Should refuse with `Conflict` when the base version isn't live.
- Should validate again. The schema or parent may have changed since preparing.
- Should also validate every inheriting child with its overrides, and name the child in the error.
- Should call `ConfigBlock.Publish`, which raises `BlockVersionPublished`.
- The version's author is the person who proposed the change. After a review, the current actor is the reviewer, so the request carries the author.
- Audit: before and after values, secrets as `***`.

## 2.4 CreateCandidateAsync (M6)

- The same checks as publish. Calls `ConfigBlock.AddCandidate`.
- Should emit nothing. Shadows announces it.

## 2.5 PromoteCandidateAsync (M6)

- Should refuse with `Conflict` when the candidate's parent is no longer live.
- Should validate inheriting children, as publish does.
- Should emit nothing. Shadows sends `shadow_committed`.

# 3. Tests

- Sending the form back unchanged, with `***`, keeps the secret
- A parent publish that breaks a child's cross-field rule is refused
- Two publishes from the same base: one wins, one gets `Conflict`

