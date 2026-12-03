// @vitest-environment jsdom
import type { ReactNode } from "react";
import { afterEach, describe, expect, it } from "vitest";
import { cleanup, render, screen } from "@testing-library/react";
import { MemoryRouter, Route, Routes } from "react-router";
import { AuthGuard, RoleGuard } from "./router";
import { useAuthStore, type UserAccount } from "../features/auth/authStore";

const user: UserAccount = { id: "user", email: "author@example.org", displayName: "Author", affiliation: "University", roles: ["Author"], claims: [] };

afterEach(() => { cleanup(); useAuthStore.getState().clearSession(); });

function renderGuard(guard: ReactNode) {
  render(<MemoryRouter initialEntries={["/protected"]}><Routes><Route element={guard}><Route path="/protected" element={<h1>Protected content</h1>} /></Route><Route path="/login" element={<h1>Sign in</h1>} /></Routes></MemoryRouter>);
}

describe("Route guards", () => {
  it("AuthGuard_WhenUnauthenticated_RedirectsToLogin", () => {
    renderGuard(<AuthGuard/>);
    expect(screen.getByRole("heading", { name: "Sign in" })).toBeTruthy();
  });

  it("AuthGuard_WhenAuthenticated_RendersOutlet", () => {
    useAuthStore.setState({ user, accessToken: "access", refreshToken: "refresh" });
    renderGuard(<AuthGuard/>);
    expect(screen.getByRole("heading", { name: "Protected content" })).toBeTruthy();
  });

  it("RoleGuard_WhenRoleMatches_RendersOutlet", () => {
    useAuthStore.setState({ user, accessToken: "access", refreshToken: "refresh" });
    renderGuard(<RoleGuard roles={["Author", "Chair"]}/>);
    expect(screen.getByRole("heading", { name: "Protected content" })).toBeTruthy();
  });

  it("RoleGuard_WhenRoleMissing_ShowsRestrictedMessage", () => {
    useAuthStore.setState({ user, accessToken: "access", refreshToken: "refresh" });
    renderGuard(<RoleGuard roles={["Chair"]}/>);
    expect(screen.getByRole("heading", { name: "Access restricted" })).toBeTruthy();
  });
});
