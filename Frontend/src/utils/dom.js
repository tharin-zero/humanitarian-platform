export function escapeHtml(value = "") {
  return String(value).replace(/[&<>"']/g, (character) => ({
    "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
  })[character]);
}

export function renderInto(selector, html) {
  const target = document.querySelector(selector);
  if (!target) throw new Error(`Required element not found: ${selector}`);
  target.innerHTML = html;
  return target;
}

export function on(target, eventName, selectorOrHandler, maybeHandler) {
  const handler = typeof selectorOrHandler === "function" ? selectorOrHandler : maybeHandler;
  const selector = typeof selectorOrHandler === "string" ? selectorOrHandler : null;
  const listener = (event) => {
    const matched = selector ? event.target.closest(selector) : event.target;
    if (matched && (!selector || target.contains(matched))) handler(event, matched);
  };
  target.addEventListener(eventName, listener);
  return () => target.removeEventListener(eventName, listener);
}
