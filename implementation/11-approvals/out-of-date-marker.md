# OutOfDateMarker

Exact signatures: [internals](internals.md).

An outbox consumer. Calls `IChangeRequestRepository`.

# 1. ConsumeAsync

- Consumes `ChangeNotice`. Should ignore the kinds `DynamicChanged`, `ShadowStarted`, `ShadowResized` and `ShadowRolledBack`.
- Should find open requests that touch the block with a different base version, and mark them out of date.
- Should skip a request whose base is live again, for example after undo and redo.
- Should write one audit entry per request.

# 2. Why a consumer

- It runs moments after the change. In between, `ApproveAsync` does its own check, so nothing outdated can slip through.

