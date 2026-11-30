import { USER_ROLES } from "../utils/constants.js";

export const routes = [
  { path: "/", redirect: true },
  { path: "/login", public: true, guestOnly: true, module: () => import("../pages/public/login.js") },
  { path: "/register", public: true, guestOnly: true, module: () => import("../pages/public/register.js") },
  { path: "/logout", public: true, action: "logout" },
  { path: "/about", public: true, module: () => import("../pages/public/home.js") },
  { path: "/forbidden", public: true, module: () => import("../pages/public/forbidden.js") },
  { path: "/not-found", public: true, module: () => import("../pages/public/not-found.js") },

  { path: "/citizen/dashboard", roles: [USER_ROLES.CITIZEN], module: () => import("../pages/citizen/dashboard.js") },
  { path: "/citizen/requests", roles: [USER_ROLES.CITIZEN], module: () => import("../pages/citizen/requests.js") },
  { path: "/citizen/requests/new", roles: [USER_ROLES.CITIZEN], module: () => import("../pages/citizen/request-create.js") },
  { path: "/citizen/requests/:id", roles: [USER_ROLES.CITIZEN], module: () => import("../pages/citizen/request-detail.js") },
  { path: "/citizen/notifications", roles: [USER_ROLES.CITIZEN], module: () => import("../pages/citizen/notifications.js") },
  { path: "/citizen/profile", roles: [USER_ROLES.CITIZEN], module: () => import("../pages/citizen/profile.js") },

  { path: "/coordinator/dashboard", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/dashboard.js") },
  { path: "/coordinator/crises", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/crises.js") },
  { path: "/coordinator/crises/:id", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/crisis-detail.js") },
  { path: "/coordinator/requests", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/requests.js") },
  { path: "/coordinator/requests/:id", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/request-detail.js") },
  { path: "/coordinator/ai-review", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/ai-review.js") },
  { path: "/coordinator/ai-review/:requestId", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/ai-review.js") },
  { path: "/coordinator/duplicates/:requestId", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/duplicates.js") },
  { path: "/coordinator/audit", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/audit.js") },
  { path: "/coordinator/resources", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/resources.js") },
  { path: "/coordinator/shelters", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/shelters.js") },
  { path: "/coordinator/volunteers", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/volunteers.js") },
  { path: "/coordinator/volunteers/:id", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/volunteers.js") },
  { path: "/coordinator/assignments", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/assignments.js") },
  { path: "/coordinator/resources/:id", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/resources.js") },
  { path: "/coordinator/shelters/:id", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/shelters.js") },
  { path: "/coordinator/donations", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/donations.js") },
  { path: "/coordinator/reports", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/reports.js") },
  { path: "/coordinator/decision-support", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/decision-support.js") },

  { path: "/volunteer/dashboard", roles: [USER_ROLES.VOLUNTEER], module: () => import("../pages/volunteer/dashboard.js") },
  { path: "/volunteer/profile", roles: [USER_ROLES.VOLUNTEER], module: () => import("../pages/volunteer/profile.js") },
  { path: "/volunteer/availability", roles: [USER_ROLES.VOLUNTEER], module: () => import("../pages/volunteer/availability.js") },
  { path: "/volunteer/assignments", roles: [USER_ROLES.VOLUNTEER], module: () => import("../pages/volunteer/assignments.js") },

  { path: "/admin/dashboard", roles: [USER_ROLES.ADMIN], module: () => import("../pages/admin/dashboard.js") },
  { path: "/admin/users", roles: [USER_ROLES.ADMIN], module: () => import("../pages/admin/users.js") }
];
