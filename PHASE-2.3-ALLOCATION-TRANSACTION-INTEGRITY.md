# Phase 2.3 — Allocation Transaction Integrity

## Changes

- Allocation workflows now execute at SQL Server `Serializable` isolation so the request-level duplicate checks and allocation writes participate in a serializable transaction.
- Existing filtered unique indexes continue to enforce one shelter allocation and one resource allocation per assistance request, including under concurrent requests.
- Added database check constraints requiring exactly one allocation target (shelter XOR resource) and a strictly positive quantity.
- Existing allocation workflows keep capacity/stock changes, resource movement history, allocation rows, and audit rows in the same unit-of-work transaction. A failure rolls back all writes.

## Migration

A database migration is required:

`20261129160000_EnforceAllocationIntegrity`

Apply it to the main database after reviewing the migration. It adds two check constraints to `Allocations`; it does not change API routes or request/response contracts.

## Verification

Run from the solution directory:

```powershell
dotnet build
$env:HUMANITARIAN_TEST_CONNECTION="Server=localhost\SQLEXPRESS;Database=HumanitarianPlatform_Test;Trusted_Connection=True;TrustServerCertificate=True"
dotnet test
```

Never point `HUMANITARIAN_TEST_CONNECTION` at the main `HumanitarianPlatform` database. The SQL Server concurrency tests reset their configured test database.

After tests pass, apply the migration to the main database using the project's normal EF Core migration workflow.
