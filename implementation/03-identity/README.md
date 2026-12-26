# Identity

Row 3. Schema `identity`. Who people are and what they may do.

| File | Builds | Milestone |
| --- | --- | --- |
| [domain-and-storage](domain-and-storage.md) | Entities, ports, tables | M1 |
| [access-control](access-control.md) | `IAccessControl` | M1 |
| [user-service](user-service.md) | `IUserService` | M1 |
| [sign-in-service](sign-in-service.md) | `ISignInService` | M1, OIDC in M8 |
| [account-service](account-service.md) | `IAccountService` | M1 |
| [identity-provider-service](identity-provider-service.md) | `IIdentityProviderService` | M8 |
| [endpoints](endpoints.md) | Routes | M1, M8 |

- **Calls:** Secrets, Audit
- **Emits:** `UserRoleChanged`, `UserSignedIn`

`ISignInService` and `IAccountService` are split out of the design's `IUserService`, to keep each one small.

