# Tokens

Row 4. Schema `tokens`. API credentials for services. Milestone [M3](../milestones/m03-delivery-and-dotnet-sdk.md).

| File | Builds |
| --- | --- |
| [domain-and-storage](domain-and-storage.md) | `ApiToken`, `Grant`, tables |
| [token-service](token-service.md) | `ITokenService` |
| [token-authenticator](token-authenticator.md) | `ITokenAuthenticator`, auth handler |
| [endpoints](endpoints.md) | Routes |
| [types](types.md) | Exact requests, results, enums, events |
| [internals](internals.md) | Exact members of the entities and internal classes |

- **Calls:** Projects, Secrets, Audit
- **Emits:** `TokenCreatedEvent`, `TokenRotatedEvent`, `TokenRevokedEvent`

