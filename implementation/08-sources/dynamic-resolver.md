# IDynamicResolver

Request and result types: [types](types.md).

Gives delivery the current dynamic values of a block.

# 1. Register IDynamicResolver

| Method | Parameters | Returns |
| --- | --- | --- |
| `ResolveAsync` | `Guid blockId`, `CancellationToken ct` | `Task<Result<DynamicResult>>` |

# 2. Implement IDynamicResolver

Calls: `ISourceRepository`, `ISourceFetcher`, `ISecretResolver`, `IValueValidator`, `IFetchLogRepository`

## 2.1 ResolveAsync

**Scheduled mode**

- Should return the stored values. Never fetches.

**On-read mode**

- Should return the cached result while it is fresh.
- Otherwise should fetch once, no matter how many callers wait. `HybridCache` handles one replica; a short lease handles several.

## 2.2 ISourceRefresher.FetchAndStoreAsync (internal)

Shared by on-read, the job, and "refresh now".

1. Resolve the secrets.
2. Call the fetcher.
3. Map the result to fields.
4. Validate with `IValueValidator`. A failure counts as a failed fetch.
5. Store through `DynamicValue.Accept` or `DynamicValue.Fail`.
6. Write the fetch log.

- Should not hold a database transaction open during the fetch.

# 3. When a fetch fails

| Policy | Result |
| --- | --- |
| Serve last good | old values with stale = true. `Unavailable` if there are none |
| Error | `Unavailable` |

- After a failed on-read fetch, wait for the cache time before trying again.

# 4. Tests

- 100 callers cause one fetch
- An invalid result leaves the last good value in place

