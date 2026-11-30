import { evidenceApi } from "../api/evidence.api.js";
import { apiClient } from "../api/apiClient.js";
import { esc, fmtDate, errorHtml } from "./phase4-ui.js";
import { showToast } from "../components/feedback/toast.js";

const MAX_SIZE = 10 * 1024 * 1024;
const ALLOWED = ["application/pdf", "image/jpeg", "image/png"];
let listeners = [];

function fileSize(bytes) {
  const value = Number(bytes) || 0;
  return value >= 1024 * 1024
    ? `${(value / 1024 / 1024).toFixed(1)} MB`
    : `${Math.max(1, Math.round(value / 1024))} KB`;
}

export function validateEvidenceFile(file) {
  if (!file) return "Select a PDF, JPG or PNG file.";
  if (!ALLOWED.includes(file.type)) return "Only PDF, JPG and PNG files are allowed.";
  if (file.size > MAX_SIZE) return "Maximum file size is 10 MB.";
  if (file.size === 0) return "Select a non-empty file.";
  return null;
}

export function renderEvidencePanel() {
  return `<section class="panel" id="evidence-panel">
    <div class="panel__head"><div><p class="section-label">Supporting documents</p><h2>Evidence</h2></div></div>
    <div class="panel__body">
      <form id="evidence-upload" class="filter-bar" enctype="multipart/form-data">
        <label class="form-field"><span>Evidence (PDF/JPG/PNG, max 10 MB)</span><input type="file" name="file" accept=".pdf,.jpg,.jpeg,.png,application/pdf,image/jpeg,image/png" required></label>
        <div class="action-row"><button class="button" type="submit">Upload evidence</button></div>
        <div data-form-error></div>
      </form>
      <div id="evidence-list" aria-live="polite"><p class="muted">Loading evidence…</p></div>
    </div>
  </section>`;
}

export async function initEvidencePanel(requestId) {
  destroyEvidencePanel();
  const host = document.querySelector("#evidence-panel");
  if (!host || !requestId) return;

  const listHost = host.querySelector("#evidence-list");
  async function load() {
    try {
      const files = await evidenceApi.list(requestId);
      const items = Array.isArray(files) ? files : [];
      listHost.innerHTML = items.length
        ? `<div class="table-wrap"><table class="data-table"><thead><tr><th scope="col">File</th><th scope="col">Type</th><th scope="col">Size</th><th scope="col">Uploaded</th><th scope="col">Action</th></tr></thead><tbody>${items.map(file => `<tr>
            <td>${esc(file.originalFileName)}</td><td>${esc(file.contentType)}</td>
            <td>${esc(fileSize(file.sizeBytes))}</td><td>${esc(fmtDate(file.uploadedAt))}</td>
            <td><button type="button" class="button button--secondary" data-download="${esc(file.id)}">Download</button></td>
          </tr>`).join("")}</tbody></table></div>`
        : '<div class="empty-state">No evidence files have been uploaded.</div>';
    } catch (error) {
      listHost.innerHTML = errorHtml(error);
    }
  }

  const upload = host.querySelector("#evidence-upload");
  const onUpload = async event => {
    event.preventDefault();
    const input = upload.elements.file;
    const file = input.files?.[0];
    const error = validateEvidenceFile(file);
    const box = upload.querySelector("[data-form-error]");
    if (error) {
      box.innerHTML = errorHtml(new Error(error));
      showToast(error, "error");
      return;
    }
    box.innerHTML = "";
    const button = upload.querySelector('[type="submit"]');
    button.disabled = true;
    try {
      await evidenceApi.upload(requestId, file);
      upload.reset();
      showToast("Evidence uploaded.", "success");
      await load();
    } catch (err) {
      box.innerHTML = errorHtml(err);
      showToast(err.message, "error");
    } finally {
      button.disabled = false;
    }
  };
  upload.addEventListener("submit", onUpload);
  listeners.push(() => upload.removeEventListener("submit", onUpload));

  const onDownload = async event => {
    const button = event.target.closest("[data-download]");
    if (!button) return;
    button.disabled = true;
    try {
      const result = await evidenceApi.download(requestId, button.dataset.download);
      apiClient.saveBlob(result.blob, result.fileName);
      showToast("Download started.", "success");
    } catch (error) {
      showToast(error.message, "error");
    } finally {
      button.disabled = false;
    }
  };
  host.addEventListener("click", onDownload);
  listeners.push(() => host.removeEventListener("click", onDownload));

  await load();
}

export function destroyEvidencePanel() {
  for (const remove of listeners) remove();
  listeners = [];
}
