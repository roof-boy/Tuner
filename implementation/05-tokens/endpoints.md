# Tokens endpoints

| Route | Permission | Calls |
| --- | --- | --- |
| `GET /projects/{projectId}/tokens` | `Admin` | `ITokenService.ListAsync` |
| `POST /projects/{projectId}/tokens` | `Admin` | `ITokenService.CreateAsync` |
| `POST /projects/{projectId}/tokens/{tokenId}/rotate` | `Admin` | `ITokenService.RotateAsync` |
| `POST /projects/{projectId}/tokens/{tokenId}/revoke` | `Admin` | `ITokenService.RevokeAsync` |
| the same four under `/tokens` | `InstanceAdmin` | the same, project null |

- Responses with a token text should send `Cache-Control: no-store`.
