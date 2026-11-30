// @vitest-environment jsdom
import { afterAll, afterEach, beforeAll, describe, expect, it } from "vitest";
import { cleanup, fireEvent, render, screen } from "@testing-library/react";
import { MemoryRouter, Route, Routes } from "react-router";
import { http, HttpResponse } from "msw";
import { setupServer } from "msw/node";
import { LoginPage } from "./LoginPage";
import { useAuthStore } from "./authStore";
const server = setupServer();
beforeAll(() => server.listen({ onUnhandledRequest: "error" }));
afterEach(() => { cleanup(); server.resetHandlers(); useAuthStore.getState().clearSession(); });
afterAll(() => server.close());
function renderLogin() {
  render(<MemoryRouter initialEntries={["/login"]}><Routes><Route path="/login" element={<LoginPage/>}/><Route path="/conferences" element={<h1>Conference directory</h1>}/></Routes></MemoryRouter>);
  fireEvent.change(screen.getByLabelText("Email"), { target: { value: "author@dthu.edu.vn" } });
  fireEvent.change(screen.getByLabelText("Password"), { target: { value: "Password123" } });
  fireEvent.click(screen.getByRole("button", { name: "Sign in" }));
}
describe("Login", () => {
  it("Login_WhenCredentialsValid_StoresSessionAndNavigates", async () => {
    server.use(http.post("http://localhost:5173/api/auth/login", async ({ request }) => {
      expect(await request.json()).toEqual({ email: "author@dthu.edu.vn", password: "Password123" });
      return HttpResponse.json({ accessToken: "access", refreshToken: "refresh", expiresIn: 3600, tokenType: "Bearer", user: { id: "author", email: "author@dthu.edu.vn", displayName: "Author", affiliation: "DTHU", roles: ["Author"], claims: [] } });
    }));
    renderLogin();
    expect(await screen.findByRole("heading", { name: "Conference directory" })).toBeTruthy();
    expect(useAuthStore.getState().accessToken).toBe("access");
  });
  it("Login_WhenUnauthorized_DisplaysProblemDetails", async () => {
    server.use(http.post("http://localhost:5173/api/auth/login", () => HttpResponse.json({ title: "Unauthorized", detail: "Invalid email or password.", status: 401, traceId: "test-trace" }, { status: 401 })));
    renderLogin();
    expect(await screen.findByText("Invalid email or password.")).toBeTruthy();
    expect(screen.getByText("Unauthorized (401)")).toBeTruthy();
    expect(screen.getByText("Reference: test-trace")).toBeTruthy();
    expect(useAuthStore.getState().user).toBeNull();
  });
});
