# Tokens

Row 4. Schema `tokens`. API credentials for services. Milestone [M3](../milestones/m03-delivery-and-dotnet-sdk.md).

| File | Builds |
| --- | --- |
| [domain-and-storage](domain-and-storage.md) | `ApiToken`, `Grant`, tables |
| [token-service](token-service.md) | `ITokenService` |
| [token-authenticator](token-authenticator.md) | `ITokenAuthenticator`, auth handler |
| [endpoints](endpoints.md) | Routes |

- **Calls:** Projects, Secrets, Audit
- **Emits:** `TokenCreated`, `TokenRotated`, `TokenRevoked`

