# AI-Gateway — Global Repository State

**Snapshot date:** 2026-11-30  
**Source:** live GitHub branch refs and pull-request metadata queried on this date.  
**Purpose:** navigation and governance snapshot only; revalidate live refs before every task.  
**Authority:** implementation is proven by code/configuration on the owning branch at a verified SHA. This file does not make unmerged PR work part of its base branch.

## Live branch snapshot

| Ref | Live HEAD at snapshot | Responsibility / note |
|---|---|---|
| `main` | `cc3ba3a73daaa79427c2269daab956cc523e7c9d` | Canonical global memory and governance |
| `integration/consolidated` | `9e54b17deac7881487ec5600f5d0f60de4690d27` | Consolidated implementation workstream |
| `foundation/architecture` | `7fee494ef7e74d1fa0ec9817aed9210e131b5543` | Foundation architecture review baseline |
| `integration/free-hosting-architecture` | `11dc072c15dc6f47ccf6ccec20438127af583e4d` | Head of PR #13 |
| `deployment/free-hosting` | `d02eec2981d8fe23c5885ae7ab041267456668bd` | Earlier hosting workstream/reference |
| `integration/models-dev-catalog-m6` | `062f460dc55a07f20213d6ae1ac2c204529ee8d4` | Head of PR #14 |
| `feature/models-dev-catalog-persistence` | `68ff254f29dfea5e96a3fe877494ed1a2e0946ca` | Head of PR #15 |
| `fix/pr15-review-followups` | `c90f88942b1010339174283f77c1ae211380758d` | Head of PR #16; stacked on PR #15 |

Other branches exist. This table lists the refs material to the open review chain and current governance snapshot; it is not a complete branch inventory.

## Open pull requests at snapshot

| PR | Head → base | State | Important relationship |
|---|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | `integration/free-hosting-architecture` → `foundation/architecture` | Open, ready for review | Separate legacy/free-hosting architecture review |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | `integration/models-dev-catalog-m6` → `integration/consolidated` | Open, Draft | Separate M6 manual-provider discovery work |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | `feature/models-dev-catalog-persistence` → `integration/consolidated` | Open, Draft | Catalog persistence and multi-user implementation |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | `fix/pr15-review-followups` → `feature/models-dev-catalog-persistence` | Open, Draft | **Stacked child of PR #15; not independent** |

### Merged governance pull requests

| PR | Head → base | Result |
|---|---|---|
| [#17](https://github.com/marcosbrandi/AI-Gateway/pull/17) | `governance/global-memory` → `main` | Merged; merge commit `cc3ba3a73daaa79427c2269daab956cc523e7c9d` |
| [#18](https://github.com/marcosbrandi/AI-Gateway/pull/18) | `governance/agent-preflight` → `integration/consolidated` | Merged; merge commit `f5737e6fc9d3aa30df23b171b9979dd38adfe1e3` |

PR #17 established the global governance layer. PR #18 added mandatory remote preflight to `integration/consolidated`. Both are merged and must not be described as open work.

## Base/head drift that must be respected

When PR #14 and PR #15 were last inspected, their recorded base SHA was `9e2e799701a646e3f4759c0193a7ae08d179dd6f`. The live `integration/consolidated` HEAD is now `9e54b17deac7881487ec5600f5d0f60de4690d27`. Therefore the target branch has advanced since those PR base snapshots. Re-evaluate the merge base and diff before reviewing or changing either PR; do not assume the old base snapshot is current.

PR #16's recorded base SHA is `68ff254f29dfea5e96a3fe877494ed1a2e0946ca`, matching the current PR #15 head at this snapshot. Preserve the stacked relationship.

## Validation evidence and limits

- PR #16 head `c90f88942b1010339174283f77c1ae211380758d`: Build #1375 passed for this exact SHA. This is deterministic CI evidence, not live OAuth/upstream-provider or production validation.
- PR #15 head `68ff254f29dfea5e96a3fe877494ed1a2e0946ca`: no successful workflow run for this exact SHA was verified in the current inspection. Build #1336 passed an earlier implementation commit `9b91357c540f9947e06711d3e911082b1b9b49ea`; do not attribute that run to the newer head.
- `integration/consolidated` current HEAD `9e54b17deac7881487ec5600f5d0f60de4690d27`: Build #1398 passed on earlier code commit `766595751a6186d9c3a0cf0ad5aa73aa7dc5d2b9`; later commits updated documentation. No exact-HEAD run was verified in this snapshot.
- PR #14 and PR #13 exact-head CI state was not established in this snapshot.

Always query CI for the exact live head before claiming it is green. External provider credentials, real OAuth, production migration/deployment and rollback remain separate real-validation gates.

## Technology baseline

- .NET 11; SDK baseline `11.0.100`.
- .NET Aspire 17; package baseline `17.0.0`.
- Consolidated implementation evidence lives in `global.json`, project/package configuration, workflows and the owning branch's project status.
- The approved technology decision is [ADR-001](../decisions/ADR-001-dotnet11-aspire17.md).

## Authority and operating rules

- Global repository memory and branch/PR map: live `main/README.md` and this governance directory.
- Implementation status: code/configuration and project status on the owning branch at a verified SHA.
- Approved decisions: applicable global ADR, with explicit approval and scope.
- Work in progress: owning branch's plan and live PR.
- Conversation summaries: discovery hints only.
- Do not merge, rebase, cherry-pick, retarget, close or delete branches/PRs without explicit authorization.
- Do not synchronize divergent branches implicitly.
- Do not claim CI, implementation or documentation synchronization without exact evidence.

See [Branch Strategy](BRANCH-STRATEGY.md), [Development Rules](DEVELOPMENT-RULES.md), [Documentation Sync Contract](DOCUMENTATION-SYNC.md), and [Decision Index](DECISION-INDEX.md).
