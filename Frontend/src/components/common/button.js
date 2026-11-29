import { escapeHtml } from "../../utils/dom.js";

export function button({ label, type = "button", variant = "primary", disabled = false, className = "" } = {}) {
  return `<button type="${escapeHtml(type)}" class="button button--${escapeHtml(variant)} ${escapeHtml(className)}" ${disabled ? "disabled" : ""}>${escapeHtml(label)}</button>`;
}
