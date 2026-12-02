// @vitest-environment jsdom
import { afterAll, afterEach, beforeAll, expect, test } from 'vitest';
import { render, screen, cleanup, fireEvent } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { MemoryRouter, Routes, Route } from 'react-router';
import { http, HttpResponse } from 'msw';
import { setupServer } from 'msw/node';
import { BlindReviewPage } from './BlindReviewPage';
const server = setupServer(http.get('/api/papers/paper-1/blind-view', () => HttpResponse.json({ id: 'paper-1', title: 'Anonymous study', abstract: 'Scientific abstract', keywords: 'science', manuscriptUrl: 'https://example.test/paper.pdf', status: 'UnderReview', authorName: 'SECRET AUTHOR', authorAffiliation: 'SECRET UNIVERSITY', authorEmail: 'secret@example.test' })));
beforeAll(() => server.listen({ onUnhandledRequest: 'error' }));
afterEach(() => { cleanup(); server.resetHandlers(); });
afterAll(() => server.close());
function renderBlindReviewPage() {
  render(<QueryClientProvider client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}><MemoryRouter initialEntries={['/papers/paper-1/blind']}><Routes><Route path="/papers/:id/blind" element={<BlindReviewPage />} /></Routes></MemoryRouter></QueryClientProvider>);
}
test('blind view displays manuscript while excluding author identity even if extra fields arrive', async () => {
  renderBlindReviewPage();
  expect(await screen.findByRole('heading', { name: 'Anonymous study' })).toBeTruthy();
  expect(screen.getByText(/Author Identity Hidden/)).toBeTruthy();
  expect(document.body.textContent).not.toMatch(/SECRET AUTHOR|SECRET UNIVERSITY|secret@example.test/);
});
test('submitReview_WhenScoreAndCommentsProvided_PostsPayloadAndShowsSuccess', async () => {
  let captured: { score?: number; commentsForAuthor?: string; confidentialCommentsForChair?: string | null } = {};
  server.use(http.post('/api/papers/paper-1/reviews', async ({ request }) => {
    captured = await request.json() as typeof captured;
    return HttpResponse.json({ id: 'review-1', paperId: 'paper-1', reviewerIndex: 1, score: 4, recommendation: 'WeakAccept', commentsForAuthor: 'Solid methodology.', reviewedAtUtc: '2026-11-29T09:00:00Z' }, { status: 201 });
  }));
  renderBlindReviewPage();
  await screen.findByRole('heading', { name: 'Anonymous study' });
  fireEvent.change(screen.getByRole('combobox', { name: 'Score' }), { target: { value: '4' } });
  fireEvent.change(screen.getByLabelText('Comments for author'), { target: { value: 'Solid methodology.' } });
  fireEvent.change(screen.getByLabelText('Confidential comments for chair'), { target: { value: 'Confidential note for the chair.' } });
  fireEvent.click(screen.getByRole('button', { name: 'Submit review' }));
  expect((await screen.findByRole('status')).textContent).toBe('Review submitted successfully.');
  expect(captured).toEqual({ score: 4, commentsForAuthor: 'Solid methodology.', confidentialCommentsForChair: 'Confidential note for the chair.' });
});
