# CEMS Requirement Traceability Matrix (RTM)

Updated: 2026-12-10  
Repository: https://github.com/TogaChan/CampusEvents2026  
Production URL: https://campuseventskiara.vercel.app

## SRS acceptance criteria

| Requirement | Implementation | Automated evidence | Deployed evidence/status |
| --- | --- | --- | --- |
| NFR-REL-001–003 / AC-008 — persistence, atomicity, capacity | EF Core, PostgreSQL migration, RegistrationService and database constraints | GitHub Actions [run #23](https://github.com/TogaChan/CampusEvents2026/actions/runs/48643349921): 12/12 tests passed on isolated test databases | The production catalog returned events. Live writes, Neon migration history, capacity persistence and runtime least privilege remain unverified. **PARTIAL** |
| AC-010 — critical automated tests | `.github/workflows/cems-ci.yml` | [Run #23](https://github.com/TogaChan/CampusEvents2026/actions/runs/48643349921): build, test, publish and migration-script generation passed; 12 passed, 0 failed | **VERIFIED** for commit `50697e834c76c37cf25ae2dbbc30089574f20cc9` |
| AC-011 — system qualities | Security controls and regression suite carried forward from earlier lessons | CI run #23 passed | Host-specific accessibility, performance, HTTPS, error/logging and session checks still need evidence. **PARTIAL** |
| AC-012 — deployed end-to-end acceptance | Vercel application and PostgreSQL | CI run #23 passed | Vercel showed production commit `50697e8` Ready; catalog rendered eight events. Live UC-001–UC-008, database writes and migration version remain unverified. **PARTIAL** |
| AC-013 — reproducible setup and execution documentation | [README](README.md), [deployment guide](docs/Deployment-Vercel.md), CI workflow | Build/test/publish passed in run #23 | Fresh-clone demonstration and submission links remain to be recorded. **PARTIAL** |

## Use-case traceability

| Use case | Implementation | Automated evidence | Deployed demonstration |
| --- | --- | --- | --- |
| UC-001 — catalog, search, category, paging, details | EventsController, EventSearchViewModel, Views/Events | `PublicCatalog_SupportsTenTwentyFiveAndFiftyEventsPerPage`; run #23 passed | Catalog showed eight events and page-size 50. Search/filter/page navigation/details still need recording. **PENDING** |
| UC-002 — account registration, login, protected access, logout | Account controllers and ASP.NET Core Identity | HTTP/Identity tests; run #23 passed | Test-account flow on the deployed URL. **PENDING** |
| UC-003 — Participant event registration | RegistrationsController and RegistrationService | Registration/capacity integration tests; run #23 passed | Live registration and changed availability. **PENDING** |
| UC-004 — view and cancel own registration | Registration/Participant controllers and views | Integration test suite; run #23 passed | Live list, cancellation and released capacity. **PENDING** |
| UC-005 — Organizer event lifecycle | EventsController, event views and role checks | Role/ownership integration tests; run #23 passed | Draft, publish, edit, cancel and eligible draft deletion. **PENDING** |
| UC-006 — roster, count and capacity | Event registrations action/view and owner checks | `Organizer_CannotViewAnotherOrganizersRoster`; run #23 passed | Live roster with disposable accounts. **PENDING** |
| UC-007 — Administrator roles and categories | Admin controllers and views | Authorization/HTTP integration tests; run #23 passed | Organizer membership and category create/edit/delete. **PENDING** |
| UC-008 — cross-owner event oversight | Admin event controller/view | Run #23 passed | Cross-owner list, paging and demo-event cancellation. **PENDING** |

## Release evidence

- Production baseline observed: commit `50697e834c76c37cf25ae2dbbc30089574f20cc9`, Vercel Ready.
- CI run #23: 12 passed, 0 failed. Test and release artifacts are retained through 2026-12-24.
- CI generated PostgreSQL migration SQL for review; it did not apply it to Neon.
- Keep all unobserved production checks marked pending.