import { reportsApi } from "../../api/reports.api.js";
<<<<<<< HEAD
import { esc, fmtDate, loading, empty } from "../phase4-ui.js";

const number = (value, options) => {
  if (value === null || value === undefined || value === "") return "Unavailable";
  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed.toLocaleString(undefined, options) : String(value);
};

const text = value => value === null || value === undefined || value === "" ? "Not available" : String(value);
const dateText = value => value === null || value === undefined || value === "" ? "Not available" : fmtDate(value);

const metric = (label, value, suffix = "") => {
  const display = value === "Unavailable" ? value : `${value}${suffix ? ` ${suffix}` : ""}`;
  return `<article class="metric-card"><span class="muted">${esc(label)}</span><strong>${esc(display)}</strong></article>`;
};
const statusPill = (value, modifier = "") => `<span class="status-pill${modifier ? ` ${modifier}` : ""}">${esc(text(value))}</span>`;
const numCell = (value, options) => esc(number(value, options));
const textCell = value => esc(text(value));

function section(title, body) {
  return `<section class="panel"><header class="panel__head"><h2>${esc(title)}</h2></header><div class="panel__body">${body}</div></section>`;
}

function table(headers, rows) {
  return `<div class="table-wrap"><table class="data-table"><thead><tr>${headers.map(header => `<th scope="col">${esc(header)}</th>`).join("")}</tr></thead><tbody>${rows.map(cells => `<tr>${cells.map(cell => `<td>${cell}</td>`).join("")}</tr>`).join("")}</tbody></table></div>`;
}

function unavailable(result, label) {
  const message = result.status === "rejected"
    ? (result.reason?.message || "The request failed.")
    : "The endpoint returned no data.";
  return `<p class="error-message" role="alert">${esc(label)} unavailable: ${esc(message)}</p>`;
}

function overviewSection(result) {
  const title = "Platform overview";
  if (result.status === "rejected" || !result.value || typeof result.value !== "object") return section(title, unavailable(result, title));
  const data = result.value;
  const requests = data.requests || {};
  const crises = data.crises || {};
  const shelters = data.shelters || {};
  const resources = data.resources || {};
  const volunteers = data.volunteers || {};
  const donations = data.donations || {};
  const percentOptions = { maximumFractionDigits: 2 };
  return section(title, `
    <div class="dashboard-metrics">
      ${metric("Total requests", number(requests.total))}
      ${metric("Pending requests", number(requests.pending))}
      ${metric("Completed requests", number(requests.completed))}
      ${metric("Rejected requests", number(requests.rejected))}
      ${metric("Request completion rate", number(requests.completionRatePercent, percentOptions), "%")}
      ${metric("Active crises", number(crises.active))}
      ${metric("Open shelters", number(shelters.open))}
      ${metric("Shelter capacity", number(shelters.capacity))}
      ${metric("Occupied spaces", number(shelters.occupied))}
      ${metric("Available spaces", number(shelters.availableSpaces))}
      ${metric("Shelter utilisation", number(shelters.utilisationPercent, percentOptions), "%")}
      ${metric("Available resource units", number(resources.availableUnits))}
      ${metric("Low-stock resource items", number(resources.lowStockItems))}
      ${metric("Active volunteers", number(volunteers.active))}
      ${metric("Completed assignments", number(volunteers.completedAssignments))}
      ${metric("Received monetary donations (total)", number(donations.receivedMonetaryTotal, percentOptions))}
    </div>
    <p class="muted">${data.generatedAtUtc ? `Report generated ${esc(dateText(data.generatedAtUtc))}.` : "Report generation time was not provided by the backend."}</p>`);
}

function requestSection(result) {
  const title = "Request status and humanitarian-aid distribution";
  if (result.status === "rejected") return section(title, unavailable(result, title));
  const rows = Array.isArray(result.value) ? result.value : [];
  if (!rows.length) return section(title, empty("No request distribution rows were returned by the backend."));
  return section(title, table(
    ["Status", "Aid needed", "Urgency", "Requests", "People affected"],
    rows.map(row => [
      statusPill(row.status),
      textCell(row.aidNeeded),
      textCell(row.urgency),
      numCell(row.count),
      numCell(row.peopleAffected)
    ])
  ));
}

