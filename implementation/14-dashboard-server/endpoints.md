# Dashboard endpoints

Any signed-in user. The service limits what each one sees.

| Route | Calls |
| --- | --- |
| `GET /projects` | `IDashboardService.ListMyProjectsAsync` |
| `GET /home` | `IDashboardService.GetHomeAsync` |
| `POST /alerts/{alertId}/dismiss` | `IDashboardService.DismissAlertAsync` |
| `GET /me/preferences` | `IDashboardService.GetPreferencesAsync` |
| `PUT /me/preferences` | `IDashboardService.SavePreferencesAsync` |
