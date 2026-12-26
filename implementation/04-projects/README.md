# Projects

Row 3. Schema `projects`. Projects, environments and their settings. Milestone [M1](../milestones/m01-people-and-projects.md).

| File | Builds |
| --- | --- |
| [domain-and-storage](domain-and-storage.md) | `Project`, `ProjectEnvironment`, tables |
| [project-service](project-service.md) | `IProjectService` |
| [environment-service](environment-service.md) | `IEnvironmentService`, port `IEnvironmentSeeder` |
| [endpoints](endpoints.md) | Routes |
| [types](types.md) | Exact requests, results, enums, events |
| [internals](internals.md) | Exact members of the entities and internal classes |

- **Calls:** Audit
- **Emits:** `EnvironmentCreatedEvent`, `ApprovalPolicyChangedEvent`

