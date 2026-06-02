import { authApi } from "@/features/auth/api/auth.api";
import { getLocalStorage, setLocalStorage } from "@/stores/localStorageProvider";
// import { getSessionStorage, setSessionStorage } from "@/stores/sessionStorageProvider";
import axios from "axios";

const API_BASE_URL = import.meta.env.PROD
  // ? new URL(import.meta.env.VITE_API_BASE_URL).pathname
  ? "/api/v1"
  : import.meta.env.VITE_API_BASE_URL;

export const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    "Content-Type": "application/json",
  },
  withCredentials: true
});

apiClient.interceptors.request.use((config) => {
  // const token = sessionStorage.getItem("accessToken");
  const token = getLocalStorage<string>("accessToken");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// ── Response interceptor: bắt 401, refresh rồi retry ─────────────────────────
let isRefreshing = false;
let pendingQueue: Array<{
  resolve: (token: string) => void;
  reject: (err: unknown) => void;
}> = [];

function processQueue(error: unknown, token: string | null) {
  pendingQueue.forEach((p) => (error ? p.reject(error) : p.resolve(token!)));
  pendingQueue = [];
}

apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config;
    const requestUrl = originalRequest?.url ?? "";

    if (
      error.response?.status !== 401 ||
      originalRequest._retry ||
      requestUrl.includes("/auth/refresh-token") ||
      requestUrl.includes("/auth/logout")
    ) {
      return Promise.reject(error);
    }

    // Nếu đang refresh rồi → queue request lại, chờ token mới
    if (isRefreshing) {
      return new Promise((resolve, reject) => {
        pendingQueue.push({
          resolve: (token) => {
            originalRequest.headers.Authorization = `Bearer ${token}`;
            resolve(apiClient(originalRequest));
          },
          reject,
        });
      });
    }

    originalRequest._retry = true;
    isRefreshing = true;

    try {
      const data = await authApi.refreshToken();
      const newToken = data.data.accessToken;
      console.log("Get new token!!");
      setLocalStorage<string>("accessToken", newToken);
      apiClient.defaults.headers.common.Authorization = `Bearer ${newToken}`;

      if (typeof window !== "undefined") {
        window.dispatchEvent(
          new CustomEvent("auth:refresh", {
            detail: { accessToken: newToken },
          }),
        );
      }

      processQueue(null, newToken);
      return apiClient(originalRequest); // retry request gốc
    } catch (refreshError) {
      processQueue(refreshError, null);
      // Refresh fail → force logout
      window.dispatchEvent(new CustomEvent("auth:logout"));
      return Promise.reject(refreshError);
    } finally {
      isRefreshing = false;
    }
  },
);

export default apiClient;
