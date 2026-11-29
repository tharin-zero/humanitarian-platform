# Security Consistency — Phase 1 (Items 1–3)

Implemented on the supplied current backend.

## Included

1. **Central user identity extraction** — API controllers now use `ClaimsPrincipalExtensions.TryGetUserId`, which accepts the API's canonical JWT `sub` claim and rejects unauthenticated or malformed identities.
2. **Active-account enforcement** — JWT bearer validation looks up the account in the database on every authenticated request. Missing or inactive accounts fail authentication. Public registration/login remain available without a token.
3. **Fresh role enforcement** — the role claim from the token is removed and replaced with the current database role during token validation. Role changes therefore take effect for the next request using an existing token.

## Database and migration

No schema changes were made. No EF migration is required.

## Behaviour notes

- Every request authenticated with a bearer token now requires a database lookup. If the database is unavailable, token validation cannot complete; this is intentional fail-closed behaviour.
- Existing JWTs continue to work, but their role is refreshed from SQL Server on each request.
- The API's own tokens use the `sub` claim. Tokens from any external issuer or older custom format without a valid GUID `sub` are rejected.
- This phase does not yet standardize the role-permission matrix or perform resource ownership review; those are Phase 1 items 4–6 and remain intentionally untouched.

## Verification

Run `dotnet build` and `dotnet test` locally. The current test project does not yet include dedicated API-level tests for the bearer event, so manually verify: deactivate a user, reuse their token (expect 401); change an Admin to Citizen, reuse the same token on an Admin endpoint (expect 403).
