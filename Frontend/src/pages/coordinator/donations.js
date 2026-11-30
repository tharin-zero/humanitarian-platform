import { donationsApi } from "../../api/donations.api.js";
import { crisisApi } from "../../api/crisis.api.js";
import { sheltersApi } from "../../api/shelters.api.js";
import { esc, fmtDate, errorHtml } from "../phase4-ui.js";
import { showToast } from "../../components/feedback/toast.js";

let crises = [];
let shelters = [];
let campaigns = [];
let donors = [];
let donations = [];
let campaignFilter = "";
let donationFilter = "";
let listeners = [];

const num = (value, digits = 2) => Number(value || 0).toLocaleString(undefined, { maximumFractionDigits: digits });
const options = (values, selected = "") => values.map(v => `<option value="${esc(v.value)}" ${v.value === selected ? "selected" : ""}>${esc(v.label)}</option>`).join("");

export function render() {
  return `<section class="page-heading"><p class="page-heading__eyebrow">Coordination centre</p><h1>Donations and campaigns</h1><p>Create campaigns, record donations and allocate received gifts.</p></section>
    <section id="donations-content" aria-live="polite">
      <section class="panel"><div class="panel__head"><div><p class="section-label">Funding</p><h2>Campaigns</h2></div></div><div class="panel__body">
        <form id="campaign-form" class="form-grid">
          <label class="form-field"><span>Name</span><input name="name" maxlength="150" required></label>
          <label class="form-field"><span>Currency (3 letters)</span><input name="currency" maxlength="3" value="LKR" required></label>
          <label class="form-field"><span>Description</span><textarea name="description" maxlength="2000"></textarea></label>
          <label class="form-field"><span>Crisis event (optional)</span><select name="crisisEventId"><option value="">None</option></select></label>
          <label class="form-field"><span>Monetary target (optional)</span><input name="monetaryTarget" type="number" min="0" step="0.01"></label>
          <label class="form-field"><span>Starts at</span><input name="startsAt" type="datetime-local" required></label>
          <label class="form-field"><span>Ends at (optional)</span><input name="endsAt" type="datetime-local"></label>
          <div class="action-row"><button class="button" type="submit">Create campaign</button></div><div data-form-error></div>
        </form>
        <div id="campaign-table"><p class="muted">Loading campaigns…</p></div>
      </div></section>
      <section class="panel"><div class="panel__head"><h2>Donors</h2></div><div class="panel__body">
        <form id="donor-form" class="filter-bar">
          <label class="form-field"><span>Name</span><input name="name" maxlength="150" required></label>
          <label class="form-field"><span>Email</span><input name="email" type="email" maxlength="256" required></label>
          <label class="form-field"><span>Phone (optional)</span><input name="phone"></label>
          <div class="action-row"><button class="button" type="submit">Add donor</button></div><div data-form-error></div>
        </form>
        <div id="donor-list"><p class="muted">Loading donors…</p></div>
      </div></section>
      <section class="panel"><div class="panel__head"><h2>Record a donation</h2></div><div class="panel__body">
        <form id="donation-form" class="form-grid">
          <label class="form-field"><span>Donor</span><select name="donorId" required></select></label>
          <label class="form-field"><span>Campaign (active)</span><select name="campaignId" required></select></label>
          <label class="form-field"><span>Type</span><select name="type"><option value="Monetary">Monetary</option><option value="Material">Material</option></select></label>
          <div data-donation-fields></div>
          <label class="form-field"><span>Payment reference</span><input name="paymentReference" maxlength="200"></label>
          <label class="form-field"><span>Notes</span><textarea name="notes" maxlength="2000"></textarea></label>
          <div class="action-row"><button class="button" type="submit">Record donation</button></div><div data-form-error></div>
        </form>
      </div></section>
      <section class="panel"><div class="panel__head"><h2>Donations</h2></div><div class="panel__body">
        <form id="donation-filter" class="filter-bar">
          <label class="form-field"><span>Campaign</span><select name="campaignId"><option value="">All</option></select></label>
          <label class="form-field"><span>Status</span><select name="status"><option value="">All</option><option>Pledged</option><option>Received</option><option>Cancelled</option><option>Rejected</option></select></label>
          <div class="action-row"><button class="button" type="submit">Apply</button></div>
        </form>
        <div id="donation-table"><p class="muted">Loading donations…</p></div>
      </div></section>
    </section>`;
}

