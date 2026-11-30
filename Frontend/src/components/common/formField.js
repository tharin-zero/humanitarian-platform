import { escapeHtml } from "../../utils/dom.js";

export function formField({ name, label, type = "text", required = false, autocomplete = "", placeholder = "", value = "" } = {}) {
  const id = `field-${name}`;
  return `<label class="form-field" for="${escapeHtml(id)}"><span>${escapeHtml(label)}</span><input id="${escapeHtml(id)}" name="${escapeHtml(name)}" type="${escapeHtml(type)}" value="${escapeHtml(value)}" ${required ? "required" : ""} ${autocomplete ? `autocomplete="${escapeHtml(autocomplete)}"` : ""} ${placeholder ? `placeholder="${escapeHtml(placeholder)}"` : ""}></label>`;
}
