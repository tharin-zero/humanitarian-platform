import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const integrationsApi = Object.freeze({
  geocode(address) {
    const query = encodeURIComponent(String(address || "").trim());
    return apiClient.get(`${endpoints.integrations.geocode}?address=${query}`);
  }
});
