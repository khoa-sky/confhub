import { create } from "zustand";
import { persist } from "zustand/middleware";
import { httpClient, normalizeApiError } from "../../shared/api/httpClient";

export interface UserAccount {
  id: string;
  email: string;
  displayName: string;
  affiliation: string;
  roles: string[];
  claims: unknown[];
}
export interface AuthTokens {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  tokenType: string;
  user: UserAccount;
}
export interface RegisterInput {
  email: string; password: string; displayName: string; affiliation: string; role: string;
}
interface AuthState {
  user: UserAccount | null;
  accessToken: string | null;
  refreshToken: string | null;
  setSession: (session: AuthTokens) => void;
  clearSession: () => void;
  login: (email: string, password: string) => Promise<void>;
  register: (input: RegisterInput) => Promise<void>;
  logout: () => Promise<void>;
  restoreSession: () => Promise<void>;
}
export const useAuthStore = create<AuthState>()(persist((set, get) => ({
  user: null, accessToken: null, refreshToken: null,
  setSession: ({ user, accessToken, refreshToken }) => set({ user, accessToken, refreshToken }),
  clearSession: () => set({ user: null, accessToken: null, refreshToken: null }),
  login: async (email, password) => {
    const { data } = await httpClient.post<AuthTokens>("/auth/login", { email, password });
    get().setSession(data);
  },
  register: async (input) => {
    const { data } = await httpClient.post<AuthTokens>("/auth/register", input);
    get().setSession(data);
  },
  logout: async () => {
    try { await httpClient.post("/auth/logout", { refreshToken: get().refreshToken }); }
    catch (error) { if (normalizeApiError(error).status !== 404) throw error; }
    finally { get().clearSession(); }
  },
  restoreSession: async () => {
    if (!get().accessToken && !get().refreshToken) return;
    try {
      const { data } = await httpClient.get<UserAccount>("/auth/me");
      set({ user: data });
    } catch (error) {
      const { status } = normalizeApiError(error);
      if (status !== 404 && status !== 0) get().clearSession();
    }
  },
}), {
  name: "confhub-session",
  partialize: ({ user, accessToken, refreshToken }) => ({ user, accessToken, refreshToken }),
}));
