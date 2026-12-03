// @vitest-environment jsdom
import { afterAll, afterEach, beforeAll, expect, test, vi } from 'vitest';
import { render, screen, cleanup, fireEvent } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { http, HttpResponse } from 'msw';
import { setupServer } from 'msw/node';
import { ReportsPage } from './ReportsPage';

const exportRequests: string[] = [];
const downloads: string[] = [];
const server = setupServer(
  http.get('/api/reports/papers', () => HttpResponse.json([
    { paperId: 'paper-1', title: 'Blind review study', conferenceAcronym: 'E2E-CONF', authorAffiliation: 'Dong Thap University', status: 'Accepted', assignedReviewers: 2, completedReviews: 2, averageScore: 4.5 },
  ])),
  http.get('/api/reports/papers/export', ({ request }) => {
    const url = new URL(request.url);
    exportRequests.push(url.searchParams.toString());
    const format = url.searchParams.get('format');
    const body = format === 'CSV' ? 'title,averageScore\nBlind review study,4.5\n' : '[{"paperId":"paper-1","title":"Blind review study"}]';
    return new HttpResponse(body, { status: 200, headers: { 'Content-Type': format === 'CSV' ? 'text/csv' : 'application/json' } });
  }),
);
beforeAll(() => {
  server.listen({ onUnhandledRequest: 'error' });
  URL.createObjectURL = vi.fn(() => 'blob:confhub-report') as unknown as typeof URL.createObjectURL;
  URL.revokeObjectURL = vi.fn() as unknown as typeof URL.revokeObjectURL;
  vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(function (this: HTMLAnchorElement) { downloads.push(this.download); });
});
afterEach(() => { cleanup(); server.resetHandlers(); exportRequests.length = 0; downloads.length = 0; });
afterAll(() => { server.close(); vi.restoreAllMocks(); });
test('reportsTable_WhenRowsReturned_RendersSummaryColumns', async () => {
  render(<QueryClientProvider client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}><ReportsPage /></QueryClientProvider>);
  expect(await screen.findByRole('cell', { name: 'Blind review study' })).toBeTruthy();
  expect(screen.getByRole('cell', { name: 'E2E-CONF' })).toBeTruthy();
  expect(screen.getByRole('cell', { name: 'Dong Thap University' })).toBeTruthy();
  expect(screen.getByRole('cell', { name: 'Accepted' })).toBeTruthy();
  expect(screen.getAllByRole('cell', { name: '2' })).toHaveLength(2);
  expect(screen.getByRole('cell', { name: '4.50' })).toBeTruthy();
});
test('downloadReports_WhenCsvAndJsonRequested_FetchesExportAndSavesFiles', async () => {
  render(<QueryClientProvider client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}><ReportsPage /></QueryClientProvider>);
  await screen.findByRole('cell', { name: 'Blind review study' });
  fireEvent.click(screen.getByRole('button', { name: 'Download CSV' }));
  await vi.waitFor(() => expect(exportRequests).toContainEqual(expect.stringContaining('format=CSV')));
  fireEvent.click(screen.getByRole('button', { name: 'Download JSON' }));
  await vi.waitFor(() => expect(exportRequests).toContainEqual(expect.stringContaining('format=JSON')));
  expect(exportRequests.every(params => params.includes('minCompletedReviews=0'))).toBe(true);
  expect(downloads).toEqual(['confhub-paper-reports.csv', 'confhub-paper-reports.json']);
});
