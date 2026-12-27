# Vairas.UserManagement — code coverage

**Line coverage 86.53 %** (1959/2264 executable lines), branch coverage 57.29 % — threshold 70 % **met**. Generated 2026-12-27.

| Assembly | Line % | Lines | Branch % |
|---|---:|---:|---:|
| Vairas.UserManagement | 79.09 | 1063/1344 | 45.71 |
| Vairas.UserManagement.Business | 100.0 | 560/560 | 98.78 |
| Vairas.UserManagement.Domain | 100.0 | 29/29 | 100.0 |
| Vairas.UserManagement.Persistence | 92.75 | 307/331 | 62.5 |

## How it was measured

- Tool: coverlet (`XPlat Code Coverage`) driven by `Backend/local/coverage.py`; settings `Vairas.UserManagement/coverage.runsettings` (migrations and test assemblies excluded).
- Test projects: `Vairas.UserManagement.Business.Tests`, `Vairas.UserManagement.Domain.Tests`, `Vairas.UserManagement.Tests`; line hits of all test projects of the service are merged (maximum per line), so shared code is never counted twice.
- Filter: `TestCategory!=Broker`. Broker tests need the Service Bus emulator and are executed (and passed) separately by `local/test_all.py`.
- The numbers are measured line coverage, not a statement about functional completeness; acceptance status is tracked in `Verification/ba-traceability.md` of the project workspace.

## Reproduce

```powershell
cd Backend
py -3 local/coverage.py --services Vairas.UserManagement --filter "TestCategory!=Broker" --threshold 70
```

## Files

`coverage-summary.json` (machine-readable, per file) and `index.html` (per-file table, lowest coverage first) are in this folder.

## Least covered files

| File | Line % | Lines |
|---|---:|---:|
| `Controllers/DocumentProfile/DocumentProfileController.cs` | 0.0 | 0/5 |
| `Controllers/NotificationBinding/NotificationBindingController.cs` | 0.0 | 0/5 |
| `Security/ConfirmedActions/LessonActions.cs` | 0.0 | 0/61 |
| `Vairas.UserManagement.Persistence/DataAccess/VairasDbContextFactory.cs` | 0.0 | 0/7 |
| `Security/Delegation/ReadPreviewDelegation.cs` | 8.43 | 7/83 |
| `Configuration/MessageBrokerConfiguration.cs` | 42.86 | 9/21 |
| `Configuration/Options/OutboxOptionsValidator.cs` | 50.0 | 6/12 |
| `Workers/OutboxWorker.cs` | 55.56 | 55/99 |
