import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const reportsApi = {
  getOverview() { return apiClient.get(endpoints.reports.overview); },
  getRequestReport({ fromUtc, toUtc } = {}) {
    const q = new URLSearchParams();
    if (fromUtc) q.set("fromUtc", fromUtc);
    if (toUtc) q.set("toUtc", toUtc);
    return apiClient.get(`${endpoints.reports.requests}${q.size ? `?${q}` : ""}`);
  },
  getResourceReport() { return apiClient.get(endpoints.reports.resources); },
  getVolunteerReport() { return apiClient.get(endpoints.reports.volunteers); }
};
