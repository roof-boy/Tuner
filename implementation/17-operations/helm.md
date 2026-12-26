# Helm chart

`deploy/helm/tuner`

# 1. Templates

| Template | Notes |
| --- | --- |
| `server-deployment` | role `api`, sandbox as sidecar |
| `worker-deployment` | role `worker`, sandbox as sidecar |
| `migrate-job` | `pre-install,pre-upgrade` hook, runs `tuner migrate` |
| `httproute`, `ingress` | one of the two |
| `networkpolicy` | see 2 |
| `poddisruptionbudget`, `hpa` | HPA is optional |
| `valkey` | optional, single node |
| `cloudnative-pg-cluster` | optional |

- A bundled database can't exist yet when a `pre-install` hook runs. With CloudNativePG on, run the migration as an init container instead.

# 2. Network policy

- A policy applies to the whole pod. A sidecar can't have its own.
- So "sandbox may only use 443" would also cut the server off from its database. Limit the pod to 443, database, Valkey and OTLP, and rely on the checks in [script-fetch](../09-sandbox/script-fetch.md) for the sandbox itself.

# 3. Values

- Names as in design 13.2, checked by `values.schema.json`.

# 4. Check

- Install on kind with an external database, then upgrade from the previous chart while a client is connected.

