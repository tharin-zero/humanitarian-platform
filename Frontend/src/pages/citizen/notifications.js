import { notificationsApi } from "../../api/notifications.api.js";
import { escapeHtml } from "../../utils/dom.js";
import { showToast } from "../../components/feedback/toast.js";

let notifications = [];
let preferences = null;
const date = value => {
  const parsed = new Date(value);
  return Number.isNaN(parsed.getTime()) ? "Unknown date" : parsed.toLocaleString();
};
function renderNotifications() {
  if (!notifications.length) return '<div class="empty-state">You do not have any notifications yet.</div>';
  return `<ul class="notification-list">${notifications.map(item => `<li class="notification-item ${item.isRead ? "" : "notification-item--unread"}">
    <div class="request-card__top"><strong>${escapeHtml(item.title)}</strong>${item.isRead ? "" : '<span class="status-pill">New</span>'}</div>
    <p>${escapeHtml(item.message)}</p><small>${escapeHtml(date(item.createdAt))}</small></li>`).join("")}</ul>`;
}
export function render() {
  return `<section class="page-heading"><p class="page-heading__eyebrow">Citizen portal</p><h1>Notifications</h1><p>Updates about your assistance requests and account.</p></section>
    <section class="panel"><div class="panel__head"><div><p class="section-label">Inbox</p><h2>Recent notifications</h2></div></div><div class="panel__body" id="notification-items"><p class="muted">Loading notifications…</p></div></section>
    <section class="panel"><div class="panel__head"><h2>Notification preferences</h2></div><div class="panel__body"><p class="muted">Choose how the platform may contact you.</p>
      <form id="preferences-form" class="form-grid">
        <div class="form-grid"><p class="section-label">Request updates</p>
          <label class="check-field"><input type="checkbox" name="requestStatusEnabled" checked> <span>In-app request status notifications</span></label>
          <p class="muted">When this is off, status updates are still audited but are not shown in your inbox, by email or by SMS.</p>
        </div>
        <div class="form-grid"><p class="section-label">Delivery channels</p>
          <label class="check-field"><input type="checkbox" name="emailEnabled"> <span>Email notifications</span></label>
          <label class="check-field"><input type="checkbox" name="smsEnabled"> <span>SMS notifications</span></label>
        </div>
        <div id="preferences-error" role="alert"></div>
        <div class="action-row"><button class="button" type="submit" disabled>Save preferences</button></div>
      </form>
    </div></section>
    <section class="panel"><div class="panel__head"><h2>Phone number</h2></div><div class="panel__body"><p class="muted">Use international E.164 format, for example +94771234567.</p>
      <form id="phone-form" class="form-grid">
        <label class="form-field"><span>Phone number</span><input name="phoneNumber" type="tel" inputmode="tel" placeholder="+94771234567" pattern="\\+[1-9][0-9]{7,14}"></label>
        <label class="check-field" id="remove-phone-wrap" hidden><input type="checkbox" name="removePhone"> <span>Remove my saved phone number</span></label>
        <p id="phone-hint" class="muted">Your phone number is only used for account notification settings.</p>
        <div id="phone-error" role="alert"></div>
        <div class="action-row"><button class="button" type="submit" disabled>Save phone number</button></div>
      </form>
    </div></section>`;
}
export async function init() {
  if (typeof document === "undefined") return;
  const prefForm = document.querySelector("#preferences-form");
  const phoneForm = document.querySelector("#phone-form");
  const prefButton = prefForm.querySelector("button");
  const phoneButton = phoneForm.querySelector("button");
  try {
    const [list, prefs] = await Promise.all([notificationsApi.getMine(), notificationsApi.getPreferences()]);
    notifications = Array.isArray(list) ? list : [];
    preferences = prefs;
    document.querySelector("#notification-items").innerHTML = renderNotifications();
    prefForm.elements.requestStatusEnabled.checked = prefs.requestStatusEnabled !== false;
    prefForm.elements.emailEnabled.checked = Boolean(prefs.emailEnabled);
    prefForm.elements.smsEnabled.checked = Boolean(prefs.smsEnabled);
    if (prefs.hasPhoneNumber) {
      document.querySelector("#remove-phone-wrap").hidden = false;
      document.querySelector("#phone-hint").textContent = "A phone number is already saved. Enter a new number to replace it, or select the removal option. Disable SMS first if it is currently enabled.";
      phoneForm.elements.phoneNumber.placeholder = "Enter a replacement number";
    }
    prefButton.disabled = false;
    phoneButton.disabled = false;
  } catch (error) {
    document.querySelector("#notification-items").innerHTML = `<div class="error-message">${escapeHtml(error.message)}</div>`;
    document.querySelector("#preferences-error").innerHTML = '<p class="muted">Preference settings could not be loaded.</p>';
  }
  prefForm.addEventListener("submit", async event => {
    event.preventDefault();
    prefButton.disabled = true;
    const dto = {
      requestStatusEnabled: prefForm.elements.requestStatusEnabled.checked,
      emailEnabled: prefForm.elements.emailEnabled.checked,
      smsEnabled: prefForm.elements.smsEnabled.checked
    };
    try {
      preferences = await notificationsApi.updatePreferences(dto);
      showToast("Notification preferences saved.", "success");
      document.querySelector("#phone-hint").textContent = preferences.hasPhoneNumber
        ? "A phone number is saved on your account."
        : "Add a phone number before enabling SMS notifications.";
    } catch (error) {
      document.querySelector("#preferences-error").innerHTML = `<div class="error-message">${escapeHtml(error.message)}</div>`;
    } finally { prefButton.disabled = false; }
  });
  phoneForm.addEventListener("submit", async event => {
    event.preventDefault();
    phoneButton.disabled = true;
    const value = phoneForm.elements.phoneNumber.value.trim();
    const remove = phoneForm.elements.removePhone?.checked;
    if (preferences?.hasPhoneNumber && !value && !remove) {
      document.querySelector("#phone-error").innerHTML = '<div class="error-message">Enter a replacement number or select the removal option.</div>';
      phoneButton.disabled = false;
      return;
    }
    try {
      preferences = await notificationsApi.updatePhone({ phoneNumber: remove || !value ? null : value });
      showToast(remove ? "Phone number removed." : "Phone number saved.", "success");
      if (remove) {
        phoneForm.reset();
        document.querySelector("#remove-phone-wrap").hidden = true;
      } else if (preferences.hasPhoneNumber) {
        document.querySelector("#remove-phone-wrap").hidden = false;
        document.querySelector("#phone-hint").textContent = "A phone number is saved on your account. Disable SMS before removing it.";
      }
      document.querySelector("#phone-error").textContent = "";
    } catch (error) {
      document.querySelector("#phone-error").innerHTML = `<div class="error-message">${escapeHtml(error.message)}</div>`;
    } finally { phoneButton.disabled = false; }
  });
}
export function destroy() { notifications = []; preferences = null; }