function resourceSection(result) {
  const title = "Resource status and stock levels";
  if (result.status === "rejected") return section(title, unavailable(result, title));
  const rows = Array.isArray(result.value) ? result.value : [];
  if (!rows.length) return section(title, empty("No resource records were returned by the backend."));
  return section(title, table(
    ["Resource", "Category", "Unit", "Available", "Reorder level", "Stock status", "Storage location", ""],
    rows.map(row => [
      textCell(row.name),
      textCell(row.category),
      textCell(row.unit),
      numCell(row.available),
      numCell(row.reorderLevel),
      row.isLowStock === true ? statusPill("Low stock", "status-pill--rejected") : statusPill("Normal", "status-pill--completed"),
      textCell(row.storageLocation),
      row.id ? `<a href="#/coordinator/resources/${esc(encodeURIComponent(String(row.id)))}">Details</a>` : "&mdash;"
    ])
  ));
}

function volunteerSection(result) {
  const title = "Volunteer status and assignments";
  if (result.status === "rejected") return section(title, unavailable(result, title));
  const rows = Array.isArray(result.value) ? result.value : [];
  if (!rows.length) return section(title, empty("No volunteer records were returned by the backend."));
  return section(title, table(
    ["Volunteer ID", "Status", "Assignments", "Completed assignments", "Verified assignments", ""],
    rows.map(row => [
      textCell(row.id),
      statusPill(row.status),
      numCell(row.assignments),
      numCell(row.completedAssignments),
      numCell(row.verifiedAssignments),
      row.id ? `<a href="#/coordinator/volunteers/${esc(encodeURIComponent(String(row.id)))}">Details</a>` : "&mdash;"
    ])
  ));
}

const statusValues = ["Submitted", "UnderReview", "Approved", "Rejected", "InProgress", "Completed"];
const urgencyValues = ["Low", "Medium", "High", "Critical"];
const aidValues = ["Food", "Water", "Medicine", "Clothing", "Shelter", "Hygiene", "Other"];
let requestFilters = {};
let filterListener = null;

function filterForm() {
  return `<section class="panel"><div class="panel__head"><div><p class="section-label">Request distribution</p><h2>Filter request report</h2></div></div><div class="panel__body">
    <form id="report-filter" class="filter-bar">
      <label class="form-field"><span>Status</span><select name="status"><option value="">All</option>${statusValues.map(value => `<option value="${esc(value)}">${esc(value)}</option>`).join("")}</select></label>
      <label class="form-field"><span>Urgency</span><select name="urgency"><option value="">All</option>${urgencyValues.map(value => `<option value="${esc(value)}">${esc(value)}</option>`).join("")}</select></label>
      <label class="form-field"><span>Aid type</span><select name="aidNeeded"><option value="">All</option>${aidValues.map(value => `<option value="${esc(value)}">${esc(value)}</option>`).join("")}</select></label>
      <label class="form-field"><span>From (local time)</span><input name="fromUtc" type="datetime-local"></label>
      <label class="form-field"><span>To (local time)</span><input name="toUtc" type="datetime-local"></label>
      <div class="action-row"><button class="button" type="submit">Apply filters</button><button class="button button--secondary" type="reset">Clear</button></div>
    </form>
  </div></section>`;
}

function toUtc(value) {
  if (!value) return undefined;
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? undefined : date.toISOString();
}

export function render() {
  return `<section class="page-heading"><h1>Operational reports</h1><p>Platform metrics and operational distributions taken directly from the report endpoints.</p></section>
    ${filterForm()}
    <div id="reports-content" class="workspace-grid" aria-live="polite">${loading("Loading operational reports…")}</div>`;
}

export async function init() {
  const host = document.querySelector("#reports-content");
  const form = document.querySelector("#report-filter");
  if (!host || !form) return;

  async function load() {
    host.innerHTML = loading("Loading operational reports…");
    const [overviewResult, requestsResult, resourcesResult, volunteersResult] = await Promise.allSettled([
      reportsApi.getOverview(),
      reportsApi.getRequestSummary(requestFilters),
      reportsApi.getResourceReport(),
      reportsApi.getVolunteerReport()
    ]);
    const sources = [
      ["Overview", overviewResult],
      ["Request summary", requestsResult],
      ["Resource report", resourcesResult],
      ["Volunteer report", volunteersResult]
    ];
    const failures = sources
      .filter(([, result]) => result.status === "rejected")
      .map(([label, result]) => `${label}: ${result.reason?.message || "The request failed."}`);
    const applied = Object.entries(requestFilters).filter(([, value]) => value).map(([key, value]) => `${key}: ${value}`);
    host.innerHTML = `${failures.length ? `<div class="alert" role="alert">Some report sources could not be loaded. ${esc(failures.join(" "))}</div>` : ""}
      ${overviewSection(overviewResult)}
      ${requestSection(requestsResult)}
      ${resourceSection(resourcesResult)}
      ${volunteerSection(volunteersResult)}
      <p class="muted">${applied.length ? `Active request filters — ${esc(applied.join(", "))}. ` : ""}Values, statuses and counts are shown as returned by the backend; no estimates are added.</p>`;
  }

  const onSubmit = async event => {
    event.preventDefault();
    const data = new FormData(form);
    requestFilters = {
      status: String(data.get("status") || ""),
      urgency: String(data.get("urgency") || ""),
      aidNeeded: String(data.get("aidNeeded") || ""),
      fromUtc: toUtc(data.get("fromUtc")),
      toUtc: toUtc(data.get("toUtc"))
    };
    await load();
  };
  const onReset = async () => {
    requestFilters = {};
    setTimeout(load, 0);
  };
  form.addEventListener("submit", onSubmit);
  form.addEventListener("reset", onReset);
  filterListener = () => {
    form.removeEventListener("submit", onSubmit);
    form.removeEventListener("reset", onReset);
  };

  await load();
}

