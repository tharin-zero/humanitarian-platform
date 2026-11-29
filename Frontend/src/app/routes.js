import { USER_ROLES } from "../utils/constants.js";

export const routes = [
  { path: "/", redirect: true },
  { path: "/login", public: true, module: () => import("../pages/public/login.js") },
  { path: "/register", public: true, module: () => import("../pages/public/register.js") },
  { path: "/logout", public: true, action: "logout" },
  { path: "/forbidden", public: true, module: () => import("../pages/public/forbidden.js") },
  { path: "/not-found", public: true, module: () => import("../pages/public/not-found.js") },

  { path: "/citizen/dashboard", roles: [USER_ROLES.CITIZEN], module: () => import("../pages/citizen/dashboard.js") },
  { path: "/citizen/requests", roles: [USER_ROLES.CITIZEN], module: () => import("../pages/citizen/requests.js") },

  { path: "/coordinator/dashboard", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/dashboard.js") },
  { path: "/coordinator/crises", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/crises.js") },
  { path: "/coordinator/requests", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/requests.js") },
  { path: "/coordinator/ai-review", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/ai-review.js") },
  { path: "/coordinator/resources", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/resources.js") },
  { path: "/coordinator/shelters", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/shelters.js") },
  { path: "/coordinator/volunteers", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/volunteers.js") },
  { path: "/coordinator/reports", roles: [USER_ROLES.COORDINATOR, USER_ROLES.ADMIN], module: () => import("../pages/coordinator/reports.js") },

  { path: "/volunteer/dashboard", roles: [USER_ROLES.VOLUNTEER], module: () => import("../pages/volunteer/dashboard.js") },
  { path: "/volunteer/assignments", roles: [USER_ROLES.VOLUNTEER], module: () => import("../pages/volunteer/assignments.js") },

  { path: "/admin/dashboard", roles: [USER_ROLES.ADMIN], module: () => import("../pages/admin/dashboard.js") },
  { path: "/admin/users", roles: [USER_ROLES.ADMIN], module: () => import("../pages/admin/users.js") }
];
