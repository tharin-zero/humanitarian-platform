import { navbar } from "./navbar.js";
import { footer } from "./footer.js";
import { sidebar } from "./sidebar.js";
import { currentPath, sectionNavigation } from "./navigation.js";

<<<<<<< HEAD
export function pageLayout(content, { navigation } = {}) {
  const path = currentPath();
  const items = navigation === undefined ? sectionNavigation() : navigation;
  return `<a class="skip-link" href="#page-content">Skip to main content</a>
    ${navbar(path)}
    <div class="app-scrim" data-nav-close aria-hidden="true"></div>
    <div class="page-shell">${sidebar(items, path)}<main id="page-content" class="page-content" tabindex="-1">${content}</main></div>
    ${footer()}`;
=======
export function pageLayout(content) {
  const authenticated = Boolean(sessionStorage.getItem("humanitarian.auth.session"));
  if (!authenticated) return `<div class="public-shell"><a class="skip-link" href="#page-content">Skip to content</a>${navbar()}<main id="page-content" class="public-content">${content}</main>${footer()}</div>`;
  return `<div class="app-shell"><a class="skip-link" href="#page-content">Skip to content</a><input class="sidebar-collapse-toggle" type="checkbox" id="sidebar-collapse" aria-label="Collapse navigation sidebar">${sidebar()}<div class="app-main">${navbar()}<main id="page-content" class="page-content"><div class="content-inner">${content}</div></main>${footer()}</div></div>`;
>>>>>>> 20de1a7758d2e7f1078c48dc5e66865b55f36679
}
