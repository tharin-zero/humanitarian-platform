import { authService } from "../../services/auth.service.js";
import { escapeHtml } from "../../utils/dom.js";

export function navbar() {
  const user = authService.getCurrentUser();
  return `<header class="site-header"><a href="#/" class="site-brand">Humanitarian Platform</a><nav aria-label="Main navigation">${user ? `<span>${escapeHtml(user.fullName || user.role)}</span><a href="#/logout" data-logout>Log out</a>` : `<a href="#/login">Log in</a>`}</nav></header>`;
}
