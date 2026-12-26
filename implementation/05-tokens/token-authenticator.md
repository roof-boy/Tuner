# ITokenAuthenticator

# 1. Register ITokenAuthenticator

| Method | Takes | Returns |
| --- | --- | --- |
| `AuthenticateAsync` *(read)* | token text | `TokenPrincipal` or `Unauthorized` |
| `RecordUse` | token id, instance id | nothing |

`TokenPrincipal`: token id, name, permissions, grants, expiry, `Covers(…)`.

# 2. Implement ITokenAuthenticator

Calls: `ITokenRepository`, `IKeyDeriver`

## 2.1 AuthenticateAsync

- Should check the format first, then look up by prefix.
- Should compare hashes with `CryptographicOperations.FixedTimeEquals`.
- Should cache a valid result in memory for 30 seconds, keyed by a hash of the token.
- Should check expiry on every call, also for a cached result.
- Should give one answer for unknown, wrong, expired and revoked.

## 2.2 RecordUse

- Should only update memory. `TokenUsageFlushJob` writes to the database every 30 seconds.
- Runs on every replica that has the `api` role, so it doesn't use a lease.

# 3. TokenAuthenticationHandler (Tuner.Api)

- Reads `Authorization: Bearer`, calls `AuthenticateAsync`, and puts the principal on the request.
- Should also read `Tuner-Instance-Id` and `Tuner-Sdk`. Longer than 200 characters gives 400.

# 4. Tests

- A revoked token stops working on a second replica without waiting 30 seconds

