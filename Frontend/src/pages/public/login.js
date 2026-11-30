import { authService } from "../../services/auth.service.js";
import { showToast } from "../../components/feedback/toast.js";
import { errorMessage } from "../../components/feedback/errorMessage.js";
import { formField } from "../../components/common/formField.js";
import coverPhoto from "../../assets/cover_photo.jpg";

const cleanups = [];

const ICON_HEART = `<svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M19 14c1.49-1.46 3-3.21 3-5.5A5.5 5.5 0 0 0 16.5 3c-1.76 0-3 .5-4.5 2-1.5-1.5-2.74-2-4.5-2A5.5 5.5 0 0 0 2 8.5c0 2.3 1.5 4.05 3 5.5l7 7Z"/></svg>`;
const ICON_EYE = `<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12Z"/><circle cx="12" cy="12" r="3"/></svg>`;
const ICON_EYE_OFF = `<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M9.88 9.88a3 3 0 1 0 4.24 4.24"/><path d="M10.73 5.08A10.4 10.4 0 0 1 12 5c6.5 0 10 7 10 7a17.6 17.6 0 0 1-2.16 3.19"/><path d="M6.61 6.61A17.5 17.5 0 0 0 2 12s3.5 7 10 7a9.7 9.7 0 0 0 5.39-1.61"/><path d="m2 2 20 20"/></svg>`;
const ICON_CHECK = `<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M20 6 9 17l-5-5"/></svg>`;
const ICON_ACTIVITY = `<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M22 12h-4l-3 9L9 3l-3 9H2"/></svg>`;

function bindPasswordToggle(form) {
  const toggle = form.querySelector("[data-password-toggle]");
  const password = form.querySelector('[name="password"]') || form.elements?.password;
  if (!toggle || !password) return;

  const sync = (visible) => {
    toggle.setAttribute("aria-pressed", String(visible));
    toggle.setAttribute("aria-label", visible ? "Hide password" : "Show password");
    toggle.innerHTML = visible ? ICON_EYE_OFF : ICON_EYE;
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
  return `<section class="auth-split" style="--auth-photo: url('${coverPhoto}')">
    <aside class="auth-hero" aria-labelledby="login-hero-title">
      <div class="auth-hero__logo">${ICON_HEART}<span>Humanitarian Platform</span></div>
      <div class="auth-hero__copy">
        <h1 id="login-hero-title">Help is coordinated here. You are not alone.</h1>
        <p>Tell us what you need and where. A coordinator reviews every request and keeps you updated until help arrives.</p>
        <ul class="auth-hero__trust">
          <li>${ICON_CHECK}<span>Requests reviewed by people</span></li>
          <li>${ICON_ACTIVITY}<span>Live status updates</span></li>
        </ul>
      </div>
    </aside>

    <div class="auth-panel">
      <p class="auth-panel__switch">New here? <a href="#/register">Create an account</a></p>

      <div class="auth-panel__main">
        <header class="auth-panel__head">
          <h2>Welcome back</h2>
          <p>Sign in to follow your requests and updates.</p>
        </header>

        <form id="login-form" class="auth-form">
          ${formField({ name: "email", label: "Email", type: "email", required: true, autocomplete: "email", placeholder: "you@example.com" })}
          <div class="form-field password-field">
            <div class="password-field__row">
              <label for="field-password"><span>Password</span></label>
              <!-- Enable once a forgot-password route exists:
              <a href="#/forgot-password">Forgot it?</a> -->
            </div>
            <div class="password-field__control">
              <input id="field-password" name="password" type="password" required autocomplete="current-password">
              <button class="password-field__toggle" type="button" data-password-toggle aria-label="Show password" aria-pressed="false">${ICON_EYE}</button>
            </div>
          </div>
          <div id="form-error" class="auth-form__error" aria-live="polite"></div>
          <button class="button button--primary button--lg" type="submit">Sign in</button>
        </form>
      </div>

      <p class="emergency-strip">Need urgent help? Call the emergency line: <strong>[YOUR HOTLINE NUMBER]</strong></p>
    </div>
  </section>`;
}

export function init() {
  destroy();
  document.body.classList.add("is-auth-page");
  const form = document.querySelector("#login-form");
  if (!form) return;

  bindPasswordToggle(form);

  const button = form.querySelector('button[type="submit"]');
  const error = document.querySelector("#form-error") || form.querySelector("#form-error");
  const onSubmit = async (event) => {
    event.preventDefault();
    if (error) error.innerHTML = "";
    if (!button) return;

    const label = button.textContent;
    button.disabled = true;
    button.textContent = "Signing in…";
    const data = new FormData(form);
    try {
      const session = await authService.login(data.get("email"), data.get("password"));
      showToast(`Welcome, ${session.user.fullName}.`, "success");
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
  document.body.classList.remove("is-auth-page");
  cleanups.forEach((fn) => fn());
  cleanups.length = 0;
}
