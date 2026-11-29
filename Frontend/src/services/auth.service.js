import { authApi } from "../api/auth.api.js";
import { sessionService } from "./session.service.js";

export const authService = {
  async login(email, password) {
    const response = await authApi.login({ email, password });
    return sessionService.setFromAuthResponse(response);
  },
  async register(fullName, email, password) {
    // Backend self-registration always creates a Citizen and returns AuthResponseDto.
    const response = await authApi.register({ fullName, email, password });
    return sessionService.setFromAuthResponse(response);
  },
  logout() {
    sessionService.clear();
    window.dispatchEvent(new CustomEvent("auth:logout"));
  },
  getCurrentUser() { return sessionService.getUser(); },
  isAuthenticated() { return sessionService.isAuthenticated(); }
};
