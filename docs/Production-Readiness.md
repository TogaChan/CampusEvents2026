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
- CI is configured to restore, build, run tests, publish a ZIP, calculate SHA-256, and upload artifacts; a GitHub Actions run for the new tests is still pending.
- Azure deployment workflow was removed because Azure is not the selected host.

## Required before production acceptance

- [ ] A successful GitHub Actions CI run for the current source, with actual test count and passing result.
- [ ] Release ZIP and SHA-256 artifact retained; digest matches a downloaded artifact.
- [ ] Confirm the intended Neon schema/migration version and least-privilege runtime access. No production database was changed by the local test run.
- [ ] Confirm Vercel has the Neon `DATABASE_URL` secret in the intended environments without exposing it in logs.
- [ ] Confirm the Vercel deployment points to the tested commit and reaches the database over TLS.
- [ ] Exercise disposable Participant, Organizer, and Administrator accounts on the deployed app and verify access boundaries. Local HTTP coverage passes, but is not a substitute for live checks.
- [ ] Verify registration, capacity, cancellation, and data persistence after refresh and ordinary redeployment.
- [ ] Review runtime logs, HTTPS behavior, error handling, session/data-protection behavior, and recovery options.
- [ ] Rehearse recovery in a disposable environment and the midterm demonstration; record actual evidence in `Project1-Traceability.md`.

## Release decision

Status: **Deployment candidate; production acceptance is pending.** The prior Vercel homepage/CSS check is not evidence of a successful PostgreSQL-backed release. Do not claim all Lesson 10 acceptance criteria are complete until the checklist above has evidence.

