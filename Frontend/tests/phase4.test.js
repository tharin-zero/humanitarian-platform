import test, { beforeEach } from "node:test";
import assert from "node:assert/strict";

class Storage {
  #data = new Map();
  getItem(k) { return this.#data.get(k) ?? null; }
  setItem(k, v) { this.#data.set(k, String(v)); }
  removeItem(k) { this.#data.delete(k); }
}
globalThis.sessionStorage = new Storage();
globalThis.window = { dispatchEvent() {} };
const { sessionService } = await import("../src/services/session.service.js");
const { resourcesApi } = await import("../src/api/resources.api.js");
const { sheltersApi } = await import("../src/api/shelters.api.js");
const { volunteersApi } = await import("../src/api/volunteers.api.js");
const { allocationsApi } = await import("../src/api/allocations.api.js");
const { routes } = await import("../src/app/routes.js");

const requests = [];
beforeEach(() => {
  requests.length = 0;
  const payload = Buffer.from(JSON.stringify({ sub: "staff-1", role: "Coordinator" })).toString("base64url");
  sessionService.setFromAuthResponse({ token: `header.${payload}.signature`, userId: "staff-1", fullName: "Coordinator", role: "Coordinator", expiresAtUtc: new Date(Date.now()+60000).toISOString() });
  globalThis.fetch = async (url, options) => {
    requests.push({ url, method: options.method, body: options.body ? JSON.parse(options.body) : undefined });
    return new Response(JSON.stringify({ ok: true }), { status: 200, headers: { "Content-Type": "application/json" } });
  };
});

test("resource API uses the verified CRUD, stock and movement routes", async () => {
  await resourcesApi.list();
  await resourcesApi.getById("r1");
  await resourcesApi.create({ name: "Water" });
  await resourcesApi.update("r1", { name: "Water" });
  await resourcesApi.adjust("r1", { quantity: 2, reason: "Count correction" });
  await resourcesApi.replenish("r1", { quantity: 3, reason: "Delivery" });
  await resourcesApi.dispatch("r1", { quantity: 1, reason: "Dispatch" });
  await resourcesApi.getMovements("r1");
  assert.deepEqual(requests.map(x => `${x.method} ${new URL(x.url).pathname}`), [
    "GET /api/resources", "GET /api/resources/r1", "POST /api/resources", "PUT /api/resources/r1",
    "POST /api/resources/r1/adjustments", "POST /api/resources/r1/replenishments",
    "POST /api/resources/r1/dispatches", "GET /api/resources/r1/movements"
  ]);
});

test("shelter API uses the verified management and availability routes", async () => {
  await sheltersApi.list({ includeUnavailable: true });
  await sheltersApi.getById("s1");
  await sheltersApi.create({ name: "Shelter" });
  await sheltersApi.update("s1", { name: "Shelter" });
  await sheltersApi.setAvailability("s1", { availability: "Full" });
  assert.deepEqual(requests.map(x => `${x.method} ${new URL(x.url).pathname}`), [
    "GET /api/shelters", "GET /api/shelters/s1", "POST /api/shelters", "PUT /api/shelters/s1", "PATCH /api/shelters/s1/availability"
  ]);
});

test("volunteer API uses self-service, directory and assignment routes", async () => {
  await volunteersApi.getMyProfile();
  await volunteersApi.createMyProfile({ phone: "12345678" });
  await volunteersApi.updateMyProfile({ phone: "12345678" });
  await volunteersApi.list();
  await volunteersApi.setStatus("v1", { status: "Active" });
  await volunteersApi.addMyAvailability({ availableFrom: "2026-12-01T00:00:00Z", availableTo: "2026-12-02T00:00:00Z" });
  await volunteersApi.deleteMyAvailability("a1");
  await volunteersApi.getAssignments();
  await volunteersApi.createAssignment("v1", { title: "Task" });
  await volunteersApi.acceptAssignment("a1");
  await volunteersApi.rejectAssignment("a1");
  await volunteersApi.startAssignment("a1");
  await volunteersApi.completeAssignment("a1", { completionNotes: "Done" });
  await volunteersApi.verifyAssignment("a1");
  assert.ok(requests.some(x => x.method === "POST" && new URL(x.url).pathname === "/api/volunteers/assignments/a1/accept"));
  assert.ok(requests.some(x => x.method === "POST" && new URL(x.url).pathname === "/api/volunteers/assignments/a1/verify"));
  assert.ok(requests.some(x => x.method === "PATCH" && new URL(x.url).pathname === "/api/volunteers/v1/status"));
});

test("allocation API uses bodyless backend-selected allocation operations", async () => {
  await allocationsApi.list("request-1");
  await allocationsApi.allocateResource("request-1");
  await allocationsApi.allocateShelter("request-1");
  assert.deepEqual(requests.map(x => [x.method, new URL(x.url).pathname, x.body]), [
    ["GET", "/api/requests/request-1/allocations", undefined],
    ["POST", "/api/requests/request-1/allocations/resource", undefined],
    ["POST", "/api/requests/request-1/allocations/shelter", undefined]
  ]);
});

test("Phase 4 routes are role-restricted and retain the existing volunteer role", () => {
  const find = path => routes.find(route => route.path === path);
  for (const path of ["/coordinator/resources", "/coordinator/resources/:id", "/coordinator/shelters", "/coordinator/shelters/:id", "/coordinator/volunteers", "/coordinator/volunteers/:id", "/coordinator/assignments"]) {
    assert.deepEqual(find(path).roles, ["Coordinator", "Admin"]);
  }
  for (const path of ["/volunteer/dashboard", "/volunteer/profile", "/volunteer/availability", "/volunteer/assignments"]) {
    assert.deepEqual(find(path).roles, ["Volunteer"]);
  }
});
