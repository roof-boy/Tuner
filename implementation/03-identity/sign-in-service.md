# ISignInService

Request and result types: [types](types.md).

Decides whether a sign-in succeeds. `Tuner.Api` writes the cookie.

# 1. Register ISignInService

| Method | Parameters | Returns |
| --- | --- | --- |
| `SignInLocalAsync` | `LocalSignInRequest request`, `CancellationToken ct` | `Task<Result<SignInOutcome>>` |
| `CompleteTotpAsync` | `TotpSignInRequest request`, `CancellationToken ct` | `Task<Result<SignedInUser>>` |
| `SignInExternalAsync` | `ExternalSignInRequest request`, `CancellationToken ct` | `Task<Result<SignedInUser>>` |

# 2. Implement ISignInService

Calls: `IUserDirectory`, `IRoleRepository`, `IIdentityProviderRepository`, `IAuditWriter`

## 2.1 SignInLocalAsync

- Should give the same answer for unknown email, wrong password, locked and disabled.
- Should do the same password hashing work for an unknown email, so timing tells nothing.
- Should record failures with `RecordDetachedAsync`.
- The lockout counter must also survive the failed result. Don't wrap this method in `ExecuteAsync`.

## 2.2 CompleteTotpAsync

- The ticket should last 5 minutes and work once.
- Should count failures towards the same lockout.
- Should refuse a TOTP code that was already used.

## 2.3 SignInExternalAsync (M8)

- Should match on provider and subject, never on email alone.
- Should create the user on first sign-in.
- Should replace all roles of origin *group* with what the mappings give now. The highest wins.
- Manual roles should stay, and win over a group role in the same project.

# 3. Both successful paths

- Should audit and emit `UserSignedInEvent`.

# 4. Cookie (Tuner.Api)

- `__Host-tuner`, `HttpOnly`, `Secure`, `SameSite=Strict`.
- Should check the security stamp every minute, so disabling a user takes effect.
- After an OIDC return, land on a small page that then opens the app. A `Strict` cookie isn't sent on the redirect from another site.

