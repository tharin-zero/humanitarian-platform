import { aiApi } from "../../api/ai.api.js";
<<<<<<< HEAD
import { esc, fmtDate, loading, empty } from "../phase4-ui.js";

const cleanups = [];
const confirmAction = message => typeof window !== "undefined" && typeof window.confirm === "function" ? window.confirm(message) : true;

const number = (value, options) => {
  if (value === null || value === undefined || value === "") return "Unavailable";
  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed.toLocaleString(undefined, options) : String(value);
};

const text = value => value === null || value === undefined || value === "" ? "Not available" : String(value);
const optional = value => value === null || value === undefined || value === "" ? "&mdash;" : esc(String(value));
const numCell = (value, options) => esc(number(value, options));
const textCell = value => esc(text(value));

function section(title, body) {
  return `<section class="panel"><header class="panel__head"><h2>${esc(title)}</h2></header><div class="panel__body">${body}</div></section>`;
}

function table(headers, rows) {
  return `<div class="table-wrap"><table class="data-table"><thead><tr>${headers.map(header => `<th scope="col">${esc(header)}</th>`).join("")}</tr></thead><tbody>${rows.map(cells => `<tr>${cells.map(cell => `<td>${cell}</td>`).join("")}</tr>`).join("")}</tbody></table></div>`;
}

function forecastHtml(data) {
  if (!data || typeof data !== "object") return `<div class="alert" role="status">The forecast endpoint returned no data.</div>`;
  const rows = Array.isArray(data.forecast) ? data.forecast : [];
  return `<dl class="detail-grid">
      <div><dt>Generated</dt><dd>${data.generatedAtUtc ? esc(fmtDate(data.generatedAtUtc)) : "Not available"}</dd></div>
      <div><dt>Horizon (days)</dt><dd>${numCell(data.horizonDays)}</dd></div>
      <div><dt>Crisis event ID</dt><dd>${data.crisisEventId ? esc(String(data.crisisEventId)) : "No crisis filter applied"}</dd></div>
    </dl>
    ${rows.length ? table(
      ["Category", "Historical requests (last 90 days)", "Estimated requests", "Method", "Confidence"],
      rows.map(row => [
        textCell(row.category),
        numCell(row.historicalRequestsLast90Days),
        numCell(row.estimatedRequests),
        textCell(row.method),
        textCell(row.confidence)
      ])
    ) : empty("No forecast categories were returned by the backend.")}
    <p class="muted">${data.note ? `Backend note: ${esc(data.note)}` : "Baseline statistical estimate, not a machine-learning prediction. Validate against local conditions."}</p>`;
}

function scanHtml(data) {
  if (!data || typeof data !== "object") return `<div class="alert" role="status">The scan endpoint returned no data.</div>`;
  const flags = Array.isArray(data.flags) ? data.flags : [];
  return `<dl class="detail-grid">
      <div><dt>Scanned</dt><dd>${data.scannedAtUtc ? esc(fmtDate(data.scannedAtUtc)) : "Not available"}</dd></div>
      <div><dt>Window (hours)</dt><dd>${numCell(data.windowHours)}</dd></div>
      <div><dt>Flags returned</dt><dd>${number(flags.length)}</dd></div>
    </dl>
    ${flags.length ? table(
      ["Flag ID", "Category", "User ID", "Request count", "Donation ID", "Amount", "Currency", "Review required"],
      flags.map(flag => [
        optional(flag.flagId),
        textCell(flag.category),
        optional(flag.userId),
        optional(flag.count),
        optional(flag.donationId),
        flag.amount === undefined || flag.amount === null ? "&mdash;" : numCell(flag.amount, { maximumFractionDigits: 2 }),
        optional(flag.currency),
        flag.reviewRequired === true ? "Yes" : "No"
      ])
    ) : empty("No suspicious activity flags were returned by this scan.")}
    <p class="muted">${data.note ? `Backend note: ${esc(data.note)}` : "Flags are indicators for human review, not proof of misconduct."}</p>`;
}

export function render() {
  return `<section class="page-heading"><h1>Decision support</h1><p>Forecasts and review flags returned by the decision-support endpoints. Every result is advisory and requires human judgement.</p></section>
    <div class="workspace-grid">
      ${section("Demand forecast", `<p class="muted">Baseline statistical estimate, not a machine-learning prediction. Validate against local conditions.</p>
        <form id="forecast-form" class="form-grid" novalidate>
          <div class="form-field"><label for="forecast-crisis-id">Crisis event ID (optional)</label><input id="forecast-crisis-id" name="crisisEventId" type="text" autocomplete="off" placeholder="xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"></div>
          <div class="form-field"><label for="forecast-days">Forecast horizon (days)</label><input id="forecast-days" name="days" type="number" min="7" max="90" step="1" value="30" required></div>
          <div class="action-row"><button class="button" type="submit">Generate forecast</button></div>
          <div id="forecast-error" aria-live="polite"></div>
        </form>`)}
      <section class="panel" id="forecast-panel"><header class="panel__head"><h2>Forecast result</h2></header><div class="panel__body" id="forecast-result" aria-live="polite">${empty("No forecast has been generated in this view.")}</div></section>
      ${section("Suspicious activity scan", `<p class="muted">Flags are indicators for human review, not proof of misconduct. The scan inspects the most recent 24 hours and records audit events for any flags it creates.</p>
        <div class="action-row"><button id="scan-button" class="button button--danger" type="button">Scan recent activity</button></div>
        <div id="scan-error" aria-live="polite"></div>`)}
      <section class="panel" id="scan-panel"><header class="panel__head"><h2>Scan result</h2></header><div class="panel__body" id="scan-result" aria-live="polite">${empty("No scan has been run in this view.")}</div></section>
    </div>`;
}

