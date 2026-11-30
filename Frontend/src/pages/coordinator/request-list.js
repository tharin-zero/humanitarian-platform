import { requestsApi } from "../../api/requests.api.js";
import { esc, fmtDate } from "../phase4-ui.js";

const STATUSES = ["Submitted", "UnderReview", "Approved", "Rejected", "InProgress", "Completed"];
const URGENCIES = ["Low", "Medium", "High", "Critical"];
const AID_TYPES = ["Food", "Water", "Medicine", "Clothing", "Shelter", "Hygiene", "Other"];

let state = null;
let listeners = [];

const options = (values, selected = "") => values.map(value =>
  `<option value="${esc(value)}" ${value === selected ? "selected" : ""}>${esc(value)}</option>`).join("");

export function renderRequestList({ title = "Incoming assistance requests", subtitle = "Filter, page through and open requests without copying IDs.", queueOnly = false } = {}) {
  return `<section class="page-heading"><p class="page-heading__eyebrow">Coordination centre</p><h1>${esc(title)}</h1><p>${esc(subtitle)}</p></section>
    <section class="panel"><div class="panel__head"><div><p class="section-label">Request queue</p><h2>Filter requests</h2></div></div><div class="panel__body">
      <form id="request-list-filter" class="filter-bar">
        ${queueOnly ? "" : `<label class="form-field"><span>Status</span><select name="status"><option value="">All</option>${options(STATUSES)}</select></label>`}
        <label class="form-field"><span>Urgency</span><select name="urgency"><option value="">All</option>${options(URGENCIES)}</select></label>
        <label class="form-field"><span>Aid type</span><select name="aidNeeded"><option value="">All</option>${options(AID_TYPES)}</select></label>
        <label class="form-field"><span>Rows per page</span><select name="pageSize"><option>10</option><option selected>25</option><option>50</option><option>100</option></select></label>
        <div class="action-row"><button class="button" type="submit">Apply</button><button class="button button--secondary" type="reset">Reset</button></div>
      </form>
    </div></section>
    <section class="panel"><div class="panel__head"><div><p class="section-label">Results</p><h2>Requests</h2></div><span id="request-list-summary" class="muted"></span></div>
      <div class="panel__body"><div id="request-list-rows" aria-live="polite"><p class="muted">Loading requests…</p></div></div>
      <div class="panel__body"><div class="action-row"><button id="request-list-prev" class="button button--secondary" type="button">Previous</button><span id="request-list-page" class="muted"></span><button id="request-list-next" class="button button--secondary" type="button">Next</button></div></div>
    </section>
    <section class="panel"><div class="panel__head"><h2>Open by ID</h2></div><div class="panel__body">
      <form id="request-lookup" class="filter-bar"><label class="form-field"><span>Assistance request ID</span><input name="id" placeholder="xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx" required pattern="[0-9a-fA-F-]{36}"></label>
        <div class="action-row"><button class="button button--secondary" type="submit">Open request</button></div><span id="request-lookup-result" class="muted"></span>
      </form>
    </div></section>`;
}

function row(item) {
  const id = esc(item.id);
  return `<tr>
    <td><a href="#/coordinator/requests/${encodeURIComponent(item.id)}">${esc(item.title)}</a>${item.requestedByName ? `<br><small class="muted">${esc(item.requestedByName)}</small>` : ""}</td>
    <td><span class="status-pill status-pill--${esc(String(item.status).toLowerCase())}">${esc(item.status)}</span></td>
    <td>${esc(item.urgency)}</td><td>${esc(item.aidNeeded)}</td><td>${esc(item.peopleAffected)}</td>
    <td>${esc(fmtDate(item.createdAt))}</td>
    <td><div class="action-row"><a class="button button--secondary" href="#/coordinator/requests/${encodeURIComponent(item.id)}">Open</a><a class="button button--secondary" href="#/coordinator/ai-review/${encodeURIComponent(item.id)}">AI review</a></div></td>
  </tr>`;
}

