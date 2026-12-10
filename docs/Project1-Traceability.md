# Project 1 Traceability and Lesson 10 Evidence

## Deployment record

- Hosting path: Vercel Docker deployment.
- Database provider: Neon PostgreSQL (conversion authorized by the project owner; the Lesson 10 Azure/SQL Server path was intentionally not used).
- Public URL: https://campuseventskiara.vercel.app
- Last observed ready deployment before the PostgreSQL conversion was published: commit `68c4aec`; the homepage and green CSS theme were visible.
- Current local work branch: `lesson10-completion`, based on the last locally available source; pending changes are not yet pushed to GitHub or deployed to Vercel.
- Local verification on 2026-12-10: `dotnet test tests/CampusEvents.Tests/CampusEvents.Tests.csproj --no-restore` passed 12/12 tests, including isolated SQLite relational and HTTP tests. The tests do not connect to Neon or modify production data.
- Release verification on 2026-12-10: the same 12 tests passed in Release; `dotnet publish` succeeded and the published output contains `wwwroot/css/site.css`.
- GitHub Actions CI run, release artifact SHA-256, and artifact download/checksum comparison: pending for this revision.
- Neon schema migration: pending. Do not treat the current live URL as proof that database-backed production workflows work.
- Production acceptance evidence: pending completion of the checks in `Production-Readiness.md`.

The earlier Lesson 9 feature checks below are inherited checklist records. They are not evidence that the same workflows passed against the new Neon database or the current Vercel deployment.

| Requirement | Implementation | Lesson 9 record | Lesson 10 deployed verification |
| --- | --- | --- | --- |
| Event catalog, search, category filtering, paging | EventsController and views; page sizes 10/25/50 | Previously marked verified | Local HTTP tests pass; deployed Vercel check pending |
| Authentication and account flows | ASP.NET Core Identity; new accounts receive Participant role in a transaction | Previously marked verified | Local HTTP test passes; deployed Neon check pending |
| Authorization and role boundaries | Administrator endpoints remain restricted; event management requires Organizer or Administrator | Previously marked verified | Local HTTP tests pass; deployed disposable-account check pending |
| Registration and cancellation | RegistrationService and controllers | Previously marked verified | Pending; verify persistence and capacity |
| Organizer and administrative workflows | Controllers and views | Previously marked verified | Pending with distinct test accounts |
| Security refusals and protected writes | Authorization, antiforgery, validation, rate limiting | Previously marked verified | Pending on deployed host |
| CI quality gate | `.github/workflows/cems-ci.yml` | Prior workflow existed | Workflow includes build, test, publish, migration script, and artifact steps; updated run evidence pending |
| Release artifact and SHA-256 | CI workflow artifact | Not confirmed for this revision | Pending successful CI run |
| Vercel hosting and CSS/static files | Dockerfile and ASP.NET static-file pipeline | Previous Vercel build was Ready | Homepage/style observed; DB-backed acceptance pending |
| Neon schema and persistence | EF Core PostgreSQL migration | Not applicable to prior SQL Server evidence | Migration and persistence checks pending |
| Recovery rehearsal | Recovery procedure | Not recorded | Pending or document blocker |

## Acceptance status

The Vercel homepage and CSS were observed working in an earlier deployment, and the owner later reported that created events persist after refresh. This work has not independently verified the current deployed commit, Neon schema version, role workflows, or persistence after redeployment. Mark the deployment accepted only after the pending checks above pass and record the deployed commit, CI run URL, artifact digest, migration version, and results here.

