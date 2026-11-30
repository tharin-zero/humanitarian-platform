import { authService } from "../../services/auth.service.js";
import { escapeHtml } from "../../utils/dom.js";
import { icon } from "../common/icon.js";
import { currentPath } from "./navigation.js";

export function sidebar(items = [], path = currentPath()) {
  if (!items.length) return "";

  const activePath = items
    .flatMap(group => group.items)
    .filter(item => path === item.path || path.startsWith(`${item.path}/`))
    .map(item => item.path)
    .sort((a, b) => b.length - a.length)[0];

  const role = authService.getCurrentUser()?.role || "Authenticated";

  return `<aside id="app-sidebar" class="site-sidebar" aria-label="Section navigation">
    <div class="sidebar-heading"><strong>${escapeHtml(role)} workspace</strong><span>Signed-in tools</span></div>
    <button class="icon-button sidebar-close" type="button" data-nav-close aria-label="Close navigation">${icon("close")}</button>
    ${items.map(group => `<nav class="sidebar-group" aria-label="${escapeHtml(group.title)}">
      <h2>${escapeHtml(group.title)}</h2>
      <ul>${group.items.map(item => {
        const active = item.path === activePath;
        const label = escapeHtml(item.label);
        return `<li><a class="sidebar-link" href="#${escapeHtml(item.path)}"${active ? ' aria-current="page"' : ""}>${icon(item.icon)}${active ? `<strong>${label}</strong>` : `<span>${label}</span>`}</a></li>`;
      }).join("")}</ul>
    </nav>`).join("")}
    <div class="sidebar-footer">${icon("lock", "icon--sm")}<span>Access is determined by your assigned role. Actions are checked by the server.</span></div>
  </aside>`;
}
