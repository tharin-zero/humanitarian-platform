import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const adminUsersApi = {
  changeRole(userId, dto) { return apiClient.patch(endpoints.adminUsers.role(userId), dto); }
};