function campaignRows() {
  if (!campaigns.length) return '<div class="empty-state">No campaigns yet.</div>';
  return `<div class="table-wrap"><table class="data-table"><thead><tr><th scope="col">Name</th><th scope="col">Status</th><th scope="col">Target</th><th scope="col">Received</th><th scope="col">Pledged</th><th scope="col">Allocated</th><th scope="col">Progress</th><th scope="col">Actions</th></tr></thead><tbody>${campaigns.map(c => {
    const progress = c.progressPercent === null || c.progressPercent === undefined ? "No target" : `${num(c.progressPercent)}%`;
    const width = Math.max(0, Math.min(100, Number(c.progressPercent) || 0));
    const statuses = c.status === "Active" ? ["Paused", "Completed", "Closed"] : c.status === "Paused" ? ["Active", "Closed"] : [];
    return `<tr><td>${esc(c.name)}<br><small class="muted">${esc(c.description)}</small></td><td><span class="status-pill">${esc(c.status)}</span></td>
      <td>${c.monetaryTarget == null ? "—" : esc(`${num(c.monetaryTarget)} ${c.currency}`)}</td>
      <td>${esc(num(c.receivedMonetaryTotal))}</td><td>${esc(num(c.pledgedMonetaryTotal))}</td><td>${esc(num(c.allocatedMonetaryTotal))}</td>
      <td>${esc(progress)}<div class="progress" role="img" aria-label="${esc(progress)}"><div class="progress__bar" style="width:${width}%"></div></div></td>
      <td><div class="action-row">${statuses.map(s => `<button class="button button--secondary" type="button" data-campaign-status="${esc(c.id)}|${esc(s)}">${esc(s)}</button>`).join("")}<span class="muted">${esc(c.donationCount)} donations</span></div></td></tr>`;
  }).join("")}</tbody></table></div>`;
}

function donorRows() {
  if (!donors.length) return '<div class="empty-state">No donor profiles yet.</div>';
  return `<div class="table-wrap"><table class="data-table"><thead><tr><th scope="col">Name</th><th scope="col">Email</th><th scope="col">Phone</th></tr></thead><tbody>${donors.map(d => `<tr><td>${esc(d.name)}</td><td>${esc(d.email)}</td><td>${esc(d.phone || "—")}</td></tr>`).join("")}</tbody></table></div>`;
}

function allocationRows(donation) {
  if (!donation.allocations?.length) return '<p class="muted">No allocations.</p>';
  return `<ul class="timeline">${donation.allocations.map(a => `<li class="timeline__item"><strong>${a.amount != null ? esc(num(a.amount)) : esc(num(a.quantity, 0))}</strong> to ${esc(a.shelterId ? shelters.find(s => s.id === a.shelterId)?.name || "shelter" : crises.find(c => c.id === a.crisisEventId)?.name || "crisis")} · ${esc(fmtDate(a.allocatedAt))}</li>`).join("")}</ul>`;
}

function donationRows() {
  if (!donations.length) return '<div class="empty-state">No donations matched these filters.</div>';
  return `<div class="table-wrap"><table class="data-table"><thead><tr><th scope="col">Donor</th><th scope="col">Campaign</th><th scope="col">Gift</th><th scope="col">Status</th><th scope="col">Actions</th><th scope="col">Allocations</th></tr></thead><tbody>${donations.map(d => {
    const campaign = campaigns.find(c => c.id === d.campaignId)?.name || "—";
    const gift = d.type === "Monetary" ? `${num(d.amount)} ${d.currency || ""}` : `${num(d.quantity, 0)} ${d.unit || ""} ${d.materialName || ""}`;
    const remaining = d.type === "Monetary"
      ? Number(d.amount || 0) - (d.allocations || []).reduce((sum, a) => sum + Number(a.amount || 0), 0)
      : Number(d.quantity || 0) - (d.allocations || []).reduce((sum, a) => sum + Number(a.quantity || 0), 0);
    const statusButtons = d.status === "Pledged"
      ? ["Received", "Cancelled", "Rejected"].map(s => `<button class="button button--secondary" type="button" data-donation-status="${esc(d.id)}|${esc(s)}">Mark ${esc(s)}</button>`).join("")
      : "";
    const allocate = d.status === "Received"
      ? `<details><summary>Allocate</summary><form class="form-grid" data-allocate-form="${esc(d.id)}">
          <label class="form-field"><span>Target</span><select name="target"><option value="">Choose crisis or shelter</option>${crises.filter(c => c.isActive !== false).map(c => `<option value="crisis:${esc(c.id)}">Crisis: ${esc(c.name)}</option>`).join("")}${shelters.map(s => `<option value="shelter:${esc(s.id)}">Shelter: ${esc(s.name)}</option>`).join("")}</select></label>
          <label class="form-field"><span>${d.type === "Monetary" ? "Amount" : "Quantity"}</span><input name="value" type="number" min="0.01" step="0.01" value="${esc(remaining)}" required></label>
          <p class="muted">Remaining unallocated: ${esc(num(remaining, 2))}</p>
          <div class="action-row"><button class="button" type="submit">Allocate</button></div><div data-form-error></div>
        </form></details>` : "";
    return `<tr><td>${esc(d.donorName)}</td><td>${esc(campaign)}</td><td>${esc(gift)}</td><td><span class="status-pill">${esc(d.status)}</span></td>
      <td><div class="action-row">${statusButtons}${allocate}</div></td><td>${allocationRows(d)}</td></tr>`;
  }).join("")}</tbody></table></div>`;
}

