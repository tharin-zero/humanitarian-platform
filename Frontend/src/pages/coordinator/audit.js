import { auditApi } from "../../api/audit.api.js";
import { escapeHtml } from "../../utils/dom.js";

let currentPage = 1;
let currentFilter = { pageSize: 25 };
let listeners = [];
const date = value => { const d = new Date(value); return Number.isNaN(d.getTime()) ? "Unknown" : d.toLocaleString(); };
const toUtc = value => {
  if (!value) return undefined;
  const d = new Date(value);
  return Number.isNaN(d.getTime()) ? undefined : d.toISOString();
};
const on = (target, event, handler) => {
  if (!target) return;
  target.addEventListener(event, handler);
  listeners.push(() => target.removeEventListener(event, handler));
};

export function render() {
  return `<section class="page-heading"><p class="page-heading__eyebrow">Coordination centre</p><h1>Audit history</h1><p>Coordinator and administrator audit events available to the current account.</p></section>
    <section class="panel"><div class="panel__head"><div><p class="section-label">Traceability</p><h2>Filter audit events</h2></div></div><div class="panel__body">
      <form id="audit-filter" class="filter-bar form-row">
        <label class="form-field" for="audit-action"><span>Action</span><input id="audit-action" name="action" placeholder="e.g. AiRecommendationReviewed"></label>
        <label class="form-field" for="audit-entity"><span>Entity type</span><input id="audit-entity" name="entityType" placeholder="e.g. AssistanceRequest"></label>
        <label class="form-field" for="audit-actor"><span>Actor ID</span><input id="audit-actor" name="performedByUserId" placeholder="xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"></label>
        <label class="form-field" for="audit-from"><span>From (local time)</span><input id="audit-from" name="fromUtc" type="datetime-local"></label>
        <label class="form-field" for="audit-to"><span>To (local time)</span><input id="audit-to" name="toUtc" type="datetime-local"></label>
        <label class="form-field" for="audit-page-size"><span>Rows per page</span><select id="audit-page-size" name="pageSize"><option>25</option><option>50</option><option>100</option></select></label>
        <div class="action-row"><button class="button" type="submit">Apply filters</button><button class="button button--secondary" type="reset">Clear</button></div>
      </form>
    </div></section>
    <section id="audit-list" class="panel"><div class="panel__body"><p class="muted">Loading audit history…</p></div></section>
    <section class="panel"><div class="panel__body"><div class="action-row"><button id="audit-prev" class="button button--secondary" disabled>Previous</button><span id="audit-page-label" class="muted"></span><button id="audit-next" class="button button--secondary" disabled>Next</button></div></div></section>`;
}

async function load() {
  const host = document.querySelector("#audit-list");
  if (!host) return;
  host.innerHTML = '<div class="panel__body"><p class="muted">Loading audit history…</p></div>';
  try {
    const data = await auditApi.list({ page: currentPage, ...currentFilter });
    const items = data.items || [];
    host.innerHTML = `<div class="panel__head"><h2>Audit events</h2></div><div class="panel__body">${items.length
      ? `<div class="table-wrap"><table class="data-table"><thead><tr><th scope="col">Action</th><th scope="col">Entity</th><th scope="col">Entity ID</th><th scope="col">Actor</th><th scope="col">Details</th><th scope="col">Occurred</th></tr></thead><tbody>${items.map(x => {
        const actor = x.performedByName || x.performedByUserId || "System";
        return `<tr><td>${escapeHtml(x.action)}</td><td>${escapeHtml(x.entityType)}</td><td>${escapeHtml(x.entityId)}</td><td>${escapeHtml(actor)}${x.performedByRole ? `<br><small class="muted">${escapeHtml(x.performedByRole)}</small>` : ""}</td><td>${escapeHtml(x.details)}</td><td>${escapeHtml(date(x.occurredAt))}</td></tr>`;
      }).join("")}</tbody></table></div>`
      : '<div class="empty-state">No audit events matched these filters.</div>'}</div>`;
    const label = document.querySelector("#audit-page-label");
    if (label) label.textContent = `Page ${data.page} of ${data.totalPages} · ${data.totalCount} events`;
    document.querySelector("#audit-prev").disabled = data.page <= 1;
    document.querySelector("#audit-next").disabled = data.page >= data.totalPages;
  } catch (error) {
    host.innerHTML = `<div class="panel__body"><div class="error-message alert" role="alert">${escapeHtml(error.message)}</div></div>`;
    const label = document.querySelector("#audit-page-label");
    if (label) label.textContent = "Audit data unavailable";
    document.querySelector("#audit-prev").disabled = true;
    document.querySelector("#audit-next").disabled = true;
  }
}

function applyQuery(params = {}) {
  const query = params.query || {};
  const form = document.querySelector("#audit-filter");
  if (!form) return;
  if (query.entityType) form.elements.entityType.value = query.entityType;
  if (query.action) form.elements.action.value = query.action;
  if (query.fromUtc) form.elements.fromUtc.value = query.fromUtc;
  if (query.toUtc) form.elements.toUtc.value = query.toUtc;
  currentFilter = {
    action: String(form.elements.action.value || "").trim(),
    entityType: String(form.elements.entityType.value || "").trim(),
    performedByUserId: String(form.elements.performedByUserId.value || "").trim(),
    fromUtc: toUtc(form.elements.fromUtc.value),
    toUtc: toUtc(form.elements.toUtc.value),
    pageSize: Number(form.elements.pageSize.value) || 25
  };
}

export async function init(params = {}) {
  for (const remove of listeners) remove();
  listeners = [];
  currentPage = 1;
  applyQuery(params);
  const form = document.querySelector("#audit-filter");
  on(form, "submit", async event => {
    event.preventDefault();
    const data = new FormData(form);
    currentPage = 1;
    currentFilter = {
      action: String(data.get("action") || "").trim(),
      entityType: String(data.get("entityType") || "").trim(),
      performedByUserId: String(data.get("performedByUserId") || "").trim(),
      fromUtc: toUtc(data.get("fromUtc")),
      toUtc: toUtc(data.get("toUtc")),
      pageSize: Number(data.get("pageSize")) || 25
    };
    await load();
  });
  on(form, "reset", () => { currentPage = 1; currentFilter = { pageSize: 25 }; setTimeout(load, 0); });
  on(document.querySelector("#audit-prev"), "click", async () => { if (currentPage > 1) { currentPage--; await load(); } });
  on(document.querySelector("#audit-next"), "click", async () => { currentPage++; await load(); });
  await load();
}

export function destroy() {
  for (const remove of listeners) remove();
  listeners = [];
  currentFilter = { pageSize: 25 };
}
