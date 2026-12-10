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
- Local source branch: `lesson10-completion`; current working changes have not yet been pushed to GitHub.
- Local verification on 2026-12-10: 12/12 tests passed, including HTTP and relational integration tests against isolated SQLite files. Tests did not connect to Neon or change production data.
- Release configuration tests passed and `dotnet publish` produced the static CSS asset in the publish output.
- GitHub Actions verification, release artifact digest validation, and deployed acceptance evidence for this revision are pending.
- Local NuGet vulnerability-data access returned NU1900, so the package audit result from this environment is inconclusive; review the audit output from GitHub Actions.
- CI workflow and test project were extended, but a successful GitHub Actions run for this revision has not yet been recorded.
- The previous Vercel homepage/CSS deployment was observed ready; it predates the current PostgreSQL conversion.
- The PostgreSQL migration has not yet been applied to Neon.
- Database-backed production acceptance and persistence after redeploy remain pending.

## Release decision

Status: **Candidate only; not yet accepted for final evaluation.** Attach the CI run, release artifact digest, deployed commit, Neon migration evidence, and end-to-end acceptance results before changing this status.

