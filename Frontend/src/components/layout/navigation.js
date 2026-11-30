import { authService } from "../../services/auth.service.js";
import { escapeHtml } from "../../utils/dom.js";

const citizenGroups = [
  {
    title: "Citizen portal",
    items: [
      { path: "/citizen/dashboard", label: "Overview", icon: "home" },
      { path: "/citizen/requests/new", label: "New request", icon: "add" },
      { path: "/citizen/requests", label: "My requests", icon: "requests" },
      { path: "/citizen/notifications", label: "Notifications", icon: "bell" },
      { path: "/citizen/profile", label: "My profile", icon: "user" }
    ]
  }
];

const volunteerGroups = [
  {
    title: "Volunteer portal",
    items: [
      { path: "/volunteer/dashboard", label: "Overview", icon: "home" },
      { path: "/volunteer/assignments", label: "My assignments", icon: "clipboard" },
      { path: "/volunteer/availability", label: "Availability", icon: "clock" },
      { path: "/volunteer/profile", label: "My profile", icon: "user" }
    ]
  }
];

const staffGroups = [
  {
    title: "Response operations",
    items: [
      { path: "/coordinator/dashboard", label: "Operations overview", icon: "home" },
      { path: "/coordinator/crises", label: "Crisis events", icon: "crisis" },
      { path: "/coordinator/requests", label: "Find requests", icon: "search" },
      { path: "/coordinator/ai-review", label: "AI review queue", icon: "shield" }
    ]
  },
  {
    title: "Capacity and people",
    items: [
      { path: "/coordinator/resources", label: "Resources", icon: "layers" },
      { path: "/coordinator/shelters", label: "Shelters", icon: "shelter" },
      { path: "/coordinator/volunteers", label: "Volunteers", icon: "users" },
       { path: "/coordinator/assignments", label: "Assignments", icon: "clipboard" },
       { path: "/coordinator/donations", label: "Donations", icon: "chart" }
    ]
  },
  {
    title: "Assurance",
    items: [
      { path: "/coordinator/reports", label: "Reports", icon: "chart" },
      { path: "/coordinator/decision-support", label: "Decision support", icon: "shield" },
      { path: "/coordinator/audit", label: "Audit history", icon: "clipboard" }
    ]
  }
];

const adminGroups = [
  {
    title: "Administration",
    items: [
      { path: "/admin/dashboard", label: "Admin overview", icon: "admin" },
      { path: "/admin/users", label: "Role management", icon: "users" }
    ]
  }
];

const sectionLabels = {
  "/citizen": "Citizen portal",
  "/volunteer": "Volunteer portal",
  "/coordinator": "Response operations",
  "/admin": "Administration"
};

const pageLabels = {
  "/citizen/dashboard": "Overview",
  "/citizen/requests": "My requests",
  "/citizen/requests/new": "New request",
  "/citizen/notifications": "Notifications",
  "/citizen/profile": "My profile",
  "/volunteer/dashboard": "Overview",
  "/volunteer/profile": "My profile",
  "/volunteer/availability": "Availability",
  "/volunteer/assignments": "My assignments",
  "/coordinator/dashboard": "Operations overview",
  "/coordinator/crises": "Crisis events",
  "/coordinator/requests": "Find requests",
  "/coordinator/ai-review": "AI review queue",
  "/coordinator/audit": "Audit history",
  "/coordinator/resources": "Resources",
  "/coordinator/shelters": "Shelters",
  "/coordinator/volunteers": "Volunteers",
  "/coordinator/assignments": "Assignments",
  "/coordinator/donations": "Donations",
  "/coordinator/reports": "Reports",
  "/coordinator/decision-support": "Decision support",
  "/admin/dashboard": "Admin overview",
  "/admin/users": "Role management",
  "/login": "Sign in",
  "/register": "Create account",
  "/about": "Platform",
  "/forbidden": "Access denied",
  "/not-found": "Page not found"
};

const detailLabels = [
  ["/citizen/requests/", "Request details"],
  ["/coordinator/crises/", "Crisis details"],
  ["/coordinator/requests/", "Request details"],
  ["/coordinator/ai-review/", "AI review"],
  ["/coordinator/duplicates/", "Duplicate review"],
  ["/coordinator/resources/", "Resource details"],
  ["/coordinator/shelters/", "Shelter details"],
  ["/coordinator/volunteers/", "Volunteer details"]
];

export function currentPath() {
  if (typeof window === "undefined" || !window.location) return "/";
  const raw = window.location.hash.replace(/^#/, "") || "/";
  return raw.split("?")[0] || "/";
}

export function sectionNavigation() {
  const role = authService.getCurrentUser()?.role;
  if (role === "Citizen") return citizenGroups;
  if (role === "Volunteer") return volunteerGroups;
  if (role === "Coordinator") return staffGroups;
  if (role === "Admin") return [...staffGroups, ...adminGroups];
  return [];
}

export function pageLabel(path = currentPath()) {
  if (pageLabels[path]) return pageLabels[path];
  const detail = detailLabels.find(([prefix]) => path.startsWith(prefix));
  return detail ? detail[1] : "Workspace";
}

export function breadcrumb(path = currentPath()) {
  const parts = [];
  const section = Object.keys(sectionLabels)
    .filter(prefix => path === prefix || path.startsWith(`${prefix}/`))
    .sort((a, b) => b.length - a.length)[0];
  if (section) parts.push(sectionLabels[section]);
  parts.push(pageLabel(path));
  return parts.map((part, index) => {
    const escaped = escapeHtml(part);
    if (index === parts.length - 1) return `<span class="breadcrumb__current">${escaped}</span>`;
    return `<span>${escaped}</span><span class="breadcrumb__divider" aria-hidden="true">/</span>`;
  }).join("");
}
