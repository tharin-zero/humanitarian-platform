import { requestsApi } from "../../api/requests.api.js";
import { crisisApi } from "../../api/crisis.api.js";
import { showToast } from "../../components/feedback/toast.js";
import { initLocationPicker, renderLocationPicker } from "../../components/common/locationPicker.js";
import { escapeHtml } from "../../utils/dom.js";

const aidTypes = ["Food", "Water", "Medicine", "Clothing", "Shelter", "Hygiene", "Other"];
const ICON_ALERT = `<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="9"/><path d="M12 8v5"/><path d="M12 16h.01"/></svg>`;
let crises = [];
let picker = null;

function setFieldError(field, message = "") {
  const target = field.querySelector(".form-field__error");
  if (!target) return;
  target.innerHTML = message ? `${ICON_ALERT}<span>${escapeHtml(message)}</span>` : "";
}

export function render() {
  return `<div class="request-page">
    <p class="request-page__eyebrow">Citizen portal</p>
    <h1>Request help</h1>
    <p class="request-page__intro">Tell us what you need and where. A coordinator will review your request and keep you updated.</p>

    <form id="request-form" class="request-form">
      <fieldset>
        <legend>What do you need?</legend>
        <label class="form-field" for="field-title">
          <span>Give your request a short title</span>
          <input id="field-title" name="title" maxlength="150" required aria-describedby="field-title-error">
          <span class="form-field__error" id="field-title-error" aria-live="polite"></span>
        </label>
        <label class="form-field" for="field-aidNeeded">
          <span>What kind of help do you need?</span>
          <select id="field-aidNeeded" name="aidNeeded" required aria-describedby="field-aidNeeded-error">${aidTypes.map(x => `<option value="${x}">${x}</option>`).join("")}</select>
          <span class="form-field__error" id="field-aidNeeded-error" aria-live="polite"></span>
        </label>
        <label class="form-field" for="field-description">
          <span>Tell us more</span>
          <textarea id="field-description" name="description" rows="4" maxlength="2000" required aria-describedby="description-hint field-description-error"></textarea>
          <span class="form-field__hint" id="description-hint">Anything that will help us reach you faster.</span>
          <span class="form-field__error" id="field-description-error" aria-live="polite"></span>
        </label>
      </fieldset>

      <fieldset>
        <legend>Where is help needed?</legend>
        <label class="form-field" for="field-crisisEventID">
          <span>Which situation is this related to?</span>
          <select id="field-crisisEventID" name="crisisEventID" required aria-describedby="field-crisisEventID-error"><option value="">Loading active crises…</option></select>
          <span class="form-field__error" id="field-crisisEventID-error" aria-live="polite"></span>
        </label>
        ${renderLocationPicker()}
      </fieldset>

      <fieldset>
        <legend>Who is affected?</legend>
        <label class="form-field" for="field-peopleAffected">
          <span>How many people are affected?</span>
          <input id="field-peopleAffected" name="peopleAffected" type="number" min="1" max="100000" value="1" required aria-describedby="people-hint field-peopleAffected-error">
          <span class="form-field__hint" id="people-hint">An estimate is fine.</span>
          <span class="form-field__error" id="field-peopleAffected-error" aria-live="polite"></span>
        </label>
      </fieldset>

       <div id="request-error" role="alert"></div>
       <p class="muted">After submitting, you can attach a PDF, JPG or PNG on the request details page to help coordinators verify your request.</p>
       <div class="request-form__actions">
        <a class="button button--secondary" href="#/citizen/requests">Cancel</a>
        <button class="button button--primary" type="submit" disabled>Submit request</button>
      </div>
    </form>
  </div>`;
}

export async function init() {
  if (typeof document === "undefined") return;
  const form = document.querySelector("#request-form");
  const crisisSelect = form.elements.crisisEventID;
  const submit = form.querySelector('[type="submit"]');

  form.addEventListener("invalid", (event) => {
    const field = event.target.closest?.(".form-field");
    if (field) setFieldError(field, event.target.validationMessage);
  }, true);
  for (const type of ["input", "change"]) {
    form.addEventListener(type, (event) => {
      const field = event.target.closest?.(".form-field");
      if (field) setFieldError(field);
    }, true);
  }

  try {
    picker = await initLocationPicker();
  } catch (error) {
    const status = document.querySelector("#location-status");
    if (status) status.textContent = "The map could not load. Check your connection, then refresh the page.";
  }
  try {
    const data = await crisisApi.getAll();
    crises = Array.isArray(data) ? data.filter(x => x.isActive) : [];
    crisisSelect.innerHTML = '<option value="">Choose an active crisis</option>' +
      crises.map(x => `<option value="${escapeHtml(x.id)}">${escapeHtml(x.name)} · ${escapeHtml(x.type)}</option>`).join("");
    submit.disabled = crises.length === 0;
    if (!crises.length) document.querySelector("#request-error").innerHTML = '<div class="empty-state">There are no active crises available for a new request right now.</div>';
  } catch (error) {
    crisisSelect.innerHTML = '<option value="">Unable to load crises</option>';
    document.querySelector("#request-error").innerHTML = `<div class="error-message">${escapeHtml(error.message)}</div>`;
  }
  form.addEventListener("submit", async event => {
    event.preventDefault();
    if (!form.reportValidity() || !crises.length) return;
    const data = new FormData(form);
    const dto = {
      title: String(data.get("title")).trim(),
      description: String(data.get("description")).trim(),
      aidNeeded: data.get("aidNeeded"),
      peopleAffected: Number(data.get("peopleAffected")),
      latitude: Number(data.get("latitude")),
      longitude: Number(data.get("longitude")),
      crisisEventID: data.get("crisisEventID")
    };
    submit.disabled = true;
    document.querySelector("#request-error").textContent = "";
    try {
      const created = await requestsApi.create(dto);
      showToast("Your assistance request has been submitted.", "success");
      window.location.hash = `/citizen/requests/${created.id}`;
    } catch (error) {
      document.querySelector("#request-error").innerHTML = `<div class="error-message">${escapeHtml(error.message)}</div>`;
      submit.disabled = false;
    }
  });
}

export function destroy() {
  crises = [];
  picker?.destroy();
  picker = null;
}
