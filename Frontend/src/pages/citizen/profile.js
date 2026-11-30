import { citizenProfileApi } from "../../api/citizen-profile.api.js";
import { sessionService } from "../../services/session.service.js";
import { escapeHtml } from "../../utils/dom.js";
import { showToast } from "../../components/feedback/toast.js";

let profile = null;
export function render() {
  const user = sessionService.getUser() || {};
  return `<section class="page-heading"><p class="page-heading__eyebrow">Citizen portal</p><h1>My profile</h1><p>Manage the account details associated with your Citizen account.</p></section>
    <section class="panel"><div class="panel__head"><h2>Account details</h2></div><div class="panel__body">
      <form id="profile-form" class="form-grid">
        <div class="form-grid"><p class="section-label">Contact information</p>
          <label class="form-field"><span>Full name</span><input name="fullName" maxlength="120" required value="${escapeHtml(user.fullName || "")}"></label>
          <label class="form-field"><span>Email address</span><input name="email" type="email" maxlength="256" required value="${escapeHtml(user.email || "")}"></label>
        </div>
        <div class="profile-readonly" id="profile-meta"><p class="muted">Loading account information…</p></div>
        <div id="profile-error" role="alert"></div>
        <div class="action-row"><button class="button" type="submit" disabled>Save profile</button></div>
      </form>
    </div></section>
    <section class="panel"><div class="panel__head"><h2>Notification settings</h2></div><div class="panel__body"><div class="action-row"><a class="button button--secondary" href="#/citizen/notifications">Manage phone and notification settings</a></div></div></section>`;
}
export async function init() {
  if (typeof document === "undefined") return;
  const form = document.querySelector("#profile-form");
  const button = form.querySelector("button[type=submit]");
  try {
    profile = await citizenProfileApi.getMine();
    form.elements.fullName.value = profile.fullName || "";
    form.elements.email.value = profile.email || "";
    document.querySelector("#profile-meta").innerHTML = `<div class="panel"><div class="panel__body"><p class="section-label">Account record</p><dl class="detail-grid profile-list">
      <div><dt>Account role</dt><dd>${escapeHtml(profile.role)}</dd></div>
      <div><dt>Phone number</dt><dd>${profile.phoneNumber ? escapeHtml(profile.phoneNumber) : "Not added"}</dd></div>
      <div><dt>Member since</dt><dd>${escapeHtml(new Date(profile.createdAt).toLocaleDateString())}</dd></div>
    </dl></div></div>`;
    button.disabled = false;
  } catch (error) {
    document.querySelector("#profile-meta").innerHTML = `<div class="error-message">${escapeHtml(error.message)}</div>`;
  }
  form.addEventListener("submit", async event => {
    event.preventDefault();
    if (!form.reportValidity()) return;
    button.disabled = true;
    document.querySelector("#profile-error").textContent = "";
    const dto = {
      fullName: form.elements.fullName.value.trim(),
      email: form.elements.email.value.trim()
    };
    try {
      profile = await citizenProfileApi.updateMine(dto);
      sessionService.updateUser({ fullName: profile.fullName, email: profile.email });
      form.elements.fullName.value = profile.fullName;
      form.elements.email.value = profile.email;
      showToast("Your profile has been updated.", "success");
    } catch (error) {
      document.querySelector("#profile-error").innerHTML = `<div class="error-message">${escapeHtml(error.message)}</div>`;
    } finally { button.disabled = false; }
  });
}
export function destroy() { profile = null; }
