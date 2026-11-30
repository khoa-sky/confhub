import { test, expect, type APIRequestContext } from '@playwright/test';

type Session = { accessToken: string; refreshToken: string; expiresIn: number; tokenType: string; user: { id: string; displayName: string; email: string; affiliation: string; roles: string[]; claims: unknown[] } };
type Assignment = { oneTimeInvitationToken: string };
const environment = (globalThis as unknown as { process?: { env?: Record<string, string | undefined> } }).process?.env;
const baseUrl = (environment?.CONFHUB_E2E_BASE_URL ?? 'http://localhost:8080').replace(/\/$/, '');

// Requires the user-reviewed FE1–FE4 and OOP2–OOP4 branches to be integrated,
// an initialized database, and the seeded demo accounts. No automatic server/merge.
test('author submission, assignment rules, one-time invitation, blind reviews and report exports', async ({ page, request, browser }) => {
  test.setTimeout(120_000);
  async function login(email: string): Promise<Session> {
    const response = await request.post(`${baseUrl}/api/auth/login`, { data: { email, password: 'Password123' } });
    expect(response.status(), `Login failed for ${email}: ${await response.text()}`).toBe(200);
    return response.json() as Promise<Session>;
  }
  async function postAs(api: APIRequestContext, session: Session, route: string, data: unknown) {
    return api.post(`${baseUrl}/api${route}`, { headers: { Authorization: `Bearer ${session.accessToken}` }, data });
  }
  const author = await login('author@dthu.edu.vn');
  const chair = await login('chair@confhub.local');
  const reviewerOne = await login('reviewer1@ctu.edu.vn');
  const reviewerTwo = await login('reviewer2@hcmut.edu.vn');
  const coiReviewer = await login('reviewer.dthu@dthu.edu.vn');
  const suffix = `${Date.now()}-${Math.random().toString(36).slice(2, 7)}`;
  const thirdResponse = await request.post(`${baseUrl}/api/auth/register`, { data: { email: `e2e-${suffix}@independent.test`, password: 'Password123', displayName: 'Independent E2E Reviewer', affiliation: 'Independent Research Institute', role: 'Reviewer' } });
  expect(thirdResponse.status()).toBe(201);
  const thirdReviewer = await thirdResponse.json() as Session;
  const conferenceResponse = await postAs(request, chair, '/papers/conferences', { acronym: `E2E-${suffix}`, name: 'E2E Scientific Conference', description: 'Automated end-to-end validation', submissionDeadlineUtc: new Date(Date.now() + 7 * 86_400_000).toISOString() });
  expect(conferenceResponse.status()).toBe(201);
  const conference = await conferenceResponse.json() as { id: string };
  const title = `Blind review study ${suffix}`;
  const paperResponse = await postAs(request, author, '/papers', { conferenceId: conference.id, title, abstract: 'A controlled scientific study of confidential peer review workflows.', keywords: 'peer review, confidentiality', manuscriptUrl: 'https://example.test/anonymous-manuscript.pdf' });
  expect(paperResponse.status()).toBe(201);
  const paper = await paperResponse.json() as { id: string };
  const coi = await postAs(request, chair, '/invitations/assign', { paperId: paper.id, reviewerId: coiReviewer.user.id, notificationChannel: 1 });
  expect(coi.status()).toBe(400);
  const invitations: Assignment[] = [];
  for (const reviewer of [reviewerOne, reviewerTwo]) {
    const assigned = await postAs(request, chair, '/invitations/assign', { paperId: paper.id, reviewerId: reviewer.user.id, notificationChannel: 1 });
    expect(assigned.status()).toBe(201);
    invitations.push(await assigned.json() as Assignment);
  }
  const maximum = await postAs(request, chair, '/invitations/assign', { paperId: paper.id, reviewerId: thirdReviewer.user.id, notificationChannel: 1 });
  expect(maximum.status()).toBe(409);
  for (const [index, reviewer] of [reviewerOne, reviewerTwo].entries()) {
    const context = await browser.newContext();
    const reviewerPage = await context.newPage();
    const invitationPath = `${baseUrl}/invitations/respond?token=${encodeURIComponent(invitations[index].oneTimeInvitationToken)}`;
    await reviewerPage.goto(invitationPath);
    const response = reviewerPage.waitForResponse(res => res.url().endsWith('/api/invitations/respond') && res.request().method() === 'POST');
    await reviewerPage.getByRole('button', { name: 'Accept', exact: true }).click();
    expect((await response).status()).toBe(200);
    await expect(reviewerPage.getByText('Invitation Accepted', { exact: true })).toBeVisible();
    // Reload the same link to verify the server rejects reuse.
    await reviewerPage.goto(invitationPath);
    await reviewerPage.getByRole('button', { name: 'Accept', exact: true }).click();
    await expect(reviewerPage.getByRole('alert')).toContainText('409 Conflict');
    await context.addInitScript(session => localStorage.setItem('confhub-session', JSON.stringify({ state: { user: session.user, accessToken: session.accessToken, refreshToken: session.refreshToken }, version: 0 })), reviewer);
    await reviewerPage.goto(`${baseUrl}/reviewer/assignments`);
    const assignment = reviewerPage.getByRole('listitem').filter({ hasText: title });
    await assignment.getByRole('link', { name: 'Review manuscript' }).click();
    await expect(reviewerPage.getByRole('heading', { name: title, exact: true })).toBeVisible();
    await expect(reviewerPage.getByText(/Author Identity Hidden/)).toBeVisible();
    const content = reviewerPage.locator('main');
    await expect(content).not.toContainText(author.user.email);
    await expect(content).not.toContainText(author.user.displayName);
    await expect(content).not.toContainText(author.user.affiliation);
    await reviewerPage.getByRole('combobox', { name: 'Score', exact: true }).selectOption(index === 0 ? '4' : '5');
    await reviewerPage.getByLabel('Comments for author', { exact: true }).fill('Clear methodology and reproducible scientific findings.');
    await reviewerPage.getByLabel('Confidential comments for chair', { exact: true }).fill('Confidential assessment for the chair only.');
    await reviewerPage.getByRole('button', { name: 'Submit review', exact: true }).click();
    await expect(reviewerPage.getByRole('status')).toHaveText('Review submitted successfully.');
    await context.close();
  }
  await page.addInitScript(session => localStorage.setItem('confhub-session', JSON.stringify({ state: { user: session.user, accessToken: session.accessToken, refreshToken: session.refreshToken }, version: 0 })), chair);
  await page.goto(`${baseUrl}/reports`);
  await page.getByLabel('Minimum completed reviews').selectOption('2');
  const row = page.getByRole('row').filter({ hasText: title });
  await expect(row).toContainText('Accepted');
  await expect(row.getByRole('cell').nth(4)).toHaveText('2');
  await expect(row.getByRole('cell').nth(5)).toHaveText('2');
  await expect(row.getByRole('cell').nth(6)).toHaveText('4.50');
  for (const format of ['CSV', 'JSON']) {
    const download = page.waitForEvent('download');
    await page.getByRole('button', { name: `Download ${format}`, exact: true }).click();
    expect((await download).suggestedFilename()).toBe(`confhub-paper-reports.${format.toLowerCase()}`);
  }
});
