import { routes } from "./routes.js";
import { guardRoute, getHomeRoute } from "./guards.js";
import { pageLayout } from "../components/layout/pageLayout.js";
import { loader } from "../components/common/loader.js";
import { errorMessage } from "../components/feedback/errorMessage.js";
import { authService } from "../services/auth.service.js";

export function createRouter({ outlet, onRouteError } = {}) {
  if (!outlet) throw new Error("Router requires an application outlet.");
  let activePage = null;
  let navigationId = 0;

  async function navigate() {
    const currentNavigation = ++navigationId;
    const rawHash = window.location.hash.replace(/^#/, "") || "/";
    const path = rawHash.split("?")[0] || "/";
    let route = routes.find((item) => item.path === path);

    if (!route) route = routes.find((item) => item.path === "/not-found");
    if (route.redirect) {
      window.location.hash = getHomeRoute();
      return;
    }
    if (route.action === "logout") {
      authService.logout();
      window.location.hash = "/login";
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
      outlet.innerHTML = pageLayout(module.render(), { navigation: [] });
      await module.init?.();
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
