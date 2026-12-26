# Shadow pages

# 1. StartShadowDialog

- Percentage with `FluentSlider`, starting at 50.
- Should show about how many of the known instances that would be.

# 2. ProjectShadowWizard

`FluentWizard`: choose blocks, edit each candidate, set the percentage, review all diffs.

# 3. ShadowPage

Route `/p/{project}/{env}/shadows/{id}`

- Diff between live and candidate.
- Instance list: id, SDK, last fetch, shadow or live, pinned.
- Per instance: *Switch to shadow* and *Switch back*. The second should explain when the percentage still keeps it in.
- *Commit* and *Roll back*. Commit asks to confirm, roll back doesn't.

# 4. Elsewhere

- A block covered by a shadow is read-only in the editor, with a link to the shadow.

