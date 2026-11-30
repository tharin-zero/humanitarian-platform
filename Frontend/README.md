# Frontend

Vanilla JavaScript frontend for the Humanitarian Crisis Management Platform. It is delivered as the `Frontend/` folder.

The application keeps the shared routing, session, API, permission, and page-lifecycle conventions while providing a responsive, role-aware operational UI. Presentation tokens live in `src/styles/variables.css`; shared shell, navigation, tables, forms, alerts, cards, and feedback patterns live in `src/styles/` and `src/components/`.

## 1. Technology

- HTML5 and CSS3
- Vanilla JavaScript (ES modules, ES6+)
- Vite for local development and production bundling
- npm for dependency management
- Fetch API for backend communication
- Leaflet for the citizen map-based location picker using OpenStreetMap tiles

No React, Vue, Angular, Bootstrap, Tailwind, or component framework is used. Vite is the only build tool; Leaflet is the only runtime UI library.

## 2. Requirements and setup

Install Node.js (LTS recommended) and npm. The supplied backend repository README specifies .NET SDK 11 and SQL Server / SQL Server Express.

From the repository root:

```powershell
cd Frontend
npm install
Copy-Item .env.example .env
```

Edit `.env`:

```dotenv
VITE_API_BASE_URL=http://localhost:5080
VITE_API_TIMEOUT_MS=15000
```

`VITE_API_BASE_URL` is the backend origin, not an API route. Do not add `/api` or a trailing slash.

Start the frontend:

```powershell
npm run dev
```

Open `http://localhost:5173`.

Create a production build:

```powershell
npm run build
```

Preview the build:

```powershell
npm run preview
```

`dist/` is generated output and is not committed.

## 3. Run the backend and frontend together

Follow the repository-level README for SQL Server setup, migrations, and secrets. In a separate terminal, from the repository root:

```powershell
dotnet run --project src/Api --urls http://localhost:5080
```

The backend's supplied `Program.cs` allows these development CORS origins:

- `http://localhost:5173`
- `http://localhost:3000`

Vite is configured to use port 5173 and fails if that port is already occupied. If you change the frontend origin, update the backend CORS policy in coordination with the backend owner. The frontend task does not change backend files.

The backend applies HTTPS redirection. The repository README uses `http://localhost:5080` for local execution. If your local backend redirects to HTTPS, configure `VITE_API_BASE_URL` to the actual HTTPS API origin and ensure its development certificate is trusted by the browser.

Backend OpenAPI / Scalar documentation is enabled in Development at:

- `http://localhost:5080/openapi/v1.json`
- `http://localhost:5080/scalar/v1`

## 4. Backend contract verified for this frontend

The frontend was based on the supplied C# controllers, DTOs, JWT setup, enum, and root README.

### Authentication

- `POST /api/auth/login`, body `{ "email": "...", "password": "..." }`
- `POST /api/auth/register`, body `{ "fullName": "...", "email": "...", "password": "..." }`

Both return `AuthResponseDto`:

```json
{
  "token": "<JWT>",
  "expiresAtUtc": "2026-11-29T12:00:00Z",
  "userId": "00000000-0000-0000-0000-000000000000",
  "fullName": "Example User",
  "role": "Citizen"
}
```

Self-registration always creates a `Citizen`. The authenticated citizen profile is available through `GET/PUT /api/users/me`. JWT claims created by the backend are `sub`, `name`, `email`, and `role`. The backend validates the account against the database on each authenticated request and refreshes the role claim.

Backend roles, verified from `Domain.Enums.UserRole`:

- `Citizen`
- `Volunteer`
- `Coordinator`
- `Admin`

There is no separate `Donor` role in the supplied enum.

### Other implemented endpoint groups

The API modules in `src/api/` map to controller routes verified in the supplied source:

| Module | Confirmed route group | Notes |
|---|---|---|
| `requests.api.js` | `/api/requests` | Create, own requests, details, status, request allocations |
| `crisis.api.js` | `/api/crisisevents` | Controller class is `CrisisEventsController` |
| `ai.api.js` | `/api/requests/{requestId}/ai-review`, `/api/decision-support` | Coordinator/Admin AI review and decision support |
| `resources.api.js` | `/api/resources` | List, CRUD, stock operations, movements |
| `shelters.api.js` | `/api/shelters` | List, CRUD, availability |
| `volunteers.api.js` | `/api/volunteers` | Profile, availability, assignments |
| `donations.api.js` | `/api/donors`, `/api/donation-campaigns`, `/api/donations` | Campaign/donation access rules remain backend-enforced |
| `organisations.api.js` | `/api/organisations` | Includes admin directory and status operations |
| `notifications.api.js` | `/api/notifications` | Own notifications, preferences, phone |
| `reports.api.js` | `/api/reports` | Coordinator/Admin reports |
| `admin-users.api.js` | `/api/admin/users/{id}/role` | Admin-only role changes |

