# ConfigStore endpoints

Prefix: `/projects/{projectId}`

| Route | Permission | Calls |
| --- | --- | --- |
| `GET /environments/{environmentId}/blocks` | `ViewValues` | `IConfigBlockService.ListAsync` |
| `POST /environments/{environmentId}/blocks` | `EditValues` | `IConfigBlockService.RegisterConfigBlockAsync` |
| `GET /blocks/{blockId}` | `ViewValues` | `IConfigBlockService.GetAsync` |
| `GET /blocks/{blockId}/versions` | `ViewValues` | `IConfigBlockService.GetHistoryAsync` |
| `GET /blocks/{blockId}/versions/{versionId}` | `ViewValues` | `IConfigBlockService.GetVersionAsync` |
| `GET /diff` | `ViewValues` | `IConfigBlockService.DiffAsync` |
| `POST /blocks/{blockId}/versions` | `EditValues` | `IChangeService.SubmitAsync` (publish or shadow) |
| `POST /blocks/{blockId}/undo` | `EditValues` | `IChangeService.SubmitAsync` (undo) |
| `POST /blocks/{blockId}/redo` | `EditValues` | `IChangeService.SubmitAsync` (redo) |
| `POST /blocks/{blockId}/restore` | `EditValues` | `IChangeService.SubmitAsync` (restore) |

- The last four return 200 when applied, or 202 with a change request id.
