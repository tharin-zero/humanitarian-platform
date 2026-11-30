import { sessionService } from "../services/session.service.js";

const environment = import.meta.env || {};
const baseUrl = (environment.VITE_API_BASE_URL || "http://localhost:5080").replace(/\/+$/, "");
const timeoutMs = Number(environment.VITE_API_TIMEOUT_MS || 15000);

export class ApiError extends Error {
  constructor(message, { status = 0, data = null, url = "" } = {}) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.data = data;
    this.url = url;
  }
}

async function parseResponse(response) {
  if (response.status === 204 || response.status === 205) return null;
  const text = await response.text();
  if (!text) return null;
  const contentType = response.headers.get("content-type") || "";
  if (contentType.includes("application/json") || contentType.includes("+json")) {
    try { return JSON.parse(text); } catch { return text; }
  }
  return text;
}

function errorMessage(data, status) {
  if (typeof data === "string" && data.trim()) return data;
  if (data?.detail) return data.detail;
  if (data?.message) return data.message;
  if (data?.title) return data.title;
  if (data?.errors) return Object.values(data.errors).flat().join(" ");
  return `Request failed with HTTP ${status}.`;
}

async function request(method, path, body, options = {}) {
  const url = `${baseUrl}${path.startsWith("/") ? "" : "/"}${path}`;
  const headers = new Headers(options.headers || {});
  const token = sessionService.getToken();
  if (token && !headers.has("Authorization")) headers.set("Authorization", `Bearer ${token}`);

  const isFormData = typeof FormData !== "undefined" && body instanceof FormData;
  if (body !== undefined && body !== null && !isFormData && !headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }

  const controller = new AbortController();
  const timeout = setTimeout(() => controller.abort(new DOMException("Request timed out", "TimeoutError")), options.timeoutMs ?? timeoutMs);
  const externalSignal = options.signal;
  const abortFromExternal = () => controller.abort(externalSignal.reason);
  if (externalSignal) {
    if (externalSignal.aborted) abortFromExternal();
    else externalSignal.addEventListener("abort", abortFromExternal, { once: true });
  }

  try {
    const response = await fetch(url, {
      method,
      headers,
      body: body === undefined || body === null ? undefined : (isFormData || typeof body === "string" ? body : JSON.stringify(body)),
      signal: controller.signal
    });
    const data = await parseResponse(response);
    if (!response.ok) {
      if (response.status === 401) {
        sessionService.clear();
        window.dispatchEvent(new CustomEvent("auth:unauthorized"));
      }
      const message = response.status === 403
        ? "You do not have permission to perform this action."
        : errorMessage(data, response.status);
      throw new ApiError(message, { status: response.status, data, url });
    }
    return data;
  } catch (error) {
    if (error instanceof ApiError) throw error;
    if (error?.name === "AbortError" || error?.name === "TimeoutError") {
      throw new ApiError("The request timed out. Please try again.", { url });
    }
    throw new ApiError("Unable to reach the API. Check the backend URL and your network connection.", { url });
  } finally {
    clearTimeout(timeout);
    externalSignal?.removeEventListener("abort", abortFromExternal);
  }
}

async function requestBlob(path, options = {}) {
  const url = `${baseUrl}${path.startsWith("/") ? "" : "/"}${path}`;
  const headers = new Headers(options.headers || {});
  const token = sessionService.getToken();
  if (token && !headers.has("Authorization")) headers.set("Authorization", `Bearer ${token}`);

  const controller = new AbortController();
  const timeout = setTimeout(() => controller.abort(new DOMException("Request timed out", "TimeoutError")), options.timeoutMs ?? timeoutMs);
  const externalSignal = options.signal;
  const abortFromExternal = () => controller.abort(externalSignal.reason);
  if (externalSignal) {
    if (externalSignal.aborted) abortFromExternal();
    else externalSignal.addEventListener("abort", abortFromExternal, { once: true });
  }

  try {
    const response = await fetch(url, { method: "GET", headers, signal: controller.signal });
    if (!response.ok) {
      if (response.status === 401) {
        sessionService.clear();
        window.dispatchEvent(new CustomEvent("auth:unauthorized"));
      }
      const data = await parseResponse(response.clone());
      const message = response.status === 403
        ? "You do not have permission to perform this action."
        : errorMessage(data, response.status);
      throw new ApiError(message, { status: response.status, data, url });
    }
    const disposition = response.headers.get("content-disposition") || "";
    const encoded = disposition.match(/filename\*=UTF-8''([^;]+)/i)?.[1];
    const quoted = disposition.match(/filename="?([^";]+)"?/i)?.[1];
    const fallback = encoded ? decodeURIComponent(encoded.trim()) : quoted?.trim();
    return {
      blob: await response.blob(),
      fileName: fallback || "download",
      contentType: response.headers.get("content-type") || "application/octet-stream"
    };
  } catch (error) {
    if (error instanceof ApiError) throw error;
    if (error?.name === "AbortError" || error?.name === "TimeoutError") {
      throw new ApiError("The request timed out. Please try again.", { url });
    }
    throw new ApiError("Unable to reach the API. Check the backend URL and your network connection.", { url });
  } finally {
    clearTimeout(timeout);
    externalSignal?.removeEventListener("abort", abortFromExternal);
  }
}

export function saveBlob(blob, fileName = "download") {
  const url = URL.createObjectURL(blob);
  const anchor = document.createElement("a");
  anchor.href = url;
  anchor.download = fileName;
  document.body.append(anchor);
  anchor.click();
  anchor.remove();
  window.setTimeout(() => URL.revokeObjectURL(url), 1000);
}

export const apiClient = Object.freeze({
  get: (path, options) => request("GET", path, undefined, options),
  post: (path, body, options) => request("POST", path, body, options),
  postForm: (path, formData, options) => request("POST", path, formData, options),
  upload: (path, formData, options) => request("POST", path, formData, options),
  getBlob: (path, options) => requestBlob(path, options),
  saveBlob,
  put: (path, body, options) => request("PUT", path, body, options),
  patch: (path, body, options) => request("PATCH", path, body, options),
  delete: (path, options) => request("DELETE", path, undefined, options),
  get baseUrl() { return baseUrl; }
});
