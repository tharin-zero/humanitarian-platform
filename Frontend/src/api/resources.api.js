import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const resourcesApi = {
  list({ category, lowStockOnly } = {}) {
    const query = new URLSearchParams();
    if (category) query.set("category", category);
    if (lowStockOnly !== undefined) query.set("lowStockOnly", String(lowStockOnly));
    return apiClient.get(`${endpoints.resources.collection}${query.size ? `?${query}` : ""}`);
  },
  getById(id) { return apiClient.get(endpoints.resources.byId(id)); },
  create(dto) { return apiClient.post(endpoints.resources.collection, dto); },
  update(id, dto) { return apiClient.put(endpoints.resources.byId(id), dto); },
  remove(id) { return apiClient.delete(endpoints.resources.byId(id)); },
  adjust(id, dto) { return apiClient.post(endpoints.resources.adjustments(id), dto); },
  replenish(id, dto) { return apiClient.post(endpoints.resources.replenishments(id), dto); },
  dispatch(id, dto) { return apiClient.post(endpoints.resources.dispatches(id), dto); },
  getMovements(id) { return apiClient.get(endpoints.resources.movements(id)); }
};
