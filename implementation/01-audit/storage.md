# Audit domain and storage

Exact signatures: [internals](internals.md), [types](types.md).

# 1. AuditEntry (Core)

| Property | Notes |
| --- | --- |
| `Id`, `OccurredAt` | |
| `Actor` | kind, id, display name at that moment |
| `Action` | an `AuditAction` |
| `Target` | kind, id, name |
| `ProjectId`, `EnvironmentId` | optional, for filtering |
| `Before`, `After` | JSON, secrets as `***` |
| `SourceIp` | optional |

- No methods that change an entry after creation.

# 2. AuditAction (Application, public)

One value per recorded action, grouped by prefix:

- `SignIn…`, `User…`, `Role…`, `IdentityProvider…`
- `Token…`, `Schema…`, `Project…`, `Environment…`
- `Version…`, `ChangeRequest…`, `BreakGlass…`, `Shadow…`
- `Source…`, `Secret…`, `MasterKey…`, `Webhook…`, `Retention…`

# 3. IAuditRepository

| Method | Does |
| --- | --- |
| `Add` | adds an entry to the DbContext |
| `SearchAsync` | filtered page, newest first |
| `StreamAsync` | the same filter without paging, for export |

# 4. AuditDbContext

- `audit.entries`, partitioned by month on `occurred_at`.
- `audit.settings`, one row: retention in months.
- Index (project_id, occurred_at) and (actor_id, occurred_at).

# 5. AuditPartitionJob

- Daily `PeriodicJob`.
- Should create the next two months' partitions.
- Should drop whole partitions older than the retention period, through the `SECURITY DEFINER` function.
- Should write one entry for each drop.

