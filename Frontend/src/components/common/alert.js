import { escapeHtml } from "../../utils/dom.js";

export function alert({ message, type = "info" } = {}) {
  return `<div class="alert alert--${escapeHtml(type)}" role="status">${escapeHtml(message)}</div>`;
}
