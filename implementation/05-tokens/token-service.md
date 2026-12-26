# ITokenService

# 1. Register ITokenService

| Method | Takes | Returns |
| --- | --- | --- |
| `CreateAsync` | project id or null, name, permissions, grants, expiry | token text and `TokenDto` |
| `RotateAsync` | project id or null, token id, overlap | token text and `TokenDto` |
| `RevokeAsync` | project id or null, token id | nothing |
| `ListAsync` *(read)* | project id or null | list of `TokenDto` |

A null project means an instance-wide token, managed by Instance Admins.

# 2. Implement ITokenService

Calls: `ITokenRepository`, `IEnvironmentService`, `IKeyDeriver`, `IAuditWriter`

## 2.1 CreateAsync

- Format: `tnr_<8 characters>_<32 random bytes in base62>`.
- Should store prefix and `HMAC-SHA256(secret, pepper)`. The pepper comes from `IKeyDeriver`, purpose `token-pepper`.
- Should return the text once, and never log or audit it.
- For a project token, every grant should name that project, and environments should belong to it.
- Block keys that don't exist yet are fine.
- Should emit `TokenCreated`.

## 2.2 RotateAsync

- Should copy name, permissions, grants and expiry length to the new token.
- Overlap: 0 to 30 days, default 24 hours.
- Should emit `TokenRotated`.

## 2.3 RevokeAsync

- Should emit `TokenRevoked`. `TokenRevocationConsumer` (outbox) then sends it on `IChangeBus`.
- Every replica clears its cached token and closes that token's live streams.

## 2.4 ListAsync

- Should show prefix, grants, permissions, expiry, last used and instances seen. Never the hash.

