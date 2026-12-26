# Identity domain and storage

Exact signatures: [internals](internals.md), [ports-signatures](ports-signatures.md), [types](types.md).

# 1. Core types

| Type | Holds | Rules |
| --- | --- | --- |
| `ProjectRoleAssignment` | user id, project id, `ProjectRole`, origin (manual or group) | One per user and project |
| `ProjectRole` | Viewer, Editor, Reviewer, Admin | Ordered; each includes the one before |
| `RevealGrant` | project id, role | Every member with that exact role may reveal |
| `IdentityProvider` | name, authority, client id, secret id, enabled | Name is unique |
| `GroupMapping` | provider id, group, project id, role | |
| `OneTimeLink` | user id, purpose, token hash, expires at, used at | 24 hours, one use |

# 2. IUserDirectory (port)

Wraps ASP.NET Core Identity's `UserManager`, so Application stays free of ASP.NET Core.

| Method | Does |
| --- | --- |
| `FindAsync`, `FindByEmailAsync`, `ListAsync` | look up |
| `CreateAsync` | user with no password |
| `CheckPasswordAsync` | counts failures, locks after 5 |
| `SetPasswordAsync` | also changes the security stamp, which ends sessions |
| `VerifyTotpAsync`, `StartTotpAsync`, `ConfirmTotpAsync`, `DisableTotpAsync` | second factor |
| `UseRecoveryCodeAsync` | one use each |
| `FindOrCreateExternalAsync` | by provider and subject |
| `SetDisabledAsync`, `SetInstanceAdminAsync` | flags |

- The class `IdentityUserDirectory` and the EF user entity live in Infrastructure.
- TOTP keys should be stored through [`ISecretService`](../02-secrets/secret-service.md).

# 3. Repositories

| Interface | For |
| --- | --- |
| `IRoleRepository` | assignments and reveal grants |
| `IIdentityProviderRepository` | providers and mappings |
| `IOneTimeLinkRepository` | links |

# 4. Tables

`identity.users`, `identity.user_logins`, `identity.recovery_codes`, `identity.project_roles`, `identity.reveal_grants`, `identity.providers`, `identity.group_mappings`, `identity.one_time_links`, `identity.data_protection_keys`

# 5. FirstAdminBootstrapper

- Runs at startup when there are no users.
- Should create an Instance Admin from the first-admin email setting.
- Should write a one-time setup link to the server log. Running again before use should make a new link.

