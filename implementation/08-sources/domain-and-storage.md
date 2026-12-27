# Sources domain and storage

Exact signatures: [internals](internals.md), [types](types.md).

# 1. SourceDefinition (Core)

One per block.

| Member | Rules |
| --- | --- |
| `BlockId`, `Kind` | HTTP, SQL, reference or script |
| `Settings` | depends on the kind |
| `Mapping` | from result to field names |
| `Mode` | on read (cache seconds, 1 to 300, default 10) or scheduled (interval or cron) |
| `FailurePolicy` | serve last good, or error |
| `SecretIds` | the secrets it may use, by name |
| `NextRunAt` | for scheduled mode |

- Each mapped field must exist in the block's schema.
- Shortest interval: 10 seconds.

# 2. DynamicValue (Core)

- Holds the last good values, a `Revision`, fetched time, and failures in a row.
- `Accept(values, now)` raises `DynamicValueChanged` and adds 1 to `Revision`, only when the values differ.
- `Fail(error, now)` raises `SourceFailing` at the 3rd failure in a row, once.
- `Accept` after that raises `SourceRecovered`.

# 3. Repositories

- `ISourceRepository`: `GetAsync`, `GetByBlockAsync`, `ListDueAsync`, `ListReferencingAsync`, `Add`, `RemoveAsync`
- `IFetchLogRepository`: `AddAsync`, `ListAsync`, `TrimAsync`

# 4. Tables

`sources.definitions`, `sources.dynamic_values`, `sources.fetch_log`

- Values for secret fields should be protected through `ISecretService` before they are stored.
- The fetch log keeps the last 100 entries per block. Duration, outcome and error, never the values.

# 5. SourcedFieldSource

- Implements ConfigStore's [`ISourcedFieldSource`](../07-config-store/ports.md) from the mapping.

