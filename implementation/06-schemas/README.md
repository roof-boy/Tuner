# Schemas

Row 4. Schema `schemas`. The shape of every block. Milestone [M2](../milestones/m02-config-core.md).

| File | Builds |
| --- | --- |
| [rules-library](rules-library.md) | `Tuner.Schemas.Rules`, shared with the browser |
| [domain-and-storage](domain-and-storage.md) | `Schema`, `SchemaVersion`, tables |
| [value-validator](value-validator.md) | `IValueValidator` |
| [schema-service](schema-service.md) | `ISchemaService`, port `ISchemaMigrationTarget` |
| [endpoints](endpoints.md) | Routes |
| [types](types.md) | Exact requests, results, enums, events |
| [internals](internals.md) | Exact members of the entities and internal classes |
| [rules-signatures](rules-signatures.md) | Exact members of `Tuner.Schemas.Rules` |

- **Calls:** Audit
- **Emits:** `SchemaVersionPublishedEvent`

