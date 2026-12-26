# Docker Compose

`deploy/compose`

# 1. docker-compose.yml

| Service | Notes |
| --- | --- |
| `tuner` | both roles, waits for a healthy database |
| `postgres` | named volume, health check |
| `valkey` | no volume needed |
| `caddy` | TLS; `flush_interval -1` for `/api/v1/live` |
| `sandbox` | added in M7, shares the `tuner-socket` volume, no TCP port |

# 2. .env.example

- Domain, database password, master key path, first admin email.
- Should say how to make a master key, and that losing it means losing every secret.

# 3. Later additions (M10)

- `docker-compose.scaled.yml`: two `api` replicas, one `worker`.
- Profile `observability`: the standalone Aspire Dashboard.

# 4. Check

- From a clean machine to the setup page with nothing but the README.

