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
<<<<<<< HEAD
  getRequestSummary(params = {}) { return apiClient.get(`${endpoints.reports.requests}${queryString(params)}`); },
=======
  getRequestSummary({ fromUtc, toUtc } = {}) {
    const params = new URLSearchParams();
    if (fromUtc) params.set("fromUtc", fromUtc);
    if (toUtc) params.set("toUtc", toUtc);
    return apiClient.get(`${endpoints.reports.requests}${params.size ? `?${params}` : ""}`);
  },
>>>>>>> 20de1a7758d2e7f1078c48dc5e66865b55f36679
  getResourceReport() { return apiClient.get(endpoints.reports.resources); },
  getVolunteerReport() { return apiClient.get(endpoints.reports.volunteers); }
};
