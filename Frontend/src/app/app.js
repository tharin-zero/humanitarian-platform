import { createRouter } from "./router.js";
import { showToast } from "../components/feedback/toast.js";

export function createApp() {
  const outlet = document.querySelector("#app");
  if (!outlet) throw new Error("Application root #app was not found.");

  const router = createRouter({
    outlet,
    onRouteError: () => showToast("The page could not be loaded.", "error")
  });

  return {
    async start() {
      await router.start();
    },
    async stop() {
      await router.destroy();
    }
  };
}
