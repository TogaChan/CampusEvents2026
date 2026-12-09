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

No production recovery rehearsal is recorded yet. Rehearse only in a disposable environment and document the observed result before marking recovery readiness complete.