export async function initRequestList({ queueOnly = false } = {}) {
  destroyRequestList();
  state = { page: 1, pageSize: 25, filters: {}, queueOnly, items: [], totalPages: 0, totalCount: 0 };

  const form = document.querySelector("#request-list-filter");
  const rowsHost = document.querySelector("#request-list-rows");
  if (!form || !rowsHost) return;

  async function load() {
    rowsHost.innerHTML = '<p class="muted">Loading requests…</p>';
    try {
      if (state.queueOnly) {
        const [submitted, underReview] = await Promise.all([
          requestsApi.listAll({ status: "Submitted", pageSize: 100 }),
          requestsApi.listAll({ status: "UnderReview", pageSize: 100 })
        ]);
        let all = [...(submitted.items || []), ...(underReview.items || [])];
        const { status, urgency, aidNeeded } = state.filters;
        all = all.filter(item =>
          (!urgency || item.urgency === urgency) && (!aidNeeded || item.aidNeeded === aidNeeded));
        all.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));
        state.totalCount = all.length;
        state.totalPages = Math.max(1, Math.ceil(all.length / state.pageSize));
        state.items = all.slice((state.page - 1) * state.pageSize, state.page * state.pageSize);
      } else {
        const data = await requestsApi.listAll({ ...state.filters, page: state.page, pageSize: state.pageSize });
        state.items = data.items || [];
        state.totalCount = data.totalCount || 0;
        state.totalPages = data.totalPages || 0;
      }
      rowsHost.innerHTML = state.items.length
        ? `<div class="table-wrap"><table class="data-table"><thead><tr><th scope="col">Title</th><th scope="col">Status</th><th scope="col">Urgency</th><th scope="col">Aid</th><th scope="col">People</th><th scope="col">Created</th><th scope="col">Actions</th></tr></thead><tbody>${state.items.map(row).join("")}</tbody></table></div>`
        : '<div class="empty-state">No requests matched these filters.</div>';
      const summary = document.querySelector("#request-list-summary");
      if (summary) summary.textContent = `${state.totalCount} request${state.totalCount === 1 ? "" : "s"} found`;
      const pageLabel = document.querySelector("#request-list-page");
      if (pageLabel) pageLabel.textContent = `Page ${state.page} of ${state.totalPages}`;
      document.querySelector("#request-list-prev").disabled = state.page <= 1;
      document.querySelector("#request-list-next").disabled = state.page >= state.totalPages;
    } catch (error) {
      rowsHost.innerHTML = `<div class="error-message alert" role="alert">${esc(error.message)}</div>`;
    }
  }

  const onSubmit = async event => {
    event.preventDefault();
    const data = new FormData(form);
    state.filters = {
      status: String(data.get("status") || ""),
      urgency: String(data.get("urgency") || ""),
      aidNeeded: String(data.get("aidNeeded") || "")
    };
    state.pageSize = Number(data.get("pageSize")) || 25;
    state.page = 1;
    await load();
  };
  const onReset = async () => {
    state.filters = {};
    state.page = 1;
    setTimeout(load, 0);
  };
  const onPrev = async () => { if (state.page > 1) { state.page--; await load(); } };
  const onNext = async () => { if (state.page < state.totalPages) { state.page++; await load(); } };
  const onLookup = event => {
    event.preventDefault();
    const data = new FormData(event.currentTarget);
    const id = String(data.get("id") || "").trim();
    const result = document.querySelector("#request-lookup-result");
    if (!/^[0-9a-f-]{36}$/i.test(id)) {
      result.textContent = "Enter a valid request ID.";
      return;
    }
    window.location.hash = `/coordinator/requests/${encodeURIComponent(id)}`;
  };

  form.addEventListener("submit", onSubmit);
  form.addEventListener("reset", onReset);
  document.querySelector("#request-list-prev").addEventListener("click", onPrev);
  document.querySelector("#request-list-next").addEventListener("click", onNext);
  document.querySelector("#request-lookup").addEventListener("submit", onLookup);
  listeners.push(
    () => form.removeEventListener("submit", onSubmit),
    () => form.removeEventListener("reset", onReset),
    () => document.querySelector("#request-list-prev")?.removeEventListener("click", onPrev),
    () => document.querySelector("#request-list-next")?.removeEventListener("click", onNext),
    () => document.querySelector("#request-lookup")?.removeEventListener("submit", onLookup)
  );

  await load();
}

export function destroyRequestList() {
  for (const remove of listeners) remove();
  listeners = [];
  state = null;
}
