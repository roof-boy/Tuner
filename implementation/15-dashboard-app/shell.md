# App shell

# 1. API client

- Kiota generates it from `openapi/v1.json` at build time into `ApiClient/`. Never edit it by hand.
- `ApiResult` helper: turns Problem Details into field errors or one message.
- `AntiforgeryHandler`: adds the header on unsafe methods.
- `UnauthorizedHandler`: on 401, goes to sign-in and comes back afterwards.

# 2. SessionState

| Member | Type or returns | Does |
| --- | --- | --- |
| `LoadAsync(CancellationToken ct)` | `Task` | reads `/me` and preferences |
| `Can(Permission permission, Guid projectId)` | `bool` | used by pages to show or hide |
| `CurrentProject`, `CurrentEnvironment` | `ProjectDto?`, `EnvironmentDto?` | follow the route |
| `Changed` | `event Action?` | for components |

- These DTOs and `Permission` are the ones Kiota generates, not the server's own classes.

# 3. Layout

- `MainLayout`: `FluentLayout` with `FluentNav`, project picker, environment tabs, profile menu, light and dark theme.
- `ConfirmDialog`: used for anything that can't be undone.

# 4. Pages

| Page | Route |
| --- | --- |
| `SignInPage` | `/sign-in`, with TOTP step and provider buttons |
| `CompleteLinkPage` | `/setup`, `/reset` |
| `HomePage` | `/`, review queue and alerts |
| `AccountPage` | `/account`, password, TOTP, recovery codes |

