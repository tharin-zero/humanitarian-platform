import { sessionService } from "../services/session.service.js";
import { canAccessRoute } from "../services/permission.service.js";

export function guardRoute(route) {
  if (route.public) return { allowed: true };
  if (!sessionService.isAuthenticated()) return { allowed: false, redirect: "/login" };
  if (!canAccessRoute(route)) return { allowed: false, redirect: "/forbidden" };
  return { allowed: true };
}

export function getHomeRoute() {
  const user = sessionService.getUser();
  switch (user?.role) {
    case "Citizen": return "/citizen/dashboard";
    case "Volunteer": return "/volunteer/dashboard";
    case "Coordinator": return "/coordinator/dashboard";
    case "Admin": return "/admin/dashboard";
    default: return "/login";
  }
}
