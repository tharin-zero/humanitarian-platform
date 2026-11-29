# Phase 2.1 — Resource Stock Consistency

## Scope

This update hardens resource quantity changes without changing the database schema or API routes.

### Changes
- Stock adjustments and replenishments now use one atomic SQL increment.
- Dispatches continue to use an atomic conditional decrement.
- Resource allocations continue to use an atomic conditional decrement.
- Allocation now writes a `ResourceMovement` entry with type `Allocation`.
- Stock changes, movement history, allocation records, and audit records remain inside the existing unit-of-work transaction.
- Stock increments reject non-positive quantities and prevent integer overflow.
- `Resource.AddStock` also uses checked arithmetic.
- Resource reads used by the management service are no-tracking so values returned after `ExecuteUpdate` are fresh.

## Database

No EF migration is required. `ResourceMovementType` is stored as a string, so adding `Allocation` does not require a schema change.

## Verification

From the solution root:

```powershell
dotnet build
$env:HUMANITARIAN_TEST_CONNECTION="Server=localhost\SQLEXPRESS;Database=HumanitarianPlatform_Test;Trusted_Connection=True;TrustServerCertificate=True"
dotnet test
```

Never point `HUMANITARIAN_TEST_CONNECTION` at the main `HumanitarianPlatform` database.

The new SQLite tests cover atomic stock increase, insufficient-stock dispatch rejection, invalid quantities, and overflow protection. Existing SQL Server allocation concurrency tests continue to cover concurrent resource allocation.

## Notes

The existing stock-adjustment endpoint is an additive adjustment: its quantity must be positive. This phase preserves that API contract; it does not introduce negative corrections. A future stock correction workflow should use a separate, explicitly named operation and record the reason.
