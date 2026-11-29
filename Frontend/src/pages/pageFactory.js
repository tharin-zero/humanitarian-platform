import { escapeHtml } from "../utils/dom.js";

export function createPlaceholderPage(title, description) {
  return {
    render() {
      return `<section class="page-heading"><h1>${escapeHtml(title)}</h1><p>${escapeHtml(description)}</p></section>
        <section class="placeholder-panel"><h2>Module workspace</h2><p>This page is a structural placeholder. Implement the module here when its backend workflow and UI requirements are agreed.</p></section>`;
    },
    async init() {},
    destroy() {}
  };
}
