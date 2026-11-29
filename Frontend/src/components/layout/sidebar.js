import { escapeHtml } from "../../utils/dom.js";

export function sidebar(items = []) {
  if (!items.length) return "";
  return `<aside class="site-sidebar" aria-label="Section navigation"><ul>${items.map((item) => `<li><a href="#${escapeHtml(item.path)}">${escapeHtml(item.label)}</a></li>`).join("")}</ul></aside>`;
}
