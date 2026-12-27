# Sources

Row 6. Schema `sources`. Fills blocks and fields from outside. Milestone [M7](../milestones/m07-dynamic-sources.md).

| File | Builds |
| --- | --- |
| [domain-and-storage](domain-and-storage.md) | `SourceDefinition`, last good values, fetch log |
| [fetchers](fetchers.md) | `ISourceFetcher`: HTTP, SQL, reference |
| [sandbox-client](sandbox-client.md) | Script fetcher |
| [dynamic-resolver](dynamic-resolver.md) | `IDynamicResolver` |
| [source-service](source-service.md) | `ISourceService` |
| [scheduled-fetch-job](scheduled-fetch-job.md) | Refresh on a schedule |
| [endpoints](endpoints.md) | Routes |
| [types](types.md) | Exact requests, results, enums, events |
| [internals](internals.md) | Exact members of the entities and internal classes |

- **Calls:** ConfigStore, Schemas, Secrets, Projects, Audit, and the [sandbox](../09-sandbox/README.md)
- **Emits:** `ChangeNotice` with the kind `DynamicChanged`, `SourceFailingEvent`, `SourceRecoveredEvent`

