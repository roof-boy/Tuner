# Source pages

# 1. SourceEditorPage

Route `/p/{project}/{env}/b/{block}/source`

| Tab | Holds |
| --- | --- |
| Source | kind, and the settings of that kind |
| Mapping | result path to field, with types from the schema |
| Refresh | on read or scheduled, next 5 run times for cron, failure policy |
| Log | last fetches |

# 2. TestRunPanel

- Runs the unsaved settings.
- Shows output, mapped values, field errors, logs and duration.

# 3. ScriptEditor

- Plain `FluentTextArea` with a fixed-width font in 1.0. A real code editor can come later.
- Lists allowed hosts and secrets beside the script.

