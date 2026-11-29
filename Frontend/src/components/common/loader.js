import { escapeHtml } from "../../utils/dom.js";

export function loader(label = "Loading…") {
  return `<div class="loader" role="status" aria-live="polite"><span class="loader__indicator" aria-hidden="true"></span>${escapeHtml(label)}</div>`;
}
