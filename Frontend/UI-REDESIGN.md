# UI/UX redesign notes

## Design system
The frontend remains HTML5, CSS3, Vanilla JavaScript and Vite. The redesign introduces a navy operations sidebar, a collapsible desktop navigation rail, mobile horizontal navigation, a clean top bar, responsive content canvas, teal action accents, amber warning states and restrained red critical states. Shared CSS tokens and existing component class names keep styling consistent across the current module pages. Focus states, skip-to-content navigation and reduced-motion support are included.

## Existing access model
The verified roles are Citizen, Volunteer, Coordinator and Admin. Coordinator and Admin share the coordinator workspace routes. The backend reports controller and decision-support controller require the CoordinatorOrAdmin policy. Citizen profile endpoints are restricted to Citizen. Admin role changes require AdminOnly. Authentication remains the existing POST /api/auth/login and POST /api/auth/register flow with the existing JWT session storage, route guards and API client.

## Modules updated
- Shared application shell: role-aware navigation, active route state, collapsible desktop sidebar, responsive mobile navigation, user identity, sign-out link and skip-to-content link.
- Shared visual system: centralized design tokens, responsive layouts, forms, tables, cards, status indicators, loading/error/empty states, focus states and reduced-motion support.
- Citizen and Coordinator existing modules retain their API-backed workflows and use the shared design system.
- Volunteer dashboard now presents real profile details, assignment totals, offers awaiting response, active assignments and links to existing volunteer workflows.
- Admin dashboard now reads the real GET /api/reports/overview response and displays operational indicators.
- Admin role management uses the existing PATCH /api/admin/users/{id}/role endpoint. The backend has no user-list endpoint, so an administrator must supply a known user GUID. The backend prevents self-role changes and blocks assigning Admin through this endpoint.
- Coordinator reports use the existing overview, request, resource and volunteer report endpoints. Request report date filters are sent as fromUtc and toUtc query parameters.
- Coordinator Decision Support uses the existing 7–90 day demand forecast and 24-hour suspicious activity scan endpoints. The forecast is a historical average estimate. Scan flags are indicators for human review, not fraud verdicts.

## Remaining limitations
The repository still contains placeholder pages and missing frontend routes for some backend-backed modules, including donations, campaigns and organisations. The admin user directory cannot be shown because the backend exposes role changes by user ID but no user-list endpoint. The Coordinator request workspace remains an ID lookup because the backend does not expose a coordinator-wide request collection endpoint. These gaps are not simulated or represented as complete functionality. The backend, database schema, API contracts, dependencies, Vite configuration and GitHub workflows were not changed.

## Verification
Changes are committed on the dedicated branch uiux/operations-platform-redesign and proposed in PR #1. This repository-edit environment does not provide a local Node/Vite runtime, browser or running ASP.NET Core/SQL Server process. Therefore npm tests, production build, browser console inspection, responsive device testing and live API workflows were not run here. Run npm ci, npm test and npm run build from Frontend, then verify against the configured backend and role-specific test accounts.
