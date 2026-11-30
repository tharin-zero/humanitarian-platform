const paths = {
  brand: '<path d="M12 3.25 4.75 6.5v5.4c0 4.5 3.05 7.9 7.25 9.35 4.2-1.45 7.25-4.85 7.25-9.35V6.5L12 3.25Z"/><path d="M12 8v8M8 12h8"/>',
  menu: '<path d="M4 7h16M4 12h16M4 17h16"/>',
  close: '<path d="m6 6 12 12M18 6 6 18"/>',
  chevron: '<path d="m8 10 4 4 4-4"/>',
  arrowRight: '<path d="M5 12h14m-6-6 6 6-6 6"/>',
  home: '<path d="m3.5 11 8.5-7 8.5 7"/><path d="M5.75 9.75V20h12.5V9.75M9.75 20v-5.5h4.5V20"/>',
  requests: '<path d="M7 3.75h7l4 4V20H7z"/><path d="M14 3.75V8h4M10 12h5M10 16h5"/>',
  add: '<path d="M12 5v14M5 12h14"/>',
  bell: '<path d="M18 15.5V11a6 6 0 0 0-12 0v4.5L4.5 18h15L18 15.5Z"/><path d="M10 20h4"/>',
  user: '<circle cx="12" cy="8" r="3.5"/><path d="M5 20c0-3.25 3.1-5.5 7-5.5s7 2.25 7 5.5"/>',
  users: '<circle cx="9" cy="8" r="3"/><path d="M3.5 19c0-2.9 2.45-4.75 5.5-4.75s5.5 1.85 5.5 4.75"/><path d="M16 5.5a3 3 0 0 1 0 5.75M16.5 14.5c2.25.45 4 2 4 4.5"/>',
  crisis: '<path d="M12 3.5 3.75 19h16.5L12 3.5Z"/><path d="M12 9v4.5M12 16.25h.01"/>',
  layers: '<path d="m12 3.5 8.5 4.25L12 12 3.5 7.75 12 3.5Z"/><path d="m4 12 8 4 8-4M4 16l8 4 8-4"/>',
  shelter: '<path d="m3.5 11 8.5-7 8.5 7"/><path d="M6 9.5V20h12V9.5"/><path d="M10 20v-5h4v5"/>',
  clipboard: '<path d="M9 4.5H6.5v15h11v-15H15"/><rect x="9" y="3" width="6" height="3" rx="1"/><path d="M9.5 11h5M9.5 15h5"/>',
  shield: '<path d="M12 3.25 5 6v5.4c0 4.35 2.95 7.75 7 9.35 4.05-1.6 7-5 7-9.35V6l-7-2.75Z"/><path d="m9 12 2 2 4-4"/>',
  chart: '<path d="M4 20h16M7 20v-6M12 20V6M17 20v-9"/>',
  admin: '<path d="M12 3.5 5 6v5c0 4.3 2.9 7.85 7 9.5 4.1-1.65 7-5.2 7-9.5V6l-7-2.5Z"/><circle cx="12" cy="10.5" r="2"/><path d="M8.75 16c.65-1.4 1.8-2.1 3.25-2.1s2.6.7 3.25 2.1"/>',
  lock: '<rect x="5" y="10" width="14" height="10" rx="2"/><path d="M8 10V7.5a4 4 0 0 1 8 0V10"/>',
  search: '<circle cx="11" cy="11" r="6"/><path d="m16 16 4 4"/>',
  info: '<circle cx="12" cy="12" r="8.5"/><path d="M12 11v5M12 8h.01"/>',
  logout: '<path d="M15 5.5H6.5v13H15"/><path d="m12 12 8 0m-3-3 3 3-3 3"/>',
  clock: '<circle cx="12" cy="12" r="8.5"/><path d="M12 7.5V12l3 2"/>',
  crosshair: '<circle cx="12" cy="12" r="7.5"/><circle cx="12" cy="12" r="2"/><path d="M12 2v3M12 19v3M2 12h3M19 12h3"/>',
  trash: '<path d="M4.5 7h15M9 7V4.5h6V7M7 7l1 13h8l1-13M10.5 10.5v6M13.5 10.5v6"/>',
  check: '<path d="m5 12.5 4.5 4.5L19 7.5"/>'
};

export function icon(name, className = "") {
  const body = paths[name] || paths.info;
  const classes = ["icon", className].filter(Boolean).join(" ");
  return `<svg class="${classes}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false">${body}</svg>`;
}
