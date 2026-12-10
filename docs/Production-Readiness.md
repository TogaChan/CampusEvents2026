# Production Readiness Assessment

## Current deployment path

- Application: ASP.NET Core MVC on .NET 10, packaged with `Dockerfile.vercel`.
- Hosting: Vercel.
- Database: Neon PostgreSQL, replacing the previous local SQL Server setup for this deployment by explicit project-owner choice.
- Secrets: configure `DATABASE_URL` in Vercel Project Settings for Production and Preview. Never commit the value or paste it into workflow logs.
- Administration: set `ADMIN_EMAIL` to the trusted owner account. Production startup ensures the Identity roles exist and grants that account Administrator and Organizer access; administration endpoints require Administrator.
- Public homepage and CSS were observed working at https://campuseventskiara.vercel.app on a prior ready deployment.

## Verified locally / in source

- Identity, Administrator-gated management endpoints, antiforgery validation, account rate limiting, and development-only demo seeding remain in the application.
- Static files are served through ASP.NET Core; the shared layout references the site stylesheet.
- EF Core uses Npgsql and a PostgreSQL migration is present.
- Local verification on 2026-12-10: 12/12 tests passed, including HTTP and relational tests against per-test SQLite databases. The tests never connect to Neon.
- Release publish also succeeded locally, and its output includes `wwwroot/css/site.css`.
- GitHub Actions [run #15](https://github.com/TogaChan/CampusEvents2026/actions/runs/48636586774) passed on PR head `987b299db1b1576ab7232045e5f25b96669dfd5a`; its TRX shows 12 passed, 0 failed.
- The downloaded Release ZIP's SHA-256 matched the value packaged by CI: `6af07aec9e3009e811076e15a09a5ef3538b7d1214780f82fc66da42d508bd86` (GitHub artifact digest: `sha256:cb8c5311f82c896594164b2669decaaa21a3f5508540903c6cc2b38d51d9a9e1`).
- Vercel's PR status reports the intended `campuseventskiara` preview as Ready. Direct HTTP inspection without Vercel authentication was intercepted by its login page, so preview route/CSS behavior is not independently verified for this candidate.
- Azure deployment workflow was removed because Azure is not the selected host.

## Required before production acceptance

- [x] A successful GitHub Actions CI run for the PR candidate, with actual test count and passing result (12/12).
- [x] Release ZIP retained and its packaged SHA-256 verified against the downloaded ZIP.
- [ ] Run the disposable-branch deliberate failing-test exercise; confirm CI fails, restore the test, and confirm CI passes.
- [ ] Confirm the intended Neon schema/migration version and least-privilege runtime access. No production database was changed by the local test run.
- [ ] Confirm Vercel has the Neon `DATABASE_URL` secret in the intended environments without exposing it in logs.
- [ ] After merge, confirm the Vercel production deployment points to the tested commit and reaches Neon over TLS.
- [ ] Exercise disposable Participant, Organizer, and Administrator accounts on the deployed app and verify access boundaries. Local HTTP coverage passes, but is not a substitute for live checks.
- [ ] Verify registration, capacity, cancellation, and data persistence after refresh and ordinary redeployment.
- [ ] Review runtime logs, HTTPS behavior, error handling, session/data-protection behavior, and recovery options.
- [ ] Rehearse recovery in a disposable environment and the midterm demonstration; record actual evidence in `Project1-Traceability.md`.

## Release decision

Status: **CI-verified candidate; production acceptance is pending.** The PR has not been merged; Vercel preview inspection is blocked by its login gate, and Neon/live workflows and recovery evidence remain unverified. Do not claim all Lesson 10 acceptance criteria are complete until the checklist above has evidence.
