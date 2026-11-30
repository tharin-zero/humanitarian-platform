import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const volunteersApi = {
  createMyProfile(dto) { return apiClient.post(endpoints.volunteers.myProfile, dto); },
  getMyProfile() { return apiClient.get(endpoints.volunteers.myProfile); },
  updateMyProfile(dto) { return apiClient.put(endpoints.volunteers.myProfile, dto); },
  list({ status } = {}) { const q = new URLSearchParams(); if (status) q.set("status", status); return apiClient.get(`${endpoints.volunteers.collection}${q.size ? `?${q}` : ""}`); },
  setStatus(id, dto) { return apiClient.patch(`${endpoints.volunteers.collection}/${id}/status`, dto); },
  addMyAvailability(dto) { return apiClient.post(endpoints.volunteers.myAvailability, dto); },
  deleteMyAvailability(id) { return apiClient.delete(`${endpoints.volunteers.myAvailability}/${id}`); },
  getAssignments({ volunteerId, status } = {}) {
    const q = new URLSearchParams();
    if (volunteerId) q.set("volunteerId", volunteerId);
    if (status) q.set("status", status);
    return apiClient.get(`${endpoints.volunteers.assignments}${q.size ? `?${q}` : ""}`);
  },
  createAssignment(volunteerId, dto) { return apiClient.post(`${endpoints.volunteers.collection}/${volunteerId}/assignments`, dto); },
  acceptAssignment(id) { return apiClient.post(`${endpoints.volunteers.assignments}/${id}/accept`); },
  rejectAssignment(id) { return apiClient.post(`${endpoints.volunteers.assignments}/${id}/reject`); },
  startAssignment(id) { return apiClient.post(`${endpoints.volunteers.assignments}/${id}/start`); },
  completeAssignment(id, dto) { return apiClient.post(`${endpoints.volunteers.assignments}/${id}/complete`, dto); },
  verifyAssignment(id) { return apiClient.post(`${endpoints.volunteers.assignments}/${id}/verify`); },
  getAssignment(id) { return this.getAssignments().then(items => items.find(item => item.id === id) || null); }
};
