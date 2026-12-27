# Config store

Row 5. Schema `config`. Blocks, versions and history. The heart of Tuner.

| File | Builds | Milestone |
| --- | --- | --- |
| [domain](domain.md) | `ConfigBlock`, undo and redo rules | M2 |
| [storage](storage.md) | Repository, tables | M2 |
| [ports](ports.md) | What Sources and Shadows plug into | M2 |
| [block-service-write](block-service-write.md) | Register, prepare, publish, candidates | M2, M6 |
| [block-service-history](block-service-history.md) | Undo, redo, restore | M2 |
| [block-service-read](block-service-read.md) | Lists, history, diff, static resolve | M2 |
| [environment-seeder](environment-seeder.md) | Copies an environment | M2 |
| [schema-migration-target](schema-migration-target.md) | Rewrites values for a new schema | M2 |
| [retention-job](retention-job.md) | Deletes old versions | M2 |
| [endpoints](endpoints.md) | Routes | M2 |
| [types](types.md) | Exact requests, results, enums, events | M2 |
| [internals](internals.md) | Exact members of the entities and internal classes | M2 |
| [ports-signatures](ports-signatures.md) | Exact members of the repository | M2 |

- **Calls:** Schemas, Projects, Secrets, Audit
- **Emits:** `ChangeNotice` with the kinds `Published`, `Undone`, `Redone`, `Restored`, `Migrated`

`IConfigBlockService` is one interface, described in three files so each stays short. Split the class with `partial` in the same way.

**Never call its write methods from an endpoint.** They go through [Approvals](../11-approvals/change-service.md). The one exception is `RegisterConfigBlockAsync`.