export function init() {
  cleanups.forEach(fn => fn());
  cleanups.length = 0;
  const form = document.querySelector("#forecast-form");
  const forecastError = document.querySelector("#forecast-error");
  const forecastResult = document.querySelector("#forecast-result");
  const scanButton = document.querySelector("#scan-button");
  const scanError = document.querySelector("#scan-error");
  const scanResult = document.querySelector("#scan-result");

  if (form) {
    const onSubmit = async event => {
      event.preventDefault();
      const submit = form.querySelector('[type="submit"]');
      if (submit?.disabled) return;
      const data = new FormData(form);
      const crisisEventId = String(data.get("crisisEventId") || "").trim();
      const daysValue = String(data.get("days") || "").trim();
      const days = Number(daysValue);
      if (forecastError) forecastError.innerHTML = "";
      if (crisisEventId && !/^[0-9a-f-]{36}$/i.test(crisisEventId)) {
        if (forecastError) forecastError.innerHTML = `<div class="error-message" role="alert">Enter a valid crisis event ID or leave the field empty.</div>`;
        return;
      }
      if (!Number.isInteger(days) || days < 7 || days > 90) {
        if (forecastError) forecastError.innerHTML = `<div class="error-message" role="alert">The forecast horizon must be a whole number from 7 to 90 days.</div>`;
        return;
      }
      if (submit) submit.disabled = true;
      if (forecastResult) forecastResult.innerHTML = loading("Generating forecast…");
      const params = { days };
      if (crisisEventId) params.crisisEventId = crisisEventId;
      try {
        const response = await aiApi.getDemandForecast(params);
        if (forecastResult) forecastResult.innerHTML = forecastHtml(response);
      } catch (error) {
        if (forecastResult) forecastResult.innerHTML = `<div class="error-message" role="alert">${esc(error?.message || "The forecast could not be generated.")}</div>`;
      } finally {
        if (submit) submit.disabled = false;
      }
    };
    form.addEventListener("submit", onSubmit);
    cleanups.push(() => form.removeEventListener("submit", onSubmit));
  }

  if (scanButton) {
    const onScan = async () => {
      if (scanButton.disabled) return;
      if (!confirmAction("Run a suspicious-activity scan? The backend records audit events for any flags it creates.")) {
        if (scanResult) scanResult.innerHTML = `<p class="muted">Scan cancelled.</p>`;
        return;
      }
      scanButton.disabled = true;
      if (scanError) scanError.innerHTML = "";
      if (scanResult) scanResult.innerHTML = loading("Scanning recent activity…");
      try {
        const response = await aiApi.scanSuspiciousActivity();
        if (scanResult) scanResult.innerHTML = scanHtml(response);
      } catch (error) {
        if (scanResult) scanResult.innerHTML = `<div class="error-message" role="alert">${esc(error?.message || "The scan could not be completed.")}</div>`;
      } finally {
        scanButton.disabled = false;
      }
    };
    scanButton.addEventListener("click", onScan);
    cleanups.push(() => scanButton.removeEventListener("click", onScan));
  }
}

export function destroy() {
  cleanups.forEach(fn => fn());
  cleanups.length = 0;
}
=======
import { crisisApi } from "../../api/crisis.api.js";
import { escapeHtml } from "../../utils/dom.js";
import { showToast } from "../../components/feedback/toast.js";

export function render() {
  return '<section class="page-heading"><div><h1>Decision support</h1><p>Use backend-generated baseline forecasts and activity flags to support human review.</p></div></section>' +
    '<section class="panel"><div class="panel-heading-row"><div><h2>Demand forecast</h2><p>Uses the previous 90 days of requests. This is a statistical baseline, not a machine-learning prediction.</p></div></div>' +
    '<form id="forecast-form" class="filter-form"><div class="form-field"><label for="forecast-crisis">Crisis event</label><select id="forecast-crisis" name="crisisEventId"><option value="">All crisis events</option></select></div>' +
    '<div class="form-field"><label for="forecast-days">Forecast horizon (7 to 90 days)</label><input id="forecast-days" name="days" type="number" min="7" max="90" step="1" value="30" required></div>' +
    '<div class="form-actions"><button class="button" type="submit">Generate forecast</button></div></form><div id="forecast-result" aria-live="polite"></div></section>' +
    '<section class="panel"><div class="panel-heading-row"><div><h2>Suspicious activity scan</h2><p>Scans the last 24 hours. Returned flags are indicators for human review, not proof of misconduct.</p></div><button id="run-activity-scan" class="button button--secondary" type="button">Run 24-hour scan</button></div>' +
    '<div id="activity-scan-result" aria-live="polite"><p class="muted">No scan has been run in this session.</p></div></section>';
}

