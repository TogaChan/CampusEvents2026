# Campus Events Management System (CEMS)

ASP.NET Core MVC application targeting .NET 10, backed by PostgreSQL and Entity Framework Core.

## Prerequisites

- .NET 10 SDK
- PostgreSQL (local or hosted, such as Neon)

## Configure the database

The application reads either `ConnectionStrings__DefaultConnection` in standard Npgsql key/value format or a PostgreSQL URI in `DATABASE_URL` (the format supplied by Neon). Keep credentials in user secrets or the hosting provider's environment variables, never in source control.

For local development, set a user secret from the repository root:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=CampusEventsDb;Username=postgres;Password=<your-local-password>" --project src/CampusEvents
```

## Build and run

```powershell
dotnet build src/CampusEvents/CampusEvents.csproj
dotnet test tests/CampusEvents.Tests/CampusEvents.Tests.csproj
dotnet run --project src/CampusEvents
```

Apply the PostgreSQL schema to the configured database before the first run:

```powershell
dotnet tool restore
dotnet ef database update --project src/CampusEvents
```

For Vercel, keep `PORT=8080` and add Neon’s `DATABASE_URL` as a secret environment variable. The new PostgreSQL database starts empty; data in the previous local SQL Server database is not copied automatically.

On the first production startup, the application adds the starter categories and sample events from `DbInitializer` when the configured `ADMIN_EMAIL` account exists. The events are assigned to that account as organizer; no sample accounts or registrations are created. The operation is idempotent.

See [Vercel and Neon deployment instructions](docs/Deployment-Vercel.md) for project settings, migration handling, CI evidence, and production acceptance checks.

## Features

- Public event catalog with search, category filters, and pagination
- ASP.NET Core Identity authentication
- Organizer event management and participant registration workflows
- Administrative event and category oversight
- Database constraints for category uniqueness, duplicate registrations, event capacity, and organizer ownership

## CI/CD and traceability

GitHub Actions runs CI on pull requests and `main`. Production CD waits for CI and requests Vercel deployment through the repository secret `VERCEL_DEPLOY_HOOK_URL`; configure it as described in [docs/Deployment-Vercel.md](docs/Deployment-Vercel.md). `vercel.json` disables Vercel's automatic commit deployment for `main` to avoid duplicate production releases.

See [RTM.md](RTM.md) for the requirement/use-case matrix and evidence status.
