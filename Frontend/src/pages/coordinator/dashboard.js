import { reportsApi } from "../../api/reports.api.js";
import { crisisApi } from "../../api/crisis.api.js";
import { auditApi } from "../../api/audit.api.js";
import { escapeHtml } from "../../utils/dom.js";

const fmt = value => Number(value ?? 0).toLocaleString();
const date = value => { const d = new Date(value); return Number.isNaN(d.getTime()) ? "Unknown date" : d.toLocaleString(); };
function card(label, value, note = "") { return `<article class="metric-card request-card"><div class="request-card__top"><h3>${escapeHtml(label)}</h3></div><p class="dashboard-number">${escapeHtml(value == null ? "Unavailable" : fmt(value))}</p>${note ? `<small class="muted">${escapeHtml(note)}</small>` : ""}</article>`; }
export function render() {
  return `<section class="page-heading"><p class="page-heading__eyebrow">Coordination centre</p><h1>Coordinator dashboard</h1><p>Emergency coordination overview from the platform records.</p></section>
    <section class="panel"><div class="panel__head"><div><p class="section-label">Operations</p><h2>Quick actions</h2></div></div><div class="panel__body"><div class="quick-links"><a class="button" href="#/coordinator/requests">Review incoming requests</a><a class="button button--secondary" href="#/coordinator/ai-review">AI review queue</a><a class="button button--secondary" href="#/coordinator/donations">Donations and campaigns</a><a class="button button--secondary" href="#/coordinator/reports">Operational reports</a></div></div></section>
    <section id="coord-dashboard" class="panel"><div class="panel__body"><p class="muted">Loading coordination data…</p></div></section>`;
}
export async function init() {
  const host = document.querySelector("#coord-dashboard");
  const results = await Promise.allSettled([reportsApi.getOverview(), reportsApi.getRequestSummary(), crisisApi.getAll(), auditApi.list({ page: 1, pageSize: 5, action: "AiRecommendationReviewed" })]);
  const [overviewResult, summaryResult, crisesResult, auditResult] = results;
  const errors = results.filter(x => x.status === "rejected").map(x => x.reason?.message || "A dashboard data source failed.");
  const overview = overviewResult.status === "fulfilled" ? overviewResult.value : null;
  const summaries = summaryResult.status === "fulfilled" && Array.isArray(summaryResult.value) ? summaryResult.value : [];
  const crises = crisesResult.status === "fulfilled" && Array.isArray(crisesResult.value) ? crisesResult.value : [];
  const decisions = auditResult.status === "fulfilled" ? (auditResult.value?.items || []) : [];
  if (results.every(result => result.status === "rejected")) {
    host.innerHTML = `<div class="error-message">${escapeHtml(errors.join(" ") || "Dashboard data is unavailable.")}</div>`;
    return;
  }
  const statusCounts = summaries.reduce((acc, item) => { acc[item.status] = (acc[item.status] || 0) + Number(item.count || 0); return acc; }, {});
  host.innerHTML = `${errors.length ? `<div class="alert">Some dashboard data could not be loaded: ${escapeHtml(errors.join(" "))}</div>` : ""}
    <div class="panel__head"><div><p class="section-label">Live overview</p><h2>Request overview</h2></div></div>
    <div class="panel__body"><div class="metrics-grid">
      ${card("Total requests", overview?.requests?.total)}${card("Awaiting review", overview?.requests?.pending)}${card("Active crises", overview?.crises?.active ?? (crisesResult.status === "fulfilled" ? crises.filter(c => c.isActive).length : null))}${card("Completed", overview?.requests?.completed)}
    </div>
    <section class="panel"><div class="panel__head"><h3>Request status distribution</h3></div><div class="panel__body">${summaryResult.status === "fulfilled" ? `<div class="status-summary">${["Submitted","UnderReview","Approved","Rejected","InProgress","Completed"].map(s => `<div><strong>${fmt(statusCounts[s])}</strong><span>${escapeHtml(s.replace(/([A-Z])/g," $1").trim())}</span></div>`).join("")}</div>` : `<div class="empty-state">Request status distribution is unavailable.</div>`}</div></section>
    <section class="panel"><div class="panel__head"><h3>Active and recent crisis events</h3></div><div class="panel__body">${crises.length ? `<div class="request-list">${crises.slice(0,5).map(c => `<article class="request-card"><div class="request-card__top"><strong>${escapeHtml(c.name)}</strong><span class="status-pill">${c.isActive ? "Active" : "Inactive"}</span></div><p>${escapeHtml(c.type)} · Started ${escapeHtml(date(c.startedAt))}</p><div class="action-row"><a class="button button--secondary" href="#/coordinator/crises/${encodeURIComponent(c.id)}">View crisis</a></div></article>`).join("")}</div>` : `<div class="empty-state">No crisis events were returned.</div>`}</div></section>
    <section class="panel"><div class="panel__head"><h3>Recent coordinator decisions</h3></div><div class="panel__body">${decisions.length ? `<ul class="timeline">${decisions.map(x => `<li class="timeline__item"><strong>${escapeHtml(x.action)}</strong><p>${escapeHtml(x.details || "Decision recorded")}</p><small>${escapeHtml(date(x.occurredAt))}</small></li>`).join("")}</ul>` : `<div class="empty-state">No AI review decisions were found in the latest audit page.</div>`}</div></section>
    <p class="muted">${overview?.generatedAtUtc ? `Data generated ${escapeHtml(date(overview.generatedAtUtc))}.` : ""} Open the request queue to filter, page through and action individual assistance requests.</p></div>`;
}
export function destroy() {}
