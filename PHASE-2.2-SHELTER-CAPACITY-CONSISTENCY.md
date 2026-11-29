# Phase 2.2 — Shelter Capacity Consistency

## Changes
- Shelter admissions now use one conditional database update. The database checks that the shelter is open, marked Available, and has enough remaining capacity before incrementing occupancy.
- Shelter domain eligibility (`CanAccommodate`) now uses the same availability rule.
- Shelter edits now update capacity atomically only when the database's current occupancy is less than or equal to the requested capacity.
- Shelter scalar updates and facility replacement execute inside the existing service transaction, alongside the audit event.
- Shelter reads used by the update workflow are no-tracking reads to avoid stale tracked values after atomic updates.
- Added SQLite-backed regression tests for admission limits, unavailable shelters, capacity reduction rejection, and capacity reduction to exactly current occupancy.

## Database
No schema changes and no EF migration are required.

## Verification
The environment used to prepare this package does not have the .NET SDK installed, so the build and tests could not be executed here. Run the build and tests locally before treating this phase as verified.
