import axios from "axios";
import { clearAuthTokenIfExpired, getAuthToken } from "./auth-token";
import { normalizeApiBaseUrl } from "./public-url";

export const apiClient = axios.create({
  baseURL: normalizeApiBaseUrl(process.env.NEXT_PUBLIC_API_BASE_URL, "https://api.topstock360.com"),
  headers: {
    Accept: "application/json",
  },
  timeout: 10_000,
});

apiClient.interceptors.request.use((config) => {
  const token = getAuthToken();

  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) clearAuthTokenIfExpired();
    return Promise.reject(error);
  },
);
