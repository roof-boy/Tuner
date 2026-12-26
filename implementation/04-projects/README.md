# Projects

Row 3. Schema `projects`. Projects, environments and their settings. Milestone [M1](../milestones/m01-people-and-projects.md).

| File | Builds |
| --- | --- |
| [domain-and-storage](domain-and-storage.md) | `Project`, `Environment`, tables |
| [project-service](project-service.md) | `IProjectService` |
| [environment-service](environment-service.md) | `IEnvironmentService`, port `IEnvironmentSeeder` |
| [endpoints](endpoints.md) | Routes |

- **Calls:** Audit
- **Emits:** `EnvironmentCreated`, `ApprovalPolicyChanged`