`/api/audit`, `/api/requests/{id}/evidence`, `/api/integrations`, `/api/notifications/preferences`, donations and filtered reports have feature API modules and integrated pages. All calls continue through `apiClient.js`.

The AI urgency classifier in the backend snapshot is rule-based placeholder logic, not an external AI model. A human decision is required for review. Do not describe its recommendations as generated by a production AI service.

## 5. Folder structure and ownership

```text
Frontend/
├── index.html
├── package.json
├── vite.config.js
├── .env.example
├── .gitignore
├── README.md
└── src/
    ├── main.js
    ├── app/
    │   ├── app.js
    │   ├── router.js
    │   ├── routes.js
    │   └── guards.js
    ├── api/
    │   ├── apiClient.js
    │   ├── endpoints.js
    │   └── *.api.js
    ├── services/
    │   ├── auth.service.js
    │   ├── session.service.js
    │   └── permission.service.js
    ├── components/
    │   ├── common/
    │   ├── feedback/
    │   └── layout/
    ├── pages/
    │   ├── public/
    │   ├── citizen/
    │   ├── coordinator/
    │   ├── volunteer/
    │   └── admin/
    ├── styles/
    └── utils/
```

Responsibilities:

- `main.js`: global CSS import, startup, application-level error reporting.
- `app/`: route definitions, route lifecycle, navigation and guards.
- `api/`: backend endpoint paths and feature-specific API functions. All HTTP calls go through `apiClient.js`.
- `services/`: authentication/session state and reusable permission checks.
- `components/`: reusable structural UI pieces.
- `pages/`: route-level modules, grouped by audience.
- `utils/`: shared formatting, validation, constants, and safe DOM helpers.
- `styles/`: minimal shared CSS only. Feature-specific styling can be added in a module-owned stylesheet and imported by its page module if needed.

### Shared core infrastructure

Coordinate changes to these files before editing them:

- `src/main.js`
- `src/app/app.js`
- `src/app/router.js`
- `src/app/routes.js`
- `src/app/guards.js`
- `src/api/apiClient.js`
- `src/api/endpoints.js`
- `src/services/auth.service.js`
- `src/services/session.service.js`
- `src/services/permission.service.js`

Shared components and utilities should also be discussed before making breaking changes. Feature page modules and feature API modules are normally owned by the relevant module developer.

## 6. Routing

The router uses the URL hash. It changes views without a full page reload:

```text
#/login
#/register
#/citizen/dashboard
#/citizen/requests
#/coordinator/dashboard
#/coordinator/crises
#/coordinator/requests
#/coordinator/ai-review
#/volunteer/dashboard
#/volunteer/assignments
#/admin/dashboard
#/admin/users
```

The route table is `src/app/routes.js`. Each route provides a `path`, a lazy `module` import, and optionally `public` or `roles`. `/` redirects to the signed-in user's role dashboard. Unknown routes resolve to `/not-found`.

### Add a page

Create a page file in the appropriate role folder. Follow this lifecycle contract:

```javascript
export function render() {
  return `
    <section>
      <h1>My module</h1>
      <div id="module-content"></div>
    </section>
  `;
}

export async function init() {
  // Fetch initial data and attach event listeners.
}

export function destroy() {
  // Remove manually registered listeners, abort requests,
  // clear subscriptions, and release other page-owned resources.
}
```

`render()` returns HTML synchronously. `init()` may be asynchronous and runs after the page has been inserted into the document. `destroy()` runs when the router leaves the active page. Keep event listeners and state owned by the page, and clean them up in `destroy()`.

For an initial placeholder, reuse `createPlaceholderPage`:

```javascript
import { createPlaceholderPage } from "../pageFactory.js";

const page = createPlaceholderPage("My module", "Short module description.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
```

### Register the route

Add a route to `src/app/routes.js`:

```javascript
{
  path: "/coordinator/my-module",
  roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN],
  module: () => import("../pages/coordinator/my-module.js")
}
```

Import the role constants from `../utils/constants.js` at the top of `routes.js`. Do not put role checks inside the page to replace route guards. Pages may still hide or disable individual actions for usability, but the backend must enforce access.

