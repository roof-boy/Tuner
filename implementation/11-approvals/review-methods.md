# IChangeService: reviews

# 1. Who may review

- Role in the project must be at least the environment's reviewer role. Ask `IAccessControl.GetProjectRoleAsync`.
- The author never may, not even as Admin. Break glass is the way out.
- Tokens can't review.

# 2. Implement the review methods

Calls: `IChangeRequestRepository`, `IAccessControl`, `IEnvironmentService`, `ChangeApplier`, `IConfigBlockService`, `ISecretService`, `IAuditWriter`

## 2.1 ApproveAsync

- Should refuse with `Conflict` when out of date, or when a base version isn't live anymore.
- Should call `ChangeApplier.ApplyAsync` in the same operation. If applying fails, the request stays open.
- Should not try to mark the request out of date itself. The refusal rolls back, so the mark would be lost.
- Should emit `ChangeRequestApprovedEvent`.

## 2.2 DenyAsync

- Should delete secrets that only this request uses.
- Should emit `ChangeRequestDeniedEvent`.

## 2.3 RebaseAsync

- The author, or anyone with `EditValues`.
- Should put the request's own field changes on top of the current live values.
- Should refuse with `Conflict` and list the fields when both sides changed the same one.
- Should run `PrepareAsync` again.
- Rebasing doesn't change the author, so they still can't approve it.
- Undo and redo requests can't be rebased. Withdraw and submit again.

## 2.4 WithdrawAsync

- Author only. Same clean-up as deny.
- Should emit `ChangeRequestWithdrawnEvent`.

## 2.5 GetAsync

- Should compute the diff against **current** live, secrets masked.

## 2.6 ListAsync

- Open and out of date first, oldest first.

# 3. Tests

- Two reviewers approve at once: one version, one `Conflict`

