# IShadowService

# 1. Register IShadowService

| Method | Takes | Returns |
| --- | --- | --- |
| `StartAsync` | environment id, scope, percentage, items (block id, base version, `PreparedValues`), reason | `ShadowDto` |
| `ResizeAsync` | shadow id, percentage | `ShadowDto` |
| `PinAsync` | shadow id, instance id | nothing |
| `UnpinAsync` | shadow id, instance id | nothing |
| `CommitAsync` | shadow id | nothing |
| `RollBackAsync` | shadow id, reason | nothing |
| `GetAsync` *(read)* | shadow id | `ShadowDto` with candidates |
| `ListAsync` *(read)* | environment id, status | list of `ShadowDto` |
| `ListRunningAsync` *(read)* | environment id | small records for the assigner |
| `GetCoverageAsync` *(read)* | block ids | running shadow per block, if any |

# 2. Implement IShadowService

Calls: `IShadowRepository`, `IConfigBlockService`, `IAuditWriter`

## 2.1 StartAsync

- Only [Approvals](../11-approvals/change-service.md) may call this.
- Should refuse with `Conflict` when a shadow with the same scope already runs.
- Should call `IConfigBlockService.CreateCandidateAsync` per block.
- Should emit `ShadowStarted`.

## 2.2 ResizeAsync

- Should emit `ShadowResized`, up or down.

## 2.3 PinAsync

- The instance doesn't need to have been seen before.

## 2.4 UnpinAsync

- The instance goes back to what the percentage says. That can still be the shadow.

## 2.5 CommitAsync

- Should call `PromoteCandidateAsync` for every candidate, all in one operation.
- Committing a **project** shadow should be refused while a block shadow covers one of its blocks. Name the block.
- Committing a **block** shadow should drop that block from a running project shadow ([B12](../decisions.md)). If it was the only one, roll the project shadow back.
- Should emit `ShadowCommitted`.

## 2.6 RollBackAsync

- Should not touch ConfigStore. Live never changed.
- Should always be possible, whatever else is wrong.
- Should emit `ShadowRolledBack`.

## 2.7 GetAsync

- Plain lookup.

## 2.8 ListAsync

- Running first, then newest.

## 2.9 ListRunningAsync

- Delivery caches this per environment.

## 2.10 GetCoverageAsync

- Approvals uses it to block edits.

