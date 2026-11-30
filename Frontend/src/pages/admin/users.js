import { adminUsersApi } from "../../api/admin-users.api.js";
import { authService } from "../../services/auth.service.js";
import { esc, fmtDate } from "../phase4-ui.js";

const ROLES = ["Citizen", "Volunteer", "Coordinator", "Admin"];
const cleanups = [];

function currentUserId() {
  try {
    return authService.getCurrentUser()?.id || "";
  } catch {
    return "";
  }
}

const text = value => value === null || value === undefined || value === "" ? "Not available" : String(value);
const confirmAction = message => typeof window !== "undefined" && typeof window.confirm === "function" ? window.confirm(message) : true;

function resultHtml(user) {
  if (!user || typeof user !== "object") return `<p class="empty-state">The backend confirmed the change but returned no user details.</p>`;
  return `<dl class="detail-grid">
    <div><dt>User ID</dt><dd>${esc(text(user.id))}</dd></div>
    <div><dt>Name</dt><dd>${esc(text(user.fullName))}</dd></div>
    <div><dt>Email</dt><dd>${esc(text(user.email))}</dd></div>
    <div><dt>Role</dt><dd>${esc(text(user.role))}</dd></div>
    <div><dt>Active</dt><dd>${user.isActive ? "Yes" : "No"}</dd></div>
    <div><dt>Created</dt><dd>${user.createdAt ? esc(fmtDate(user.createdAt)) : "Not available"}</dd></div>
  </dl>`;
}

export function render() {
  const current = currentUserId();
  return `<section class="page-heading"><h1>User role management</h1><p>Change the role of an existing account through the administration endpoint.</p></section>
    <section class="panel"><header class="panel__head"><h2>Change a user role</h2></header><div class="panel__body">
      <form id="admin-role-form" class="form-grid" novalidate>
        <div class="form-field"><label for="user-id">User ID</label><input id="user-id" name="userId" type="text" required autocomplete="off" placeholder="xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"></div>
        <div class="form-field"><label for="user-role">New role</label><select id="user-role" name="role" required>${ROLES.map(role => `<option value="${esc(role)}">${esc(role)}</option>`).join("")}</select></div>
        <div class="alert" role="status">There is no backend user-list endpoint. Enter the target user ID exactly. The backend prevents creating another Admin and prevents changing the caller's own role; this page does not override those rules.</div>
        <p class="muted">Current administrator ID: ${esc(current || "Unavailable")}.</p>
        <div class="action-row"><button class="button" type="submit">Change role</button><button id="role-reset" class="button button--secondary" type="button">Clear form</button></div>
        <div id="role-error" aria-live="polite"></div>
      </form>
    </div></section>
    <section class="panel"><header class="panel__head"><h2>Last role change</h2></header><div class="panel__body" id="role-result" aria-live="polite"><p class="muted">No role change has been submitted in this view.</p></div></section>`;
}

export function init() {
  cleanups.forEach(fn => fn());
  cleanups.length = 0;
  const form = document.querySelector("#admin-role-form");
  if (!form) return;
  const errorBox = document.querySelector("#role-error");
  const resultBox = document.querySelector("#role-result");

  const onSubmit = async event => {
    event.preventDefault();
    const data = new FormData(form);
    const userId = String(data.get("userId") || "").trim();
    const role = String(data.get("role") || "");
    if (errorBox) errorBox.innerHTML = "";
    if (!userId || !ROLES.includes(role)) {
      if (resultBox) resultBox.innerHTML = "";
      if (errorBox) errorBox.innerHTML = `<div class="error-message" role="alert">Enter a user ID and select a valid role.</div>`;
      return;
    }
    if (!confirmAction(`Change the role of user ${userId} to ${role}? The backend will reject Admin creation and self-role changes.`)) {
      if (resultBox) resultBox.innerHTML = `<p class="muted">Role change cancelled.</p>`;
      return;
    }
    const button = form.querySelector('[type="submit"]');
    if (button) button.disabled = true;
    if (resultBox) resultBox.innerHTML = `<p class="muted">Submitting role change…</p>`;
    try {
      const updated = await adminUsersApi.changeRole(userId, { role });
      if (resultBox) resultBox.innerHTML = resultHtml(updated);
      if (typeof form.reset === "function") form.reset();
    } catch (error) {
      if (resultBox) resultBox.innerHTML = `<p class="muted">No role change was confirmed.</p>`;
      if (errorBox) errorBox.innerHTML = `<div class="error-message" role="alert">${esc(error?.message || "The role change failed.")}</div>`;
    } finally {
      if (button) button.disabled = false;
    }
  };

  const onReset = () => {
    if (typeof form.reset === "function") form.reset();
    if (errorBox) errorBox.innerHTML = "";
    if (resultBox) resultBox.innerHTML = `<p class="muted">No role change has been submitted in this view.</p>`;
  };

  form.addEventListener("submit", onSubmit);
  cleanups.push(() => form.removeEventListener("submit", onSubmit));
  const reset = document.querySelector("#role-reset");
  if (reset) {
    reset.addEventListener("click", onReset);
    cleanups.push(() => reset.removeEventListener("click", onReset));
  }
}

export function destroy() {
  cleanups.forEach(fn => fn());
  cleanups.length = 0;
}
