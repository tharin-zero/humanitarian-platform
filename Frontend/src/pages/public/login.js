import { authService } from "../../services/auth.service.js";
import { showToast } from "../../components/feedback/toast.js";
import { errorMessage } from "../../components/feedback/errorMessage.js";
import { formField } from "../../components/common/formField.js";

export function render() {
  return `<section class="auth-panel"><h1>Log in</h1><p>Use your platform account.</p>
    <form id="login-form">
      ${formField({ name: "email", label: "Email", type: "email", required: true, autocomplete: "email" })}
      ${formField({ name: "password", label: "Password", type: "password", required: true, autocomplete: "current-password" })}
      <div id="form-error"></div><button class="button" type="submit">Log in</button>
    </form><p>New here? <a href="#/register">Create a Citizen account</a></p></section>`;
}

export function init() {
  const form = document.querySelector("#login-form");
  form?.addEventListener("submit", async (event) => {
    event.preventDefault();
    const button = form.querySelector("button[type=submit]");
    const error = document.querySelector("#form-error");
    button.disabled = true;
    error.innerHTML = "";
    const data = new FormData(form);
    try {
      const session = await authService.login(data.get("email"), data.get("password"));
      showToast(`Welcome, ${session.user.fullName}.`, "success");
      window.location.hash = "/";
    } catch (exception) {
      error.innerHTML = errorMessage(exception);
    } finally {
      button.disabled = false;
    }
  });
}
export function destroy() {}
