# Approvals

Row 7. Schema `approvals`. The single door for every change to values.

| File | Builds | Milestone |
| --- | --- | --- |
| [change-service](change-service.md) | `IChangeService.SubmitAsync`, `ChangeApplier` | M2, M5, M6 |
| [domain-and-storage](domain-and-storage.md) | `ChangeRequest`, tables | M5 |
| [review-methods](review-methods.md) | Approve, deny, rebase, withdraw | M5 |
| [out-of-date-marker](out-of-date-marker.md) | Marks stale requests | M5 |
| [endpoints](endpoints.md) | Routes | M5 |
| [types](types.md) | Exact requests, results, enums, events | M2, M5 |
| [internals](internals.md) | Exact members of the entities and internal classes | M2, M5 |

- **Calls:** Shadows, ConfigStore, Projects, Identity, Secrets, Audit
- **Emits:** `ChangeRequestOpenedEvent`, `ChangeRequestApprovedEvent`, `ChangeRequestDeniedEvent`, `ChangeRequestWithdrawnEvent`, `BreakGlassUsedEvent`

