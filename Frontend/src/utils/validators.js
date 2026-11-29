export const validators = {
  required(value) { return String(value ?? "").trim().length > 0; },
  email(value) { return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(String(value ?? "")); },
  password(value) { return String(value ?? "").length >= 8 && String(value ?? "").length <= 128; }
};
