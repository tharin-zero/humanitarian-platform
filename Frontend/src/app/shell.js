let installed = false;

function closeNavigation() {
  if (typeof document === "undefined") return;
  document.body.classList.remove("nav-open");
  const toggle = document.querySelector("[data-nav-toggle]");
  if (toggle) {
    toggle.setAttribute("aria-expanded", "false");
    toggle.setAttribute("aria-label", "Open navigation");
  }
}

function closeDetails(except = null) {
  if (typeof document === "undefined" || !document.querySelectorAll) return;
  document.querySelectorAll("details[data-nav-details][open]").forEach((details) => {
    if (details !== except) details.open = false;
  });
}

export function installShell() {
  if (installed || typeof document === "undefined") return;
  installed = true;

  document.addEventListener("click", (event) => {
    const toggle = event.target.closest?.("[data-nav-toggle]");
    if (toggle) {
      event.preventDefault();
      const open = !document.body.classList.contains("nav-open");
      document.body.classList.toggle("nav-open", open);
      toggle.setAttribute("aria-expanded", String(open));
      toggle.setAttribute("aria-label", open ? "Close navigation" : "Open navigation");
      closeDetails();
      return;
    }

    if (event.target.closest?.("[data-nav-close]")) closeNavigation();
    closeDetails(event.target.closest?.("details[data-nav-details]"));
  });

  document.addEventListener("keydown", (event) => {
    if (event.key !== "Escape") return;
    closeNavigation();
    closeDetails();
  });

  if (typeof window !== "undefined") {
    window.addEventListener("hashchange", () => {
      closeNavigation();
      closeDetails();
    });
  }
}
