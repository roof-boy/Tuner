# CI and release

# 1. Workflows

| File | When | Milestone |
| --- | --- | --- |
| `ci.yml` | pull request, push to `main` | M0 |
| `codeql.yml` | pull request, weekly | M0 |
| `sdk-dotnet.yml` | SDK or protocol changes | M3 |
| `e2e.yml` | push to `main`, nightly | M10 |
| `sdk-ts.yml`, `sdk-python.yml` | SDK or protocol changes | M9 |
| `release.yml` | tags | M10 |

# 2. ci.yml

- Order: restore, build, format check, unit and architecture tests, integration tests, bUnit, OpenAPI snapshot.
- Fast checks first. Integration tests use Testcontainers on `ubuntu-latest`.

# 3. release.yml

| Tag | Publishes |
| --- | --- |
| `server/v*` | both images (amd64, arm64) and the Helm chart, to GHCR |
| `sdk-dotnet/v*` | NuGet packages |
| `sdk-ts/v*` | npm package |
| `sdk-python/v*` | PyPI package |

- Should sign images with cosign, and attach SBOM and provenance.
- Should use trusted publishing. No stored registry keys.
- Try each path once with a pre-release tag before 1.0.

# 4. Dependabot

- NuGet, npm, pip, Docker and Actions.

