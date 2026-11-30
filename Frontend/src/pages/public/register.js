import { authService } from "../../services/auth.service.js";
import { showToast } from "../../components/feedback/toast.js";
import { errorMessage } from "../../components/feedback/errorMessage.js";
import { formField } from "../../components/common/formField.js";

const cleanups = [];

function bindPasswordToggle(form, password) {
  const toggle = form.querySelector("[data-password-toggle]");
  if (!toggle || !password) return;

  const sync = (visible) => {
    toggle.setAttribute("aria-pressed", String(visible));
    toggle.setAttribute("aria-label", visible ? "Hide password" : "Show password");
    toggle.textContent = visible ? "Hide" : "Show";
  };
  const onClick = () => {
    const visible = password.type === "text";
    password.type = visible ? "password" : "text";
    sync(!visible);
  };

  toggle.addEventListener("click", onClick);
  cleanups.push(() => toggle.removeEventListener?.("click", onClick));
}

export function render() {
  return `<section class="auth-layout">
    <aside class="auth-aside" aria-labelledby="register-aside-title">
      <p>Humanitarian Crisis Management Platform</p>
      <h2 id="register-aside-title">Join the response workflow as a Citizen.</h2>
      <p>Create an account to submit and follow assistance requests and manage your notification preferences.</p>
      <p>Self-registration creates a Citizen account. If you need a coordinator or volunteer role, ask your response team to update your account.</p>
    </aside>
    <div class="auth-card">
      <header class="auth-card__head">
        <h1>Create account</h1>
        <p>Use your name and email address to register.</p>
      </header>
      <form id="register-form" class="auth-form">
        ${formField({ name: "fullName", label: "Full name", required: true, autocomplete: "name" })}
        ${formField({ name: "email", label: "Email", type: "email", required: true, autocomplete: "email" })}
        <div class="form-field password-field">
          <label for="field-password"><span>Password (8 to 128 characters)</span></label>
          <div class="password-field__control">
            <input id="field-password" name="password" type="password" required autocomplete="new-password">
            <button class="password-field__toggle" type="button" data-password-toggle aria-label="Show password" aria-pressed="false">Show</button>
          </div>
        </div>
        <div id="form-error" aria-live="polite"></div>
        <div class="action-row"><button class="button" type="submit">Create account</button></div>
      </form>
      <p>Already registered? <a href="#/login">Sign in</a></p>
    </div>
  </section>`;
}

export function init() {
  destroy();
  const form = document.querySelector("#register-form");
  if (!form) return;

  const fullName = form.querySelector('[name="fullName"]') || form.elements?.fullName;
  const email = form.querySelector('[name="email"]') || form.elements?.email;
  const password = form.querySelector('[name="password"]') || form.elements?.password;
  if (fullName) fullName.maxLength = 120;
  if (email) email.maxLength = 256;
  if (password) { password.minLength = 8; password.maxLength = 128; }

  bindPasswordToggle(form, password);

  const button = form.querySelector('button[type="submit"]');
  const error = document.querySelector("#form-error") || form.querySelector("#form-error");
  const onSubmit = async (event) => {
    event.preventDefault();
    if (error) error.innerHTML = "";
    if (typeof form.reportValidity === "function" && !form.reportValidity()) return;
    if (!button) return;

    const data = new FormData(form);
    const passwordValue = String(data.get("password") ?? "");
    if (passwordValue && (passwordValue.length < 8 || passwordValue.length > 128)) {
      if (error) error.innerHTML = errorMessage("Password must be between 8 and 128 characters.");
      return;
    }

    const label = button.textContent;
    button.disabled = true;
    button.textContent = "Creating account…";
    try {
      const session = await authService.register(data.get("fullName"), data.get("email"), data.get("password"));
      showToast(`Account created. Signed in as ${session.user.role}.`, "success");
      window.location.hash = "/";
    } catch (exception) {
      if (error) error.innerHTML = errorMessage(exception);
    } finally {
      button.disabled = false;
      button.textContent = label;
    }
  };

  form.addEventListener("submit", onSubmit);
  cleanups.push(() => form.removeEventListener?.("submit", onSubmit));
}

export function destroy() {
  cleanups.forEach((fn) => fn());
  cleanups.length = 0;
}
