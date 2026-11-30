import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const citizenProfileApi = {
  getMine() { return apiClient.get(endpoints.citizenProfile); },
  updateMine(dto) { return apiClient.put(endpoints.citizenProfile, dto); }
};
