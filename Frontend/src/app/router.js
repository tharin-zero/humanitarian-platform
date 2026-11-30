import { routes } from "./routes.js";
import { guardRoute, getHomeRoute } from "./guards.js";
import { pageLayout } from "../components/layout/pageLayout.js";
import { loader } from "../components/common/loader.js";
import { errorMessage } from "../components/feedback/errorMessage.js";
import { authService } from "../services/auth.service.js";

function matchRoute(path) {
  for (const route of routes) {
    const names = [];
    const pattern = route.path.split("/").map((part) => {
      if (part.startsWith(":")) { names.push(part.slice(1)); return "([^/]+)"; }
      return part.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");
    }).join("/");
    const match = path.match(new RegExp(`^${pattern}/?$`));
    if (!match) continue;
    const params = Object.fromEntries(names.map((name, index) => [name, decodeURIComponent(match[index + 1])]));
    return { ...route, params };
  }
  return routes.find((item) => item.path === "/not-found");
}

export function createRouter({ outlet, onRouteError } = {}) {
  if (!outlet) throw new Error("Router requires an application outlet.");
  let activePage = null;
  let navigationId = 0;

  function focusContent() {
    if (typeof document === "undefined" || typeof outlet.querySelector !== "function") return;
    const main = outlet.querySelector("#page-content");
    main?.focus?.({ preventScroll: true });
  }

  async function navigate() {
    const currentNavigation = ++navigationId;
    const rawHash = window.location.hash.replace(/^#/, "") || "/";
    const [path, search = ""] = rawHash.split("?");
    const routePath = path || "/";
    const route = matchRoute(routePath);
    const query = Object.fromEntries(new URLSearchParams(search));
    const params = { ...(route.params || {}), query };

    if (route.redirect) {
      window.location.hash = getHomeRoute();
      return;
    }
    if (route.action === "logout") {
      authService.logout();
      window.location.hash = "/login";
      return;
    }
    if (route.guestOnly && authService.isAuthenticated()) {
      window.location.hash = getHomeRoute();
      return;
    }

    const access = guardRoute(route);
    if (!access.allowed) {
      window.location.hash = access.redirect;
      return;
    }

    if (activePage?.destroy) {
      try { await activePage.destroy(); } catch (error) { console.error("Page cleanup failed:", error); }
    }
    activePage = null;

    try {
      outlet.innerHTML = pageLayout(loader());
      const module = await route.module();
      if (currentNavigation !== navigationId) return;
      activePage = module;
      outlet.innerHTML = pageLayout(module.render(params));
      focusContent();
      await module.init?.(params);
    } catch (error) {
      if (currentNavigation !== navigationId) return;
      console.error("Route loading failed:", error);
      outlet.innerHTML = pageLayout(errorMessage(error, "Unable to load this page."));
      onRouteError?.(error);
    }
  }

  function handleUnauthorized() {
    if (window.location.hash !== "#/login") window.location.hash = "/login";
  }

  window.addEventListener("hashchange", navigate);
  window.addEventListener("auth:unauthorized", handleUnauthorized);

  return {
    start: navigate,
    async destroy() {
      window.removeEventListener("hashchange", navigate);
      window.removeEventListener("auth:unauthorized", handleUnauthorized);
      try { await activePage?.destroy?.(); } catch (error) { console.error(error); }
      activePage = null;
    },
    navigate
  };
}
