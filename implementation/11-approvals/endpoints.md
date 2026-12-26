# Approvals endpoints

Prefix: `/projects/{projectId}`

| Route | Permission | Calls |
| --- | --- | --- |
| `GET /change-requests` | `ViewValues` | `IChangeService.ListAsync` |
| `GET /change-requests/{requestId}` | `ViewValues` | `IChangeService.GetAsync` |
| `POST /change-requests/{requestId}/approve` | `Review` | `IChangeService.ApproveAsync` |
| `POST /change-requests/{requestId}/deny` | `Review` | `IChangeService.DenyAsync` |
| `POST /change-requests/{requestId}/rebase` | `EditValues` | `IChangeService.RebaseAsync` |
| `POST /change-requests/{requestId}/withdraw` | `EditValues` | `IChangeService.WithdrawAsync` |
| `POST /break-glass` | `Admin` | `IChangeService.BreakGlassAsync` |

- `Review` is only the first check. The service then compares with the environment's reviewer role.
- Submitting has no route here. See the write routes in [ConfigStore](../07-config-store/endpoints.md) and [Shadows](../10-shadows/endpoints.md).

