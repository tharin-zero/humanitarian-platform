import { adminUsersApi } from "../../api/admin-users.api.js";
<<<<<<< HEAD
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
=======
import { escapeHtml } from "../../utils/dom.js";
import { showToast } from "../../components/feedback/toast.js";

export function render() {
  return `<section class="page-heading"><div><h1>User role management</h1><p>Change the role assigned to a known platform account.</p></div></section>
    <section class="panel"><div class="notice notice--warning"><strong>Directory limitation</strong><p>The current backend exposes role changes by user ID, but it does not expose an administrator user-list endpoint. This page therefore does not invent a user directory. Obtain the account ID from an approved source before changing a role.</p></div>
    <form id="role-change-form" class="role-form">
      <div class="form-field"><label for="target-user-id">User ID</label><input id="target-user-id" name="userId" type="text" required minlength="36" maxlength="36" pattern="[0-9a-fA-F-]{36}" placeholder="xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx" autocomplete="off"><small class="muted">Enter the account GUID.</small></div>
      <div class="form-field"><label for="target-role">New role</label><select id="target-role" name="role" required><option value="Citizen">Citizen</option><option value="Volunteer">Volunteer</option><option value="Coordinator">Coordinator</option></select><small class="muted">Admin roles can only be provisioned through a controlled database operation.</small></div>
      <div class="form-actions"><button class="button" type="submit">Update user role</button></div>
      <div id="role-change-feedback" aria-live="polite"></div>
    </form></section>
    <section class="panel"><h2>Role change safeguards</h2><ul class="safeguard-list"><li>The backend prevents administrators from changing their own role.</li><li>The backend rejects invalid roles and blocks assigning Admin through this endpoint.</li><li>Changes are submitted to the existing authenticated admin API. The API remains the authority for the result.</li></ul></section>`;
}
export function init() {
  const form = document.querySelector("#role-change-form");
  const feedback = document.querySelector("#role-change-feedback");
  form?.addEventListener("submit", async event => {
    event.preventDefault();
    const userId = form.elements.namedItem("userId").value.trim();
    const role = form.elements.namedItem("role").value;
    if (!/^[0-9a-f-]{8}-[0-9a-f-]{4}-[1-8][0-9a-f-]{3}-[89ab][0-9a-f-]{3}-[0-9a-f-]{12}$/i.test(userId)) {
      feedback.innerHTML = '<p class="error-message">Enter a valid user ID.</p>';
      return;
    }
    if (!window.confirm(`Change this account's role to ${role}?`)) return;
    const button = form.querySelector("button[type=submit]");
    button.disabled = true;
    feedback.innerHTML = '<p class="muted">Submitting role change…</p>';
    try {
      const result = await adminUsersApi.changeRole(userId,{role});
      feedback.innerHTML = `<div class="success-message"><strong>Role updated.</strong><p>${escapeHtml(result?.fullName || result?.email || userId)} is now assigned the ${escapeHtml(result?.role || role)} role.</p></div>`;
      showToast("User role updated successfully.","success");
      form.reset();
    } catch (error) {
      feedback.innerHTML = `<p class="error-message">${escapeHtml(error.message)}</p>`;
    } finally {
      button.disabled = false;
    }
  });
}
export function destroy() {}
>>>>>>> 20de1a7758d2e7f1078c48dc5e66865b55f36679
