# Humanitarian Crisis Management Platform

ASP.NET Core Web API for coordinating humanitarian assistance requests, AI-assisted urgency review, and resource/shelter allocation.

## Solution structure

- `src/Domain` — domain entities, enums, and business rules.
- `src/Application` — DTOs, interfaces, and application services.
- `src/Infrastructure` — Entity Framework Core, SQL Server repositories, JWT/password infrastructure, and the rule-based urgency classifier.
- `src/Api` — ASP.NET Core controllers, authentication, CORS, rate limiting, and API documentation.
- `tests/Domain.Tests` — domain rule unit tests.
- `scripts` — local development SQL scripts (do not run against production).

## Requirements

- .NET SDK 11
- SQL Server / SQL Server Express
- A database named `HumanitarianPlatform`
- Visual Studio, VS Code, or another .NET-compatible editor

## Configuration

The API reads these settings from `src/Api/appsettings.json` and environment variables:

- `ConnectionStrings:DefaultConnection`
- `Jwt:Key` (minimum 32 characters)
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:ExpiresHours`

**Before sharing or deploying:** replace the development JWT key and use User Secrets or environment variables for secrets. Do not commit real credentials. The seeded citizen and crisis records in `AppDbContext` are for local development only.

Example PowerShell environment overrides:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost\SQLEXPRESS;Database=HumanitarianPlatform;Trusted_Connection=True;TrustServerCertificate=True"
$env:Jwt__Key = "replace-with-a-random-secret-at-least-32-characters"
```

## Database setup

From the repository root:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

Use a local development database only. The SQL file `scripts/dev_test_data.sql` is optional development data for coordinator, shelter, and resource testing; inspect it before running. It is not a migration and must not be applied to production.

## Run the API

```powershell
dotnet run --project src/Api --urls http://localhost:5080
```

In Development, the OpenAPI document and Scalar UI are available at:

- `http://localhost:5080/openapi/v1.json`
- `http://localhost:5080/scalar/v1`

## Run tests

```powershell
dotnet test
```

## Main API routes

All routes are under `/api`.

| Method | Route | Access | Purpose |
|---|---|---|---|
| POST | `/auth/register` | Public | Create a Citizen account |
| POST | `/auth/login` | Public | Obtain a JWT |
| POST | `/requests` | Authenticated | Submit an assistance request |
| GET | `/requests/mine` | Authenticated | List the caller's requests |
| GET | `/requests/{id}` | Owner or staff | Read a request |
| PATCH | `/requests/{id}/status` | Coordinator/Admin | Advance request status |
| POST | `/requests/{id}/ai-review` | Coordinator/Admin | Create an urgency recommendation |
| GET | `/requests/{id}/ai-review` | Coordinator/Admin | Read latest recommendation |
| POST | `/requests/{id}/ai-review/decision` | Coordinator/Admin | Record human decision |
| GET | `/requests/{id}/allocations` | Coordinator/Admin | List allocations |
| POST | `/requests/{id}/allocations/shelter` | Coordinator/Admin | Allocate shelter capacity |
| POST | `/requests/{id}/allocations/resource` | Coordinator/Admin | Allocate resource stock |
| GET | `/audit` | Coordinator/Admin | Read filtered, paginated audit events |
| PATCH | `/admin/users/{id}/role` | Admin | Change a user's role |

Self-registration always creates a Citizen. Admin accounts must be provisioned through a controlled database operation; the role endpoint cannot create another Admin or change the caller's own role.

## Important implementation notes

- JWTs carry the user ID in `sub` and the role in `role`.
- Passwords are hashed with BCrypt.
- Enum values are serialized as strings in API JSON.
- AI urgency review currently uses a **rule-based placeholder classifier**, not an external AI model. Human review remains required.
- Resource allocation currently uses `PeopleAffected` as the requested quantity; confirm units with the project team before production use.
- Shelter/resource allocation still needs a database-level concurrency strategy and transaction hardening before production deployment.
- Rate limiting is enabled globally (120 requests per IP per minute).
- Local CORS origins currently include Vite (`5173`) and React (`3000`); update them to match the deployed frontend.
- File upload, notification delivery, and external AI/map integrations are not implemented in this backend snapshot.


## Phase 3 — Shelter and Resource Management

See `PHASE-3-INSTRUCTIONS.md` for the Phase 3 backend features, routes, migration steps, and known limitations.


## Phase 4 — Volunteer Management

See `PHASE-4-INSTRUCTIONS.md` for volunteer profile, skills, availability, assignment endpoints and migration steps.
\n\n## Phase 5 – Donation Management\nSee `PHASE-5-INSTRUCTIONS.md` for the donor, campaign, donation and allocation API workflows and migration instructions.\n
## Phase 9
See `PHASE-9-INSTRUCTIONS.md` for operational reporting endpoints, secure request evidence uploads, migration steps and verification.


## Phase 3 — Notification delivery and preferences
See `PHASE-3-NOTIFICATIONS-INSTRUCTIONS.md` for the combined Phase 3.1 and 3.3 implementation, configuration, migration order, and verification steps.


## Automated verification

The `.github/workflows/project-verification.yml` workflow runs on pushes to branches and pull requests targeting `main`. It can also be started manually from GitHub Actions. It runs the frontend Node test suite and Vite production build, then restores, tests, and builds the .NET solution. The backend job starts a disposable SQL Server container, runs the SQL Server concurrency tests, applies EF Core migrations to the isolated test database, starts the API, and runs live HTTP smoke tests for CORS, authentication, crisis listing, and citizen assistance-request workflows. No production database or production credentials are used.

To view results, open the repository's **Actions** tab and select **Project verification**. These are automated CI checks. They do not replace a full browser-based usability review or manual verification of every business workflow.
