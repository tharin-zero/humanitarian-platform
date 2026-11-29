import { navbar } from "./navbar.js";
import { footer } from "./footer.js";
import { sidebar } from "./sidebar.js";

export function pageLayout(content, { navigation = [] } = {}) {
  return `${navbar()}<div class="page-shell">${sidebar(navigation)}<main id="page-content" class="page-content">${content}</main></div>${footer()}`;
}
