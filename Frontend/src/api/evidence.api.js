import { apiClient } from "./apiClient.js";
import { endpoints } from "./endpoints.js";

export const evidenceApi = {
  list(requestId) { return apiClient.get(endpoints.evidence.collection(requestId)); },
  upload(requestId, file) {
    const form = new FormData();
    form.append("file", file);
    return apiClient.upload(endpoints.evidence.collection(requestId), form);
  },
  download(requestId, fileId) { return apiClient.getBlob(endpoints.evidence.download(requestId, fileId)); }
};
