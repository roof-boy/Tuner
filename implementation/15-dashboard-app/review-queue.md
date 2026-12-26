# Review pages

# 1. ChangeRequestsPage

Route `/p/{project}/changes`. Open requests first, filter by environment and status.

# 2. ChangeRequestPage

Route `/p/{project}/changes/{id}`

- Author, reason, action, `DiffView` against live, earlier reviews.
- Reviewer: *Approve* and *Deny*, with a comment.
- Author: *Withdraw*. Should say why they can't approve.
- Out of date: a `FluentMessageBar` and *Rebase*. If it conflicts, open the editor with both values.

# 3. BreakGlassDialog

- Should name the environment and ask to type it.
- Reason is optional, but should be encouraged.

# 4. HomePage

- Add the review queue: project, environment, author, age.

