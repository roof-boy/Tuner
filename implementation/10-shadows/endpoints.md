# Shadows endpoints

Prefix: `/projects/{projectId}`

| Route | Permission | Calls |
| --- | --- | --- |
| `POST /environments/{environmentId}/shadows` | `EditValues` | `IChangeService.SubmitAsync` (project shadow) |
| `GET /environments/{environmentId}/shadows` | `ViewValues` | `IShadowService.ListAsync` |
| `GET /shadows/{shadowId}` | `ViewValues` | `IShadowService.GetAsync` |
| `PUT /shadows/{shadowId}/percentage` | `EditValues` | `IShadowService.ResizeAsync` |
| `PUT /shadows/{shadowId}/pins/{instanceId}` | `EditValues` | `IShadowService.PinAsync` |
| `DELETE /shadows/{shadowId}/pins/{instanceId}` | `EditValues` | `IShadowService.UnpinAsync` |
| `POST /shadows/{shadowId}/commit` | `EditValues` | `IShadowService.CommitAsync` |
| `POST /shadows/{shadowId}/roll-back` | `EditValues` | `IShadowService.RollBackAsync` |

- A block shadow starts through `POST /blocks/{blockId}/versions` with shadow options.

