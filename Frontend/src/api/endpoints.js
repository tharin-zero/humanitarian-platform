// Paths below are verified against src/Api/Controllers in the supplied backend.
export const endpoints = Object.freeze({
  auth: { login: "/api/auth/login", register: "/api/auth/register" },
  citizenProfile: "/api/users/me",
  requests: { collection: "/api/requests", mine: "/api/requests/mine", byId: (id) => `/api/requests/${id}`, status: (id) => `/api/requests/${id}/status` },
  evidence: { collection: (requestId) => `/api/requests/${requestId}/evidence`, download: (requestId, fileId) => `/api/requests/${requestId}/evidence/${fileId}/download` },
  crises: { collection: "/api/crisisevents", byId: (id) => `/api/crisisevents/${id}`, activation: (id) => `/api/crisisevents/${id}/activation` },
  aiReview: { collection: (requestId) => `/api/requests/${requestId}/ai-review`, decision: (requestId) => `/api/requests/${requestId}/ai-review/decision` },
  resources: { collection: "/api/resources", byId: (id) => `/api/resources/${id}`, adjustments: (id) => `/api/resources/${id}/adjustments`, replenishments: (id) => `/api/resources/${id}/replenishments`, dispatches: (id) => `/api/resources/${id}/dispatches`, movements: (id) => `/api/resources/${id}/movements` },
  shelters: { collection: "/api/shelters", byId: (id) => `/api/shelters/${id}`, availability: (id) => `/api/shelters/${id}/availability` },
  volunteers: { collection: "/api/volunteers", myProfile: "/api/volunteers/me/profile", myAvailability: "/api/volunteers/me/availability", assignments: "/api/volunteers/assignments" },
  donations: { donors: "/api/donors", myDonorProfile: "/api/donors/me/profile", campaigns: "/api/donation-campaigns", collection: "/api/donations" },
  organisations: { collection: "/api/organisations", admin: "/api/organisations/admin", byId: (id) => `/api/organisations/${id}`, status: (id) => `/api/organisations/${id}/status` },
  notifications: { mine: "/api/notifications/mine", preferences: "/api/notifications/preferences", phone: "/api/notifications/phone" },
  reports: { overview: "/api/reports/overview", requests: "/api/reports/requests", resources: "/api/reports/resources", volunteers: "/api/reports/volunteers" },
  adminUsers: { collection: "/api/admin/users", role: (id) => `/api/admin/users/${id}/role` },
  allocations: (requestId) => `/api/requests/${requestId}/allocations`,
  audit: "/api/audit",
  integrations: { geocode: "/api/integrations/geocode" },
  decisionSupport: "/api/decision-support"
});
