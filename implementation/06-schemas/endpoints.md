# Schemas endpoints

| Route | Permission | Calls |
| --- | --- | --- |
| `GET /projects/{projectId}/schemas` | `ViewValues` | `ISchemaService.ListAsync` |
| `GET /projects/{projectId}/schemas/{schemaId}` | `ViewValues` | `ISchemaService.GetAsync` |
| `POST /projects/{projectId}/schemas` | `Admin` | `ISchemaService.CreateAsync` |
| `POST /projects/{projectId}/schemas/{schemaId}/preview` | `Admin` | `ISchemaService.PreviewAsync` |
| `POST /projects/{projectId}/schemas/{schemaId}/versions` | `Admin` | `ISchemaService.PublishVersionAsync` |