The router checks guards before importing the page. On a failed authentication check it redirects to `/login`. On a role mismatch it redirects to `/forbidden`. The router calls `destroy()` on the previous page and then calls the next page's `render()` and `init()`.

## 7. Authentication and session handling

`auth.service.js` calls the verified login and registration endpoints. On success, it passes the response to `session.service.js`, which validates the expected response fields and stores the session.

The session contains the backend's token, expiry, and basic user fields. `getUser()` also decodes the JWT payload for `sub`, `name`, `email`, and `role`. The frontend does not treat decoded claims as trusted authorization proof. The backend remains authoritative.

### Storage security

This foundation uses `sessionStorage` because the supplied backend returns a bearer token in JSON and does not implement an HttpOnly-cookie authentication flow or token refresh endpoint.

- `sessionStorage` is scoped to the browser tab and is cleared when that tab's session ends.
- JavaScript can read it. A successful XSS attack can steal the token.
- It is not equivalent to an HttpOnly, Secure, SameSite cookie.
- Do not store passwords or other secrets in browser storage.
- The backend JWT expires after the configured lifetime (the supplied appsettings default is eight hours). The frontend checks `expiresAtUtc` before returning the session.
- There is no refresh-token endpoint in the supplied backend. When a token expires or the backend returns 401, the frontend clears the session and redirects to login.

A future move to HttpOnly cookies requires coordinated backend changes, including cookie issuance, CORS credentials, CSRF protection, and logout handling.

## 8. Role-based access and permissions

Use the centralized permission service:

```javascript
import {
  hasRole,
  hasAnyRole,
  isAuthenticated,
  getCurrentRole
} from "../services/permission.service.js";

if (hasRole("Coordinator")) {
  // Show coordinator-only controls.
}
```

The route table accepts `roles` arrays. Current route groups use the backend's exact role names. Coordinator pages allow both `Coordinator` and `Admin` in the frontend route table. Admin user management is restricted to `Admin`.

These checks are only for navigation and user experience. They do not secure API operations. Every protected endpoint must continue to enforce authorization in ASP.NET Core.

## 9. Central API client

Feature developers must use `apiClient` instead of writing `fetch()` calls in page files:

```javascript
import { apiClient } from "../api/apiClient.js";

const requests = await apiClient.get("/api/requests/mine");
const created = await apiClient.post("/api/requests", requestDto);
```

Available methods:

```javascript
apiClient.get(path, options)
apiClient.post(path, body, options)
apiClient.put(path, body, options)
apiClient.patch(path, body, options)
apiClient.delete(path, options)
```

The client:

- Reads its base URL from `VITE_API_BASE_URL`.
- Adds `Authorization: Bearer <token>` when a session exists.
- Serializes ordinary request bodies as JSON.
- Supports `FormData` without forcing a JSON content type.
- Parses JSON and text responses.
- Handles empty responses such as HTTP 204.
- Applies a default timeout controlled by `VITE_API_TIMEOUT_MS`.
- Throws `ApiError` with `status`, `data`, and `url` fields.
- Clears the session and emits `auth:unauthorized` after HTTP 401.
- Provides a specific permission message for HTTP 403.

Example page-level handling:

```javascript
import { requestsApi } from "../api/requests.api.js";
import { showToast } from "../components/feedback/toast.js";

export async function init() {
  try {
    const rows = await requestsApi.getMyRequests();
    // Render rows into this page.
  } catch (error) {
    showToast(error.message, "error");
  }
}
```

Do not catch and silently discard errors. Show a useful message and log unexpected technical details where appropriate. Do not put access tokens in URLs or logs.

## 10. Feature-specific API modules

Each module in `src/api/` contains endpoint calls for one backend area. Keep endpoint strings in `endpoints.js` where they are shared or reused. Keep request DTO construction in the feature workflow, not inside the generic API client.

Example of the existing convention:

```javascript
// src/api/requests.api.js
export const requestsApi = {
  getMyRequests() {
    return apiClient.get("/api/requests/mine");
  }
};
```

Only add methods after verifying the controller route, HTTP method, request DTO, response DTO, and authorization requirements in the backend source or OpenAPI document. If the backend operation does not exist yet, document it as pending instead of adding a guessed URL.

## 11. Shared components

Available structural components:

- Layout: `navbar`, `sidebar`, `footer`, `pageLayout`
- Common: `button`, `modal`, `table`, `formField`, `alert`, `loader`
- Feedback: `toast`, `errorMessage`

