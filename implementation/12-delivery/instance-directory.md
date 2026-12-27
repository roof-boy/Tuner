# IInstanceDirectory

Request and result types: [types](types.md).

Knows which instances exist and what they run.

# 1. Register IInstanceDirectory

| Method | Parameters | Returns |
| --- | --- | --- |
| `Record` | `InstanceSighting sighting` | `void` |
| `ListAsync` *(read)* | `Guid projectId`, `Guid environmentId`, `Guid? blockId`, `CancellationToken ct` | `Task<Result<IReadOnlyList<InstanceDto>>>` |

# 2. Implement IInstanceDirectory

Calls: `IInstanceRepository`, `IShadowService`, `IShadowAssigner`, `ILiveChannel`

## 2.1 Record

- Should only update memory. `InstanceFlushJob` writes every 10 seconds, on each `api` replica.
- Should ignore requests without an instance id.

## 2.2 ListAsync

- Should show last fetch, SDK, version held, connected or not, and shadow or live.
- Shadow or live should come from `IShadowAssigner` now, not from what was served last.
- "Connected" is stored by the live channel in the same flush.

# 3. Clean-up

- Daily: remove instances not seen for 7 days.

