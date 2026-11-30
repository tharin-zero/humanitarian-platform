import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

function queryString(params = {}) {
  const query = new URLSearchParams();
  for (const [key, value] of Object.entries(params)) {
    if (value !== undefined && value !== null && value !== "") query.set(key, value);
  }
  return query.size ? `?${query}` : "";
}

export const reportsApi = {
  getOverview() { return apiClient.get(endpoints.reports.overview); },
  getRequestSummary(params = {}) { return apiClient.get(`${endpoints.reports.requests}${queryString(params)}`); },
  getResourceReport() { return apiClient.get(endpoints.reports.resources); },
  getVolunteerReport() { return apiClient.get(endpoints.reports.volunteers); }
};
