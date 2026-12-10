# Operations Standard Operating Procedure

## Daily health check

1. Open the Vercel production URL and confirm the homepage and static CSS load.
2. Review Vercel runtime logs for startup, database, or authentication errors. Do not share logs containing secrets or personal data.
3. Check the event catalog and sign-in using approved disposable accounts.
4. Confirm database availability in Neon without exposing connection details.

## Release procedure

1. Review the source changes and ensure no credentials, database files, or generated build output are staged.
2. Push the reviewed source to GitHub. The `CEMS CI` workflow must pass restore, Release build, tests, publish, and artifact checksum steps. For this candidate, [run #17](https://github.com/TogaChan/CampusEvents2026/actions/runs/48638874209) passed on `a9591db870d026d79b899c986a2ed4f2c2ddebbd` with the candidate test artifact reporting 12/12 tests.
3. Retain the CI run URL, tested commit SHA, test result, release artifact, and SHA-256 digest. The downloaded candidate Release ZIP matched `b4d3f48dc3878c0a84cee848868873fa81d0452d66aa491ae4b4c84800e369a5` (verified for the same candidate head).
4. The disposable CI failure gate was exercised: [failure run](https://github.com/TogaChan/CampusEvents2026/actions/runs/48638921972) failed on the intentional test; [restored run #19](https://github.com/TogaChan/CampusEvents2026/actions/runs/48639497812) passed. Temporary PR #2 was closed unmerged.
5. For a schema change, review the EF migration and apply it as a separate, authorized database operation before promoting the application. Never run production schema updates automatically using the web runtime identity.
6. Add or verify `DATABASE_URL` in Vercel Project Settings for the required environments. Keep it secret.
7. Confirm Vercel deployed the intended tested commit. Smoke-test the homepage, stylesheet, catalog, and database-backed routes. A Vercel Ready status alone is not a smoke test; this PR preview currently presents a Vercel login gate to unauthenticated HTTP checks.
8. Run the acceptance checks in `Production-Readiness.md`; record results in `Project1-Traceability.md`.

## Database and secret handling

- Neon is the selected production database for this deployment. The former local SQL Server database is not automatically copied.
- Do not put connection strings in source control, screenshots, CI output, or support messages.
- Keep schema-migration authority separate from the database credentials used by the running application.
- Production startup adds only the reviewed starter categories and sample events, assigned to the configured `ADMIN_EMAIL` account. It does not copy the former SQL Server database or create sample accounts or registrations.
- Never run tests, seed scripts, or destructive migration commands against the live Neon database. Current automated tests use temporary SQLite databases; production data is not touched by CI.
- The current Lesson 10 candidate is still in PR #1. Do not treat its CI success as production acceptance until merge and live verification.

## Rollback

1. Identify the affected Vercel deployment and the last known good deployment.
2. Review whether a database migration was applied. Rolling back application code does not reverse schema changes.
3. Use Vercel's deployment rollback only when the prior application version is compatible with the current schema.
4. Confirm the homepage, static files, database routes, and logs after rollback.
5. Record the incident and recovery evidence in `Recovery-and-Incident-Response.md`.
