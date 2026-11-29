import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const authApi = {
  login(credentials) { return apiClient.post(endpoints.auth.login, credentials); },
  register(details) { return apiClient.post(endpoints.auth.register, details); }
};
