# Secrets endpoints

| Route | Permission | Calls |
| --- | --- | --- |
| `POST /projects/{projectId}/secrets/{secretId}/reveal` | `RevealSecrets` | `ISecretService.RevealAsync` |
| `GET /master-key` | `InstanceAdmin` | `IMasterKeyService.GetStatusAsync` |
| `POST /master-key/rotate` | `InstanceAdmin` | `IMasterKeyService.RotateAsync` |

- Reveal is a `POST` so the value never lands in a browser or proxy cache. Should also send `Cache-Control: no-store`.

