import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const organisationsApi = {
  register(dto) { return apiClient.post(endpoints.organisations.collection, dto); },
  getDirectory() { return apiClient.get(endpoints.organisations.collection); },
  getAllForAdmin() { return apiClient.get(endpoints.organisations.admin); },
  getById(id) { return apiClient.get(endpoints.organisations.byId(id)); },
  update(id, dto) { return apiClient.put(endpoints.organisations.byId(id), dto); },
  setStatus(id, dto) { return apiClient.patch(endpoints.organisations.status(id), dto); }
};
