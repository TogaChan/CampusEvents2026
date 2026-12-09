# Project 1 Traceability and Lesson 10 Evidence

## Deployment record

- Hosting path: Vercel Docker deployment.
- Database provider: Neon PostgreSQL (conversion authorized by the project owner; the Lesson 10 Azure/SQL Server path was intentionally not used).
- Public URL: https://campuseventskiara.vercel.app
- Last observed ready deployment before the PostgreSQL conversion was published: commit `68c4aec`; the homepage and green CSS theme were visible.
- Current source commit containing the PostgreSQL conversion: local `main` HEAD (not yet pushed to GitHub or deployed to Vercel; record its SHA after publishing).
- GitHub Actions CI run, test count, release artifact SHA-256: pending a successful run from the updated workflow.
- Local verification: 2 controller unit tests passed; Release publish succeeded and included `wwwroot/css/site.css`; the idempotent PostgreSQL migration script generated locally. These are not relational/HTTP integration tests and do not prove Neon was updated.
- Neon schema migration: pending. Do not treat the current live URL as proof that database-backed production workflows work.
- Production acceptance evidence: pending completion of the checks in `Production-Readiness.md`.

The earlier Lesson 9 feature checks below are inherited checklist records. They are not evidence that the same workflows passed against the new Neon database or the current Vercel deployment.

| Requirement | Implementation | Lesson 9 record | Lesson 10 deployed verification |
| --- | --- | --- | --- |
| Event catalog, search, category filtering, paging | EventsController and views | Previously marked verified | Pending on deployed Vercel build |
| Authentication and account flows | ASP.NET Core Identity | Previously marked verified | Pending against Neon |
| Authorization and role boundaries | Identity and protected controllers | Previously marked verified | Pending on disposable deployed accounts |
| Registration and cancellation | RegistrationService and controllers | Previously marked verified | Pending; verify persistence and capacity |
| Organizer and administrative workflows | Controllers and views | Previously marked verified | Pending with distinct test accounts |
| Security refusals and protected writes | Authorization, antiforgery, validation, rate limiting | Previously marked verified | Pending on deployed host |
| CI quality gate | `.github/workflows/cems-ci.yml` | Prior workflow existed | Updated workflow; run evidence pending |
| Release artifact and SHA-256 | CI workflow artifact | Not confirmed for this revision | Pending successful CI run |
| Vercel hosting and CSS/static files | Dockerfile and ASP.NET static-file pipeline | Previous Vercel build was Ready | Homepage/style observed; DB-backed acceptance pending |
| Neon schema and persistence | EF Core PostgreSQL migration | Not applicable to prior SQL Server evidence | Migration and persistence checks pending |
| Recovery rehearsal | Recovery procedure | Not recorded | Pending or document blocker |

## Acceptance status

The Vercel homepage and CSS were observed working in the earlier deployment. This does not verify Neon connectivity, schema creation, authentication, roles, persistence, or redeploy survival. Mark the deployment accepted only after the pending checks above pass and record the deployed commit, CI run URL, artifact digest, migration version, and results here.
