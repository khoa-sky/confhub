# FE-4 review notes

Branch: feature/fe4-blind-review-reports

## Run

From frontend/:

    npm run test:e2e -- --config e2e/playwright.config.ts

Requires the combined application running at http://localhost:8080 (override CONFHUB_E2E_BASE_URL if needed). The test creates uniquely named demo data in that target. It never starts services or merges branches.

## Verification on 2026-11-30

- E2E files pass TypeScript checking.
- The combined frontend suite passed 9/9 tests, including the Blind View identity test.
- The live Playwright scenario reached both reviewer submissions successfully, after checking COI, maximum two reviewers, invitation acceptance/replay rejection, and author identity masking.
- Full E2E remains failing at the report assertion. GET /api/reports/papers returns HTTP 500: PostgreSQL COUNT yields Int64, whereas PaperReportRow requires Int32 for AssignedReviewers and CompletedReviews, so Dapper cannot materialize the record.
- Report and CSV/JSON download assertions remain enabled. They have not been weakened or marked skipped.

The report query is owned by BE-2 (ConfHub.Infrastructure/Queries/DapperPaperReportQuery.cs). It is left unchanged at the user's request to stop after FE-4. Review and correct that backend mapping before rerunning the full scenario.

The invitation screens run anonymously before restoring the reviewer session for protected pages. This matches the public invitation contract and avoids unnecessary /auth/me calls. The score selector uses the combobox's accessible role/name.
