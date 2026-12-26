# ITokenService

Request and result types: [types](types.md).

# 1. Register ITokenService

| Method | Parameters | Returns |
| --- | --- | --- |
| `CreateAsync` | `CreateTokenRequest request`, `CancellationToken ct` | `Task<Result<IssuedTokenDto>>` |
| `RotateAsync` | `RotateTokenRequest request`, `CancellationToken ct` | `Task<Result<IssuedTokenDto>>` |
| `RevokeAsync` | `RevokeTokenRequest request`, `CancellationToken ct` | `Task<Result>` |
| `ListAsync` *(read)* | `Guid? projectId`, `CancellationToken ct` | `Task<Result<IReadOnlyList<TokenDto>>>` |

A null project means an instance-wide token, managed by Instance Admins.

# 2. Implement ITokenService

Calls: `ITokenRepository`, `IEnvironmentService`, `IKeyDeriver`, `IAuditWriter`

## 2.1 CreateAsync

- Format: `tnr_<8 characters>_<32 random bytes in base62>`.
- Should store prefix and `HMAC-SHA256(secret, pepper)`. The pepper comes from `IKeyDeriver`, purpose `token-pepper`.
- Should return the text once, and never log or audit it.
- For a project token, every grant should name that project, and environments should belong to it.
- Block keys that don't exist yet are fine.
- Should emit `TokenCreatedEvent`.

## 2.2 RotateAsync

- Should copy name, permissions, grants and expiry length to the new token.
- Overlap: 0 to 30 days, default 24 hours.
- Should emit `TokenRotatedEvent`.

## 2.3 RevokeAsync

- Should emit `TokenRevokedEvent`. `TokenRevocationConsumer` (outbox) then sends it on `IChangeBus`.
- Every replica clears its cached token and closes that token's live streams.

## 2.4 ListAsync

- Should show prefix, grants, permissions, expiry, last used and instances seen. Never the hash.

