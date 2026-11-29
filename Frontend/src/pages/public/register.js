import { authService } from "../../services/auth.service.js";
import { showToast } from "../../components/feedback/toast.js";
import { errorMessage } from "../../components/feedback/errorMessage.js";
import { formField } from "../../components/common/formField.js";

export function render() {
  return `<section class="auth-panel"><h1>Create account</h1><p>Self-registration creates a Citizen account on this backend.</p>
    <form id="register-form">
      ${formField({ name: "fullName", label: "Full name", required: true, autocomplete: "name" })}
      ${formField({ name: "email", label: "Email", type: "email", required: true, autocomplete: "email" })}
      ${formField({ name: "password", label: "Password (8 to 128 characters)", type: "password", required: true, autocomplete: "new-password" })}
      <div id="form-error"></div><button class="button" type="submit">Register</button>
    </form><p>Already registered? <a href="#/login">Log in</a></p></section>`;
}
export function init() {
  const form = document.querySelector("#register-form");
  form?.addEventListener("submit", async (event) => {
    event.preventDefault();
    const button = form.querySelector("button[type=submit]");
    const error = document.querySelector("#form-error");
    button.disabled = true;
    error.innerHTML = "";
    const data = new FormData(form);
    try {
      const session = await authService.register(data.get("fullName"), data.get("email"), data.get("password"));
      showToast(`Account created. Signed in as ${session.user.role}.`, "success");
      window.location.hash = "/";
    } catch (exception) {
      error.innerHTML = errorMessage(exception);
    } finally {
      button.disabled = false;
    }
  });
}
export function destroy() {}
