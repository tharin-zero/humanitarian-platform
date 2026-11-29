# Security Consistency — Phase 1 (Items 4–6)

This package builds on the supplied Phase 1 items 1–3 source.

## Item 4 — Centralized role-permission matrix

Added `Api.Security.SecurityPolicies` and registered three named policies:
- `Authenticated`: any authenticated account.
- `CoordinatorOrAdmin`: Coordinator or Admin.
- `AdminOnly`: Admin only.

Replaced duplicated role-string attributes across controllers with these named policies. The role matrix preserves the existing endpoint permissions; it does not silently grant new access.

## Item 5 — Sensitive operation and ownership review

Reviewed and retained the existing ownership/role enforcement for:
- Assistance request details: requester or Coordinator/Admin.
- Evidence upload/list/download: request owner or Coordinator/Admin.
- Volunteer self-service: profile/assignment scope is tied to the authenticated volunteer; staff assignment actions require staff roles.
- Donations: citizen donation queries are scoped to the donor associated with that citizen; staff-only campaign/status/allocation operations remain restricted.
- Organisation operations: owner and Admin checks remain in the organisation service.
- Audit, reports, admin user management and external integration endpoints: named role policies now centralize their existing role requirements.

No business ownership rules were intentionally broadened. This is a source-level review; runtime/API authorization tests for every ownership branch remain a follow-up if any manual test reveals a gap.

## Item 6 — Security regression tests

Added `SecurityPolicyTests` covering the central policy definitions:
- CoordinatorOrAdmin contains exactly Coordinator and Admin.
- AdminOnly contains exactly Admin.
- Authenticated requires an authenticated principal.

The existing bearer validation from items 1–3 remains responsible for rejecting inactive/missing users and refreshing the role claim from SQL Server on every authenticated request.

## Important verification

Run from the solution directory:

```powershell
dotnet build
dotnet test
```

The test project now references the API project so it can test the actual policy definitions. Restore may take longer the first time.

No database schema changes were made. No EF migration is required.

## Scope boundaries

This phase does not change endpoint business workflows, DTO contracts, database schema, or Git history. It preserves existing role assignments and endpoint-level permissions. If you want a different permission matrix (for example, Donor or Volunteer access to additional operations), that should be an explicit product decision rather than an incidental security refactor.
