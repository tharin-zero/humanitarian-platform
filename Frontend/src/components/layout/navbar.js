import { sessionService } from "../../services/session.service.js";
import { escapeHtml } from "../../utils/dom.js";
import { icon } from "../common/icon.js";
import { breadcrumb, currentPath, pageLabel } from "./navigation.js";

<<<<<<< HEAD
function initials(name) {
  return String(name || "User")
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map(part => part[0]?.toUpperCase() || "")
    .join("") || "U";
}

function quickLink(path, label, glyph) {
  return `<a href="#${path}">${icon(glyph, "icon--sm")}<span>${escapeHtml(label)}</span></a>`;
}

export function navbar(path = currentPath()) {
  const user = authService.getCurrentUser();
  const quickLinks = [];

  if (user?.role === "Citizen") {
    quickLinks.push(
      quickLink("/citizen/dashboard", "Overview", "home"),
      quickLink("/citizen/requests", "My requests", "requests"),
      quickLink("/citizen/notifications", "Notifications", "bell"),
      quickLink("/citizen/profile", "My profile", "user")
    );
  } else if (user?.role === "Volunteer") {
    quickLinks.push(
      quickLink("/volunteer/dashboard", "Overview", "home"),
      quickLink("/volunteer/assignments", "My assignments", "clipboard"),
      quickLink("/volunteer/availability", "Availability", "clock"),
      quickLink("/volunteer/profile", "My profile", "user")
    );
  } else if (user?.role === "Coordinator" || user?.role === "Admin") {
    quickLinks.push(
      quickLink("/coordinator/dashboard", "Operations overview", "home"),
      quickLink("/coordinator/crises", "Crisis events", "crisis"),
      quickLink("/coordinator/requests", "Find requests", "search"),
      quickLink("/coordinator/ai-review", "AI review queue", "shield"),
      quickLink("/coordinator/resources", "Resources", "layers"),
      quickLink("/coordinator/shelters", "Shelters", "shelter"),
      quickLink("/coordinator/volunteers", "Volunteers", "users"),
      quickLink("/coordinator/assignments", "Assignments", "clipboard"),
      quickLink("/coordinator/reports", "Reports", "chart"),
      quickLink("/coordinator/decision-support", "Decision support", "shield"),
      quickLink("/coordinator/audit", "Audit history", "clipboard")
    );
    if (user.role === "Admin") {
      quickLinks.push(
        quickLink("/admin/dashboard", "Admin overview", "admin"),
        quickLink("/admin/users", "Role management", "users")
      );
    }
  }

  const shortcuts = user ? `<details class="top-shortcuts" data-nav-details>
      <summary>Quick links ${icon("chevron", "icon--sm")}</summary>
      <div class="popover"><p class="popover__label">Your workspace</p>${quickLinks.join("")}</div>
    </details>` : `<details class="top-shortcuts" data-nav-details>
      <summary>Platform ${icon("chevron", "icon--sm")}</summary>
      <div class="popover">${quickLink("/about", "About the platform", "info")}${quickLink("/login", "Log in", "user")}${quickLink("/register", "Create account", "add")}</div>
    </details>`;

  const account = user ? `<details class="user-menu" data-nav-details>
      <summary class="user-trigger" aria-label="Account menu for ${escapeHtml(user.fullName || user.role)}">
        <span class="avatar" aria-hidden="true">${escapeHtml(initials(user.fullName || user.role))}</span>
        <span class="user-meta"><strong>${escapeHtml(user.fullName || user.role)}</strong><small>${escapeHtml(user.role || "Authenticated")}</small></span>
        ${icon("chevron", "icon--sm")}
      </summary>
      <div class="popover"><p class="popover__label">${escapeHtml(user.fullName || user.role)}</p>
        ${user.role === "Citizen" ? quickLink("/citizen/profile", "My profile", "user") : ""}
        ${user.role === "Volunteer" ? quickLink("/volunteer/profile", "My profile", "user") : ""}
        ${user.role === "Admin" ? quickLink("/admin/users", "Role management", "admin") : ""}
        <div class="popover__divider"></div>
        <a href="#/logout" data-logout>${icon("logout", "icon--sm")}<span>Log out</span></a>
      </div>
    </details>` : `<a class="button button--secondary" href="#/login">Log in</a>`;

  return `<header class="site-header">
    <div class="header-start">
      <button class="icon-button nav-toggle" type="button" data-nav-toggle aria-controls="app-sidebar" aria-expanded="false" aria-label="Open navigation">${icon("menu")}</button>
      <a href="#/" class="site-brand"><span class="brand-mark">${icon("brand")}</span><span class="brand-copy"><strong>Humanitarian Platform</strong><small>Crisis management</small></span></a>
    </div>
    <div class="header-center"><span class="header-context">${escapeHtml(pageLabel(path))}</span><nav class="breadcrumb" aria-label="Breadcrumb">${breadcrumb(path)}</nav></div>
    <div class="header-actions">${shortcuts}${account}</div>
=======
const titles = [
  ["/citizen/dashboard","Dashboard"],["/citizen/requests/new","New assistance request"],["/citizen/requests","My requests"],["/citizen/notifications","Notifications"],["/citizen/profile","My profile"],
  ["/volunteer/dashboard","Dashboard"],["/volunteer/assignments","My assignments"],["/volunteer/availability","Availability"],["/volunteer/profile","My profile"],
  ["/admin/dashboard","Administration"],["/admin/users","User management"],
  ["/coordinator/dashboard","Operations overview"],["/coordinator/crises","Crisis events"],["/coordinator/requests","Assistance requests"],["/coordinator/ai-review","AI review"],["/coordinator/duplicates","Duplicate review"],["/coordinator/resources","Resource management"],["/coordinator/shelters","Shelter management"],["/coordinator/volunteers","Volunteer management"],["/coordinator/assignments","Assignments"],["/coordinator/reports","Operational reports"],["/coordinator/decision-support","Decision support"],["/coordinator/audit","Audit history"]
];
function pageTitle() {
  const path = (window.location.hash.replace(/^#/, "").split("?")[0] || "/").replace(/\/$/, "") || "/";
  const match = titles.find(([route]) => path === route || path.startsWith(route + "/"));
  return match?.[1] || "Workspace";
}
export function navbar() {
  const user = sessionService.getUser();
  if (!user) return `<header class="public-header"><a class="public-brand" href="#/"><span class="brand-mark">H</span>ReliefLink</a><a class="button button--primary" href="#/login">Sign in</a></header>`;
  const initials = (user.fullName || user.role || "U").split(/\s+/).slice(0,2).map(part => part[0]).join("").toUpperCase();
  const title = pageTitle();
  return `<header class="topbar">
    <div class="topbar-heading"><span class="topbar-eyebrow">HUMANITARIAN RESPONSE PLATFORM</span><h1>${escapeHtml(title)}</h1></div>
    <div class="topbar-actions">
      <span class="topbar-date">${escapeHtml(new Intl.DateTimeFormat(undefined,{weekday:"short",month:"short",day:"numeric"}).format(new Date()))}</span>
      <div class="topbar-profile"><span class="avatar avatar--small">${escapeHtml(initials)}</span><span><strong>${escapeHtml(user.fullName || "Platform user")}</strong><small>${escapeHtml(user.role)}</small></span></div>
    </div>
>>>>>>> 20de1a7758d2e7f1078c48dc5e66865b55f36679
  </header>`;
}
