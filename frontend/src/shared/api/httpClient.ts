import axios, { type InternalAxiosRequestConfig } from "axios";
import { useAuthStore, type AuthTokens } from "../../features/auth/authStore";

export interface ApiError {
  title: string;
  detail: string;
  status: number;
  traceId?: string;
}
export function normalizeApiError(error: unknown): ApiError {
  if (axios.isAxiosError(error)) {
    const problem = error.response?.data;
    return {
      title: typeof problem?.title === "string" ? problem.title : "Request failed",
      detail: typeof problem?.detail === "string" ? problem.detail : "Unable to complete the request. Please try again.",
      status: error.response?.status ?? 0,
      traceId: typeof problem?.traceId === "string" ? problem.traceId : undefined,
    };
  }
  if (error && typeof error === "object" && "detail" in error && "status" in error) return error as ApiError;
  return { title: "Unexpected error", detail: "Unable to complete the request. Please try again.", status: 0 };
}
export const httpClient = axios.create({ baseURL: "/api", timeout: 15000 });
const refreshClient = axios.create({ baseURL: "/api", timeout: 15000 });
let refreshRequest: Promise<AuthTokens> | null = null;
httpClient.interceptors.request.use((config) => {
  const token = useAuthStore.getState().accessToken;
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});
httpClient.interceptors.response.use(response => response, async (error: unknown) => {
  if (!axios.isAxiosError(error)) return Promise.reject(normalizeApiError(error));
  const config = error.config as (InternalAxiosRequestConfig & { retried?: boolean }) | undefined;
  const store = useAuthStore.getState();
  const isAuthRequest = /\/auth\/(login|register|refresh|logout)/.test(config?.url ?? "");
  if (error.response?.status !== 401 || !config || config.retried || isAuthRequest || !store.refreshToken) {
    return Promise.reject(normalizeApiError(error));
  }
  config.retried = true;
  const oldRefreshToken = store.refreshToken;
  try {
    if (!refreshRequest) {
      refreshRequest = refreshClient.post<AuthTokens>("/auth/refresh", { refreshToken: oldRefreshToken })
        .then(({ data }) => {
          if (useAuthStore.getState().refreshToken !== oldRefreshToken) throw new Error("Session changed");
          useAuthStore.getState().setSession(data);
          return data;
        }).finally(() => { refreshRequest = null; });
    }
    const session = await refreshRequest;
    config.headers.Authorization = `Bearer ${session.accessToken}`;
    return await httpClient.request(config);
  } catch (refreshError) {
    if (useAuthStore.getState().refreshToken === oldRefreshToken) useAuthStore.getState().clearSession();
    return Promise.reject(normalizeApiError(refreshError));
  }
});
