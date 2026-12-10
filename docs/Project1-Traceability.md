# Project 1 Traceability and Lesson 10 Evidence

## Deployment record

- Hosting path: Vercel Docker deployment.
- Database provider: Neon PostgreSQL (conversion authorized by the project owner; the Lesson 10 Azure/SQL Server path was intentionally not used).
- Public URL: https://campuseventskiara.vercel.app
- Current candidate: PR [#1](https://github.com/TogaChan/CampusEvents2026/pull/1), branch `codex/lesson10-completion`, head `a9591db870d026d79b899c986a2ed4f2c2ddebbd` (not yet merged to `main`).
- GitHub Actions [CI run #17](https://github.com/TogaChan/CampusEvents2026/actions/runs/48638874209) completed successfully for that head. The uploaded TRX reports 12 passed, 0 failed, 12 total.
- CI Release ZIP `cems-release.zip` was downloaded from artifact `cems-release-5abe1aa95d7ea5cd45341ac3025a7e97f103a6bc`; the included `cems-release.sha256` value `b4d3f48dc3878c0a84cee848868873fa81d0452d66aa491ae4b4c84800e369a5` matched a fresh SHA-256 calculation of the downloaded ZIP for the same candidate head. GitHub's outer artifact digest is `sha256:b8367458ec3369f4e664a021452c7a90290b19c19cbf6ac2ee434bf682abb3d9`.
- Read-only Edge inspection of the PR preview (`https://campuseventskiara-8s4lcs82n-kiara-3455.vercel.app/Events?pageSize=50`) displayed the green CSS theme, showed the page-size selector set to 50, and rendered eight upcoming events. Direct unauthenticated HTTP requests still encounter Vercel's login page. This preview check did not test writes or production persistence.
- Vercel Project Settings showed `DATABASE_URL` configured for Production and Preview and `ADMIN_EMAIL` for Production. Secret values were not opened.
- Local Release publish and 12/12 Release tests also passed on 2026-12-10. The isolated SQLite tests did not connect to Neon or modify production data.
- Neon schema migration: pending. Do not treat the current live URL as proof that database-backed production workflows work.
- Deliberate failing-test CI rehearsal is complete: [run 48638921972](https://github.com/TogaChan/CampusEvents2026/actions/runs/48638921972) caught the intentional failure; after restoring the test, [run #19](https://github.com/TogaChan/CampusEvents2026/actions/runs/48639497812) passed and temporary PR #2 was closed unmerged. Production acceptance, recovery rehearsal, and demo evidence remain pending. See `Production-Readiness.md`.

The earlier Lesson 9 feature checks below are inherited checklist records. They are not evidence that the same workflows passed against the new Neon database or the current Vercel deployment.

| Requirement | Implementation | Lesson 9 record | Lesson 10 deployed verification |
| --- | --- | --- | --- |
| Event catalog, search, category filtering, paging | EventsController and views; page sizes 10/25/50 | Previously marked verified | Local HTTP tests pass; deployed Vercel check pending |
| Authentication and account flows | ASP.NET Core Identity; new accounts receive Participant role in a transaction | Previously marked verified | Local HTTP test passes; deployed Neon check pending |
| Authorization and role boundaries | Administrator endpoints remain restricted; event management requires Organizer or Administrator | Previously marked verified | Local HTTP tests pass; deployed disposable-account check pending |
| Registration and cancellation | RegistrationService and controllers | Previously marked verified | Pending; verify persistence and capacity |
| Organizer and administrative workflows | Controllers and views | Previously marked verified | Pending with distinct test accounts |
| Security refusals and protected writes | Authorization, antiforgery, validation, rate limiting | Previously marked verified | Pending on deployed host |
| CI quality gate | `.github/workflows/cems-ci.yml` | Prior workflow existed | Run #17 passed for `a9591db`; candidate tests 12/12; disposable failure gate failed as intended and restored run #19 passed |
| Release artifact and SHA-256 | CI workflow artifact | Not confirmed for this revision | Downloaded ZIP checksum matched: `6af07aec9e3009e811076e15a09a5ef3538b7d1214780f82fc66da42d508bd86` |
| Vercel hosting and CSS/static files | Dockerfile and ASP.NET static-file pipeline | Earlier homepage/style observed | Authenticated Edge preview rendered CSS and event list; unauthenticated HTTP remains access-gated |
| Neon schema and persistence | EF Core PostgreSQL migration | Not applicable to prior SQL Server evidence | Migration and persistence checks pending; Vercel `DATABASE_URL` presence confirmed without viewing its value |
| Recovery rehearsal | Recovery procedure | Not recorded | Not executed; pending in a disposable environment |

## Acceptance status

The CI gate, 12-test result, and downloaded Release ZIP checksum are verified for the PR head. The PR is not merged. No production database operation was performed. This work has not verified the current deployed commit, Neon schema version, role workflows, persistence after redeployment, the deliberate failure gate, or recovery rehearsal. Mark the deployment accepted only after the pending checks pass and record the deployed commit, migration version, and results here.
