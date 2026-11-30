import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

function queryString(params = {}) {
  const query = new URLSearchParams();
  for (const [key, value] of Object.entries(params)) {
    if (value !== undefined && value !== null && value !== "") query.set(key, value);
  }
  return query.size ? `?${query}` : "";
}

export const requestsApi = {
  create(dto) { return apiClient.post(endpoints.requests.collection, dto); },
  listAll(params = {}) { return apiClient.get(`${endpoints.requests.collection}${queryString(params)}`); },
  getMyRequests() { return apiClient.get(endpoints.requests.mine); },
  getById(id) { return apiClient.get(endpoints.requests.byId(id)); },
  changeStatus(id, dto) { return apiClient.patch(endpoints.requests.status(id), dto); },
  getAllocations(id) { return apiClient.get(endpoints.allocations(id)); },
  allocateShelter(id, body) { return apiClient.post(`${endpoints.allocations(id)}/shelter`, body); },
  allocateResource(id, body) { return apiClient.post(`${endpoints.allocations(id)}/resource`, body); }
};