export function destroy() {
  filterListener?.();
  filterListener = null;
  requestFilters = {};
}
=======
import { escapeHtml } from "../../utils/dom.js";

const fmt = value => value == null ? "Unavailable" : Number(value).toLocaleString();
const dateText = value => { const d = new Date(value); return Number.isNaN(d.getTime()) ? "Unknown" : d.toLocaleDateString(); };
function metric(label,value,note="") { return `<article class="metric-card"><span class="metric-label">${escapeHtml(label)}</span><strong>${escapeHtml(fmt(value))}</strong>${note ? `<small>${escapeHtml(note)}</small>` : ""}</article>`; }
function barList(rows,labelKey,valueKey) {
  if (!rows.length) return '<p class="empty-state">No report rows were returned for this selection.</p>';
  const max = Math.max(1,...rows.map(row=>Number(row[valueKey])||0));
  return `<div class="bar-list">${rows.map(row=>{const value=Number(row[valueKey])||0;return `<div class="bar-row"><div class="bar-row-heading"><span>${escapeHtml(row[labelKey] ?? "Unspecified")}</span><strong>${fmt(value)}</strong></div><div class="bar-track"><span style="width:${Math.max(0,Math.min(100,value/max*100))}%"></span></div></div>`;}).join("")}</div>`;
}
export function render() {
  return `<section class="page-heading"><div><h1>Reports and decision support</h1><p>Operational summaries generated from current backend records. Filters apply to the request report.</p></div></section>
    <section class="panel"><div class="panel-heading-row"><div><h2>Request report filters</h2><p>Choose an optional date range.</p></div></div><form id="report-filter" class="filter-form"><div class="form-field"><label for="report-from">From date</label><input id="report-from" name="from" type="date"></div><div class="form-field"><label for="report-to">To date</label><input id="report-to" name="to" type="date"></div><div class="form-actions"><button class="button" type="submit">Apply filters</button><button class="button button--secondary" id="report-reset" type="button">Clear</button></div></form><div id="report-filter-error"></div></section>
    <div id="reports-workspace"><div class="loader"><span class="loader__indicator"></span>Loading reports…</div></div>`;
}
export async function init() {
  const host=document.querySelector("#reports-workspace");
  const form=document.querySelector("#report-filter");
  const error=document.querySelector("#report-filter-error");
  async function load(filters={}) {
    host.innerHTML='<div class="loader"><span class="loader__indicator"></span>Refreshing reports…</div>';
    const results=await Promise.allSettled([reportsApi.getOverview(),reportsApi.getRequestSummary(filters),reportsApi.getResourceReport(),reportsApi.getVolunteerReport()]);
    const [overviewR,requestsR,resourcesR,volunteersR]=results;
    if(results.every(x=>x.status==="rejected")) {
      host.innerHTML=`<div class="error-message">${escapeHtml(results.map(x=>x.reason?.message).join(" "))}</div>`;return;
    }
    const overview=overviewR.status==="fulfilled"?overviewR.value:null;
    const requests=requestsR.status==="fulfilled"&&Array.isArray(requestsR.value)?requestsR.value:[];
    const resources=resourcesR.status==="fulfilled"&&Array.isArray(resourcesR.value)?resourcesR.value:[];
    const volunteers=volunteersR.status==="fulfilled"&&Array.isArray(volunteersR.value)?volunteersR.value:[];
    const failures=results.map((r,i)=>r.status==="rejected"?["Overview","Request report","Resource report","Volunteer report"][i]+": "+r.reason.message:null).filter(Boolean);
    const byStatus=Object.groupBy ? Object.groupBy(requests,r=>r.status) : requests.reduce((acc,row)=>{(acc[row.status]??=[]).push(row);return acc;},{});
    const statusRows=Object.entries(byStatus).map(([status,rows])=>({status,count:rows.reduce((sum,row)=>sum+Number(row.count||0),0)}));
    const low=resources.filter(x=>x.isLowStock);
    host.innerHTML=`${failures.length?`<div class="alert">${escapeHtml(failures.join(" · "))}</div>`:""}
      ${overview?`<section class="metric-grid">${metric("All requests",overview.requests?.total)}${metric("Pending review",overview.requests?.pending)}${metric("Completed requests",overview.requests?.completed)}${metric("Active crises",overview.crises?.active)}${metric("Open shelter spaces",overview.shelters?.availableSpaces)}${metric("Low-stock resources",overview.resources?.lowStockItems)}${metric("Active volunteers",overview.volunteers?.active)}${metric("Received donations",overview.donations?.receivedMonetaryTotal,"Monetary total reported by backend")}</section>`:""}
      <div class="report-grid"><section class="panel"><h2>Requests by status</h2>${requestsR.status==="fulfilled"?barList(statusRows,"status","count"):'<p class="empty-state">Request report unavailable.</p>'}</section>
      <section class="panel"><h2>Requests by urgency</h2>${requestsR.status==="fulfilled"?barList(requests.reduce((acc,row)=>{const key=row.urgency||"Unspecified";const found=acc.find(x=>x.urgency===key);if(found)found.count+=Number(row.count||0);else acc.push({urgency:key,count:Number(row.count||0)});return acc;},[]),"urgency","count"):'<p class="empty-state">Request report unavailable.</p>'}</section></div>
      <section class="panel"><div class="panel-heading-row"><div><h2>Resource inventory</h2><p>Current stock and reorder indicators.</p></div><span class="status-pill ${low.length?"status-pill--pending":"status-pill--completed"}">${low.length} low-stock</span></div>
      ${resourcesR.status==="fulfilled"?(resources.length?`<div class="table-wrap"><table><thead><tr><th>Resource</th><th>Category</th><th>Available</th><th>Reorder level</th><th>Storage location</th><th>Status</th></tr></thead><tbody>${resources.map(r=>`<tr><td>${escapeHtml(r.name)}</td><td>${escapeHtml(r.category)}</td><td>${escapeHtml(r.available)} ${escapeHtml(r.unit)}</td><td>${escapeHtml(r.reorderLevel)}</td><td>${escapeHtml(r.storageLocation||"Not specified")}</td><td><span class="status-pill ${r.isLowStock?"status-pill--pending":"status-pill--completed"}">${r.isLowStock?"Low stock":"In range"}</span></td></tr>`).join("")}</tbody></table></div>`:'<p class="empty-state">No resource records were returned.</p>'):'<p class="empty-state">Resource report unavailable.</p>'}</section>
      <section class="panel"><h2>Volunteer assignment summary</h2>${volunteersR.status==="fulfilled"?(volunteers.length?`<div class="table-wrap"><table><thead><tr><th>Volunteer ID</th><th>Status</th><th>Assignments</th><th>Completed</th><th>Verified</th></tr></thead><tbody>${volunteers.map(v=>`<tr><td>${escapeHtml(v.id)}</td><td>${escapeHtml(v.status)}</td><td>${escapeHtml(v.assignments)}</td><td>${escapeHtml(v.completedAssignments)}</td><td>${escapeHtml(v.verifiedAssignments)}</td></tr>`).join("")}</tbody></table></div>`:'<p class="empty-state">No volunteer report rows were returned.</p>'):'<p class="empty-state">Volunteer report unavailable.</p>'}</section>
      <p class="muted data-timestamp">${overview?.generatedAtUtc?`Overview generated ${escapeHtml(new Date(overview.generatedAtUtc).toLocaleString())}.`:"Report values are returned by the live API. No sample values are inserted."}</p>`;
  }
  form?.addEventListener("submit",event=>{
    event.preventDefault();error.innerHTML="";
    const from=form.elements.namedItem("from").value,to=form.elements.namedItem("to").value;
    if(from&&to&&from>to){error.innerHTML='<p class="error-message">The start date must be on or before the end date.</p>';return;}
    const filters={};
    if(from)filters.fromUtc=new Date(`${from}T00:00:00`).toISOString();
    if(to){const end=new Date(`${to}T00:00:00`);end.setDate(end.getDate()+1);filters.toUtc=end.toISOString();}
    load(filters);
  });
  document.querySelector("#report-reset")?.addEventListener("click",()=>{form.reset();error.innerHTML="";load();});
  await load();
}
export function destroy() {}
>>>>>>> 20de1a7758d2e7f1078c48dc5e66865b55f36679
