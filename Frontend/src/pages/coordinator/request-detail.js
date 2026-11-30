import { requestsApi } from "../../api/requests.api.js";
import { allocationsApi } from "../../api/allocations.api.js";
import { sheltersApi } from "../../api/shelters.api.js";
import { resourcesApi } from "../../api/resources.api.js";
import { escapeHtml } from "../../utils/dom.js";
import { showToast } from "../../components/feedback/toast.js";
import { renderEvidencePanel, initEvidencePanel, destroyEvidencePanel } from "../evidence-panel.js";

const transitions = {
  Submitted: ["UnderReview"],
  UnderReview: ["Approved", "Rejected"],
  Approved: ["InProgress"],
  InProgress: ["Completed"],
  Rejected: [],
  Completed: []
};

let currentId = null;
let request = null;
let shelters = [];
let resources = [];
let allocations = [];
let listeners = [];

const date = value => { const d = new Date(value); return Number.isNaN(d.getTime()) ? "Unknown" : d.toLocaleString(); };
const esc = escapeHtml;
const on = (target, event, handler) => { target?.addEventListener(event, handler); listeners.push(() => target?.removeEventListener(event, handler)); };
const clear = () => { for (const remove of listeners) remove(); listeners = []; destroyEvidencePanel(); };

export function render() {
  return `<section class="page-heading"><p class="page-heading__eyebrow">Coordination centre</p><a href="#/coordinator/requests">← Request queue</a><h1>Request details</h1></section>
    <section id="coordinator-request-detail" class="panel"><div class="panel__body"><p class="muted">Loading request details…</p></div></section>`;
}

function statusForm() {
  const allowed = transitions[request.status] || [];
  return `<form id="request-status-form" class="filter-bar">
    <label class="form-field"><span>Change status</span><select name="status" ${allowed.length ? "" : "disabled"}>${allowed.map(s => `<option value="${esc(s)}">${esc(s)}</option>`).join("")}</select></label>
    <div class="action-row"><button class="button" type="submit" ${allowed.length ? "" : "disabled"}>Update status</button></div>
    ${allowed.length ? "" : '<span class="muted">This request is at a final status.</span>'}
  </form>`;
}

function shelterForm() {
  const available = shelters.filter(s => s.isOpen !== false && s.availability === "Available" && s.availableSpaces > 0);
  return `<form id="shelter-allocation-form" class="form-grid">
    <label class="form-field"><span>Shelter</span><select name="shelterId" required>${available.map(s => `<option value="${esc(s.id)}">${esc(s.name)}: ${Number(s.availableSpaces)} of ${Number(s.capacity)} spaces free</option>`).join("")}</select></label>
    <label class="form-field"><span>Spaces to allocate</span><input name="quantity" type="number" min="1" max="100000" value="${Number(request.peopleAffected)}" required></label>
    <p class="muted" data-remaining></p>
    <div class="action-row"><button class="button" type="submit" ${available.length ? "" : "disabled"}>Allocate shelter</button><button class="button button--secondary" type="button" data-auto="shelter">Auto-pick shelter</button></div>
  </form>`;
}

function resourceForm() {
  const available = resources.filter(r => r.category === request.aidNeeded && r.quantityAvailable > 0);
  return `<form id="resource-allocation-form" class="form-grid">
    <label class="form-field"><span>Resource (${esc(request.aidNeeded)})</span><select name="resourceId" required>${available.map(r => `<option value="${esc(r.id)}">${esc(r.name)}: ${Number(r.quantityAvailable)} ${esc(r.unit)} available</option>`).join("")}</select></label>
    <label class="form-field"><span>Quantity to allocate</span><input name="quantity" type="number" min="1" max="100000" value="${Number(request.peopleAffected)}" required></label>
    <p class="muted" data-remaining></p>
    <div class="action-row"><button class="button" type="submit" ${available.length ? "" : "disabled"}>Allocate resource</button><button class="button button--secondary" type="button" data-auto="resource">Auto-pick resource</button></div>
  </form>`;
}

