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
- Candidate PR: [#1](https://github.com/TogaChan/CampusEvents2026/pull/1), head `987b299db1b1576ab7232045e5f25b96669dfd5a`; not merged to `main`.
- GitHub Actions [run #15](https://github.com/TogaChan/CampusEvents2026/actions/runs/48636586774) passed; test artifact TRX reports 12 passed and 0 failed.
- CI Release ZIP downloaded and verified against the included checksum: `6af07aec9e3009e811076e15a09a5ef3538b7d1214780f82fc66da42d508bd86`. GitHub artifact digest: `sha256:cb8c5311f82c896594164b2669decaaa21a3f5508540903c6cc2b38d51d9a9e1`.
- Local verification on 2026-12-10 also passed 12/12 HTTP/relational tests using isolated SQLite files and published the CSS asset. Neither local nor CI tests connected to Neon or changed production data.
- Deployed acceptance evidence for the current candidate remains pending; its Vercel preview is access-gated for unauthenticated requests.
- Local NuGet vulnerability-data access returned NU1900, so the package audit result from this environment is inconclusive; review the audit output from GitHub Actions.
- The deliberate failing-test CI rehearsal is not yet recorded.
- The previous Vercel homepage/CSS deployment was observed ready; it predates the current PostgreSQL conversion.
- The PostgreSQL migration has not yet been applied to Neon.
- Neon migration/schema verification, database-backed production acceptance, and persistence after redeploy remain pending.

## Release decision

Status: **Candidate only; not yet accepted for final evaluation.** Attach the CI run, release artifact digest, deployed commit, Neon migration evidence, and end-to-end acceptance results before changing this status.
