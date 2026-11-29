export function formatDate(value, options = {}) {
  if (!value) return "Not available";
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? String(value) : new Intl.DateTimeFormat(undefined, options).format(date);
}

export function formatRole(role) {
  return role || "Unknown role";
}
