# Postman Collection (BE-3)

- Full UAT flow covered: Healthcheck → Login (Author/Chair/Reviewers) → Submit Paper → COI Same-Affiliation Rejection (400) → Assign 2 Valid Reviewers (201) → 3rd Reviewer Rejection (409) → One-time HMAC Invitation Response 1st time (200) and 2nd time replay rejection (409) → Blind View Author Identity Masking → Submit 2 Blind Reviews with Automatic Decision Finalization → Dapper Reports + CSV/JSON Strategy Export.
- Newman smoke test wired into `.github/workflows/ci.yml` via `http-integration-tests` job.
- Collection asserts: COI (400), max2 (409 3rd-reviewer limit), replay (409 token reuse), blind privacy (author identity masking), final decision (auto-finalize), exports (CSV/JSON strategy).
- `baseUrl` defaults to `http://localhost:8080` for local development; CI overrides with service discovery via Docker Compose.
