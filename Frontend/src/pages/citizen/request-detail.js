import { requestsApi } from "../../api/requests.api.js";
import { renderEvidencePanel, initEvidencePanel, destroyEvidencePanel } from "../evidence-panel.js";
import { escapeHtml } from "../../utils/dom.js";

let currentId = null;

export function render() {
  return `<section class="page-heading"><p class="page-heading__eyebrow">Citizen portal</p><a href="#/citizen/requests">← My requests</a><h1>Request details</h1></section>
    <section id="request-detail" class="panel"><div class="panel__body"><p class="muted">Loading request details…</p></div></section>
    <div id="citizen-evidence-panel"></div>
    <section class="panel"><div class="panel__body"><p class="muted">Need to change your contact details or notification channels? <a href="#/citizen/notifications">Open notification settings</a>.</p></div></section>`;
}

export async function init(params = {}) {
  if (typeof document === "undefined") return;
  currentId = params.id;
  const host = document.querySelector("#request-detail");
  const evidenceHost = document.querySelector("#citizen-evidence-panel");
  if (!currentId || !/^[0-9a-f-]{36}$/i.test(currentId)) {
    host.innerHTML = '<div class="panel__body"><div class="error-message">The request ID is invalid.</div><div class="action-row"><a class="button button--secondary" href="#/citizen/requests">Return to your requests</a></div></div>';
    evidenceHost.innerHTML = "";
    return;
  }
  try {
    const item = await requestsApi.getById(currentId);
    const status = escapeHtml(String(item.status).toLowerCase().replace(/[^a-z]+/g, "-"));
    host.innerHTML = `<div class="panel__head"><div><p class="section-label">Submitted request</p><div class="request-card__top"><h2>${escapeHtml(item.title)}</h2><span class="status-pill status-pill--${status}">${escapeHtml(item.status)}</span></div></div></div>
      <div class="panel__body"><p>${escapeHtml(item.description)}</p><dl class="detail-grid">
        <div><dt>Urgency</dt><dd>${escapeHtml(item.urgency)}</dd></div><div><dt>Aid needed</dt><dd>${escapeHtml(item.aidNeeded)}</dd></div>
        <div><dt>People affected</dt><dd>${escapeHtml(item.peopleAffected)}</dd></div><div><dt>Latitude</dt><dd>${escapeHtml(item.latitude)}</dd></div>
        <div><dt>Longitude</dt><dd>${escapeHtml(item.longitude)}</dd></div><div><dt>Submitted</dt><dd>${escapeHtml(fmt(item.createdAt))}</dd></div>
      </dl><p class="muted">Request updates will appear in your <a href="#/citizen/notifications">notifications</a>.</p></div>`;
    evidenceHost.innerHTML = renderEvidencePanel();
    await initEvidencePanel(currentId);
  } catch (error) {
    host.innerHTML = `<div class="panel__body"><div class="error-message alert" role="alert">${escapeHtml(error.message)}</div><div class="action-row"><a class="button button--secondary" href="#/citizen/requests">Return to your requests</a></div></div>`;
    evidenceHost.innerHTML = "";
  }
}

function fmt(value) {
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? "Unknown" : date.toLocaleString();
}

export function destroy() {
  destroyEvidencePanel();
  currentId = null;
}
