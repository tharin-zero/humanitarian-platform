import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const crisisApi = {
  getAll() { return apiClient.get(endpoints.crises.collection); },
  getById(id) { return apiClient.get(endpoints.crises.byId(id)); },
  create(dto) { return apiClient.post(endpoints.crises.collection, dto); },
  update(id, dto) { return apiClient.put(endpoints.crises.byId(id), dto); },
  setActivation(id, isActive) { return apiClient.patch(endpoints.crises.activation(id), { isActive }); }
};
