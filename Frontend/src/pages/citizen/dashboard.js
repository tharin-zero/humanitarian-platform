import { requestsApi } from "../../api/requests.api.js";
import { notificationsApi } from "../../api/notifications.api.js";
import { authService } from "../../services/auth.service.js";
import { escapeHtml } from "../../utils/dom.js";

function date(value) {
  const parsed = new Date(value);
  return Number.isNaN(parsed.getTime()) ? "Unknown date" : parsed.toLocaleDateString();
}
function statusCount(items, status) {
  return items.filter(item => String(item.status).toLowerCase() === status).length;
}
export function render() {
  const user = authService.getCurrentUser();
  return `<section class="page-heading"><p class="page-heading__eyebrow">Citizen portal</p><h1>Welcome, ${escapeHtml(user?.fullName || "Citizen")}</h1><p>Review assistance requests, follow updates, and keep your account details current.</p></section>
    <section class="panel"><div class="panel__head"><div><p class="section-label">Start here</p><h2>Get help quickly</h2></div><a class="button" href="#/citizen/requests/new">New request</a></div>
      <div class="panel__body"><div class="quick-links"><a class="button button--secondary" href="#/citizen/requests">Track my requests</a><a class="button button--secondary" href="#/citizen/notifications">Review notifications</a><a class="button button--secondary" href="#/citizen/profile">Update my profile</a></div></div>
    </section>
    <section class="metrics-grid citizen-grid citizen-grid--dashboard">
      <article class="metric-card request-card"><div class="request-card__top"><h2>Total requests</h2></div><p class="dashboard-number" id="request-count">…</p><p class="muted">Requests submitted by you</p><div class="action-row"><a class="button" href="#/citizen/requests">View my requests</a></div></article>
      <article class="metric-card request-card"><div class="request-card__top"><h2>Notifications</h2></div><p class="dashboard-number" id="notification-count">…</p><p class="muted">Updates about your requests</p><div class="action-row"><a class="button button--secondary" href="#/citizen/notifications">View notifications</a></div></article>
    </section>
    <section class="panel"><div class="panel__head"><div><p class="section-label">Request pipeline</p><h2>Request status</h2></div><a class="button button--secondary" href="#/citizen/requests/new">+ New request</a></div>
      <div class="panel__body"><div class="status-summary"><div><strong id="submitted-count">…</strong><span>Submitted</span></div><div><strong id="review-count">…</strong><span>Under review</span></div><div><strong id="progress-count">…</strong><span>In progress</span></div><div><strong id="completed-count">…</strong><span>Completed</span></div></div></div>
    </section>
    <section class="panel"><div class="panel__head"><h2>Recent requests</h2><a href="#/citizen/requests">See all</a></div><div class="panel__body" id="recent-requests"><p class="muted">Loading your requests…</p></div></section>
    <section class="panel"><div class="panel__head"><h2>Account settings</h2></div><div class="panel__body"><div class="quick-links"><a class="button button--secondary" href="#/citizen/profile">My profile</a><a class="button button--secondary" href="#/citizen/notifications">Contact and notification settings</a></div></div></section>`;
}
export async function init() {
  if (typeof document === "undefined") return;
  const recent = document.querySelector("#recent-requests");
  try {
    const [requestData, notificationData] = await Promise.all([
      requestsApi.getMyRequests(), notificationsApi.getMine()
    ]);
    const requests = Array.isArray(requestData) ? requestData : [];
    const notifications = Array.isArray(notificationData) ? notificationData : [];
    document.querySelector("#request-count").textContent = requests.length;
    document.querySelector("#notification-count").textContent = notifications.length;
    document.querySelector("#submitted-count").textContent = statusCount(requests, "submitted");
    document.querySelector("#review-count").textContent = statusCount(requests, "underreview");
    document.querySelector("#progress-count").textContent = statusCount(requests, "inprogress");
    document.querySelector("#completed-count").textContent = statusCount(requests, "completed");
    recent.innerHTML = requests.length ? `<div class="request-list">${requests.slice(0, 4).map(item => `<article class="request-card">
      <div class="request-card__top"><h3>${escapeHtml(item.title)}</h3><span class="status-pill">${escapeHtml(item.status)}</span></div>
      <p>${escapeHtml(item.description)}</p><div class="request-meta"><span>Submitted ${escapeHtml(date(item.createdAt))}</span></div>
      <div class="action-row"><a class="button button--secondary" href="#/citizen/requests/${encodeURIComponent(item.id)}">View request</a></div></article>`).join("")}</div>` :
      '<div class="empty-state">No requests submitted yet. <a href="#/citizen/requests/new">Create your first request</a>.</div>';
  } catch (error) {
    recent.innerHTML = `<div class="error-message">${escapeHtml(error.message)}</div>`;
  }
}
export function destroy() {}
