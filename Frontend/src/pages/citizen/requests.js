import { requestsApi } from "../../api/requests.api.js";
import { escapeHtml } from "../../utils/dom.js";

function date(value) {
  const parsed = new Date(value);
  return Number.isNaN(parsed.getTime()) ? "Unknown date" : parsed.toLocaleString();
}
function renderRows(requests) {
  if (!requests.length) return '<div class="empty-state">You have not submitted any assistance requests yet. <a href="#/citizen/requests/new">Create a request</a>.</div>';
  return `<div class="request-list">${requests.map(item => `<article class="request-card">
    <div class="request-card__top"><h2>${escapeHtml(item.title)}</h2><span class="status-pill">${escapeHtml(item.status)}</span></div>
    <p>${escapeHtml(item.description)}</p><div class="request-meta"><span>Aid: ${escapeHtml(item.aidNeeded)}</span>
    <span>People affected: ${escapeHtml(item.peopleAffected)}</span><span>Submitted ${escapeHtml(date(item.createdAt))}</span></div>
    <div class="action-row"><a class="button button--secondary" href="#/citizen/requests/${encodeURIComponent(item.id)}">View details</a></div>
  </article>`).join("")}</div>`;
}
export function render() {
  return `<section class="page-heading"><p class="page-heading__eyebrow">Citizen portal</p><div class="request-card__top"><div><h1>My assistance requests</h1><p>Review the requests you have submitted and follow their progress.</p></div><a class="button" href="#/citizen/requests/new">+ New request</a></div></section>
    <section class="panel"><div class="panel__head"><div><p class="section-label">Submitted by you</p><h2>Request history</h2></div></div><div class="panel__body" id="request-list"><p class="muted">Loading your requests…</p></div></section>`;
}
export async function init() {
  if (typeof document === "undefined") return;
  const host = document.querySelector("#request-list");
  try {
    const data = await requestsApi.getMyRequests();
    host.innerHTML = renderRows(Array.isArray(data) ? data : []);
  } catch (error) {
    host.innerHTML = `<div class="error-message">${escapeHtml(error.message)}</div>`;
  }
}
export function destroy() {}
