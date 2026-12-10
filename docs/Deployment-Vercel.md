# Vercel and Neon Deployment

## Deployment design

GitHub `main` is connected to the Vercel project. Vercel builds the root `Dockerfile.vercel`; the ASP.NET Core container listens on the port supplied through `PORT` (with 8080 as the fallback). The container publishes the full application, including `wwwroot` static assets. Do not set a Vercel Build Command such as `dotnet publish`; the Dockerfile owns that build.

Public URL observed previously: https://campuseventskiara.vercel.app. The earlier ready deployment showed the homepage and the green CSS theme. It predates the PostgreSQL conversion in the local working tree.

## Vercel project configuration

- Root Directory: repository root (`./`).
- Framework Preset: Other.
- Dockerfile: `Dockerfile.vercel`.
- Build and install commands: leave unset; Vercel should use the Dockerfile.
- Runtime environment: `ASPNETCORE_ENVIRONMENT=Production` is set by the image.
- Database variable: add Neon’s PostgreSQL URI as the secret `DATABASE_URL` for Production and Preview. Do not put its value in Git, issue comments, screenshots, or logs.
- Administrator bootstrap: set `ADMIN_EMAIL` to the email of the one account that should receive Administrator and Organizer roles. The application creates the built-in roles and grants these two roles to that account once it exists. Keep this value limited to the trusted owner account.
- Port: the image listens on `$PORT` and defaults to 8080. Do not configure a different hard-coded container port.

## CI and deployment gate

`.github/workflows/cems-ci.yml` runs restore, Release build, unit tests, publish, and emits a ZIP plus SHA-256 artifact. It does not itself deploy to Vercel. Vercel’s Git integration deploys commits independently. After the first successful CI run, configure GitHub repository Rules/branch protection for `main` to require the `CEMS CI / build-test-publish` check and pull requests before merging. This prevents an unverified commit from being merged through GitHub; verify the actual setting in the repository because branch rules are hosted configuration, not source files.

## Database setup and migration

The PostgreSQL migration is prepared in `src/CampusEvents/Migrations`. It has not been applied to the hosted Neon database. Apply reviewed schema changes as a separate operator action before testing database-backed production workflows; do not give the web container schema-owner credentials or run migrations automatically on application startup.

The generated idempotent SQL is included at [`neon-postgres-migration.sql`](neon-postgres-migration.sql) so it can be reviewed and run in Neon’s SQL Editor. Confirm that the selected Neon database is the intended empty project before executing it.

To create an idempotent SQL review file locally after restoring the .NET tool manifest:

```powershell
New-Item -ItemType Directory -Force work | Out-Null
dotnet tool restore
dotnet ef migrations script --idempotent --project src/CampusEvents/CampusEvents.csproj --output work/neon-migrations.sql
```

Review the generated script, then execute it only against the intended Neon database using a protected database console or an authorized migration identity. Never include the connection URI in the generated artifact or commit it. Verify `__EFMigrationsHistory` in Neon before deploying database-dependent flows.

## Smoke and acceptance checks

1. Confirm Vercel shows the intended Git commit as Ready.
2. Open the production URL and confirm the styled homepage and `/css/site.css` return successfully.
3. After applying the migration, test the public event catalog, registration/login, role-protected workflows, persistence after refresh, and data after an ordinary redeploy.
4. Verify access restrictions using disposable test accounts; do not use real participant data.
5. Record the commit, CI run URL, artifact digest, migration version, and actual outcomes in `Project1-Traceability.md`.

Role initialization runs at application startup in every environment. The administrative controllers require the `Administrator` role; keep `ADMIN_EMAIL` configured so the owner account can manage users and categories.
