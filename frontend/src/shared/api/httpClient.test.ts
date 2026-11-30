// @vitest-environment jsdom
import { afterAll, afterEach, beforeAll, expect, it } from "vitest";
import { http, HttpResponse } from "msw";
import { setupServer } from "msw/node";
import { httpClient } from "./httpClient";
import { useAuthStore } from "../../features/auth/authStore";
const server = setupServer();
const user = { id: "user", email: "author@example.org", displayName: "Author", affiliation: "University", roles: ["Author"], claims: [] };
beforeAll(() => server.listen({ onUnhandledRequest: "error" }));
afterEach(() => { server.resetHandlers(); useAuthStore.getState().clearSession(); });
afterAll(() => server.close());
it("Refresh_WhenConcurrentRequestsExpire_RotatesOnceAndRetriesWithNewToken", async () => {
  useAuthStore.getState().setSession({ user, accessToken: "old-access", refreshToken: "old-refresh", expiresIn: 3600, tokenType: "Bearer" });
  let rotations = 0;
  server.use(
    http.get("http://localhost:5173/api/protected", ({ request }) => request.headers.get("Authorization") === "Bearer new-access" ? HttpResponse.json({ ok: true }) : HttpResponse.json({ title: "Unauthorized", status: 401 }, { status: 401 })),
    http.post("http://localhost:5173/api/auth/refresh", async ({ request }) => {
      rotations++;
      expect(await request.json()).toEqual({ refreshToken: "old-refresh" });
      await new Promise(resolve => setTimeout(resolve, 30));
      return HttpResponse.json({ user, accessToken: "new-access", refreshToken: "new-refresh", expiresIn: 3600, tokenType: "Bearer" });
    }),
  );
  const responses = await Promise.all([httpClient.get("/protected"), httpClient.get("/protected")]);
  expect(responses.every(response => response.data.ok)).toBe(true);
  expect(rotations).toBe(1);
  expect(useAuthStore.getState().refreshToken).toBe("new-refresh");
});
it("Refresh_WhenRotationRejected_ClearsSessionAndPreservesProblemDetails", async () => {
  useAuthStore.getState().setSession({ user, accessToken: "old-access", refreshToken: "old-refresh", expiresIn: 3600, tokenType: "Bearer" });
  server.use(
    http.get("http://localhost:5173/api/protected", () => HttpResponse.json({ title: "Unauthorized" }, { status: 401 })),
    http.post("http://localhost:5173/api/auth/refresh", () => HttpResponse.json({ title: "Unauthorized", detail: "Refresh token already used.", traceId: "rotation-trace" }, { status: 401 })),
  );
  await expect(httpClient.get("/protected")).rejects.toMatchObject({ status: 401, detail: "Refresh token already used.", traceId: "rotation-trace" });
  expect(useAuthStore.getState().user).toBeNull();
});
