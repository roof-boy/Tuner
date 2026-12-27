# Approvals domain and storage

Exact signatures: [internals](internals.md), [types](types.md).

# 1. ChangeRequest (aggregate)

| Member | Rules |
| --- | --- |
| `ProjectId`, `EnvironmentId`, `Action`, `Items` | Items hold base version and prepared values |
| `Author`, `Reason` | user or token |
| `Status` | open, out of date, approved, denied, withdrawn |
| `Approve(reviewer)` | only when open; never by the author |
| `Deny(reviewer, comment)` | open or out of date; never by the author |
| `MarkOutOfDate()` | open only |
| `Rebase(new bases)` | back to open; removes nothing from history |
| `Withdraw(actor)` | author only |

- Each review is kept with reviewer, decision, comment and time.

# 2. IChangeRequestRepository

`GetAsync`, `ListAsync`, `ListOpenForBlockAsync`, `Add`

# 3. Tables

`approvals.change_requests`, `approvals.change_items`, `approvals.reviews`

# 4. Tests

- Every status change that is allowed, and every one that isn't

