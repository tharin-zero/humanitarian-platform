import { reportsApi } from "../../api/reports.api.js";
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

export function destroy() {}
