import { escapeHtml } from "../../utils/dom.js";

export function table({ columns = [], rows = [], emptyMessage = "No records found." } = {}) {
  if (!rows.length) return `<p class="table-empty">${escapeHtml(emptyMessage)}</p>`;
  return `<div class="table-wrap"><table><thead><tr>${columns.map((column) => `<th scope="col">${escapeHtml(column.label)}</th>`).join("")}</tr></thead><tbody>${rows.map((row) => `<tr>${columns.map((column) => `<td>${escapeHtml(row[column.key] ?? "")}</td>`).join("")}</tr>`).join("")}</tbody></table></div>`;
}
