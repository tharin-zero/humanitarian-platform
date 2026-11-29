# Frontend foundation

Vanilla JavaScript frontend foundation for the Humanitarian Crisis Management Platform. This folder is designed to be copied into the repository as `Frontend/`.

The goal is to give every module developer the same routing, session, API, permission, component, and page-lifecycle conventions. It is intentionally a functional skeleton, not the final application design.

## 1. Technology

- HTML5 and CSS3
- Vanilla JavaScript (ES modules, ES6+)
- Vite for local development and production bundling
- npm for dependency management
- Fetch API for backend communication

No React, Vue, Angular, Bootstrap, Tailwind, or component framework is used. Vite is the only direct development dependency.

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

Self-registration always creates a `Citizen`. The backend does not expose a current-user/profile endpoint in this snapshot. The frontend therefore uses the authentication response and JWT claims. The JWT claims created by the backend are `sub`, `name`, `email`, and `role`. The backend validates the account against the database on each authenticated request and refreshes the role claim.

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

The root backend README also lists `/api/audit`, `/api/requests/{id}/evidence`, and `/api/integrations`. These are not included as convenience feature methods in this foundation. Inspect their controllers and DTOs before adding wrappers.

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

- There is no backend endpoint in this snapshot to retrieve a fresh current-user profile after login. Current user display data comes from the login/register response and JWT claims.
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
