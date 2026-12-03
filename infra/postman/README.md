# Postman Collection (BE-3)

- Full UAT flow covered: Healthcheck → Login (Author/Chair/Reviewers) → Submit Paper → COI Same-Affiliation Rejection (400) → Assign 2 Valid Reviewers (201) → 3rd Reviewer Rejection (409) → One-time HMAC Invitation Response 1st time (200) and 2nd time replay rejection (409) → Blind View Author Identity Masking → Submit 2 Blind Reviews with Automatic Decision Finalization → Dapper Reports + CSV/JSON Strategy Export.
- Newman smoke test wired into `.github/workflows/ci.yml` via `http-integration-tests` job.
- Collection asserts: COI (400), max2 (409 3rd-reviewer limit), replay (409 token reuse), blind privacy (author identity masking), final decision (auto-finalize), exports (CSV/JSON strategy).
- `baseUrl` defaults to `http://localhost:8080`; both local checks and CI use the public Nginx entry point.
- Step `10b` logs in as the third reviewer to resolve `thirdReviewerId` from `AuthTokensDto.user.id`. This keeps the max-2 assertion correct when step `10` returns `409` on repeated runs against an already-seeded database.
- Step `20` checks the submitted paper is Accepted with two assigned/completed reviews and average score 4.5. Steps `21` and `22` independently check CSV and JSON exports.

## Reproduce local validation

Reuse the existing project and volumes; do not start a second stack on port 8080. In PowerShell from the repository root:

```powershell
$env:CONFHUB_CONTAINER_PREFIX = 'confhub-be3'
$env:DB_PORT = '5434'
docker compose -p confhub-be3 config --quiet
docker compose -p confhub-be3 up -d --build --wait --wait-timeout 180
docker compose -p confhub-be3 ps
npx --yes newman run infra/postman/confhub.collection.json
```

### Trusted proxy IP for forwarded headers

The API accepts `X-Forwarded-For` only from the exact IPv4 of the Nginx container on the project network. The compose default is loopback (`127.0.0.1`) via `${TRUSTED_PROXY_IP:-127.0.0.1}`; set `TRUSTED_PROXY_IP` to the real Nginx address for local validation. Start the stack normally first, then inspect and reconfigure the API only:

```powershell
docker compose -p confhub-be3 up -d --build --wait --wait-timeout 180
$trustedProxyIp = docker inspect -f '{{range .NetworkSettings.Networks}}{{.IPAddress}}{{end}}' confhub-be3-nginx
$env:TRUSTED_PROXY_IP = $trustedProxyIp
docker compose -p confhub-be3 up -d --no-deps api
docker compose -p confhub-be3 config | Select-String -Pattern 'ForwardedHeaders__KnownProxies__0'
```

Inspect the specific Nginx container on the project network (`confhub-be3_default`); do not guess an address or trust whole networks. Repeat the inspect and `--no-deps api` recreation after any Nginx or network change, because a recreated Nginx gets a new IPv4. Empty or untrusted forwarded headers are discarded, so they cannot be used as a rate-limit identity; only the configured proxy's forwarded client IP is accepted. API ports stay internal (`expose` only, no host `ports`) — host-side requests go through Nginx on port 8080.

Wait at least 61 seconds between Newman and Playwright (or repeated runs) to respect the shared auth rate limit of 10 requests/minute/IP. From `frontend/`:

```powershell
npx playwright test --config=e2e/playwright.config.ts
npm run lint -- --ignore-pattern 'playwright-report/**' --ignore-pattern 'test-results/**'
```

Newman and Playwright create test records in the existing database. Generated reports/traces contain session data; keep them local and out of Git.

## Verified blockers (2026-12-02)

Final Newman run: 23 requests, 24 assertions, 21 passed and 3 failed (report, CSV export, JSON export); exit code 1. The single live Playwright scenario failed at the reports stage; exit code 1. Compose rebuild/wait, all five service health checks, Nginx configuration, UI routes and Swagger passed.

- **BE-2:** authenticated `GET /api/reports/papers?minCompletedReviews=0`, `GET /api/reports/papers/export?format=CSV&minCompletedReviews=0`, and the JSON variant return HTTP 500. Reproduce with the collection, then inspect `docker logs confhub-be3-api --since 5m`. The exception at `DapperPaperReportQuery.cs:70` is `System.InvalidOperationException: A parameterless default constructor or one matching signature (... System.Int64 AssignedReviewers, System.Int64 CompletedReviews, System.Double AverageScore) is required for ConfHub.Application.DTOs.PaperReportRow materialization`. PostgreSQL COUNT returns Int64 while the DTO expects Int32. No report assertions are bypassed.
- **Live E2E:** the existing single Playwright scenario completes assignment, replay, privacy and both review submissions, then fails at `frontend/e2e/confhub.spec.ts:80` because the report row never appears. The reports request returns 500 (same BE-2 blocker). Running Newman concurrently can instead cause 429/session restoration failure; run them sequentially.
- **OOP/test owners:** Release backend tests pass 46/46, but Cobertura reports 1116/3145 covered lines (35.48%). CI now enforces the documented minimum 55% and correctly fails this gate. Frontend Vitest passes 9/9; lint, typecheck and production build pass.
- **BE-1:** Nginx supplies forwarding headers, but this checkout's `ConfHub.API/Program.cs` has no `UseForwardedHeaders()` registration. Server-side consumption requires its owner; BE-3 does not modify Program.cs.

CI retains failing exit codes, runs live E2E even if Newman fails after a healthy stack startup, uploads diagnostics, and cleans up containers without deleting volumes. Workflow validation with actionlint passes locally; no hosted CI run or publication is claimed.