export async function init() {
  const crisisSelect = document.querySelector("#forecast-crisis");
  try {
    const crises = await crisisApi.getAll();
    (Array.isArray(crises) ? crises : []).filter(item => item.isActive).forEach(item => {
      const option = document.createElement("option");
      option.value = item.id;
      option.textContent = item.name;
      crisisSelect.append(option);
    });
  } catch {
    // An unfiltered forecast remains available when crisis lookup is unavailable.
  }

  document.querySelector("#forecast-form")?.addEventListener("submit", async event => {
    event.preventDefault();
    const form = event.currentTarget;
    const days = Number(form.elements.namedItem("days").value);
    const result = document.querySelector("#forecast-result");
    if (!Number.isInteger(days) || days < 7 || days > 90) {
      result.innerHTML = '<p class="error-message">Choose a forecast horizon between 7 and 90 days.</p>';
      return;
    }
    const button = form.querySelector("button[type=submit]");
    button.disabled = true;
    result.innerHTML = '<div class="loader"><span class="loader__indicator"></span>Generating estimate…</div>';
    try {
      const data = await aiApi.getDemandForecast({
        crisisEventId: form.elements.namedItem("crisisEventId").value || undefined,
        days
      });
      const rows = Array.isArray(data.forecast) ? data.forecast : [];
      if (!rows.length) {
        result.innerHTML = '<p class="empty-state">The backend returned no forecast categories.</p>';
      } else {
        const body = rows.map(row => '<tr><td>' + escapeHtml(row.category) + '</td><td>' +
          escapeHtml(row.historicalRequestsLast90Days) + '</td><td><strong>' +
          escapeHtml(row.estimatedRequests) + '</strong></td><td>' + escapeHtml(row.confidence) +
          '</td><td>' + escapeHtml(row.method) + '</td></tr>').join("");
        result.innerHTML = '<div class="table-wrap"><table><thead><tr><th>Aid category</th><th>Requests in last 90 days</th><th>Estimated requests</th><th>Confidence</th><th>Method</th></tr></thead><tbody>' + body + '</tbody></table></div>' +
          '<p class="muted">' + escapeHtml(data.note || "Baseline estimate only.") + '</p>';
      }
    } catch (error) {
      result.innerHTML = '<p class="error-message">' + escapeHtml(error.message) + '</p>';
    } finally {
      button.disabled = false;
    }
  });

  document.querySelector("#run-activity-scan")?.addEventListener("click", async event => {
    const button = event.currentTarget;
    const result = document.querySelector("#activity-scan-result");
    if (!window.confirm("Run the 24-hour activity scan? Review flags will be written to the audit log.")) return;
    button.disabled = true;
    result.innerHTML = '<div class="loader"><span class="loader__indicator"></span>Scanning recent activity…</div>';
    try {
      const data = await aiApi.scanSuspiciousActivity();
      const flags = Array.isArray(data.flags) ? data.flags : [];
      if (!flags.length) {
        result.innerHTML = '<p class="empty-state">No review flags were returned for the scanned period.</p>';
      } else {
        const rows = flags.map(flag => {
          const reference = flag.userId || flag.donationId || "Not supplied";
          const details = flag.count ? flag.count + " requests in 24 hours" :
            flag.amount != null ? flag.amount + " " + (flag.currency || "") : "Review flagged record";
          return '<tr><td>' + escapeHtml(flag.category) + '</td><td>' + escapeHtml(reference) +
            '</td><td>' + escapeHtml(details) + '</td><td><span class="status-pill status-pill--pending">Human review required</span></td></tr>';
        }).join("");
        result.innerHTML = '<div class="table-wrap"><table><thead><tr><th>Flag</th><th>Reference</th><th>Details</th><th>Review</th></tr></thead><tbody>' + rows + '</tbody></table></div>';
      }
      result.insertAdjacentHTML("beforeend", '<p class="muted">' + escapeHtml(data.note || "Flags are indicators for human review.") +
        ' Scanned ' + escapeHtml(new Date(data.scannedAtUtc).toLocaleString()) + '.</p>');
      showToast("Activity scan completed. " + flags.length + " flag(s) returned.", "success");
    } catch (error) {
      result.innerHTML = '<p class="error-message">' + escapeHtml(error.message) + '</p>';
    } finally {
      button.disabled = false;
    }
  });
}
export function destroy() {}
>>>>>>> 20de1a7758d2e7f1078c48dc5e66865b55f36679
