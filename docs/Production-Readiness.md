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
- GitHub Actions [run #17](https://github.com/TogaChan/CampusEvents2026/actions/runs/48638874209) passed on PR head `a9591db870d026d79b899c986a2ed4f2c2ddebbd`; the candidate’s verified test artifact reports 12 passed, 0 failed.
- The downloaded Release ZIP's SHA-256 matched the value packaged by CI: `b4d3f48dc3878c0a84cee848868873fa81d0452d66aa491ae4b4c84800e369a5` (GitHub wrapper artifact digest: `sha256:b8367458ec3369f4e664a021452c7a90290b19c19cbf6ac2ee434bf682abb3d9`).
- Read-only Edge inspection of the PR preview (`https://campuseventskiara-8s4lcs82n-kiara-3455.vercel.app/Events?pageSize=50`) showed the green CSS theme, the 50-per-page selection, and eight upcoming events. Direct unauthenticated HTTP requests still receive Vercel's login page; this preview check did not test writes or production persistence.
- Vercel Project Settings shows `DATABASE_URL` present for Production and Preview, and `ADMIN_EMAIL` for Production. Secret values were not opened or exposed.
- Azure deployment workflow was removed because Azure is not the selected host.

## Required before production acceptance

- [x] A successful GitHub Actions CI run for the PR candidate, with actual test count and passing result (12/12).
- [x] Release ZIP retained and its packaged SHA-256 verified against the downloaded ZIP.
- [x] Disposable CI failure gate: [failure run](https://github.com/TogaChan/CampusEvents2026/actions/runs/48638921972) caught the intentional test; restored branch [run #19](https://github.com/TogaChan/CampusEvents2026/actions/runs/48639497812) passed, and rehearsal PR #2 was closed unmerged.
- [ ] Confirm the intended Neon schema/migration version and least-privilege runtime access. No production database was changed by the local test run.
- [x] Confirmed `DATABASE_URL` is configured for Production and Preview in Vercel; `ADMIN_EMAIL` is configured for Production. Values were not viewed.
- [ ] After merge, confirm the Vercel production deployment points to the tested commit and reaches Neon over TLS.
- [ ] Exercise disposable Participant, Organizer, and Administrator accounts on the deployed app and verify access boundaries. Local HTTP coverage passes, but is not a substitute for live checks.
- [ ] Verify registration, capacity, cancellation, and data persistence after refresh and ordinary redeployment.
- [ ] Review runtime logs, HTTPS behavior, error handling, session/data-protection behavior, and recovery options.
- [ ] Rehearse recovery in a disposable environment and the midterm demonstration; record actual evidence in `Project1-Traceability.md`.

## Release decision

Status: **CI-verified candidate; production acceptance is pending.** The PR remains open. Preview CSS and event-list rendering and environment-variable presence are verified. Neon migration/schema status, production database workflows, recovery rehearsal, and demo evidence remain unverified. Do not claim all Lesson 10 acceptance criteria are complete until the checklist above has evidence.