function allocationTable() {
  if (!allocations.length) return '<div class="empty-state">No allocations have been made for this request.</div>';
  return `<div class="table-wrap"><table class="data-table"><thead><tr><th scope="col">Type</th><th scope="col">Name</th><th scope="col">Quantity</th><th scope="col">Unit</th><th scope="col">Allocated</th></tr></thead><tbody>${allocations.map(a => {
    const isShelter = Boolean(a.shelterId);
    return `<tr><td>${isShelter ? "Shelter" : "Resource"}</td><td>${esc(isShelter ? a.shelterName || a.shelterId : a.resourceName || a.resourceId)}</td><td>${esc(a.quantity)}</td><td>${esc(isShelter ? "spaces" : a.unit || "units")}</td><td>${esc(date(a.allocatedAt))}</td></tr>`;
  }).join("")}</tbody></table></div>`;
}

function renderDetail() {
  const host = document.querySelector("#coordinator-request-detail");
  clear();
  host.innerHTML = `<div class="panel__head"><div><p class="section-label">Submitted request</p><div class="request-card__top"><h2>${esc(request.title)}</h2><span class="status-pill status-pill--${esc(String(request.status).toLowerCase())}">${esc(request.status)}</span></div></div></div>
    <div class="panel__body">
      <dl class="detail-grid">
        <div><dt>Aid needed</dt><dd>${esc(request.aidNeeded)}</dd></div>
        <div><dt>Urgency</dt><dd>${esc(request.urgency)}</dd></div>
        <div><dt>People affected</dt><dd>${esc(request.peopleAffected)}</dd></div>
        <div><dt>Requested by</dt><dd>${esc(request.requestedByName || "Citizen")}</dd></div>
        <div><dt>Submitted</dt><dd>${esc(date(request.createdAt))}</dd></div>
        <div><dt>Status history</dt><dd><a href="#/coordinator/audit?entityType=AssistanceRequest">Open audit log</a></dd></div>
      </dl>
      <p>${esc(request.description)}</p>
      <section class="panel"><div class="panel__head"><h3>Request status</h3></div><div class="panel__body">${statusForm()}</div></section>
      <section class="panel"><div class="panel__head"><h3>Allocation tools</h3></div><div class="panel__body">
        <div id="allocation-error" aria-live="polite"></div>
        <div class="form-grid"><div><p class="section-label">Shelter allocation</p>${shelterForm()}</div><div><p class="section-label">Resource allocation</p>${resourceForm()}</div></div>
        <p class="section-label">Current allocations</p><div id="request-allocations">${allocationTable()}</div>
      </div></section>
      <section class="panel"><div class="panel__head"><h3>Decision support</h3></div><div class="panel__body"><div class="action-row">
        <a class="button button--secondary" href="#/coordinator/ai-review/${encodeURIComponent(request.id)}">AI urgency review</a>
        <a class="button button--secondary" href="#/coordinator/duplicates/${encodeURIComponent(request.id)}">Check duplicates</a>
      </div></div></section>
      ${renderEvidencePanel()}
    </div>`;
  bindForms();
  initEvidencePanel(currentId);
}

function showAllocationError(error) {
  document.querySelector("#allocation-error").innerHTML = `<div class="error-message alert" role="alert">${esc(error.message)}</div>`;
  showToast(error.message, "error");
}

function updateHint(form, kind) {
  const host = form.querySelector("[data-remaining]");
  const select = form.elements[kind === "shelter" ? "shelterId" : "resourceId"];
  const quantity = Number(form.elements.quantity.value) || 0;
  const selected = kind === "shelter"
    ? shelters.find(s => s.id === select.value)
    : resources.find(r => r.id === select.value);
  if (!selected) { host.textContent = ""; return; }
  const available = kind === "shelter" ? Number(selected.availableSpaces) : Number(selected.quantityAvailable);
  const remaining = available - quantity;
  host.textContent = remaining >= 0
    ? `Remaining after allocation: ${remaining} ${kind === "shelter" ? "spaces" : esc(selected.unit || "units")}`
    : `Not enough available: short by ${Math.abs(remaining)} ${kind === "shelter" ? "spaces" : esc(selected.unit || "units")}`;
}

