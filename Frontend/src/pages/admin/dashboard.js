import { reportsApi } from "../../api/reports.api.js";
<<<<<<< HEAD
import { authService } from "../../services/auth.service.js";
import { esc, fmtDate, loading } from "../phase4-ui.js";

const number = (value, options) => {
  if (value === null || value === undefined || value === "") return "Unavailable";
  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed.toLocaleString(undefined, options) : String(value);
};

const metric = (label, value, suffix = "") => {
  const display = value === "Unavailable" ? value : `${value}${suffix ? ` ${suffix}` : ""}`;
  return `<article class="metric-card"><span class="muted">${esc(label)}</span><strong>${esc(display)}</strong></article>`;
};

function currentIdentity() {
  try {
    const user = authService.getCurrentUser();
    if (!user) return "Session details are unavailable.";
    const name = user.fullName || user.email || "Authenticated user";
    return `${name} · ${user.role || "Role unavailable"}`;
  } catch {
    return "Session details are unavailable.";
  }
}

function overview(data) {
  const requests = data.requests || {};
  const crises = data.crises || {};
  const shelters = data.shelters || {};
  const resources = data.resources || {};
  const volunteers = data.volunteers || {};
  const donations = data.donations || {};
  const percentOptions = { maximumFractionDigits: 2 };
  return `<div class="dashboard-metrics">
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
    <p class="muted">${data.generatedAtUtc ? `Report generated ${esc(fmtDate(data.generatedAtUtc))}.` : "Report generation time was not provided by the backend."}</p>`;
}

export function render() {
  return `<section class="page-heading"><h1>Administration</h1><p>Platform-wide overview from the reports endpoint.</p><p class="muted">Signed in as ${esc(currentIdentity())}</p></section>
    <section class="panel" id="admin-overview" aria-live="polite"><header class="panel__head"><h2>Platform overview</h2></header><div class="panel__body">${loading("Loading platform overview…")}</div></section>
    <section class="panel"><header class="panel__head"><h2>Administrative workspaces</h2></header><div class="panel__body"><div class="action-row">
      <a class="button" href="#/admin/users">User role management — /admin/users</a>
      <a class="button button--secondary" href="#/coordinator/dashboard">Coordinator dashboard — /coordinator/dashboard</a>
      <a class="button button--secondary" href="#/coordinator/audit">Audit history — /coordinator/audit</a>
      <a class="button button--secondary" href="#/coordinator/reports">Operational reports — /coordinator/reports</a>
    </div></div></section>
    <section class="panel"><header class="panel__head"><h2>About this overview</h2></header><div class="panel__body"><p class="muted">Only metrics returned by the overview endpoint are shown. The endpoint does not provide an activity feed, so none is displayed.</p></div></section>`;
}

export async function init() {
  const host = document.querySelector("#admin-overview");
  if (!host) return;
  const write = body => {
    host.innerHTML = `<header class="panel__head"><h2>Platform overview</h2></header><div class="panel__body">${body}</div>`;
  };
  try {
    const data = await reportsApi.getOverview();
    if (!data || typeof data !== "object") {
      write(`<div class="alert" role="status">The overview endpoint returned no data.</div>`);
      return;
    }
    write(overview(data));
  } catch (error) {
    write(`<div class="error-message" role="alert">${esc(error?.message || "The platform overview could not be loaded.")}</div><p class="muted">No metrics are shown because the overview request failed.</p>`);
  }
}

=======
import { escapeHtml } from "../../utils/dom.js";

const number = value => value == null ? "Unavailable" : Number(value).toLocaleString();
function metric(label, value, note) {
  return `<article class="metric-card"><span class="metric-label">${escapeHtml(label)}</span><strong>${escapeHtml(number(value))}</strong><small>${escapeHtml(note)}</small></article>`;
}
export function render() {
  return `<section class="page-heading"><div><h1>System administration</h1><p>Platform-wide operational indicators from the reporting service.</p></div><a class="button button--secondary" href="#/admin/users">Manage user roles</a></section>
    <div id="admin-overview"><div class="loader"><span class="loader__indicator"></span>Loading system overview…</div></div>`;
}
export async function init() {
  const host = document.querySelector("#admin-overview");
  try {
    const data = await reportsApi.getOverview();
    host.innerHTML = `<section class="metric-grid">
      ${metric("Assistance requests",data.requests?.total,"All recorded requests")}
      ${metric("Awaiting review",data.requests?.pending,"Submitted or under review")}
      ${metric("Active crisis events",data.crises?.active,"Currently active")}
      ${metric("Active volunteers",data.volunteers?.active,"Volunteer records marked active")}
      ${metric("Open shelter spaces",data.shelters?.availableSpaces,"Capacity less current occupancy")}
      ${metric("Available resource units",data.resources?.availableUnits,"Across registered inventory")}
      ${metric("Low-stock resources",data.resources?.lowStockItems,"At or below reorder level")}
      ${metric("Received monetary donations",data.donations?.receivedMonetaryTotal == null ? null : Number(data.donations.receivedMonetaryTotal).toLocaleString(undefined,{maximumFractionDigits:2}),"Received monetary donations")}
    </section>
    <section class="panel"><div class="panel-heading-row"><div><h2>Request completion</h2><p>Calculated from the backend report.</p></div><strong class="panel-highlight">${escapeHtml(data.requests?.completionRatePercent ?? 0)}%</strong></div><div class="progress-track"><span style="width:${Math.max(0,Math.min(100,Number(data.requests?.completionRatePercent)||0))}%"></span></div><p class="muted">${escapeHtml(number(data.requests?.completed))} completed of ${escapeHtml(number(data.requests?.total))} total requests.</p></section>
    <section class="quick-links"><a class="button" href="#/coordinator/reports">Open operational reports</a><a class="button button--secondary" href="#/coordinator/audit">Review audit history</a><a class="button button--secondary" href="#/admin/users">Change a user role</a></section>
    <p class="muted data-timestamp">${data.generatedAtUtc ? `Report generated ${escapeHtml(new Date(data.generatedAtUtc).toLocaleString())}.` : "Live values supplied by the reporting API."}</p>`;
  } catch (error) {
    host.innerHTML = `<div class="error-message">${escapeHtml(error.message)}<p>Check the API connection and your administrator account permissions.</p></div>`;
  }
}
>>>>>>> 20de1a7758d2e7f1078c48dc5e66865b55f36679
export function destroy() {}
