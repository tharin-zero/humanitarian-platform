import { escapeHtml } from "../../utils/dom.js";

let host;
export function showToast(message, type = "info", duration = 3500) {
  if (!host) {
    host = document.createElement("div");
    host.className = "toast-region";
    host.setAttribute("aria-live", "polite");
    document.body.append(host);
  }
  const item = document.createElement("div");
  item.className = `toast toast--${type}`;
  item.innerHTML = escapeHtml(message);
  host.append(item);
  window.setTimeout(() => item.remove(), duration);
}