Examples:

```javascript
import { button } from "../components/common/button.js";
import { loader } from "../components/common/loader.js";
import { showToast } from "../components/feedback/toast.js";

const html = `${loader("Loading requests…")}${button({ label: "Refresh" })}`;
showToast("Saved successfully.", "success");
```

Components are deliberately small. Extend them only when the behavior is reusable across modules. Avoid adding module-specific business logic to shared components.

## 12. Naming and coding conventions

- Use ES modules and explicit `.js` extensions in relative imports.
- Use `camelCase` for variables and functions.
- Use `PascalCase` for classes and error types.
- Use `UPPER_SNAKE_CASE` for constant values where appropriate.
- Name page files by feature, for example `requests.js`.
- Name API modules `<feature>.api.js`.
- Name exported API objects `<feature>Api`.
- Keep one route page responsible for its own DOM event listeners and cleanup.
- Use `async` / `await` for asynchronous work.
- Keep endpoint paths and API calls out of page components.
- Use `escapeHtml()` when inserting untrusted strings into HTML templates. Prefer `textContent` when setting plain text.
- Do not trust values from the browser for authorization or validation.

## 13. Error handling

- API failures reject with `ApiError`.
- HTTP 400 validation errors may contain ASP.NET `ValidationProblemDetails` with an `errors` object.
- HTTP 401 clears the local session and redirects to login.
- HTTP 403 means the signed-in user is not allowed to perform that operation. The session is retained.
- HTTP 404 means the requested record or route was not found.
- HTTP 409 commonly indicates a workflow or state conflict.
- Network and timeout failures receive a readable message.
- Handle expected errors near the user action. Let truly unexpected errors reach the global error handlers rather than hiding them.

## 14. Team Git and integration workflow

Recommended workflow:

1. Keep `main` as the shared integration branch.
2. Each member creates a feature branch, for example `feature/citizen-requests` or `feature/volunteer-assignments`.
3. Each member owns their page files and feature API module.
4. Coordinate changes to shared core infrastructure before editing it.
5. Pull the latest `main` into the feature branch regularly.
6. Run `npm run build` before opening a pull request.
7. Open a pull request with a short description, changed routes/endpoints, screenshots only when relevant, and test notes.
8. Review and merge the pull request into `main`.
9. Resolve conflicts in shared files with the person responsible for frontend integration.

Do not create duplicate API clients, auth services, router implementations, or shared components inside feature folders.

## 15. Backend items to confirm before module implementation

The frontend source confirms the endpoint routes and authentication response listed above. The following are project coordination items, not assumed features:

- Citizen profile reads and updates use the authenticated `GET/PUT /api/users/me` endpoint.
- There is no refresh-token endpoint. Expired sessions require login again.
- The exact DTO fields for each operation must be checked in `src/Application/DTOs/` before a form is built. For example, `CreateAssistanceRequestDto` uses `Title`, `Description`, `AidNeeded`, `PeopleAffected`, `Latitude`, `Longitude`, and `CrisisEventID`.
- Some feature areas have complex owner and role rules inside services. Review the corresponding controller and service before enabling controls.
- The frontend route list is an initial role-based navigation contract. Confirm the final module navigation with the team.
- The backend README notes that file upload, external AI/map integrations, and some notification delivery details have implementation boundaries. Do not assume a frontend page makes those capabilities available.

## 16. Verification

The frontend foundation is designed to be verified with:

```powershell
npm install
npm test
npm run build
npm run dev
```

The `tests/` folder uses Node's built-in test runner to check session/logout behavior, role guards, route rendering and unknown routes, API token attachment, JSON and 204 parsing, 401 handling, and timeout handling. These tests use controlled browser/API stubs. They are not a live backend integration test.

Use the browser to check login/register page loading, hash navigation, unknown routes, redirects for unauthenticated users, role-restricted routes after signing in with test accounts, and logout. API integration requires a running backend, SQL Server, a migrated database, and valid local configuration.

A production build verifies module resolution and bundling. It does not prove that a live backend, database, JWT, CORS policy, or every business workflow is functioning.

## 17. Phase 2: Authentication and Citizen Portal

Phase 2 extends the Phase 1 authentication and routing foundation with citizen-facing account, assistance-request, and notification workflows. The frontend and backend changes are on the `phase-2-auth-citizen-portal` branch.

### Authentication and access

