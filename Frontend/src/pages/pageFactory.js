import { escapeHtml } from "../utils/dom.js";

export function createPlaceholderPage(title, description) {
  let removeHandler = null;

  return {
    render() {
      return `<section class="page-heading"><h1>${escapeHtml(title)}</h1><p>${escapeHtml(description)}</p></section>
        <section class="workspace-notice" role="status">
          <span class="workspace-notice__icon" aria-hidden="true">!</span>
          <div class="workspace-notice__body">
            <h2>This workspace is not available</h2>
            <p>The requested area is not part of the current platform workspace. Go back to continue where you were, or use the navigation available with your account.</p>
          </div>
          <div class="action-row"><button class="button button--secondary" type="button" data-workspace-back>Go back</button></div>
        </section>`;
    },
    async init() {
      if (typeof document === "undefined") return;
      const button = document.querySelector("[data-workspace-back]");
      if (!button) return;
      const onClick = () => window.history?.back?.();
      button.addEventListener("click", onClick);
      removeHandler = () => button.removeEventListener?.("click", onClick);
    },
    destroy() {
      removeHandler?.();
      removeHandler = null;
    }
  };
}
