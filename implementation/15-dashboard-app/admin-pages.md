# Admin pages

| Page | Route | Notes | Milestone |
| --- | --- | --- | --- |
| `MembersPage` | `/p/{project}/members` | roles, reveal grants per role | M4 |
| `TokensPage` | `/p/{project}/tokens` | create, rotate, revoke, instances seen | M4 |
| `AuditPage` | `/p/{project}/audit`, `/admin/audit` | filters, export, before and after | M4 |
| `UsersPage` | `/admin/users` | create, reset link, disable, Instance Admin | M4 |
| `WebhooksPage` | `/p/{project}/webhooks` | filters, delivery log, resend | M8 |
| `IdentityProvidersPage` | `/admin/identity-providers` | settings, group mappings | M8 |
| `MasterKeyPage` | `/admin/master-key` | status, re-wrap | M8 |

# 1. Shared parts

- `OneTimeSecretDialog`: shows a token, signing secret or link once, with copy. Should ask before closing.
- `GrantEditor`: rows of project, environment and block, each with an *all* choice.

# 2. AuditPage

- Filters should be in the address, so a view can be shared.

