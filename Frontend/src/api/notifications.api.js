import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const notificationsApi = {
  getMine() { return apiClient.get(endpoints.notifications.mine); },
  getPreferences() { return apiClient.get(endpoints.notifications.preferences); },
  updatePreferences(dto) { return apiClient.put(endpoints.notifications.preferences, dto); },
  updatePhone(dto) { return apiClient.put(endpoints.notifications.phone, dto); }
};
