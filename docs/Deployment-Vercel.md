# Vercel and Neon Deployment

## Deployment design

GitHub `main` is connected to Vercel and uses the repository-root `Dockerfile.vercel`. ASP.NET Core listens on Vercel's `PORT` (8080 fallback); the published output contains the `wwwroot` assets. Keep Vercel Build/Install commands empty.

- Production URL: https://campuseventskiara.vercel.app
- Framework preset: Other; Root Directory: repository root.
- Image sets `ASPNETCORE_ENVIRONMENT=Production`.
- Configure `DATABASE_URL` as a secret in Vercel Production and Preview. Keep `ADMIN_EMAIL` limited to the trusted owner in Production.
- Never commit credentials or expose them in logs/screenshots.

## CI and production CD

`.github/workflows/cems-ci.yml` restores, builds, tests, publishes and packages release/migration artifacts. Its `deploy-vercel` job waits for the CI job and runs only for pushes to `main` (or manual dispatch on `main`). It sends a POST request to a Vercel Deploy Hook, then waits for the `campuseventskiara` project's GitHub deployment status to report the same commit Ready. A failed or timed-out deployment fails the CD job.

### One-time setup

1. In Vercel Project **Settings → Git → Deploy Hooks**, create a hook for branch `main`.
2. In GitHub repository **Settings → Secrets and variables → Actions**, create secret `VERCEL_DEPLOY_HOOK_URL` containing the hook URL.
3. Root `vercel.json` disables commit-triggered production deployments for `main`, preventing a duplicate release. Other branches can still create Preview deployments.
4. After the Actions job succeeds, open Vercel Deployments and confirm the matching commit is **Ready**. A successful hook request proves only that Vercel accepted it.

Treat the hook URL like a password. Revoke and replace it if exposed.

## Database and migration

The PostgreSQL migration is in `src/CampusEvents/Migrations`. CI creates an idempotent SQL review artifact but does not apply it to Neon. Apply reviewed schema changes separately with an authorized migration identity; verify `__EFMigrationsHistory`, TLS and least-privilege runtime grants before production acceptance. Do not run migrations automatically at app startup or place the Neon URI in GitHub.

Generate a review script locally:

```powershell
dotnet tool restore
dotnet ef migrations script --idempotent --project src/CampusEvents/CampusEvents.csproj --output work/neon-migrations.sql
```

## Verification record (2026-12-10)

- GitHub Actions [run #23](https://github.com/TogaChan/CampusEvents2026/actions/runs/48643349921) passed for commit `50697e834c76c37cf25ae2dbbc30089574f20cc9`: 12 tests passed, 0 failed; artifacts were generated.
- Vercel showed production commit `50697e8` as **Ready**; the public events catalog rendered eight upcoming events and exposed the page-size 50 option.
- Vercel settings showed `DATABASE_URL` present for Production/Preview and `ADMIN_EMAIL` for Production; secret values were not viewed.
- Direct Neon migration history, live writes, role workflows, restart persistence and recovery remain unverified.