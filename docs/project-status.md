# AI-Gateway — Free-Hosting Architecture Review Status

**Last updated:** 2026-11-30  
**Owning branch:** `integration/free-hosting-architecture`  
**Pull request:** [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) — open, ready for review  
**Target branch:** `foundation/architecture`  
**Target branch HEAD:** `7fee494ef7e74d1fa0ec9817aed9210e131b5543`

## Branch purpose

This branch is the consolidated foundation/free-hosting architecture review candidate. It combines the architecture baseline with the deployment/free-hosting workstream while preserving the source branches as historical references. PR #13 is a review gate; it is not authorization to merge or deploy.

## PR #13 review scope

The PR reviews:
- CI coverage for the consolidated branch.
- GHCR/manual image publishing topology.
- Production Docker Compose topology.
- The boundary between local Aspire orchestration and production hosting.
- Admin Blazor WebAssembly and browser security boundaries.
- Authentication and reverse-proxy path consistency.
- Documentation consistency.

The detailed architecture, deployment and execution references remain in this branch's `docs/` tree. Do not duplicate those implementation details into global `main`; global memory links to this branch.

## Validation evidence

**Last exact-head CI before this documentation reconciliation:** [Build #1076](https://github.com/marcosbrandi/AI-Gateway/actions/runs/44351109020) passed on code HEAD `11dc072c15dc6f47ccf6ccec20438127af583e4d`, including build, tests, research-script validation, production Compose validation and API/Admin image builds.

The README and status updates in this reconciliation create a newer documentation head. No CI result for that later documentation head is claimed; verify CI against the exact live branch SHA before declaring it green.

## Deferred validation boundaries

The deterministic CI run does not establish:
- Real upstream provider credential or inference behavior.
- Real Google/GitHub OAuth browser behavior.
- GHCR publication.
- Contabo deployment or production startup.
- Production HTTPS/DNS/browser validation.
- PostgreSQL runtime persistence, backup/restore or rollback.

These remain separate validation activities. Do not claim them complete from static review or CI.

## Next safe step

Continue the independent review of PR #13 against its live base/head and exact-SHA CI evidence. Do not merge, retarget, rebase or close PR #13 without explicit authorization. Do not combine this review with PR #14, #15 or #16.

## Global memory and workflow

The canonical global repository memory is `main/README.md`; global governance and the documentation synchronization contract live in `main/docs/governance/`. Until PR #19 is merged, use its reviewed branch `governance/memory-workflow-recovery` as the pending global governance source. Before every task or continuation, follow this branch's `AGENTS.md` and the global preflight/closeout rules.
