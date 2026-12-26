# Audit

Row 1. Schema `audit`. Append-only record of who did what. Milestone [M1](../milestones/m01-people-and-projects.md).

| File | Builds |
| --- | --- |
| [storage](storage.md) | `AuditEntry`, table, partitions |
| [audit-writer](audit-writer.md) | `IAuditWriter` |
| [audit-query](audit-query.md) | `IAuditQueryService` |
| [endpoints](endpoints.md) | Routes |

- **Calls:** no other module
- **Emits:** nothing

