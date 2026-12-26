# API host

Exact signatures: [infrastructure-signatures](infrastructure-signatures.md).

Project `Tuner.Api`.

# 1. Program.cs

- Should read `Tuner:Roles` (`api`, `worker`, default both).
- Should call each module's `Add…Application()` and `Add…Infrastructure(configuration)`.
- Should run `MigrationRunner` before accepting traffic.
- Should map `/api/manage/v1` (cookie), `/api/v1` (token), `/openapi/v1.json`, `/scalar`, health endpoints and the dashboard's static files.
- Should support the command `tuner migrate`.

# 2. RequirePermission

Endpoint filter.

- Should read `projectId` from the route and call [`IAccessControl.HasPermissionAsync`](../03-identity/access-control.md).
- `InstanceAdmin` needs no project.
- Should return 401 with no user, 403 with no permission.

# 3. ToHttpResult

Maps a `Result` once, for all endpoints.

| Error kind | Status |
| --- | --- |
| `ValidationFailed` | 400, with field `errors` |
| `Unauthorized` | 401 |
| `Forbidden` | 403 |
| `NotFound` | 404 |
| `Conflict` | 409 |
| `Unavailable` | 503 |

- Errors use Problem Details (RFC 9457), with `Error.Code` as the extension `code`.

# 4. HttpActorContext

Implements `IActorContext`.

- Should build the actor from the cookie user or the API token.
- Should take the source IP from `X-Forwarded-For` only when the proxy is a configured one.

# 5. Security middleware

- Antiforgery check on unsafe `/api/manage` methods.
- Headers: HSTS, `X-Content-Type-Options`, and the CSP from design 9.5.
- Rate limits: 600 requests a minute per token, and a fixed window on sign-in.

# 6. Health

| Route | Healthy when |
| --- | --- |
| `/health/live` | the process answers |
| `/health/ready` | database and Valkey reachable, no pending migrations |

