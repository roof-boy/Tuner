# Projects endpoints

| Route | Permission | Calls |
| --- | --- | --- |
| `POST /projects` | `InstanceAdmin` | `IProjectService.CreateAsync` |
| `GET /projects/{projectId}` | `ViewValues` | `IProjectService.GetAsync` |
| `PUT /projects/{projectId}` | `Admin` | `IProjectService.UpdateAsync` |
| `PUT /projects/{projectId}/retention` | `Admin` | `IProjectService.SetRetentionAsync` |
| `GET /projects/{projectId}/environments` | `ViewValues` | `IEnvironmentService.ListAsync` |
| `POST /projects/{projectId}/environments` | `Admin` | `IEnvironmentService.CreateAsync` |
| `PUT /projects/{projectId}/environments/{environmentId}/approval` | `Admin` | `IEnvironmentService.SetApprovalPolicyAsync` |

- `GET /projects` (my projects) is in the [Dashboard module](../14-dashboard-server/endpoints.md).

