# Schema builder

# 1. SchemaEditorPage

Route `/p/{project}/schemas/{schema}`

- Field list with `FluentSortableList`, details in a side panel.
- Should run `DefinitionChecker` while editing.
- Should keep field ids when renaming, so the server sees a rename.
- A preview tab shows the real `BlockEditor`.

# 2. RuleEditor

- Shows only the rules that fit the field's type.
- Cross-field rules: field, operator, field, message.

# 3. MigrationDialog

Opens on publish, when fields were removed or retyped.

1. Choose per field: rename, convert, apply default, or drop.
2. See the preview: per environment, what changes and what is dropped.
3. Publish. Blocked while the preview has invalid blocks.

- Protected environments should be marked, since this change skips review.

