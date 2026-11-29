import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const requestsApi = {
  create(dto) { return apiClient.post(endpoints.requests.collection, dto); },
  getMyRequests() { return apiClient.get(endpoints.requests.mine); },
  getById(id) { return apiClient.get(endpoints.requests.byId(id)); },
  changeStatus(id, dto) { return apiClient.patch(endpoints.requests.status(id), dto); },
  getAllocations(id) { return apiClient.get(endpoints.allocations(id)); },
  allocateShelter(id) { return apiClient.post(`${endpoints.allocations(id)}/shelter`); },
  allocateResource(id) { return apiClient.post(`${endpoints.allocations(id)}/resource`); }
};
