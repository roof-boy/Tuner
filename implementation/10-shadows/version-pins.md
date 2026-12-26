# VersionPinSource

Implements ConfigStore's [`IVersionPinSource`](../07-config-store/ports.md).

Calls: `IShadowRepository`

# 1. GetPinnedVersionIdsAsync

- Should return candidate and base versions of all running shadows on the given blocks.

# 2. GetShadowedBlockIdsAsync

- Should return blocks covered by a running shadow of either scope.

# 3. Test

- Retention with "keep 2" leaves a running shadow's candidate alone