- Citizen registration calls `POST /api/auth/register`. The backend always assigns the Citizen role during public self-registration.
- Login calls `POST /api/auth/login`. The returned JWT, user ID, name, role, and expiry are stored in the existing tab-scoped session.
- Expired sessions are cleared, bearer tokens are attached by the shared API client, and 401 responses clear the session and redirect to login.
- Logout clears the session. Authenticated users are redirected away from guest-only login and registration pages.
- Citizen routes are role-protected. Request ownership is also enforced by the backend on `GET /api/requests/{id}`.

### Citizen portal routes

- `/citizen/dashboard`: request and notification totals, status counts, recent requests, and quick links.
- `/citizen/requests`: the signed-in citizen's own request history.
- `/citizen/requests/new`: request form with active crisis selection, aid category, people affected, and required location coordinates.
- `/citizen/requests/:id`: dedicated request detail page. The backend verifies that a citizen owns the requested record.
- `/citizen/notifications`: notification history, email/SMS preference updates, and phone-number management.
- `/citizen/profile`: editable full name and email, account role, phone number, and account creation date.

### Backend contracts and boundaries

- Request submission uses `POST /api/requests` and the backend's `CreateAssistanceRequestDto` fields: title, description, aidNeeded, peopleAffected, latitude, longitude, and crisisEventID.
- The crisis selector uses authenticated `GET /api/crisisevents` and only offers active crises.
- Request history and details use `GET /api/requests/mine` and `GET /api/requests/{id}`.
- Notification history uses `GET /api/notifications/mine`. Preferences use `GET/PUT /api/notifications/preferences`. Phone updates use `PUT /api/notifications/phone`.
- The notification phone-number validator was corrected to accept valid international E.164 values such as `+94771234567`.
- Citizen profile retrieval and editing use the authenticated `GET/PUT /api/users/me` endpoints. The API validates the name and email and rejects duplicate email addresses.
- The notification preferences response exposes whether a phone number exists, not the saved number itself. The profile endpoint returns the saved phone number to the authenticated account owner.
- Request attachments, request editing/cancellation, notification read-state mutation, password reset, and refresh tokens are not supported by the current backend endpoints and are not simulated in the frontend.
- Citizen pages do not call the allocations endpoint because it is restricted to Coordinator/Admin.

### Verification

From `Frontend/` run:

```powershell
npm ci
npm test
npm run build
```

The frontend test suite covers session handling, role guards, route contracts, dynamic request-detail routing, request DTO forwarding, notification API routes and payloads, API errors, 401 handling, and timeouts. The GitHub Actions workflow also runs backend tests, frontend tests/build, backend build, database migrations, and API smoke checks as configured by the repository workflow.

A successful CI run validates the configured automated checks. A live browser walkthrough against a separately running backend still requires valid local API configuration and test accounts.

## 18. Phase 3: Emergency Coordination and AI Decision Support

Phase 3 extends the existing router, session, permission service, API client, and page lifecycle. It does not add a second authentication system or a new frontend framework. The module remains Vanilla JavaScript and uses the existing `apiClient` for every backend request.

### Coordinator routes

All routes below are guarded for `Coordinator` and `Admin` roles in `src/app/routes.js`. The backend independently enforces the same or stricter authorization rules.

- `#/coordinator/dashboard`: live request totals, pending count, active crisis count, status distribution, recent crisis events, and recent AI review decisions where audit records exist.
- `#/coordinator/crises`: crisis event list. Coordinators have read access. Admins also see the create form.
- `#/coordinator/crises/:id`: crisis event details. Only Admins see edit and activation controls because the backend service restricts those operations to Admin.
- `#/coordinator/requests`: request-ID lookup.
- `#/coordinator/requests/:id`: request details, supported status transitions, duplicate detection link, AI review link, and resource matching suggestions.
- `#/coordinator/ai-review/:requestId`: latest urgency recommendation, trigger/retry assessment, and human decision workflow.
- `#/coordinator/duplicates/:requestId`: possible duplicate matches and links to matching request details.
- `#/coordinator/audit`: paginated audit history with action and entity-type filters.

The existing Phase 1 and Phase 2 routes and pages remain in place. Existing later-phase placeholder pages are not expanded by this task.

### API modules and integrated endpoints

