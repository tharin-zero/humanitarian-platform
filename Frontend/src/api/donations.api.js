import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const donationsApi = {
  createDonorProfile(dto) { return apiClient.post(endpoints.donations.myDonorProfile, dto); },
  getDonors() { return apiClient.get(endpoints.donations.donors); },
  listCampaigns() { return apiClient.get(endpoints.donations.campaigns); },
  createCampaign(dto) { return apiClient.post(endpoints.donations.campaigns, dto); },
  updateCampaignStatus(id, dto) { return apiClient.patch(`${endpoints.donations.campaigns}/${id}/status`, dto); },
  recordDonation(dto) { return apiClient.post(endpoints.donations.collection, dto); },
  listDonations({ donorId, campaignId, status } = {}) {
    const q = new URLSearchParams();
    if (donorId) q.set("donorId", donorId);
    if (campaignId) q.set("campaignId", campaignId);
    if (status) q.set("status", status);
    return apiClient.get(`${endpoints.donations.collection}${q.size ? `?${q}` : ""}`);
  },
  updateDonationStatus(id, dto) { return apiClient.patch(`${endpoints.donations.collection}/${id}/status`, dto); },
  allocateDonation(id, dto) { return apiClient.post(`${endpoints.donations.collection}/${id}/allocations`, dto); }
};
