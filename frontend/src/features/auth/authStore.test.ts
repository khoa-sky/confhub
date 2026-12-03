// @vitest-environment jsdom
import { afterAll, afterEach, beforeAll, expect, it } from "vitest";
import { http, HttpResponse } from "msw";
import { setupServer } from "msw/node";
import { useAuthStore, type AuthTokens, type UserAccount } from "./authStore";

const server = setupServer();
const user: UserAccount = { id: "user", email: "author@example.org", displayName: "Author", affiliation: "University", roles: ["Author"], claims: [] };
const session: AuthTokens = { user, accessToken: "access", refreshToken: "refresh", expiresIn: 3600, tokenType: "Bearer" };

beforeAll(() => server.listen({ onUnhandledRequest: "error" }));
afterEach(() => { server.resetHandlers(); useAuthStore.getState().clearSession(); localStorage.clear(); });
afterAll(() => server.close());

it("RestoreSession_WhenMeEndpointReturnsAccount_UpdatesUserAndKeepsTokens", async () => {
  useAuthStore.getState().setSession(session);
  server.use(http.get("http://localhost:5173/api/auth/me", () => HttpResponse.json({ ...user, displayName: "Restored Author" })));

  await useAuthStore.getState().restoreSession();

  expect(useAuthStore.getState().user?.displayName).toBe("Restored Author");
  expect(useAuthStore.getState().accessToken).toBe("access");
  expect(useAuthStore.getState().refreshToken).toBe("refresh");
});

it("RestoreSession_WhenMeEndpointMissing_KeepsPersistedSession", async () => {
  useAuthStore.getState().setSession(session);
  server.use(http.get("http://localhost:5173/api/auth/me", () => HttpResponse.json({ title: "Not Found", status: 404 }, { status: 404 })));

  await useAuthStore.getState().restoreSession();

  expect(useAuthStore.getState().user?.id).toBe("user");
  expect(useAuthStore.getState().refreshToken).toBe("refresh");
});

it("RestoreSession_WhenSessionRejected_ClearsSession", async () => {
  useAuthStore.getState().setSession(session);
  server.use(
    http.get("http://localhost:5173/api/auth/me", () => HttpResponse.json({ title: "Unauthorized" }, { status: 401 })),
    http.post("http://localhost:5173/api/auth/refresh", () => HttpResponse.json({ title: "Unauthorized", detail: "Refresh token already used." }, { status: 401 })),
  );

  await useAuthStore.getState().restoreSession();

  expect(useAuthStore.getState().user).toBeNull();
  expect(useAuthStore.getState().accessToken).toBeNull();
  expect(useAuthStore.getState().refreshToken).toBeNull();
});

it("Logout_WhenEndpointSucceeds_ClearsSessionAndSendsRefreshToken", async () => {
  useAuthStore.getState().setSession(session);
  server.use(http.post("http://localhost:5173/api/auth/logout", async ({ request }) => {
    expect(await request.json()).toEqual({ refreshToken: "refresh" });
    return new HttpResponse(null, { status: 204 });
  }));

  await useAuthStore.getState().logout();

  expect(useAuthStore.getState().user).toBeNull();
  expect(useAuthStore.getState().refreshToken).toBeNull();
});

it("Logout_WhenEndpointMissing_ClearsSessionWithoutError", async () => {
  useAuthStore.getState().setSession(session);
  server.use(http.post("http://localhost:5173/api/auth/logout", () => HttpResponse.json({ title: "Not Found", status: 404 }, { status: 404 })));

  await expect(useAuthStore.getState().logout()).resolves.toBeUndefined();

  expect(useAuthStore.getState().user).toBeNull();
});

it("Logout_WhenEndpointFails_ClearsSessionAndPropagatesProblemDetails", async () => {
  useAuthStore.getState().setSession(session);
  server.use(http.post("http://localhost:5173/api/auth/logout", () => HttpResponse.json({ title: "Forbidden", detail: "Logout denied.", status: 403 }, { status: 403 })));

  await expect(useAuthStore.getState().logout()).rejects.toMatchObject({ status: 403, detail: "Logout denied." });

  expect(useAuthStore.getState().user).toBeNull();
});
