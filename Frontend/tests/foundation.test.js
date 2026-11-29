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
  assert.match(outlet.innerHTML, /Citizen dashboard/);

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