- `crisis.api.js`: `GET /api/crisisevents`, `GET /api/crisisevents/{id}`, `POST /api/crisisevents`, `PUT /api/crisisevents/{id}`, and `PATCH /api/crisisevents/{id}/activation`.
- `requests.api.js`: `GET /api/requests/{id}` and `PATCH /api/requests/{id}/status` for coordinator review. The citizen-owned `/mine` route remains unchanged.
- `ai.api.js`: `POST/GET /api/requests/{requestId}/ai-review`, `POST /api/requests/{requestId}/ai-review/decision`, `GET /api/decision-support/requests/{requestId}/duplicates`, and `GET /api/decision-support/requests/{requestId}/resource-matches?quantity=...`.
- `audit.api.js`: `GET /api/audit` with page, pageSize, action, entityType, and performedByUserId query support.
- `reports.api.js`: `GET /api/reports/overview` and `GET /api/reports/requests` for dashboard totals and status distribution.

### Request management limitation

Coordinator request listing now uses the staff-only `GET /api/requests` endpoint with status, urgency, crisis, aid-type, page and pageSize filters. `GET /api/requests/mine` remains citizen-owned and is not used for staff queues. The AI review queue reuses the same request-list component for Submitted and UnderReview requests.

The request detail page only offers the state transitions defined by the backend entity: Submitted → UnderReview → Approved/Rejected → InProgress → Completed. The backend remains the authority and can reject invalid transitions.

### Crisis event authorization limitation

`CrisisEventsController` is authenticated, but `CrisisEventService` checks the actor role internally. Viewing crisis events is available to Coordinator and Admin. Creating, updating, activating, and deactivating crisis events are Admin-only. The coordinator UI is read-only for these operations. Admins can use the same coordinator crisis pages for the supported management actions. No backend permissions are widened.

### AI review and human decision

The backend's `RuleBasedUrgencyClassifier` is a placeholder, not a production AI or machine-learning model. It classifies urgency from `PeopleAffected` using these thresholds: fewer than 5 = Low, 5–19 = Medium, 20–99 = High, and 100 or more = Critical. It returns a fixed confidence of 0.5 and a rationale describing the rule. The frontend displays the returned fields without manufacturing additional scores or explanations.

The supported human decisions are `Approved`, `Overridden`, and `Rejected`. Approval adopts the suggested urgency. An override requires a final urgency and a non-empty reason. Rejection does not apply a final urgency. A pending recommendation can only be reviewed once. The frontend confirms the action and displays the backend result. The human coordinator remains responsible for the decision.

### Duplicate and resource matching boundaries

Duplicate detection returns possible matches with similarity and distance information and indicates that human confirmation is required. The frontend links to matching request details but does not reject, close, merge, or delete requests. Resource matching displays backend suggestions only. The backend explicitly reports that allocation is not automatic. Inventory editing, stock adjustments, dispatches, shelter allocation, volunteer assignment, and other later-phase workflows are not implemented here.

### Audit history

`GET /api/audit` is authorized by the backend's `CoordinatorOrAdmin` policy, so the page is available to both roles. It displays the actual audit event action, entity, entity ID, actor ID, details, and timestamp with server-side pagination and filters.

### Testing the coordinator workflow

1. Start SQL Server and the backend using the root README instructions.
2. Sign in with an existing active `Coordinator` or `Admin` account. Public registration creates Citizens only, so it cannot create a coordinator account.
3. Open the coordinator dashboard and verify the live request/crisis summaries.
4. Open a known request by its GUID from `#/coordinator/requests`.
5. Inspect its details and perform only a valid next status transition.
6. Open AI urgency review, trigger an assessment, and record one supported human decision.
7. Check duplicate matches and resource suggestions. Confirm these remain advisory.
8. Open crisis events. Use an Admin account to test create, edit, and activation. A Coordinator account should be read-only.
9. Open audit history and verify that recorded AI review actions appear.

Run automated frontend checks from `Frontend/`:

```powershell
npm ci
npm test
npm run build
```

Build and unit-test verification do not replace a live integration walkthrough. The actual request lookup, crisis authorization, AI workflow, duplicate detection, resource matching, and audit calls require a running backend, database, and valid role-specific accounts.

Additional backend response limitations:

- `AssistanceRequestResponseDto` intentionally omits the requesting citizen's user ID and personal/contact details. The coordinator detail view therefore shows only fields actually returned by that DTO.
- The AI review controller exposes only the latest recommendation for a request. There is no recommendation-history collection endpoint, so the frontend does not claim to show a full AI review timeline. Audit events can show recorded decisions where available.
- The request-status service sends citizen notifications, but the request response does not include a recent activity feed. The dashboard does not invent one.

## 19. Phase 4: Resource, Shelter and Volunteer Management

