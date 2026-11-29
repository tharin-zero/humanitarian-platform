import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const auditApi = {
  // Controller supports query filtering and pagination. Parameters are passed as supplied.
  list(query = {}) {
    const params = new URLSearchParams();
    for (const [key, value] of Object.entries(query)) {
      if (value !== undefined && value !== null && value !== "") params.set(key, value);
    }
    return apiClient.get(`${endpoints.audit}${params.size ? `?${params}` : ""}`);
  }
};
