import "./styles/main.css";
import { createApp } from "./app/app.js";
import { installShell } from "./app/shell.js";
import { showToast } from "./components/feedback/toast.js";

async function startApplication() {
  const app = createApp();
  installShell();
  window.addEventListener("error", (event) => {
    console.error("Application error:", event.error || event.message);
    showToast("An unexpected application error occurred.", "error");
  });
  window.addEventListener("unhandledrejection", (event) => {
    console.error("Unhandled promise rejection:", event.reason);
    showToast("An unexpected operation failed.", "error");
  });
  await app.start();
}

startApplication().catch((error) => {
  console.error("Application startup failed:", error);
  const root = document.querySelector("#app");
  if (root) root.textContent = "The application could not start. Check the browser console.";
});
