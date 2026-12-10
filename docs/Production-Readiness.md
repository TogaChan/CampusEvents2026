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
- CI now restores, builds, runs tests, publishes a ZIP, calculates SHA-256, and uploads artifacts when run successfully.
- Azure deployment workflow was removed because Azure is not the selected host.

## Required before production acceptance

- [ ] A successful GitHub Actions CI run for the PostgreSQL source commit, with actual test count and passing result.
- [ ] Release ZIP and SHA-256 artifact retained; digest matches a downloaded artifact.
- [ ] Apply the reviewed EF migration to the intended Neon database using an explicitly authorized operator action. The web runtime should not receive schema-owner privileges.
- [ ] Confirm Vercel has the Neon `DATABASE_URL` secret in the intended environments without exposing it in logs.
- [ ] Confirm the Vercel deployment points to the tested commit and reaches the database over TLS.
- [ ] Exercise disposable Participant, Organizer, and Administrator accounts and verify access boundaries.
- [ ] Verify registration, capacity, cancellation, and data persistence after refresh and ordinary redeployment.
- [ ] Review runtime logs, HTTPS behavior, error handling, session/data-protection behavior, and recovery options.
- [ ] Rehearse the demonstration and record actual evidence in `Project1-Traceability.md`.

## Release decision

Status: **Deployment candidate; production acceptance is pending.** The prior Vercel homepage/CSS check is not evidence of a successful PostgreSQL-backed release. Do not claim all Lesson 10 acceptance criteria are complete until the checklist above has evidence.
