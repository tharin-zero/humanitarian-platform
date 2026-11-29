import { escapeHtml } from "../../utils/dom.js";

export function errorMessage(error, fallback = "Something went wrong.") {
  const message = typeof error === "string" ? error : error?.message || fallback;
  return `<p class="error-message" role="alert">${escapeHtml(message)}</p>`;
}
