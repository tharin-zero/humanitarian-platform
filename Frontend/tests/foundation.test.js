import test, { beforeEach } from 'node:test';
import assert from 'node:assert/strict';

class MemorySessionStorage {
  #items = new Map();
  getItem(key) { return this.#items.get(key) ?? null; }
  setItem(key, value) { this.#items.set(key, String(value)); }
  removeItem(key) { this.#items.delete(key); }
  clear() { this.#items.clear(); }
}

globalThis.sessionStorage = new MemorySessionStorage();
const events = [];
const windowListeners = new Map();
globalThis.window = {
  location: { hash: '' },
  dispatchEvent(event) { events.push(event.type); },
  addEventListener(name, handler) { windowListeners.set(name, handler); },
  removeEventListener(name) { windowListeners.delete(name); }
};

const { sessionService } = await import('../src/services/session.service.js');
const { guardRoute, getHomeRoute } = await import('../src/app/guards.js');
const { authService } = await import('../src/services/auth.service.js');
const { apiClient, ApiError } = await import('../src/api/apiClient.js');
const { createRouter } = await import('../src/app/router.js');

function fakeToken(role = 'Citizen') {
  const payload = Buffer.from(JSON.stringify({ sub: 'user-123', name: 'Test User', email: 'test@example.com', role }))
    .toString('base64url');
  return `header.${payload}.signature`;
}

function signIn(role = 'Citizen') {
  return sessionService.setFromAuthResponse({
    token: fakeToken(role),
    expiresAtUtc: new Date(Date.now() + 60_000).toISOString(),
    userId: 'user-123',
    fullName: 'Test User',
    role
  });
}

beforeEach(() => {
  sessionService.clear();
  events.length = 0;
  globalThis.fetch = async () => new Response(null, { status: 204 });
});

test('unauthenticated protected routes redirect to login', () => {
  assert.deepEqual(guardRoute({ roles: ['Citizen'] }), { allowed: false, redirect: '/login' });
});

test('public routes do not require a session', () => {
  assert.deepEqual(guardRoute({ public: true }), { allowed: true });
});

test('role guards allow matching roles and reject other roles', () => {
  signIn('Citizen');
  assert.deepEqual(guardRoute({ roles: ['Citizen'] }), { allowed: true });
  assert.deepEqual(guardRoute({ roles: ['Admin'] }), { allowed: false, redirect: '/forbidden' });
});

test('home route resolves from the backend role value', () => {
  for (const [role, path] of [
    ['Citizen', '/citizen/dashboard'],
    ['Volunteer', '/volunteer/dashboard'],
    ['Coordinator', '/coordinator/dashboard'],
    ['Admin', '/admin/dashboard']
  ]) {
    signIn(role);
    assert.equal(getHomeRoute(), path);
  }
});

test('logout clears the stored session', () => {
  signIn('Citizen');
  authService.logout();
  assert.equal(sessionService.getSession(), null);
  assert.ok(events.includes('auth:logout'));
});

test('API client attaches bearer token and parses JSON responses', async () => {
  signIn('Citizen');
  globalThis.fetch = async (url, options) => {
    assert.equal(url, 'http://localhost:5080/api/test');
    assert.equal(options.headers.get('Authorization'), `Bearer ${fakeToken('Citizen')}`);
    return new Response(JSON.stringify({ ok: true }), {
      status: 200,
      headers: { 'Content-Type': 'application/json' }
    });
  };
  assert.deepEqual(await apiClient.get('/api/test'), { ok: true });
});

test('API client handles empty 204 responses', async () => {
  assert.equal(await apiClient.delete('/api/test/1'), null);
});

test('API client converts HTTP failures to ApiError and clears session on 401', async () => {
  signIn('Citizen');
  globalThis.fetch = async () => new Response(JSON.stringify({ title: 'Unauthorized' }), {
    status: 401,
    headers: { 'Content-Type': 'application/problem+json' }
  });
  await assert.rejects(apiClient.get('/api/private'), (error) => {
    assert.ok(error instanceof ApiError);
    assert.equal(error.status, 401);
    return true;
  });
  assert.equal(sessionService.getSession(), null);
  assert.ok(events.includes('auth:unauthorized'));
});

test('API client exposes configured default base URL', () => {
  assert.equal(apiClient.baseUrl, 'http://localhost:5080');
});


test('router loads a role page and resolves unknown routes', async () => {
  signIn('Citizen');
  const outlet = { innerHTML: '' };
  const router = createRouter({ outlet });
  window.location.hash = '#/citizen/dashboard';
  await router.start();
  assert.match(outlet.innerHTML, /Welcome, Test User/);

  window.location.hash = '#/this-route-does-not-exist';
  await router.navigate();
  assert.match(outlet.innerHTML, /Page not found/);
  await router.destroy();
});


test('every registered route imports a page module with the page contract', async () => {
  const { routes } = await import('../src/app/routes.js');
  for (const route of routes.filter((item) => item.module)) {
    const page = await route.module();
    assert.equal(typeof page.render, 'function', `${route.path} must export render()`);
    assert.equal(typeof page.init, 'function', `${route.path} must export init()`);
    assert.equal(typeof page.destroy, 'function', `${route.path} must export destroy()`);
    assert.equal(typeof page.render(), 'string', `${route.path} render() must return HTML`);
  }
});

test('API client reports request timeouts as ApiError', async () => {
  globalThis.fetch = async (_url, options) => new Promise((_resolve, reject) => {
    options.signal.addEventListener('abort', () => reject(options.signal.reason), { once: true });
  });
  await assert.rejects(apiClient.get('/api/slow', { timeoutMs: 5 }), (error) => {
    assert.ok(error instanceof ApiError);
    assert.match(error.message, /timed out/i);
    return true;
  });
});

test('router redirects protected navigation and processes the logout route', async () => {
  const outlet = { innerHTML: '' };
  const router = createRouter({ outlet });
  window.location.hash = '#/citizen/requests';
  await router.navigate();
  assert.equal(window.location.hash, '/login');

  signIn('Citizen');
  window.location.hash = '#/logout';
  await router.navigate();
  assert.equal(sessionService.getSession(), null);
  assert.equal(window.location.hash, '/login');
  await router.destroy();
});

test('citizen request API sends the verified create DTO through the central client', async () => {
  signIn('Citizen');
  const { requestsApi } = await import('../src/api/requests.api.js');
  const expected = {
    title: 'Need drinking water',
    description: 'Several families need clean water.',
    aidNeeded: 'Water',
    peopleAffected: 12,
    latitude: 7.2088,
    longitude: 79.8358,
    crisisEventID: 'crisis-123'
  };
  globalThis.fetch = async (url, options) => {
    assert.equal(url, 'http://localhost:5080/api/requests');
    assert.equal(options.method, 'POST');
    assert.equal(options.headers.get('Authorization'), `Bearer ${fakeToken('Citizen')}`);
    assert.deepEqual(JSON.parse(options.body), expected);
    return new Response(JSON.stringify({ id: 'request-123', ...expected }), {
      status: 201,
      headers: { 'Content-Type': 'application/json' }
    });
  };
  const result = await requestsApi.create(expected);
  assert.equal(result.id, 'request-123');
});

test('citizen request API uses the owned-request and detail routes', async () => {
  signIn('Citizen');
  const { requestsApi } = await import('../src/api/requests.api.js');
  const calls = [];
  globalThis.fetch = async (url) => {
    calls.push(url);
    return new Response('[]', { status: 200, headers: { 'Content-Type': 'application/json' } });
  };
  await requestsApi.getMyRequests();
  await requestsApi.getById('request-123');
  assert.deepEqual(calls, [
    'http://localhost:5080/api/requests/mine',
    'http://localhost:5080/api/requests/request-123'
  ]);
});


test('notification API uses authenticated endpoints and exact preference payloads', async () => {
  signIn('Citizen');
  const { notificationsApi } = await import('../src/api/notifications.api.js');
  const calls = [];
  globalThis.fetch = async (url, options) => {
    calls.push({ url, method: options.method, body: options.body ? JSON.parse(options.body) : null });
    return new Response(JSON.stringify({ emailEnabled: true, smsEnabled: false, hasPhoneNumber: true }), {
      status: 200, headers: { 'Content-Type': 'application/json' }
    });
  };
  await notificationsApi.getMine();
  await notificationsApi.getPreferences();
  await notificationsApi.updatePreferences({ emailEnabled: true, smsEnabled: false });
  await notificationsApi.updatePhone({ phoneNumber: '+94771234567' });
  assert.deepEqual(calls.map(x => [x.url, x.method]), [
    ['http://localhost:5080/api/notifications/mine', 'GET'],
    ['http://localhost:5080/api/notifications/preferences', 'GET'],
    ['http://localhost:5080/api/notifications/preferences', 'PUT'],
    ['http://localhost:5080/api/notifications/phone', 'PUT']
  ]);
  assert.deepEqual(calls[2].body, { emailEnabled: true, smsEnabled: false });
  assert.deepEqual(calls[3].body, { phoneNumber: '+94771234567' });
});

test('dynamic citizen request route loads the owned request detail page', async () => {
  signIn('Citizen');
  const requestId = '123e4567-e89b-12d3-a456-426614174000';
  globalThis.fetch = async url => {
    assert.equal(url, `http://localhost:5080/api/requests/${requestId}`);
    return new Response(JSON.stringify({
      id: requestId, title: 'Water support', description: 'Need clean water',
      aidNeeded: 'Water', peopleAffected: 4, urgency: 'High', status: 'Submitted',
      latitude: 7.2, longitude: 79.8, createdAt: new Date().toISOString()
    }), { status: 200, headers: { 'Content-Type': 'application/json' } });
  };
  const outlet = { innerHTML: '' };
  const router = createRouter({ outlet });
  window.location.hash = `#/citizen/requests/${requestId}`;
  await router.navigate();
  assert.match(outlet.innerHTML, /Request details/);
  await router.destroy();
});

test('authenticated users are redirected away from login and registration', async () => {
  signIn('Citizen');
  const outlet = { innerHTML: '' };
  const router = createRouter({ outlet });
  window.location.hash = '#/login';
  await router.navigate();
  assert.equal(window.location.hash, '/citizen/dashboard');
  await router.destroy();
});


test('citizen profile API reads and updates the authenticated user profile', async () => {
  signIn('Citizen');
  const { citizenProfileApi } = await import('../src/api/citizen-profile.api.js');
  const calls = [];
  globalThis.fetch = async (url, options) => {
    calls.push({ url, method: options.method, body: options.body ? JSON.parse(options.body) : null });
    return new Response(JSON.stringify({
      id: 'user-123', fullName: 'Updated Test User', email: 'updated@example.com',
      phoneNumber: null, role: 'Citizen', createdAt: '2026-01-01T00:00:00Z'
    }), { status: 200, headers: { 'Content-Type': 'application/json' } });
  };
  await citizenProfileApi.getMine();
  await citizenProfileApi.updateMine({ fullName: 'Updated Test User', email: 'updated@example.com' });
  assert.deepEqual(calls.map(x => [x.url, x.method]), [
    ['http://localhost:5080/api/users/me', 'GET'],
    ['http://localhost:5080/api/users/me', 'PUT']
  ]);
  assert.deepEqual(calls[1].body, { fullName: 'Updated Test User', email: 'updated@example.com' });
});

test('profile updates refresh cached session identity without changing the token', () => {
  const session = signIn('Citizen');
  const updated = sessionService.updateUser({ fullName: 'Updated Name', email: 'updated@example.com' });
  assert.equal(updated.fullName, 'Updated Name');
  assert.equal(updated.email, 'updated@example.com');
  assert.equal(sessionService.getToken(), session.token);
});


test('citizen navigation exposes all portal destinations', async () => {
  signIn('Citizen');
  const { navbar } = await import('../src/components/layout/navbar.js');
  const html = navbar();
  for (const path of ['/citizen/dashboard', '/citizen/requests', '/citizen/notifications', '/citizen/profile']) {
    assert.ok(html.includes(path), `Citizen navigation should include ${path}`);
  }
  assert.match(html, /Log out/);
});

test('coordinator routes reject citizens and allow coordinator/admin roles', async () => {
  const { routes } = await import('../src/app/routes.js');
  const coordinatorRoute = routes.find((route) => route.path === '/coordinator/requests/:id');
  assert.deepEqual(coordinatorRoute.roles, ['Coordinator', 'Admin']);
  signIn('Citizen');
  assert.deepEqual(guardRoute(coordinatorRoute), { allowed: false, redirect: '/forbidden' });
  signIn('Coordinator');
  assert.deepEqual(guardRoute(coordinatorRoute), { allowed: true });
  signIn('Admin');
  assert.deepEqual(guardRoute(coordinatorRoute), { allowed: true });
});

test('phase 3 routes expose request detail, AI review, duplicate and audit pages', async () => {
  const { routes } = await import('../src/app/routes.js');
  for (const path of [
    '/coordinator/requests/:id',
    '/coordinator/ai-review/:requestId',
    '/coordinator/duplicates/:requestId',
    '/coordinator/audit'
  ]) {
    const route = routes.find((item) => item.path === path);
    assert.ok(route, `${path} must be registered`);
    const page = await route.module();
    assert.equal(typeof page.render, 'function');
    assert.equal(typeof page.init, 'function');
    assert.equal(typeof page.destroy, 'function');
  }
});

test('phase 3 coordinator API modules call the verified backend contracts', async () => {
  const calls = [];
  globalThis.fetch = async (url, options) => {
    calls.push({ url, method: options.method, body: options.body });
    return new Response(JSON.stringify({ ok: true }), { status: 200, headers: { 'Content-Type': 'application/json' } });
  };
  const { crisisApi } = await import('../src/api/crisis.api.js');
  const { requestsApi } = await import('../src/api/requests.api.js');
  const { aiApi } = await import('../src/api/ai.api.js');
  const { auditApi } = await import('../src/api/audit.api.js');
  const { reportsApi } = await import('../src/api/reports.api.js');
  await crisisApi.getAll();
  await crisisApi.getById('crisis-1');
  await requestsApi.getById('request-1');
  await requestsApi.changeStatus('request-1', { status: 'UnderReview' });
  await aiApi.createReview('request-1');
  await aiApi.getLatestReview('request-1');
  await aiApi.submitHumanDecision('request-1', { decision: 'Approved', finalUrgency: null, reason: null });
  await aiApi.findDuplicates('request-1');
  await aiApi.matchResources('request-1', 12);
  await auditApi.list({ page: 2, pageSize: 25, action: 'AiRecommendationReviewed' });
  await reportsApi.getOverview();
  await reportsApi.getRequestSummary();
  assert.deepEqual(calls.map(x => [new URL(x.url).pathname + new URL(x.url).search, x.method]), [
    ['/api/crisisevents', 'GET'],
    ['/api/crisisevents/crisis-1', 'GET'],
    ['/api/requests/request-1', 'GET'],
    ['/api/requests/request-1/status', 'PATCH'],
    ['/api/requests/request-1/ai-review', 'POST'],
    ['/api/requests/request-1/ai-review', 'GET'],
    ['/api/requests/request-1/ai-review/decision', 'POST'],
    ['/api/decision-support/requests/request-1/duplicates', 'GET'],
    ['/api/decision-support/requests/request-1/resource-matches?quantity=12', 'GET'],
    ['/api/audit?page=2&pageSize=25&action=AiRecommendationReviewed', 'GET'],
    ['/api/reports/overview', 'GET'],
    ['/api/reports/requests', 'GET']
  ]);
  assert.deepEqual(JSON.parse(calls[3].body), { status: 'UnderReview' });
  assert.deepEqual(JSON.parse(calls[6].body), { decision: 'Approved', finalUrgency: null, reason: null });
});
