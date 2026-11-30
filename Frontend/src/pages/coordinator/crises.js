import { crisisApi } from "../../api/crisis.api.js";
import { sessionService } from "../../services/session.service.js";
import { escapeHtml } from "../../utils/dom.js";
import { showToast } from "../../components/feedback/toast.js";

const types = ["Flood","Cyclone","Landslide","Drought","Tsunami","Conflict","Other"];
const date = value => { const d = new Date(value); return Number.isNaN(d.getTime()) ? "Unknown" : d.toLocaleString(); };
export function render() {
  const isAdmin = sessionService.getUser()?.role === "Admin";
  return `<section class="page-heading"><p class="page-heading__eyebrow">Coordination centre</p><h1>Crisis events</h1><p>View active and inactive crisis events. Crisis event changes are restricted to Administrators by the backend.</p></section>
    ${isAdmin ? `<section class="panel"><div class="panel__head"><div><p class="section-label">Administration</p><h2>Create crisis event</h2></div></div><div class="panel__body"><form id="crisis-create" class="form-grid">
      <div class="form-grid"><p class="section-label">Event details</p>
        <label class="form-field"><span>Name</span><input id="crisis-name" name="name" minlength="3" maxlength="150" required></label>
        <label class="form-field"><span>Description</span><textarea id="crisis-description" name="description" minlength="10" maxlength="2000" required></textarea></label>
      </div>
      <div class="form-grid"><p class="section-label">Classification and timing</p>
        <div class="form-row"><label class="form-field"><span>Type</span><select id="crisis-type" name="type">${types.map(t=>`<option>${t}</option>`).join("")}</select></label>
        <label class="form-field"><span>Started at</span><input id="crisis-start" name="startedAt" type="datetime-local" required></label></div>
      </div>
      <p id="crisis-create-message" aria-live="polite"></p>
      <div class="action-row"><button class="button" type="submit">Create crisis</button></div>
    </form></div></section>` : ""}
    <section id="crisis-list" class="panel"><div class="panel__body"><p class="muted">Loading crisis events…</p></div></section>`;
}
function renderList(items) {
  if (!items.length) return `<div class="panel__head"><h2>Crisis events</h2></div><div class="panel__body"><div class="empty-state">No crisis events are available.</div></div>`;
  return `<div class="panel__head"><div><p class="section-label">Event register</p><h2>Crisis events</h2></div></div><div class="panel__body"><div class="request-list">${items.map(c=>`<article class="request-card"><div class="request-card__top"><h3>${escapeHtml(c.name)}</h3><span class="status-pill">${c.isActive ? "Active" : "Inactive"}</span></div><p>${escapeHtml(c.description)}</p><div class="request-meta"><span>Type: ${escapeHtml(c.type)}</span><span>Started: ${escapeHtml(date(c.startedAt))}</span></div><div class="action-row"><a class="button button--secondary" href="#/coordinator/crises/${encodeURIComponent(c.id)}">View details</a></div></article>`).join("")}</div></div>`;
}
export async function init() {
  const host = document.querySelector("#crisis-list");
  const load = async () => { host.innerHTML = `<div class="panel__body"><p class="muted">Loading crisis events…</p></div>`; try { host.innerHTML = renderList(await crisisApi.getAll()); } catch(e) { host.innerHTML = `<div class="panel__body"><div class="error-message">${escapeHtml(e.message)}</div></div>`; } };
  await load();
  const form = document.querySelector("#crisis-create");
  form?.addEventListener("submit", async event => {
    event.preventDefault(); const data = new FormData(form); const message = document.querySelector("#crisis-create-message");
    const startedAt = new Date(data.get("startedAt"));
    const dto = { name: String(data.get("name")).trim(), description: String(data.get("description")).trim(), type: data.get("type"), startedAt: startedAt.toISOString() };
    if (dto.name.length < 3 || dto.description.length < 10 || Number.isNaN(startedAt.getTime())) { message.textContent = "Check the required fields and date."; return; }
    const submit = form.querySelector("button[type=submit]"); submit.disabled = true;
    try { await crisisApi.create(dto); form.reset(); message.textContent = "Crisis event created."; showToast("Crisis event created", "success"); await load(); }
    catch(e) { message.textContent = e.message; }
    finally { submit.disabled = false; }
  });
}
export function destroy() {}
