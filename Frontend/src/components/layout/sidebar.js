<<<<<<< HEAD
import { authService } from "../../services/auth.service.js";
=======
import { sessionService } from "../../services/session.service.js";
>>>>>>> 20de1a7758d2e7f1078c48dc5e66865b55f36679
import { escapeHtml } from "../../utils/dom.js";
import { icon } from "../common/icon.js";
import { currentPath } from "./navigation.js";

<<<<<<< HEAD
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
=======
const navigation = {
  Citizen: [{ group: "My space", items: [["Dashboard","/citizen/dashboard","grid"],["My requests","/citizen/requests","clipboard"],["New request","/citizen/requests/new","plus"],["Notifications","/citizen/notifications","bell"],["My profile","/citizen/profile","user"]] }],
  Volunteer: [{ group: "Volunteer space", items: [["Dashboard","/volunteer/dashboard","grid"],["My assignments","/volunteer/assignments","clipboard"],["Availability","/volunteer/availability","calendar"],["My profile","/volunteer/profile","user"]] }],
  Coordinator: [
    { group: "Operations", items: [["Dashboard","/coordinator/dashboard","grid"],["Crisis events","/coordinator/crises","alert"],["Assistance requests","/coordinator/requests","clipboard"],["AI review","/coordinator/ai-review","spark"],["Resources","/coordinator/resources","box"],["Shelters","/coordinator/shelters","home"],["Volunteers","/coordinator/volunteers","users"],["Assignments","/coordinator/assignments","calendar"]] },
    { group: "Insights", items: [["Reports","/coordinator/reports","chart"],["Decision support","/coordinator/decision-support","spark"],["Audit history","/coordinator/audit","history"]] }
  ],
  Admin: [
    { group: "Administration", items: [["Admin dashboard","/admin/dashboard","grid"],["User management","/admin/users","users"]] },
    { group: "Operations", items: [["Coordination dashboard","/coordinator/dashboard","grid"],["Crisis events","/coordinator/crises","alert"],["Assistance requests","/coordinator/requests","clipboard"],["AI review","/coordinator/ai-review","spark"],["Resources","/coordinator/resources","box"],["Shelters","/coordinator/shelters","home"],["Volunteers","/coordinator/volunteers","users"],["Assignments","/coordinator/assignments","calendar"]] },
    { group: "Insights", items: [["Reports","/coordinator/reports","chart"],["Audit history","/coordinator/audit","history"]] }
  ]
};
const icons = {
  grid: '<rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/>',
  clipboard: '<rect x="5" y="4" width="14" height="17" rx="2"/><path d="M9 4.5V3h6v1.5M8 10h8M8 14h8M8 18h5"/>',
  plus: '<path d="M12 5v14M5 12h14"/>',
  bell: '<path d="M18 9a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9M10 21h4"/>',
  user: '<circle cx="12" cy="8" r="4"/><path d="M4 21a8 8 0 0 1 16 0"/>',
  calendar: '<rect x="3" y="5" width="18" height="16" rx="2"/><path d="M16 3v4M8 3v4M3 10h18"/>',
  alert: '<path d="m12 3 10 18H2L12 3Z"/><path d="M12 9v5M12 17h.01"/>',
  spark: '<path d="m12 3 1.8 5.2L19 10l-5.2 1.8L12 17l-1.8-5.2L5 10l5.2-1.8L12 3ZM19 14l1.1 2.9L23 18l-2.9 1.1L19 22l-1.1-2.9L15 18l2.9-1.1L19 14Z"/>',
  box: '<path d="m12 3 9 5v8l-9 5-9-5V8l9-5Z"/><path d="m3 8 9 5 9-5M12 13v8M7.5 5.5l9 5"/>',
  home: '<path d="m3 10 9-7 9 7v10a1 1 0 0 1-1 1h-6v-7h-4v7H4a1 1 0 0 1-1-1V10Z"/>',
  users: '<path d="M16 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2M10 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8ZM20 8v6M23 11h-6"/>',
  chart: '<path d="M4 19V5M4 19h17M8 15l4-4 3 2 5-6"/>',
  history: '<path d="M3 12a9 9 0 1 0 3-6.7L3 8"/><path d="M3 3v5h5M12 7v5l3 2"/>'
};
function icon(name) { return `<svg viewBox="0 0 24 24" aria-hidden="true" focusable="false"><g fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">${icons[name] || icons.grid}</g></svg>`; }
export function getNavigation(role = sessionService.getUser()?.role) { return navigation[role] || []; }
export function sidebar() {
  const user = sessionService.getUser();
  if (!user) return "";
  const groups = getNavigation(user.role);
  const path = (window.location.hash.replace(/^#/, "").split("?")[0] || "/").replace(/\/$/, "") || "/";
  const initials = (user.fullName || user.role || "U").split(/\s+/).slice(0,2).map(part => part[0]).join("").toUpperCase();
  return `<aside class="app-sidebar" aria-label="Primary navigation">
    <div class="sidebar-brand-row"><a class="sidebar-brand" href="#/"><span class="brand-mark" aria-hidden="true">H</span><span class="brand-copy"><strong>Relief<span>Link</span></strong><small>Humanitarian operations</small></span></a><label class="sidebar-collapse-control" for="sidebar-collapse" title="Collapse or expand navigation" aria-label="Collapse or expand navigation"><span aria-hidden="true">‹</span></label></div>
    <div class="sidebar-context"><span class="context-dot"></span><span>Operations workspace</span></div>
    <nav class="sidebar-nav">${groups.map(group => `<section class="nav-group"><h2>${escapeHtml(group.group)}</h2><ul>${group.items.map(([label,href,ico]) => {
      const active = path === href || (href !== "/coordinator/dashboard" && path.startsWith(href + "/"));
      return `<li><a href="#${href}" class="nav-link${active ? " is-active" : ""}" ${active ? 'aria-current="page"' : ""} title="${escapeHtml(label)}">${icon(ico)}<span class="nav-label">${escapeHtml(label)}</span></a></li>`;
    }).join("")}</ul></section>`).join("")}</nav>
    <div class="sidebar-bottom"><div class="sidebar-user"><span class="avatar">${escapeHtml(initials)}</span><span class="sidebar-user-copy"><strong>${escapeHtml(user.fullName || "Platform user")}</strong><small>${escapeHtml(user.role)}</small></span></div><a class="sidebar-logout" href="#/logout">${icon("history")}<span class="nav-label">Sign out</span></a></div>
>>>>>>> 20de1a7758d2e7f1078c48dc5e66865b55f36679
  </aside>`;
}
