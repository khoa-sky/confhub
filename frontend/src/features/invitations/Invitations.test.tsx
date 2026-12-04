// @vitest-environment jsdom
import { afterAll, afterEach, beforeAll, beforeEach, describe, expect, it, vi } from "vitest";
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
  it("AssignReviewer_WhenMaxTwoActive_Displays409ProblemAndTrace", async () => {
    server.use(
      http.get("http://localhost/api/users", () => HttpResponse.json([
        { id: "reviewer-1", displayName: "Reviewer One", email: "reviewer1@example.com", affiliation: "Dong Thap University", roles: ["Reviewer"] },
        { id: "reviewer-2", displayName: "Reviewer Two", email: "reviewer2@example.com", affiliation: "Can Tho University", roles: ["Reviewer"] },
      ])),
      http.get("http://localhost/api/invitations/paper/paper-1", () => HttpResponse.json([])),
      http.post("http://localhost/api/invitations/assign", () =>
        HttpResponse.json({ title: "Conflict", status: 409, detail: "This paper already has the maximum of 2 active reviewers.", traceId: "max2-trace" }, { status: 409 })),
    );
    mount("/papers/paper-1/assign");
    const option = await screen.findByRole("option", { name: /Reviewer Two.*reviewer2@example.com.*Can Tho University/ });
    expect(option).toBeTruthy();
    fireEvent.change(screen.getByLabelText("Reviewer"), { target: { value: "reviewer-2" } });
    fireEvent.click(screen.getByRole("button", { name: "Assign reviewer" }));
    const alert = await screen.findByRole("alert");
    expect(alert.textContent).toContain("409 Conflict");
    expect(alert.textContent).toContain("maximum of 2 active reviewers");
    expect(alert.textContent).toContain("max2-trace");
  });
  it("AssignReviewer_WhenCreated_ShowsInvitationUrlWithCopyLink", async () => {
    server.use(
      http.get("http://localhost/api/users", () => HttpResponse.json([
        { id: "reviewer-1", displayName: "Reviewer One", email: "reviewer1@example.com", affiliation: "Dong Thap University", roles: ["Reviewer"] },
      ])),
      http.get("http://localhost/api/invitations/paper/paper-1", () => HttpResponse.json([])),
      http.post("http://localhost/api/invitations/assign", () => HttpResponse.json({
        id: "assignment-1", paperId: "paper-1", paperTitle: "Anonymous paper", reviewerId: "reviewer-1",
        reviewerName: "Reviewer One", reviewerEmail: "reviewer1@example.com", reviewerAffiliation: "Dong Thap University",
        status: "Pending", isInvitationUsed: false, invitationExpiresAtUtc: "2026-12-06T08:00:00Z",
        assignedAtUtc: "2026-12-02T08:00:00Z", oneTimeInvitationToken: "signed.token",
        oneTimeInvitationUrl: "http://localhost:8080/invitations/respond?token=signed.token",
      }, { status: 201 })),
    );
    mount("/papers/paper-1/assign");
    await screen.findByRole("option", { name: /Reviewer One/ });
    fireEvent.change(screen.getByLabelText("Reviewer"), { target: { value: "reviewer-1" } });
    fireEvent.click(screen.getByRole("button", { name: "Assign reviewer" }));
    expect(await screen.findByRole("button", { name: "Copy link" })).toBeTruthy();
    const input = screen.getByLabelText("One-time invitation URL") as HTMLInputElement;
    expect(input.value).toBe("http://localhost:8080/invitations/respond?token=signed.token");
    const open = screen.getByRole("link", { name: "Open invitation" });
    expect(open.getAttribute("href")).toBe("http://localhost:8080/invitations/respond?token=signed.token");
    expect(screen.queryByRole("alert")).toBeNull();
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
  it("RespondToInvitation_WhenDeclined_PostsAcceptFalseAndShowsDeclined", async () => {
    let payload: unknown;
    server.use(http.post("http://localhost/api/invitations/respond", async ({ request }) => {
      payload = await request.json();
      return HttpResponse.json({ id: "assignment-2", paperTitle: "Anonymous paper", status: "Declined", isInvitationUsed: true });
    }));
    mount("/invitations/respond?token=signed.token");
    fireEvent.click(screen.getByRole("button", { name: "Decline" }));
    await screen.findByText("Invitation Declined");
    expect(payload).toEqual({ invitationToken: "signed.token", accept: false });
  });
  it("RespondToInvitation_WhenTokenMissing_ShowsAlertAndSkipsRequest", async () => {
    mount("/invitations/respond");
    expect(await screen.findByRole("alert")).toBeTruthy();
    expect(screen.queryByRole("button", { name: "Accept" })).toBeNull();
  });
  it("AssignReviewer_WhenCopyLinkClicked_CopiesInvitationUrlToClipboard", async () => {
    const writeText = vi.fn().mockResolvedValue(undefined);
    Object.defineProperty(navigator, "clipboard", { value: { writeText }, configurable: true });
    let payload: unknown;
    server.use(
      http.get("http://localhost/api/users", () => HttpResponse.json([
        { id: "reviewer-1", displayName: "Reviewer One", email: "reviewer1@ctu.edu.vn", affiliation: "Can Tho University", roles: ["Reviewer"] },
      ])),
      http.get("http://localhost/api/invitations/paper/paper-1", () => HttpResponse.json([])),
      http.post("http://localhost/api/invitations/assign", async ({ request }) => {
        payload = await request.json();
        return HttpResponse.json({
          id: "assignment-1", paperId: "paper-1", paperTitle: "Anonymous paper", reviewerId: "reviewer-1",
          reviewerName: "Reviewer One", reviewerEmail: "reviewer1@ctu.edu.vn", reviewerAffiliation: "Can Tho University",
          status: "Pending", isInvitationUsed: false, invitationExpiresAtUtc: "2026-12-06T08:00:00Z",
          assignedAtUtc: "2026-12-02T08:00:00Z", oneTimeInvitationToken: "signed.token",
          oneTimeInvitationUrl: "http://localhost:8080/invitations/respond?token=signed.token",
        }, { status: 201 });
      }),
    );
    mount("/papers/paper-1/assign");
    await screen.findByRole("option", { name: /Reviewer One/ });
    fireEvent.change(screen.getByLabelText("Reviewer"), { target: { value: "reviewer-1" } });
    fireEvent.change(screen.getByLabelText("Notification channel"), { target: { value: "2" } });
    fireEvent.click(screen.getByRole("button", { name: "Assign reviewer" }));
    const copyButton = await screen.findByRole("button", { name: "Copy link" });
    fireEvent.click(copyButton);
    expect(await screen.findByText("Invitation link copied.")).toBeTruthy();
    expect(writeText).toHaveBeenCalledWith("http://localhost:8080/invitations/respond?token=signed.token");
    expect(payload).toEqual({ paperId: "paper-1", reviewerId: "reviewer-1", notificationChannel: 2 });
  });
  it("RespondToInvitation_WhenTokenTampered_Displays400ProblemAndTrace", async () => {
    server.use(
      http.post("http://localhost/api/invitations/respond", () =>
        HttpResponse.json(
          { title: "Bad Request", status: 400, detail: "Invalid or tampered one-time invitation token signature.", traceId: "tampered-trace" },
          { status: 400 },
        )),
    );
    mount("/invitations/respond?token=bad.signature");
    fireEvent.click(screen.getByRole("button", { name: "Accept" }));
    const alert = await screen.findByRole("alert");
    expect(alert.textContent).toContain("400 Bad Request");
    expect(alert.textContent).toContain("tampered");
    expect(alert.textContent).toContain("tampered-trace");
  });
});
