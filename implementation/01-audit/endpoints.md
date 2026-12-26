# Audit endpoints

| Route | Permission | Calls |
| --- | --- | --- |
| `GET /projects/{projectId}/audit` | `ViewValues` | `IAuditQueryService.SearchAsync` |
| `GET /projects/{projectId}/audit/export` | `ViewValues` | `IAuditQueryService.ExportAsync` |
| `GET /audit` | `InstanceAdmin` | `IAuditQueryService.SearchAsync` |
| `GET /audit/export` | `InstanceAdmin` | `IAuditQueryService.ExportAsync` |
| `GET /audit/retention` | `InstanceAdmin` | `IAuditQueryService.GetRetentionAsync` |
| `PUT /audit/retention` | `InstanceAdmin` | `IAuditQueryService.SetRetentionAsync` |

- The project routes should force the filter's project to the one in the route.

