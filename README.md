# Vairas User Management

Owner of global personal profiles (student, teacher, administrator), audited idempotent profile commands and global
user deactivation (ASP.NET Core 10, PostgreSQL, EF Core/Npgsql). Authentication owns credentials and tokens; School
Management owns memberships and invitation authority.

## Projects

| Project | Responsibility |
|---|---|
| `Vairas.UserManagement` | HTTP API: `Controllers/<Feature>/` with its `Requests/` and `Responses/`, `Mappings/`, `Constants/`, `Configuration/*Configuration`, `Utils/`, `Middleware/`, security, dependency clients, outbox worker |
| `Vairas.UserManagement.Business` | `Services/` (`UserProfileService`, `ProfileAuthorizationService`), `Commands/`, `Dtos/`, validation, interfaces of repositories and dependencies |
| `Vairas.UserManagement.Domain` | Profiles with their behaviour, operation outcomes, outbox records, `Exceptions/`, `Metadata/` (limits and database names shared by validation and mapping), error codes |
| `Vairas.UserManagement.Persistence` | `Repositories/`, `UnitOfWork` (transactions, advisory locks), `EntityTypeConfigurations/` (EF Core mappings), migrations |
| `Vairas.UserManagement.Domain.Tests` | Unit tests of the entities |
| `Vairas.UserManagement.Business.Tests` | Unit tests of the services, validation and mappings; repositories and outgoing clients are Moq mocks, no connections |
| `Vairas.UserManagement.Tests` | Tests of the API project: integration tests over HTTP against PostgreSQL in a Testcontainers container (`Api/`, `Database/`), plus unit tests of its own classes |

Each layer registers its own services in `DependencyInjection.cs` (`AddBusiness`, `AddPersistence`, `AddApi`). Data
crosses layers as `Request` → command → entity and back as entity → `Dto` → `Response`. The rules are described in
`../../Documentation/Backend/CONVENTIONS.md`; this service is their reference implementation.

## Dependencies

PostgreSQL 17, Authentication (token issuer, session validation), School Management (invitation authority),
optionally a Service Bus broker for the `UserDeactivated` outbox. Local origin `https://localhost:7001`.

## Essential configuration

Options are bound and validated at startup (`Configuration/OptionsConfiguration.cs`). Use `__` in environment variables.

| Section | Notes |
|---|---|
| `ConnectionStrings:UserManagement` | restricted runtime role |
| `Authentication` | `Authority`, `Issuer`, `UserAudience`, `WorkloadAudience`, `WorkloadClients` allowlist |
| `Dependencies` | absolute origins, `TokenEndpoint`, `ClientId`, `ClientSecret`, `Scope` |
| `ProfileAccess` | `PlatformOperatorIdentityIds`, `BootstrapWorkloads` |
| `Outbox` | `Enabled`, `ConnectionString`, `TopicName`, `PollSeconds`; a disabled outbox needs no credentials |

## Run locally

```powershell
dotnet run --project Vairas.UserManagement --launch-profile https
```

The complete local stack is started from `../local/Start.ps1`. Database roles and grants are in `database/*.sql`;
migrations are applied with `dotnet ef database update` by the migration role, never on startup.

## Tests

```powershell
dotnet test Vairas.UserManagement.slnx                 # everything; Docker required for the integration tests
dotnet test Vairas.UserManagement.Domain.Tests         # unit tests, no Docker
dotnet test Vairas.UserManagement.Business.Tests       # unit tests, no Docker
./scripts/verify.ps1 -SkipIntegration                  # all unit tests with the Business coverage gate (70%)
./scripts/verify.ps1                                   # the same plus the integration tests
```

API export: `api/`. Extended notes, validation reports and evidence: `../../Documentation/Communication/Api/user-management.openapi.yaml` (published contract) and `../../Documentation/Database/user-management/` (database).

## Tests and coverage

Requirements: .NET SDK 10 and Docker (PostgreSQL integration tests start a throw-away container via Testcontainers).

```powershell
dotnet test Vairas.UserManagement.slnx                  # unit + integration tests
dotnet test Vairas.UserManagement.slnx --collect:"XPlat Code Coverage" --settings coverage.runsettings --results-directory TestResults   # measure coverage
```

**Coverage report:** [docs/coverage/README.md](docs/coverage/README.md) (summary, per-assembly table, least covered files); machine-readable `docs/coverage/coverage-summary.json` and `docs/coverage/index.html` (per-file table). The raw cobertura XML of a local run is written to `TestResults/`.