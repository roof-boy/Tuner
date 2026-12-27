# Delivery

Row 8. Schema `delivery`. What services talk to. Milestone [M3](../milestones/m03-delivery-and-dotnet-sdk.md).

| File | Builds |
| --- | --- |
| [effective-version](effective-version.md) | Version text and ETag |
| [storage-and-cache](storage-and-cache.md) | `ISnapshotCache`, tables |
| [delivery-service](delivery-service.md) | `IDeliveryService` |
| [instance-directory](instance-directory.md) | `IInstanceDirectory` |
| [cache-invalidator](cache-invalidator.md) | Outbox consumer and bus subscriber |
| [live-channel](live-channel.md) | `ILiveChannel` (SSE) |
| [endpoints](endpoints.md) | Routes |
| [types](types.md) | Exact requests, results, enums, events |
| [internals](internals.md) | Exact members of the entities and internal classes |

- **Calls:** Approvals, Shadows, Sources, ConfigStore, Tokens, Projects, Secrets
- **Emits:** nothing

