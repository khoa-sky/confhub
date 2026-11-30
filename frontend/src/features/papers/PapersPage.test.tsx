// @vitest-environment jsdom
import { afterAll, afterEach, beforeAll, expect, it } from "vitest";
import { cleanup, fireEvent, render, screen } from "@testing-library/react";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { MemoryRouter } from "react-router";
import { http, HttpResponse } from "msw";
import { setupServer } from "msw/node";
import { useAuthStore } from "../auth/authStore";
import { PapersPage } from "./PapersPage";

let received: Record<string, unknown> | undefined;
const conferenceId = "11111111-1111-1111-1111-111111111111";
const server = setupServer(
  http.get("*/api/papers/conferences", () => HttpResponse.json([{ id: conferenceId, acronym: "CONF", name: "Test Conference", description: "Research", submissionDeadlineUtc: "2099-12-31T00:00:00Z" }])),
  http.get("*/api/papers", () => HttpResponse.json({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 })),
  http.post("*/api/papers", async ({ request }) => { received = await request.json() as Record<string, unknown>; return HttpResponse.json({ id: "new-paper", ...received }, { status: 201 }); }),
);
beforeAll(() => server.listen({ onUnhandledRequest: "error" }));
afterEach(() => { cleanup(); server.resetHandlers(); useAuthStore.getState().clearSession(); received = undefined; });
afterAll(() => server.close());

it("submits a validated paper with the selected conference and shows success", async () => {
  useAuthStore.setState({ user: { id: "author-id", email: "author@example.com", displayName: "Author", affiliation: "University", roles: ["Author"], claims: [] }, accessToken: "access", refreshToken: null });
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } });
  render(<MemoryRouter initialEntries={[`/papers?conferenceId=${conferenceId}`]}><QueryClientProvider client={queryClient}><PapersPage /></QueryClientProvider></MemoryRouter>);
  await screen.findByText("No papers match these filters.");
  fireEvent.click(screen.getByRole("button", { name: "New submission" }));
  fireEvent.change(screen.getByLabelText("Title"), { target: { value: "Blind Review Security" } });
  fireEvent.change(screen.getByLabelText("Abstract"), { target: { value: "A detailed abstract about anonymous review." } });
  fireEvent.change(screen.getByLabelText("Keywords"), { target: { value: "security,review" } });
  fireEvent.change(screen.getByLabelText("Manuscript URL"), { target: { value: "https://example.com/anonymous.pdf" } });
  fireEvent.click(screen.getByRole("button", { name: "Submit paper" }));
  await screen.findByText("Paper saved successfully.");
  expect(received).toEqual({ conferenceId, title: "Blind Review Security", abstract: "A detailed abstract about anonymous review.", keywords: "security,review", manuscriptUrl: "https://example.com/anonymous.pdf" });
});

it("shows validation errors without creating a paper when required fields are missing", async () => {
  useAuthStore.setState({ user: { id: "author-id", email: "author@example.com", displayName: "Author", affiliation: "University", roles: ["Author"], claims: [] } });
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });
  render(<MemoryRouter><QueryClientProvider client={queryClient}><PapersPage /></QueryClientProvider></MemoryRouter>);
  await screen.findByText("No papers match these filters.");
  fireEvent.click(screen.getByRole("button", { name: "New submission" }));
  fireEvent.click(screen.getByRole("button", { name: "Submit paper" }));
  await screen.findByText("Title is required.");
  expect(received).toBeUndefined();
});
