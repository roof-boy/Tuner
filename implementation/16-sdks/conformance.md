# Conformance suite

`tests/Tuner.SdkConformance`. Proves that all SDKs behave the same.

# 1. FakeTunerServer

- A small ASP.NET Core app that plays a scenario and records requests.
- `POST /_control/step` moves on, `GET /_control/report` gives the result.

# 2. Runner contract

- Each SDK has a small console program. It reads options from environment variables and writes each applied change as one JSON line.
- The suite compares those lines and the recorded requests with the scenario.

# 3. Scenarios (YAML)

- [ ] Normal start
- [ ] Start with the server down, with and without a cache file
- [ ] 304 changes nothing and calls nothing
- [ ] Stream drops, polls, comes back with `Last-Event-ID`
- [ ] `resync` fetches everything
- [ ] Event for a version already held is ignored
- [ ] `shadow_resized` for a version already held still fetches
- [ ] Shadow flag turns off after a commit with the same version
- [ ] Undo to an older version is applied
- [ ] Secrets are not in the cache file by default
- [ ] 429 with `Retry-After`

