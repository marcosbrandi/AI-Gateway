# Global Decision Index

Global ADR IDs are unique and permanent. Never renumber or reuse an ID. Branch-specific decisions remain documented in their owning workstream unless they have an explicitly approved global scope.

## Active global ADRs

| ID | Decision | State | Date | Scope |
|---|---|---|---|---|
| [ADR-001](../decisions/ADR-001-dotnet11-aspire17.md) | .NET 11 and Aspire 17 technology baseline | Implemented | 2026-11-25 | Global technology baseline |
| [ADR-002](../decisions/ADR-002-repository-governance.md) | Two-layer repository governance and mandatory preflight | Approved | 2026-11-30 | Global governance and agent workflow |
| [ADR-003](../decisions/ADR-003-live-ui-updates-sse.md) | AI-Gateway adoption of SSE-only server-to-browser live updates; HTTP remains authoritative | Approved | 2026-12-25 | AI-Gateway architecture adoption |

## Governance operating documents

These documents implement and operationalize the approved governance. They are policies/procedures, not additional architectural decisions:

- [CURRENT-STATE.md](CURRENT-STATE.md) — dated branch, SHA and PR snapshot.
- [BRANCH-STRATEGY.md](BRANCH-STRATEGY.md) — information authority, branch ownership and propagation.
- [DEVELOPMENT-RULES.md](DEVELOPMENT-RULES.md) — mandatory preflight, remote-only operation and closeout.
- [DOCUMENTATION-SYNC.md](DOCUMENTATION-SYNC.md) — required memory artifacts, change mapping and synchronization checklist.
- [SECURITY.md](../../SECURITY.md) — private vulnerability reporting channel (merged via PR #53 on 2026-12-12); repository security settings themselves live in GitHub Settings and are snapshotted in CURRENT-STATE.md.
- [CONTRIBUTING.md](../../CONTRIBUTING.md) — contribution entry point pointing back to this governance (merged via PR #53 on 2026-12-12).

## Existing decision references

The following documents predate the global ADR format. They remain source documents until individually reviewed and migrated; this index does not silently assign them a new approval state.

- `docs/decisions/vps-hosting-comparison-2026-10-01.md` — hosting comparison and selection record.
- `docs/catalog-synchronization.md` — catalog synchronization design reference.

## Status semantics

- `Proposed`: under discussion; not approved.
- `Approved`: explicitly approved; implementation may still be pending.
- `Implemented`: implementation is confirmed by code/configuration evidence on the owning branch.
- `Deferred`: intentionally postponed.
- `Rejected`: rejected proposal retained for history.
- `Superseded`: replaced by a later decision; original record remains immutable history.

An ADR's state is not inferred from the existence of code, a PR, a passing build, or a conversation summary.

No new global ADR was created or approved by the 2026-12-12 merges (PR #29/#52/#53) or by this governance refresh. The security-audit limit defaults and the PR #31 cross-branch synchronization rule remain proposals awaiting owner decisions; they are not recorded here as approved decisions.
