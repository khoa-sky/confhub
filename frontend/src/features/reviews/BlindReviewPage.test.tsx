// @vitest-environment jsdom
import { afterAll, afterEach, beforeAll, expect, test } from 'vitest';
import { render, screen, cleanup } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { MemoryRouter, Routes, Route } from 'react-router';
import { http, HttpResponse } from 'msw';
import { setupServer } from 'msw/node';
import { BlindReviewPage } from './BlindReviewPage';
const server = setupServer(http.get('/api/papers/paper-1/blind-view', () => HttpResponse.json({ id: 'paper-1', title: 'Anonymous study', abstract: 'Scientific abstract', keywords: 'science', manuscriptUrl: 'https://example.test/paper.pdf', status: 'UnderReview', authorName: 'SECRET AUTHOR', authorAffiliation: 'SECRET UNIVERSITY', authorEmail: 'secret@example.test' })));
beforeAll(() => server.listen({ onUnhandledRequest: 'error' }));
afterEach(() => { cleanup(); server.resetHandlers(); });
afterAll(() => server.close());
test('blind view displays manuscript while excluding author identity even if extra fields arrive', async () => {
  render(<QueryClientProvider client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}><MemoryRouter initialEntries={['/papers/paper-1/blind']}><Routes><Route path="/papers/:id/blind" element={<BlindReviewPage />} /></Routes></MemoryRouter></QueryClientProvider>);
  expect(await screen.findByRole('heading', { name: 'Anonymous study' })).toBeTruthy();
  expect(screen.getByText(/Author Identity Hidden/)).toBeTruthy();
  expect(document.body.textContent).not.toMatch(/SECRET AUTHOR|SECRET UNIVERSITY|secret@example.test/);
});
