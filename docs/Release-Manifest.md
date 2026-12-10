# Release Manifest

## Product

Campus Events Management System (CEMS)

## Release target

- Application: ASP.NET Core MVC, .NET 10.
- Hosting: Vercel Docker deployment using `Dockerfile.vercel`.
- Database: Neon PostgreSQL, chosen instead of the Lesson 10 Azure SQL Server path by project-owner direction.

## Included components

- ASP.NET Core MVC application and static CSS assets.
- Entity Framework Core with Npgsql and PostgreSQL migration.
- Identity authentication and existing protected workflows.
- Organizer, participant registration, and administrative features.
- GitHub Actions CI workflow that builds, tests, publishes, packages, and calculates a release SHA-256 digest.
- Reviewed idempotent PostgreSQL schema script at `docs/neon-postgres-migration.sql`.

## Verification status

- Local SDK detected: .NET SDK 10.0.404.
- Candidate PR: [#1](https://github.com/TogaChan/CampusEvents2026/pull/1), head `a9591db870d026d79b899c986a2ed4f2c2ddebbd`; not merged to `main`.
- GitHub Actions [run #17](https://github.com/TogaChan/CampusEvents2026/actions/runs/48638874209) passed; test artifact TRX reports 12 passed and 0 failed.
- CI Release ZIP downloaded and verified against the included checksum: `b4d3f48dc3878c0a84cee848868873fa81d0452d66aa491ae4b4c84800e369a5` (previous successful artifact for the same candidate head; run #16). GitHub wrapper artifact digest: `sha256:b8367458ec3369f4e664a021452c7a90290b19c19cbf6ac2ee434bf682abb3d9`.
- Local verification on 2026-12-10 also passed 12/12 HTTP/relational tests using isolated SQLite files and published the CSS asset. Neither local nor CI tests connected to Neon or changed production data.
- Deployed acceptance evidence for the current candidate remains pending; its Vercel preview is access-gated for unauthenticated requests.
- Local NuGet vulnerability-data access returned NU1900, so the package audit result from this environment is inconclusive; review the audit output from GitHub Actions.
- CI failure gate verified on a disposable branch: [failure run](https://github.com/TogaChan/CampusEvents2026/actions/runs/48638921972) caught the intentional test failure; the restored branch [run #19](https://github.com/TogaChan/CampusEvents2026/actions/runs/48639497812) passed build, tests, publish, migration-script generation, and artifact packaging. Temporary PR #2 was closed unmerged.
- The previous Vercel homepage/CSS deployment was observed ready; it predates the current PostgreSQL conversion.
- The PostgreSQL migration has not yet been applied to Neon.
- Neon migration/schema verification, database-backed production acceptance, and persistence after redeploy remain pending.

## Release decision

Status: **Candidate only; not yet accepted for final evaluation.** Attach the CI run, release artifact digest, deployed commit, Neon migration evidence, and end-to-end acceptance results before changing this status.