function donationFields() {
  const host = document.querySelector("[data-donation-fields]");
  if (!host) return;
  const type = document.querySelector("#donation-form").elements.type.value;
  host.innerHTML = type === "Monetary"
    ? `<label class="form-field"><span>Amount</span><input name="amount" type="number" min="0.01" step="0.01" required></label>
       <label class="form-field"><span>Currency</span><input name="currency" maxlength="3" value="LKR" required></label>`
    : `<label class="form-field"><span>Material name</span><input name="materialName" required></label>
       <label class="form-field"><span>Unit</span><input name="unit" required></label>
       <label class="form-field"><span>Quantity</span><input name="quantity" type="number" min="0.01" step="0.01" required></label>`;
}

function renderAll() {
  document.querySelector("#campaign-table").innerHTML = campaignRows();
  document.querySelector("#donor-list").innerHTML = donorRows();
  document.querySelector("#donation-table").innerHTML = donationRows();
  const campaignSelects = document.querySelectorAll('select[name="campaignId"]');
  for (const select of campaignSelects) {
    const isFilter = select.id === "donation-filter" || select.form?.id === "donation-filter";
    const selected = select.value;
    const active = campaigns.filter(c => c.status === "Active");
    select.innerHTML = isFilter
      ? `<option value="">All</option>${campaigns.map(c => `<option value="${esc(c.id)}">${esc(c.name)}</option>`).join("")}`
      : `${active.map(c => `<option value="${esc(c.id)}">${esc(c.name)}</option>`).join("")}`;
    if (selected) select.value = selected;
  }
  const donorSelect = document.querySelector('#donation-form select[name="donorId"]');
  if (donorSelect) donorSelect.innerHTML = donors.map(d => `<option value="${esc(d.id)}">${esc(d.name)} (${esc(d.email)})</option>`).join("");
  const crisisSelect = document.querySelector('#campaign-form select[name="crisisEventId"]');
  if (crisisSelect) crisisSelect.innerHTML = `<option value="">None</option>${crises.filter(c => c.isActive !== false).map(c => `<option value="${esc(c.id)}">${esc(c.name)}</option>`).join("")}`;
}

async function loadData() {
  const [campaignList, donorList, donationList, crisisList, shelterList] = await Promise.all([
    donationsApi.listCampaigns(), donationsApi.getDonors(),
    donationsApi.listDonations({ campaignId: campaignFilter, status: donationFilter }),
    crisisApi.getAll(), sheltersApi.list()
  ]);
  campaigns = Array.isArray(campaignList) ? campaignList : [];
  donors = Array.isArray(donorList) ? donorList : [];
  donations = Array.isArray(donationList) ? donationList : [];
  crises = Array.isArray(crisisList) ? crisisList : [];
  shelters = Array.isArray(shelterList) ? shelterList : [];
}

async function refresh(success) {
  try {
    await loadData();
    renderAll();
    if (success) showToast(success, "success");
  } catch (error) {
    showToast(error.message, "error");
  }
}

function on(target, event, handler) {
  if (!target) return;
  target.addEventListener(event, handler);
  listeners.push(() => target.removeEventListener(event, handler));
}

function localDateTime(value) {
  if (!value) return undefined;
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? undefined : new Date(date.getTime() - date.getTimezoneOffset() * 60000).toISOString();
}