Phase 4 extends the existing Vanilla JavaScript application. All requests continue through `src/api/apiClient.js`; no new authentication, framework, or HTTP client has been introduced. The Phase 4 API wrappers are `resources.api.js`, `shelters.api.js`, `volunteers.api.js`, and `allocations.api.js`.

### Routes

| Route | Access | Purpose |
|---|---|---|
| `#/coordinator/resources` | Coordinator, Admin | Resource inventory and create resource |
| `#/coordinator/resources/:id` | Coordinator, Admin | Resource detail, edit, stock operations and movement history |
| `#/coordinator/shelters` | Coordinator, Admin | Shelter list and create |
| `#/coordinator/shelters/:id` | Coordinator, Admin | Shelter detail, edit and availability |
| `#/coordinator/volunteers` | Coordinator, Admin | Volunteer directory |
| `#/coordinator/volunteers/:id` | Coordinator, Admin | Volunteer detail and assignment offer |
| `#/coordinator/assignments` | Coordinator, Admin | Assignment progress and verification |
| `#/volunteer/dashboard` | Volunteer | Profile summary and assignment count |
| `#/volunteer/profile` | Volunteer | Create or update own profile and skills |
| `#/volunteer/availability` | Volunteer | Add and remove own availability windows |
| `#/volunteer/assignments` | Volunteer | View, accept, reject, start and complete own assignments |

The navbar exposes the relevant links by the signed-in backend role. Route guards are a usability layer only. The ASP.NET authorization policies and service-level ownership checks remain authoritative.

### Resource operations

`resources.api.js` calls the verified `ResourcesController` routes:

- `GET /api/resources` and `GET /api/resources/{id}`
- `POST /api/resources` and `PUT /api/resources/{id}`
- `DELETE /api/resources/{id}` (Admin only at the backend)
- `POST /api/resources/{id}/adjustments`
- `POST /api/resources/{id}/replenishments`
- `POST /api/resources/{id}/dispatches`
- `GET /api/resources/{id}/movements`

Resource list and detail fields are taken from `ResourceResponseDto`. Create/update payloads use `CreateResourceDto` / `UpdateResourceDto`. Stock adjustment and replenishment use `{ quantity, reason }`. The current backend implementation treats both operations as positive stock additions. Dispatch uses `{ quantity, reason, assistanceRequestId? }` and relies on the backend's conditional stock decrement. The UI never edits available stock directly.

Movement history uses `ResourceMovement` fields including `type`, `quantity`, `reason`, `assistanceRequestId`, and `occurredAt`. Resource movement history is Coordinator/Admin-only. The backend has no separate resource status field, so the UI shows the returned `isLowStock` indicator rather than inventing a status.

### Shelter operations

`shelters.api.js` calls:

- `GET /api/shelters`, `GET /api/shelters/{id}`
- `POST /api/shelters`, `PUT /api/shelters/{id}`
- `DELETE /api/shelters/{id}` (Admin only at the backend)
- `PATCH /api/shelters/{id}/availability` with `{ availability }`

The UI displays `Capacity`, `CurrentOccupancy`, `AvailableSpaces`, `Availability`, address, coordinates, accessibility and facilities only when returned by `ShelterResponseDto`. The list requests unavailable shelters for staff, which the controller permits only for Coordinator/Admin roles.

### Request allocations

`allocations.api.js` calls `GET /api/requests/{requestId}/allocations`, `POST /api/requests/{requestId}/allocations/resource`, and `POST /api/requests/{requestId}/allocations/shelter`. Both POST operations accept either no body for automatic selection or `{ resourceId, quantity }` / `{ shelterId, quantity }` for manual allocation. Allocation is permitted only when the assistance request is `Approved` or `InProgress`, and the backend prevents a second resource or shelter allocation of the same type for a request. Capacity/stock conflicts are rendered as HTTP 409 alerts with the backend message. The UI displays live remaining hints and the allocation records returned by `AllocationResponseDto`.

The backend currently uses `PeopleAffected` as the resource allocation quantity. The resource category is derived from the request's `AidNeeded`. Confirm that the unit semantics are suitable with the project team before production use. Resource allocation and shelter allocation still carry the database concurrency / transaction-hardening limitation documented in the root backend README. The frontend does not attempt to compensate for or bypass that limitation.

### Volunteer profiles and availability

`volunteers.api.js` calls:

