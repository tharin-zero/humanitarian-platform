import { STORAGE_KEYS } from "../utils/constants.js";

function decodeJwtPayload(token) {
  try {
    const payload = token.split(".")[1].replace(/-/g, "+").replace(/_/g, "/");
    const padded = payload.padEnd(Math.ceil(payload.length / 4) * 4, "=");
    return JSON.parse(decodeURIComponent(Array.from(atob(padded), (char) =>
      `%${char.charCodeAt(0).toString(16).padStart(2, "0")}`).join("")));
  } catch {
    return null;
  }
}

function normalizeSession(response) {
  if (!response?.token || !response?.userId || !response?.role) {
    throw new Error("The authentication response did not match the backend AuthResponseDto.");
  }
  return {
    token: response.token,
    expiresAtUtc: response.expiresAtUtc,
    user: {
      id: response.userId,
      fullName: response.fullName,
      role: response.role
    }
  };
}

export const sessionService = {
  getSession() {
    try {
      const raw = sessionStorage.getItem(STORAGE_KEYS.SESSION);
      if (!raw) return null;
      const session = JSON.parse(raw);
      if (!session?.token) return null;
      if (session.expiresAtUtc && Date.now() >= new Date(session.expiresAtUtc).getTime()) {
        this.clear();
        return null;
      }
      return session;
    } catch {
      this.clear();
      return null;
    }
  },

  setFromAuthResponse(response) {
    const session = normalizeSession(response);
    sessionStorage.setItem(STORAGE_KEYS.SESSION, JSON.stringify(session));
    return session;
  },

  getToken() {
    const session = this.getSession();
    return session?.token ?? null;
  },

  getUser() {
    const session = this.getSession();
    if (!session) return null;
    const claims = decodeJwtPayload(session.token) ?? {};
    return {
      ...session.user,
      // The API issues "sub", "name", "email", and "role" claims.
      id: session.user?.id ?? claims.sub,
      fullName: session.user?.fullName ?? claims.name,
      email: session.user?.email ?? claims.email,
      role: session.user?.role ?? claims.role
    };
  },

  updateUser(fields) {
    const session = this.getSession();
    if (!session) return null;
    session.user = { ...session.user, ...fields };
    sessionStorage.setItem(STORAGE_KEYS.SESSION, JSON.stringify(session));
    return this.getUser();
  },

  isAuthenticated() {
    return Boolean(this.getToken() && this.getUser()?.id);
  },

  clear() {
    sessionStorage.removeItem(STORAGE_KEYS.SESSION);
  }
};
