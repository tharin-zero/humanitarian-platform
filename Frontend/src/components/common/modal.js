import { escapeHtml } from "../../utils/dom.js";

export function modal({ id = "modal", title = "", content = "" } = {}) {
  return `<dialog class="modal" id="${escapeHtml(id)}" aria-labelledby="${escapeHtml(id)}-title"><div class="modal__header"><h2 id="${escapeHtml(id)}-title">${escapeHtml(title)}</h2><button type="button" data-modal-close aria-label="Close">×</button></div><div class="modal__content">${content}</div></dialog>`;
}
export function openModal(dialog) { if (dialog instanceof HTMLDialogElement) dialog.showModal(); }
export function closeModal(dialog) { if (dialog instanceof HTMLDialogElement) dialog.close(); }
