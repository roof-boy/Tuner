# Sources endpoints

Prefix: `/projects/{projectId}/blocks/{blockId}/source`

| Route | Permission | Calls |
| --- | --- | --- |
| `GET /` | `ViewValues` | `ISourceService.GetAsync` |
| `PUT /` | `Admin` | `ISourceService.SaveAsync` |
| `DELETE /` | `Admin` | `ISourceService.RemoveAsync` |
| `POST /test-run` | `Admin` | `ISourceService.TestRunAsync` |
| `POST /refresh` | `EditValues` | `ISourceService.RefreshNowAsync` |
| `GET /log` | `ViewValues` | `ISourceService.GetFetchLogAsync` |

