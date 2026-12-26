# Shadows

Row 6. Schema `shadows`. Tests a candidate on a share of instances. Milestone [M6](../milestones/m06-shadows.md).

| File | Builds |
| --- | --- |
| [domain-and-storage](domain-and-storage.md) | `Shadow`, tables |
| [shadow-assigner](shadow-assigner.md) | `IShadowAssigner` |
| [shadow-service](shadow-service.md) | `IShadowService` |
| [version-pins](version-pins.md) | Keeps shadow versions from clean-up |
| [endpoints](endpoints.md) | Routes |
| [types](types.md) | Exact requests, results, enums, events |
| [internals](internals.md) | Exact members of the entities and internal classes |

- **Calls:** ConfigStore, Projects, Audit
- **Emits:** `ChangeNotice` with the kinds `ShadowStarted`, `ShadowResized`, `ShadowCommitted`, `ShadowRolledBack`

## Rules in short

- At most one running shadow per block, and one project shadow per environment
- A block shadow beats a project shadow for that block, for every instance
- A person ends every shadow
- Child environments that inherit see the parent's live version, never its shadow

