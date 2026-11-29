import { USER_ROLES } from "../utils/constants.js";
import { sessionService } from "./session.service.js";

export function isAuthenticated() {
  return sessionService.isAuthenticated();
}

export function getCurrentRole() {
  return sessionService.getUser()?.role ?? null;
}

export function hasRole(role) {
  return isAuthenticated() && getCurrentRole() === role;
}

export function hasAnyRole(roles = []) {
  return isAuthenticated() && roles.includes(getCurrentRole());
}

export function canAccessRoute(route) {
  if (route.public) return true;
  if (!isAuthenticated()) return false;
  if (!route.roles?.length) return true;
  return hasAnyRole(route.roles);
}

export const permissionService = {
  isAuthenticated,
  getCurrentRole,
  hasRole,
  hasAnyRole,
  canAccessRoute,
  roles: USER_ROLES
};
