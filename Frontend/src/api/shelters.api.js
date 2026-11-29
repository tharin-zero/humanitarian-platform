import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const sheltersApi = {
  list({ includeUnavailable = false } = {}) { return apiClient.get(`${endpoints.shelters.collection}?includeUnavailable=${includeUnavailable}`); },
  getById(id) { return apiClient.get(endpoints.shelters.byId(id)); },
  create(dto) { return apiClient.post(endpoints.shelters.collection, dto); },
  update(id, dto) { return apiClient.put(endpoints.shelters.byId(id), dto); },
  remove(id) { return apiClient.delete(endpoints.shelters.byId(id)); },
  setAvailability(id, dto) { return apiClient.patch(endpoints.shelters.availability(id), dto); }
};
