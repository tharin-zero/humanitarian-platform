import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const aiApi = {
  createReview(requestId) { return apiClient.post(endpoints.aiReview.collection(requestId)); },
  getLatestReview(requestId) { return apiClient.get(endpoints.aiReview.collection(requestId)); },
  submitHumanDecision(requestId, dto) { return apiClient.post(endpoints.aiReview.decision(requestId), dto); },
  findDuplicates(requestId) { return apiClient.get(`${endpoints.decisionSupport}/requests/${requestId}/duplicates`); },
  matchResources(requestId, quantity = 1) { return apiClient.get(`${endpoints.decisionSupport}/requests/${requestId}/resource-matches?quantity=${encodeURIComponent(quantity)}`); },
  getDemandForecast({ crisisEventId, days } = {}) {
    const query = new URLSearchParams();
    if (crisisEventId) query.set("crisisEventId", crisisEventId);
    if (days !== undefined) query.set("days", days);
    return apiClient.get(`${endpoints.decisionSupport}/demand-forecast${query.size ? `?${query}` : ""}`);
  },
  scanSuspiciousActivity() { return apiClient.post(`${endpoints.decisionSupport}/suspicious-activity/scan`); },
  translatePhrase(phraseKey, language) { return apiClient.get(`${endpoints.decisionSupport}/translations/${encodeURIComponent(phraseKey)}?language=${encodeURIComponent(language)}`); }
};
