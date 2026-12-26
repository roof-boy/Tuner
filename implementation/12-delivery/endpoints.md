# Delivery endpoints

Prefix: `/api/v1`. Token authentication.

| Route | Calls |
| --- | --- |
| `GET /projects/{project}/environments/{env}/blocks/{block}` | `IDeliveryService.GetBlockAsync` |
| `GET /projects/{project}/environments/{env}/blocks?names=a,b` | `IDeliveryService.GetBlocksAsync` |
| `GET /projects/{project}/environments/{env}` | `IDeliveryService.GetEnvironmentAsync` |
| `PUT /projects/{project}/environments/{env}/blocks/{block}` | `IDeliveryService.WriteBlockAsync` |
| `GET /live?environments=billing/production,…` | `ILiveChannel.StreamAsync` |

Management route, cookie, `ViewValues`:

| Route | Calls |
| --- | --- |
| `GET /projects/{projectId}/environments/{environmentId}/instances` | `IInstanceDirectory.ListAsync` |

# 1. Headers

- Response: `ETag`, `Tuner-Version`, `Tuner-Shadow`, `Tuner-Stale`, `Cache-Control: private, no-cache`.
- `Tuner-Shadow` and `Tuner-Stale` should also be on a 304.
- For several blocks, shadow and stale are per block in the body.

# 2. Contract test

- A Verify snapshot of `openapi/v1.json` should fail the build on any change that wasn't meant.