function bindForms() {
  on(document.querySelector("#request-status-form"), "submit", async event => {
    event.preventDefault();
    const button = event.currentTarget.querySelector("button");
    button.disabled = true;
    try {
      const next = String(new FormData(event.currentTarget).get("status"));
      if (!window.confirm(`Change request status to ${next}?`)) { button.disabled = false; return; }
      await requestsApi.changeStatus(request.id, { status: next });
      showToast("Request status updated.", "success");
      await load();
    } catch (error) {
      showToast(error.message, "error");
      button.disabled = false;
    }
  });

  for (const kind of ["shelter", "resource"]) {
    const form = document.querySelector(`#${kind}-allocation-form`);
    if (!form) continue;
    on(form, "input", () => updateHint(form, kind));
    on(form, "change", () => updateHint(form, kind));
    on(form, "submit", async event => {
      event.preventDefault();
      const data = new FormData(form);
      const body = {
        [`${kind}Id`]: String(data.get(`${kind}Id`)),
        quantity: Number(data.get("quantity"))
      };
      if (!body.quantity || body.quantity <= 0) {
        showAllocationError(new Error("Enter a quantity greater than zero."));
        return;
      }
      const button = form.querySelector('[type="submit"]');
      button.disabled = true;
      document.querySelector("#allocation-error").innerHTML = "";
      try {
        await (kind === "shelter" ? allocationsApi.allocateShelter(request.id, body) : allocationsApi.allocateResource(request.id, body));
        showToast(`${kind === "shelter" ? "Shelter" : "Resource"} allocated.`, "success");
        await load();
      } catch (error) {
        showAllocationError(error);
        button.disabled = false;
      }
    });
    updateHint(form, kind);
  }

  on(document.querySelector("#coordinator-request-detail"), "click", async event => {
    const button = event.target.closest("[data-auto]");
    if (!button) return;
    button.disabled = true;
    try {
      await (button.dataset.auto === "shelter"
        ? allocationsApi.allocateShelter(request.id)
        : allocationsApi.allocateResource(request.id));
      showToast("Automatic allocation completed.", "success");
      await load();
    } catch (error) {
      showAllocationError(error);
      button.disabled = false;
    }
  });
}

async function load() {
  const host = document.querySelector("#coordinator-request-detail");
  if (!host || !currentId) return;
  host.innerHTML = '<div class="panel__body"><p class="muted">Loading request details…</p></div>';
  clear();
  try {
    const [loadedRequest, loadedShelters, loadedResources, loadedAllocations] = await Promise.all([
      requestsApi.getById(currentId), sheltersApi.list(), resourcesApi.list(), allocationsApi.list(currentId)
    ]);
    request = loadedRequest;
    shelters = Array.isArray(loadedShelters) ? loadedShelters : [];
    resources = Array.isArray(loadedResources) ? loadedResources : [];
    allocations = Array.isArray(loadedAllocations) ? loadedAllocations : [];
    renderDetail();
  } catch (error) {
    host.innerHTML = `<div class="panel__body"><div class="error-message alert">${esc(error.message)}</div><div class="action-row"><a class="button button--secondary" href="#/coordinator/requests">Return to request queue</a></div></div>`;
  }
}

export async function init(params = {}) {
  currentId = params.id;
  if (!currentId || !/^[0-9a-f-]{36}$/i.test(currentId)) {
    document.querySelector("#coordinator-request-detail").innerHTML = '<div class="panel__body"><div class="error-message">The request ID is invalid.</div></div>';
    return;
  }
  await load();
}

export function destroy() {
  clear();
  currentId = null;
  request = null;
}
