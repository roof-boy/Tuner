# Shadows domain and storage

Exact signatures: [internals](internals.md), [types](types.md).

# 1. Shadow (aggregate)

| Member | Rules |
| --- | --- |
| `EnvironmentId`, `Scope` | block or project |
| `Candidates` | block id, base version id, candidate version id. Exactly one for block scope |
| `Percentage` | 0 to 100, two decimals. 50 is filled in by the dashboard |
| `Pins` | instance ids switched in by hand |
| `Status` | running, committed, rolled back |
| `Resize`, `Pin`, `Unpin` | only while running |
| `DropCandidate(blockId)` | project scope; the last one can't be dropped |
| `Commit`, `RollBack` | only while running |

# 2. IShadowRepository

`GetAsync`, `ListRunningAsync` (by environment), `ListRunningForBlocksAsync`, `ListAsync`, `Add`

# 3. Tables

`shadows.shadows`, `shadows.candidates`, `shadows.pins`

- Partial unique indexes should enforce "one running" for both scopes. Two people starting at once must not both succeed.

# 4. ShadowEventMapper

- Turns domain events into [`ChangeNotice`](../00-foundations/application-common.md)s, one per block.
- Version in the notice: the candidate for started, resized and committed; live for rolled back.
- Pin and unpin send `shadow_resized` too.