export async function init() {
  for (const remove of listeners) remove();
  listeners = [];
  try {
    await loadData();
    renderAll();
    donationFields();
  } catch (error) {
    document.querySelector("#donations-content").innerHTML = errorHtml(error);
    return;
  }

  on(document.querySelector("#donation-form"), "change", donationFields);
  on(document.querySelector("#campaign-form"), "submit", async event => {
    event.preventDefault();
    if (!event.currentTarget.reportValidity()) return;
    const data = new FormData(event.currentTarget);
    const dto = {
      name: String(data.get("name")).trim(),
      description: String(data.get("description") || "").trim(),
      crisisEventId: data.get("crisisEventId") || null,
      monetaryTarget: data.get("monetaryTarget") ? Number(data.get("monetaryTarget")) : null,
      currency: String(data.get("currency") || "LKR").trim(),
      startsAt: localDateTime(data.get("startsAt")),
      endsAt: localDateTime(data.get("endsAt")) || null
    };
    try {
      await donationsApi.createCampaign(dto);
      event.currentTarget.reset();
      await refresh("Campaign created.");
    } catch (error) {
      event.currentTarget.querySelector("[data-form-error]").innerHTML = errorHtml(error);
      showToast(error.message, "error");
    }
  });

  on(document.querySelector("#donor-form"), "submit", async event => {
    event.preventDefault();
    const data = new FormData(event.currentTarget);
    try {
      await donationsApi.createDonorProfile({
        name: String(data.get("name")).trim(), email: String(data.get("email")).trim(),
        phone: String(data.get("phone") || "") || null
      });
      event.currentTarget.reset();
      await refresh("Donor added.");
    } catch (error) {
      event.currentTarget.querySelector("[data-form-error]").innerHTML = errorHtml(error);
      showToast(error.message, "error");
    }
  });

  on(document.querySelector("#donation-form"), "submit", async event => {
    event.preventDefault();
    const data = new FormData(event.currentTarget);
    const type = String(data.get("type"));
    const dto = {
      donorId: data.get("donorId"), campaignId: data.get("campaignId"), type,
      amount: type === "Monetary" ? Number(data.get("amount")) : null,
      currency: type === "Monetary" ? String(data.get("currency")).trim().toUpperCase() : null,
      materialName: type === "Material" ? String(data.get("materialName") || "").trim() : null,
      unit: type === "Material" ? String(data.get("unit") || "").trim() : null,
      quantity: type === "Material" ? Number(data.get("quantity")) : null,
      paymentReference: String(data.get("paymentReference") || "").trim() || null,
      notes: String(data.get("notes") || "").trim() || null
    };
    try {
      await donationsApi.recordDonation(dto);
      await refresh("Donation recorded.");
    } catch (error) {
      event.currentTarget.querySelector("[data-form-error]").innerHTML = errorHtml(error);
      showToast(error.message, "error");
    }
  });

  on(document.querySelector("#donation-filter"), "submit", async event => {
    event.preventDefault();
    const data = new FormData(event.currentTarget);
    campaignFilter = String(data.get("campaignId") || "");
    donationFilter = String(data.get("status") || "");
    await refresh();
  });

  on(document.querySelector("#donations-content"), "click", async event => {
    const campaignButton = event.target.closest("[data-campaign-status]");
    if (campaignButton) {
      const [id, status] = campaignButton.dataset.campaignStatus.split("|");
      try { await donationsApi.updateCampaignStatus(id, { status }); await refresh(`Campaign ${status}.`); }
      catch (error) { showToast(error.message, "error"); }
      return;
    }
    const donationButton = event.target.closest("[data-donation-status]");
    if (donationButton) {
      const [id, status] = donationButton.dataset.donationStatus.split("|");
      try { await donationsApi.updateDonationStatus(id, { status }); await refresh(`Donation ${status}.`); }
      catch (error) { showToast(error.message, "error"); }
    }
  });

  on(document.querySelector("#donations-content"), "submit", async event => {
    const form = event.target.closest("[data-allocate-form]");
    if (!form) return;
    event.preventDefault();
    const data = new FormData(form);
    const [kind, id] = String(data.get("target") || "").split(":");
    if ((kind !== "crisis" && kind !== "shelter") || !id) {
      showToast("Choose a crisis or shelter.", "error");
      return;
    }
    const donation = donations.find(d => d.id === form.dataset.allocateForm);
    const value = Number(data.get("value"));
    try {
      await donationsApi.allocateDonation(donation.id, {
        crisisEventId: kind === "crisis" ? id : null,
        shelterId: kind === "shelter" ? id : null,
        amount: donation.type === "Monetary" ? value : null,
        quantity: donation.type === "Material" ? value : null
      });
      await refresh("Donation allocated.");
    } catch (error) {
      form.querySelector("[data-form-error]").innerHTML = errorHtml(error);
      showToast(error.message, "error");
    }
  });
}

export function destroy() {
  for (const remove of listeners) remove();
  listeners = [];
  campaigns = []; donors = []; donations = []; crises = []; shelters = [];
}
