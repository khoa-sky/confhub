// @vitest-environment jsdom
import { afterAll, afterEach, beforeAll, beforeEach, describe, expect, it } from "vitest";
import { cleanup, fireEvent, render, screen, waitFor } from "@testing-library/react";
import { MemoryRouter, Route, Routes } from "react-router";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { http, HttpResponse } from "msw";
import { setupServer } from "msw/node";
import { httpClient } from "../../shared/api/httpClient";
import { useAuthStore } from "../auth/authStore";
import { AssignReviewerPage } from "./AssignReviewerPage";
import { RespondInvitationPage } from "./RespondInvitationPage";

const server = setupServer();
beforeAll(() => server.listen({ onUnhandledRequest: "error" }));
afterEach(() => { cleanup(); server.resetHandlers(); });
afterAll(() => server.close());
beforeEach(() => { httpClient.defaults.baseURL = "http://localhost/api"; useAuthStore.getState().clearSession(); });
function mount(path: string) {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } });
  return render(<QueryClientProvider client={client}><MemoryRouter initialEntries={[path]}><Routes>
    <Route path="/papers/:id/assign" element={<AssignReviewerPage />} />
    <Route path="/invitations/respond" element={<RespondInvitationPage />} />
  </Routes></MemoryRouter></QueryClientProvider>);
}
describe("Reviewer invitations", () => {
  it("AssignReviewer_WhenSameAffiliation_Displays400ProblemAndTrace", async () => {
    let payload: unknown;
    server.use(
      http.get("http://localhost/api/users", ({ request }) => {
        expect(new URL(request.url).searchParams.get("role")).toBe("Reviewer");
        return HttpResponse.json([{ id: "reviewer-1", displayName: "Reviewer One", email: "reviewer@example.com", affiliation: "Dong Thap University", roles: ["Reviewer"] }]);
      }),
      http.get("http://localhost/api/invitations/paper/paper-1", () => HttpResponse.json([])),
      http.post("http://localhost/api/invitations/assign", async ({ request }) => {
        payload = await request.json();
        return HttpResponse.json({ title: "Bad Request", status: 400, detail: "Conflict of interest: reviewer has the same affiliation as the author.", traceId: "coi-trace" }, { status: 400 });
      }),
    );
    mount("/papers/paper-1/assign");
    const option = await screen.findByRole("option", { name: /Reviewer One.*reviewer@example.com.*Dong Thap University/ });
    expect(option).toBeTruthy();
    fireEvent.change(screen.getByLabelText("Reviewer"), { target: { value: "reviewer-1" } });
    fireEvent.click(screen.getByRole("button", { name: "Assign reviewer" }));
    const alert = await screen.findByRole("alert");
    expect(alert.textContent).toContain("400 Bad Request");
    expect(alert.textContent).toContain("same affiliation");
    expect(alert.textContent).toContain("coi-trace");
    expect(payload).toEqual({ paperId: "paper-1", reviewerId: "reviewer-1", notificationChannel: 1 });
  });
  it("RespondToInvitation_WhenUsedTwice_Displays409ConflictAndTrace", async () => {
    let requests = 0;
    server.use(http.post("http://localhost/api/invitations/respond", async ({ request }) => {
      expect(await request.json()).toEqual({ invitationToken: "signed.token", accept: true });
      requests++;
      return requests === 1 ? HttpResponse.json({ id: "assignment-1", paperTitle: "Anonymous paper", status: "Accepted", isInvitationUsed: true }) :
        HttpResponse.json({ title: "Conflict", status: 409, detail: "One-time invitation link has already been used.", traceId: "used-trace" }, { status: 409 });
    }));
    mount("/invitations/respond?token=signed.token");
    fireEvent.click(screen.getByRole("button", { name: "Accept" }));
    await screen.findByText("Invitation Accepted");
    await waitFor(() => expect((screen.getByRole("button", { name: "Accept" }) as HTMLButtonElement).disabled).toBe(false));
    fireEvent.click(screen.getByRole("button", { name: "Accept" }));
    const alert = await screen.findByRole("alert");
    expect(alert.textContent).toContain("One-time invitation link has already been used (409 Conflict)");
    expect(alert.textContent).toContain("used-trace");
    expect(requests).toBe(2);
  });
});
