# EffectiveVersion

Says exactly which content a client has. Fixes [C4](../decisions.md).

# 1. Version text

| Part | When | Example |
| --- | --- | --- |
| `v` + own version | the environment has its own version | `v42` |
| `p` + parent version | something is inherited | `v42.p17`, or `p17` alone |
| `d` + revision | the block has a dynamic source | `v42.d9` |

- Sent in the body, in `Tuner-Version`, and in change notices.
- Clients may only compare it for equality.

# 2. ETag

Version text, plus:

| Part | When | Why |
| --- | --- | --- |
| `-s` + 8 characters of the shadow id | served from a shadow | after a commit the version is the same but the shadow flag isn't |
| `-x` | secrets included | a token that gains `ReadSecrets` must not get a 304 |
| `-e` + short hash | external secrets included | they change without a new version |

- The hash should be an HMAC with a key from `IKeyDeriver`, never a plain hash of a secret.
- **Several blocks:** SHA-256 over the sorted `key=etag` pairs.

# 3. Who builds it

- `EffectiveVersion` is a small public type in ConfigStore's Application, since the notices sent there need it too.
- Sources and Shadows use it for their notices in the same way.

# 4. Tests

- A parent publish changes the child's version text
- Commit changes the ETag for instances that were on the shadow

