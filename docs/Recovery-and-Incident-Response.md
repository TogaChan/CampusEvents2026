# Recovery and Incident Response

## Severity levels

### Critical

- Production application unavailable.
- Neon database unavailable or suspected data loss.
- Authentication or authorization boundary failure.

### High

- Registration, organizer, or administrator workflows fail.
- Persistent database errors or migration mismatch.

### Medium

- Search, filtering, static files, or noncritical pages fail.

### Low

- Cosmetic or documentation issue with core workflows available.

## Response procedure

1. Record the time, affected Vercel deployment ID/commit, URL, and user-visible symptom. Do not record secrets or personal information.
2. Check Vercel deployment and runtime logs and Neon availability.
3. Determine whether the incident followed an application release or schema migration.
4. If the application release is faulty and the current schema remains compatible, roll back to the last known good Vercel deployment.
5. For a database incident, stop writes if necessary and use Neon-supported recovery/restore procedures. Never run reset, drop, or destructive migration commands against production as a quick fix.
6. Verify authentication, role boundaries, database-backed routes, and persisted data after recovery.
7. Record root cause, timeline, mitigation, recovery evidence, and preventive actions.

## Recovery rehearsal status

Status: **Not executed.** No recovery drill has been performed or recorded for this release candidate. Do not imply that recovery readiness was demonstrated.

### Safe rehearsal procedure

1. Create an isolated disposable test deployment and database with fictional records; do not use Vercel Production or the live Neon database.
2. Record the initial deployment identifier, schema/migration version, test records, and recovery point.
3. Introduce a reversible application-only fault in the disposable environment, then use the documented Vercel rollback procedure.
4. Verify the restored page, static CSS, sign-in, role boundaries, registration, and persistence of the fictional records.
5. If rehearsing database recovery, use only a disposable database and its provider-supported restore process. Verify the recovered records and connection permissions.
6. Record timestamps, commands/actions, expected and observed results, elapsed time, and cleanup confirmation. Keep credentials and personal data out of the evidence.

The actual rehearsal and midterm demonstration remain pending. Update this section and `Project1-Traceability.md` only after the steps have been carried out and observed.
