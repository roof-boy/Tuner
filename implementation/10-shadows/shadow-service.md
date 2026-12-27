# IShadowService

Request and result types: [types](types.md).

# 1. Register IShadowService

| Method | Parameters | Returns |
| --- | --- | --- |
| `StartAsync` | `StartShadowRequest request`, `CancellationToken ct` | `Task<Result<ShadowDto>>` |
| `ResizeAsync` | `ResizeShadowRequest request`, `CancellationToken ct` | `Task<Result<ShadowDto>>` |
| `PinAsync` | `PinInstanceRequest request`, `CancellationToken ct` | `Task<Result>` |
| `UnpinAsync` | `PinInstanceRequest request`, `CancellationToken ct` | `Task<Result>` |
| `CommitAsync` | `Guid projectId`, `Guid shadowId`, `CancellationToken ct` | `Task<Result>` |
| `RollBackAsync` | `RollBackShadowRequest request`, `CancellationToken ct` | `Task<Result>` |
| `GetAsync` *(read)* | `Guid projectId`, `Guid shadowId`, `CancellationToken ct` | `Task<Result<ShadowDto>>` |
| `ListAsync` *(read)* | `Guid projectId`, `Guid environmentId`, `ShadowStatus? status`, `CancellationToken ct` | `Task<Result<IReadOnlyList<ShadowDto>>>` |
| `ListRunningAsync` *(read)* | `Guid environmentId`, `CancellationToken ct` | `Task<Result<IReadOnlyList<RunningShadow>>>` |
| `GetCoverageAsync` *(read)* | `IReadOnlyCollection<Guid> blockIds`, `CancellationToken ct` | `Task<Result<IReadOnlyList<BlockCoverage>>>` |

# 2. Implement IShadowService

Calls: `IShadowRepository`, `IConfigBlockService`, `IAuditWriter`

## 2.1 StartAsync

- Only [Approvals](../11-approvals/change-service.md) may call this.
- Should refuse with `Conflict` when a shadow with the same scope already runs.
- Should call `IConfigBlockService.CreateCandidateAsync` per block.
- Should raise `ShadowStarted`.

## 2.2 ResizeAsync

- Should raise `ShadowResized`, up or down.

## 2.3 PinAsync

- The instance doesn't need to have been seen before.

## 2.4 UnpinAsync

- The instance goes back to what the percentage says. That can still be the shadow.

## 2.5 CommitAsync

- Should call `PromoteCandidateAsync` for every candidate, all in one operation.
- Committing a **project** shadow should be refused while a block shadow covers one of its blocks. Name the block.
- Committing a **block** shadow should drop that block from a running project shadow ([B12](../decisions.md)). If it was the only one, roll the project shadow back.
- Should raise `ShadowCommitted`.

## 2.6 RollBackAsync

- Should not touch ConfigStore. Live never changed.
- Should always be possible, whatever else is wrong.
- Should raise `ShadowRolledBack`.

## 2.7 GetAsync

- Plain lookup.

## 2.8 ListAsync

- Running first, then newest.

## 2.9 ListRunningAsync

- Delivery caches this per environment.

## 2.10 GetCoverageAsync

- Approvals uses it to block edits.

