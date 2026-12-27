# IDeliveryService

Request and result types: [types](types.md).

# 1. Register IDeliveryService

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetBlockAsync` *(read)* | `ClientRequest request`, `string blockKey`, `CancellationToken ct` | `Task<Result<BlockResponse>>` |
| `GetBlocksAsync` *(read)* | `ClientRequest request`, `IReadOnlyList<string> blockKeys`, `CancellationToken ct` | `Task<Result<BlockSetResponse>>` |
| `GetEnvironmentAsync` *(read)* | `ClientRequest request`, `CancellationToken ct` | `Task<Result<BlockSetResponse>>` |
| `WriteBlockAsync` | `WriteBlockRequest request`, `CancellationToken ct` | `Task<Result<WriteOutcome>>` |

A client request holds: `TokenPrincipal`, project key, environment key, instance id, SDK, `If-None-Match`.

# 2. Implement IDeliveryService

Calls: `ISnapshotCache`, `IEnvironmentService`, `IConfigBlockService`, `IShadowService`, `IShadowAssigner`, `IDynamicResolver`, `ISecretResolver`, `IInstanceDirectory`, `ITokenAuthenticator`, `IChangeService`

## 2.1 GetBlockAsync

1. Turn keys into ids, from cache.
2. Check `TokenPrincipal.Covers` and `Read`. Not covered and not existing both give `NotFound`.
3. Read the environment index, from cache.
4. **M6:** `IShadowAssigner.Assign` may swap the version.
5. Read the snapshot, from cache. When missing, load with `ResolveStaticAsync`.
6. **M7:** for dynamic blocks, add values from `IDynamicResolver.ResolveAsync`.
7. Secrets: resolve with `ReadSecrets`, otherwise put `***`.
8. Build the ETag. If it matches, return "not modified".
9. Tell `IInstanceDirectory` and `ITokenAuthenticator.RecordUse`.

- On a cache hit, a static block without secrets should need no database query.

## 2.2 GetBlocksAsync

- Should return the blocks it can and list the missing keys. One unknown name must not break a service.
- A dynamic block with the *error* policy that fails should be listed with its error, not fail the set.

## 2.3 GetEnvironmentAsync

- Every block the token covers.

## 2.4 WriteBlockAsync

- Needs `Write`. Calls `IChangeService.SubmitAsync` with `Publish`.
- The base version comes from the `If-Match` header. Missing gives `ValidationFailed`.

# 3. Tests

- An inherited, overridden, dynamic and shadowed block, each through the endpoint
- A token without `ReadSecrets` never sees a secret, also not in an error

