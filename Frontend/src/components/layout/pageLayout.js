import { navbar } from "./navbar.js";
import { footer } from "./footer.js";
import { sidebar } from "./sidebar.js";
import { currentPath, sectionNavigation } from "./navigation.js";

export function pageLayout(content, { navigation } = {}) {
  const path = currentPath();
  const items = navigation === undefined ? sectionNavigation() : navigation;
  return `<a class="skip-link" href="#page-content">Skip to main content</a>
    ${navbar(path)}
    <div class="app-scrim" data-nav-close aria-hidden="true"></div>
    <div class="page-shell">${sidebar(items, path)}<main id="page-content" class="page-content" tabindex="-1">${content}</main></div>
    ${footer()}`;
}
