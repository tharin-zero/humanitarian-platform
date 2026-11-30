# Demo walkthrough

This guide walks through the integrated scenarios against a local SQL Server database. It is for development and demonstration only.

## Setup

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

Apply `scripts/dev_test_data.sql` in SSMS or VS Code after migrations. Then start the API and frontend:

```powershell
dotnet run --project src/Api --urls http://localhost:5080
cd Frontend
npm install
npm run dev
```

Open `http://localhost:5173`.

Seeded accounts all use password `Demo123!`:

| Account | Role |
|---|---|
| `citizen@test.local` | Citizen |
| `citizen2.test@test.local` | Citizen |
| `coordinator.test@test.local` | Coordinator |
| `admin.test@test.local` | Admin |
| `volunteer.test@test.local` | Volunteer |

The seeded crisis is `Southern Province Floods`. The seeded request IDs used below are:

| Request | Status | Owner |
|---|---|---|
| `66666666-6666-6666-6666-666666666661` | Submitted | `citizen@test.local` |
| `66666666-6666-6666-6666-666666666662` | UnderReview | `citizen2.test@test.local` |
| `66666666-6666-6666-6666-666666666663` | Approved | `citizen@test.local` |

The AI urgency classifier is rule-based placeholder logic, not an external AI service.

## Scenario A — Citizen submits a request with evidence

1. Sign in as `citizen@test.local`.
2. Open **New request**, choose the active crisis, aid type, number affected and location, then submit.
3. On the request details page, upload a PDF, JPG or PNG up to 10 MB and download it back.
4. Open **Notifications** and confirm the status notification preference is on.
5. Sign in as `coordinator.test@test.local`, open **Review incoming requests**, filter by status/urgency/aid and open the new request.
6. On the coordinator request detail page, download the citizen's evidence and inspect the audit link.

## Scenario B — Manual shelter allocation and capacity conflict

1. Sign in as `coordinator.test@test.local` and open request `66666666-6666-6666-6666-666666666663`.
2. In **Allocation tools**, select `Test Shelter North`, set a quantity and allocate. The remaining-spaces hint updates before submission.
3. To demonstrate HTTP 409, first run this once in SQL:

   ```sql
   UPDATE Shelters SET CurrentOccupancy = 48 WHERE Name = N'Test Shelter North';
   ```

4. Reload the request, select `Test Shelter North`, enter `5` and allocate. The UI shows `Only 2 spaces remain at Test Shelter North (requested 5).` The occupancy remains 48.
5. Use **Auto-pick shelter** on another approved request to confirm bodyless allocation still works.

## Scenario C — Manual resource allocation and stock conflict

1. Open request `66666666-6666-6666-6666-666666666663` as the coordinator.
2. Select a resource matching the request aid type and allocate a quantity. The remaining-stock hint updates before submission.
3. To demonstrate HTTP 409, first run this once in SQL:

   ```sql
   UPDATE Resources SET QuantityAvailable = 3 WHERE Name = N'Test Food Store';
   ```

4. Reload the request, select `Test Food Store`, enter `5` and allocate. The UI shows `Only 3 units of Test Food Store remain (requested 5).` The stock remains 3.
5. Selecting a resource whose category differs from the request aid shows a validation message before allocation.

## Scenario D — Donations and campaign totals

1. Open **Donations** as the coordinator.
2. Check the seeded `Southern Flood Relief` campaign: received, pledged, allocated and progress are shown from the backend.
3. Create a donor, record a monetary or material donation, then mark it received.
4. Allocate part of the received donation to a crisis or shelter. The allocation appears in the row and campaign totals update.
5. Verify an over-allocation is rejected with `Allocation exceeds the remaining donation amount.` or `Allocation exceeds the remaining donated quantity.`

## Scenario E — Notification status preference

1. Sign in as `citizen@test.local` and open **Notifications**.
2. Clear **In-app request status notifications** and save. Email and SMS toggles remain independent.
3. Sign in as the coordinator and change the status of a request owned by `citizen@test.local`, for example Submitted → UnderReview.
4. Verify the outbox message is processed without an inbox notification, email or SMS. Audit shows `NotificationSuppressed` with `Skipped: user preference`.
5. Re-enable the preference and repeat the status change; the inbox notification returns.

## Scenario F — Audit, reports and AI review queue

1. Open **Audit history** as the coordinator. Request events show the actor's name and role, not just the GUID. Filter by `AssistanceRequest`, action, actor and date range.
2. Open **Operational reports**. Filter the request distribution by status, urgency, aid type and local date range; the values come from `/api/reports/requests`.
3. Open **AI review queue**. Submitted and UnderReview requests appear without needing a copied ID; open one, run the assessment and record a human decision.

## Verification

```powershell
dotnet build
dotnet test
cd Frontend
npm install
npm run build
```

`scripts/ci-api-smoke.sh` checks readiness, CORS, registration, login, request creation, notification preferences and evidence upload/download. Set `CI_STAFF_EMAIL` and `CI_STAFF_PASSWORD` to also check coordinator request listing, filtered reports, audit and campaign totals.