- `POST/GET/PUT /api/volunteers/me/profile`
- `GET /api/volunteers` (staff-only through the service)
- `PATCH /api/volunteers/{id}/status` (Admin-only)
- `POST /api/volunteers/me/availability`
- `DELETE /api/volunteers/me/availability/{id}`

Profile fields are taken from `CreateVolunteerProfileDto`, `VolunteerProfileDto`, and `VolunteerSkillDto`. The profile starts in `Pending` status. Only an Active volunteer profile can add/remove availability or perform volunteer assignment self-service actions, so an Admin must activate a profile before those workflows become available. Availability windows must have an end later than the start, cannot be in the past, and cannot overlap an existing window. Browser `datetime-local` values are converted to ISO UTC timestamps before submission.

Volunteer list data includes private contact details in the backend DTO. The UI requests it only from the staff-only directory route and keeps volunteer self-service scoped to `/me` endpoints. Do not expose the staff directory to citizens or other roles.

### Volunteer assignments

The assignment API calls:

- `GET /api/volunteers/assignments` (volunteers receive their own assignments; Coordinator/Admin can query the staff list)
- `POST /api/volunteers/{volunteerId}/assignments` (Coordinator/Admin)
- `POST /api/volunteers/assignments/{id}/accept`
- `POST /api/volunteers/assignments/{id}/reject`
- `POST /api/volunteers/assignments/{id}/start`
- `POST /api/volunteers/assignments/{id}/complete` with `{ completionNotes? }`
- `POST /api/volunteers/assignments/{id}/verify` (Coordinator/Admin)

The backend status values are `Offered`, `Accepted`, `Rejected`, `InProgress`, `Completed`, `Verified`, and `Cancelled`. The UI exposes only transitions supported by the service. Assignments require an Active volunteer, an active crisis event, a valid time window, no conflicting assignment, and an availability window covering the complete assignment. Volunteers can only respond to their own assignments. Coordinators/Admins can verify completed assignments. Volunteer status changes are Admin-only, even though Coordinators can view volunteer records and create assignments.

### Backend limitations and boundaries

- There is no dedicated `GET /api/volunteers/{id}` route. The staff detail view selects the profile from the staff-only volunteer listing response.
- Manual resource/shelter selection and explicit quantity are available. Bodyless POSTs still perform automatic matching with the request's aid category and people-affected count.
- Resource adjustments and replenishments are positive quantity operations in the current service implementation. They do not support decrementing stock through a negative adjustment. Use dispatch for a stock decrease.
- Dispatch can optionally associate a movement with an assistance request, but it is not the same as creating a formal request allocation.
- The backend README flags database concurrency and transaction hardening for request allocations. The frontend does not update inventory or shelter occupancy locally.
- No live backend integration tests were run as part of this frontend implementation. Backend authorization, validation and transaction behavior must also be verified in the integrated environment.

### Testing Phase 4

From `Frontend/`:

```powershell
npm ci
npm test
npm run dev
npm run build
```

Test with backend accounts for each role. Registering through the public endpoint creates a Citizen only. A Volunteer account/profile, Coordinator and Admin must be provisioned according to the backend's controlled account setup. Exercise the resource CRUD and stock routes, shelter CRUD and availability routes, profile/availability endpoints, each assignment transition, and request allocation endpoints using real backend records. Verify Admin-only volunteer status and deletion operations with an Admin account. Do not use mock inventory or allocation records as evidence of backend integration.

**Verification note for this Phase 4 handoff:** the Node test suite and JavaScript syntax checks were executed successfully in the implementation environment. `npm ci` did not complete before the environment's command timeout, so `vite` was not installed and `npm run build` could not be completed here. No running ASP.NET API/database was available, so live endpoint and role-by-role workflow tests remain integration tasks for the team.

## 20. Integrated coordinator and citizen demo workflows

The integrated UI now includes:

- `#/coordinator/requests`: filterable and paginated request queue with open-by-ID fallback.
- `#/coordinator/requests/:id`: status transitions, manual/auto shelter and resource allocation, evidence download, audit link and decision-support links.
- `#/coordinator/ai-review`: Submitted/UnderReview review queue plus the existing assessment/decision page.
- `#/coordinator/donations`: campaigns, donors, donations and allocation with backend campaign totals.
- `#/coordinator/reports` and `#/coordinator/audit`: request report filters, audit date filters and actor labels.
- `#/citizen/requests/:id`: evidence upload/download on the citizen's own request.
- `#/citizen/notifications`: email, SMS and in-app request-status preference controls.

See `../DEMO.md` for seeded accounts and the A–F walkthrough.
