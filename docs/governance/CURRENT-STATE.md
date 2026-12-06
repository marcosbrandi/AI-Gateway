# AI-Gateway — Global Repository State

**Snapshot date:** 2026-11-30 (post-merge reconciliation)  
**Source:** live GitHub branch refs and pull-request metadata queried on this date.  
**Purpose:** navigation and governance snapshot only; revalidate live refs before every task.  
**Authority:** implementation is proven by code/configuration on the owning branch at a verified SHA. This file does not make unmerged PR work part of its base branch.

## Live branch snapshot

| Ref | Live HEAD at snapshot | Responsibility / note |
|---|---|---|
| `main` | `3f2e5bf993db26620bfd68439cafd5b16f76497a` | Canonical global memory and governance; includes PR #22 |
| `integration/consolidated` | `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` | Consolidated implementation workstream |
| `foundation/architecture` | `7fee494ef7e74d1fa0ec9817aed9210e131b5543` | Foundation architecture review baseline |
| `integration/free-hosting-architecture` | `25dc28f344f25215c35e4b247828769c1a828cc7` | Head of PR #13 after branch-memory reconciliation |
| `deployment/free-hosting` | `d02eec2981d8fe23c5885ae7ab041267456668bd` | Earlier hosting workstream/reference |
| `integration/models-dev-catalog-m6` | `6babc96a35642e3af907adb4af18087b8c0cd8ac` | Head of PR #14 after branch-memory reconciliation |
| `feature/models-dev-catalog-persistence` | `ca2ec53a886da3ca62b61534093bc53f2b6a5796` | Head of PR #15 after branch-specific documentation/guard updates |
| `fix/pr15-review-followups` | `34dd97ffa5f937708e07d70a19cca27c1f869d7a` | Head of PR #16 after branch-specific documentation updates; stacked on PR #15 |
| `governance/post-merge-memory-snapshot` | `8f0592d5a9b8e0b446db526978c10de94383c9c7` | Completed PR #21 global snapshot correction; merged into `main` |
| `governance/finalize-main-snapshot` | `0c2220e4e751f2c1924ac7d999dd3ef6b311563a` | Completed PR #22 global snapshot correction; merged into `main` at `3f2e5bf993db26620bfd68439cafd5b16f76497a` |
| `governance/post-pr22-memory-snapshot` | Open PR #23 head (read live PR metadata) | Documentation-only reconciliation after PR #22; SHA intentionally not duplicated in this self-updating snapshot |

Other branches exist. This table lists the refs material to the open review chain and current governance snapshot; it is not a complete branch inventory.

`foundation/architecture` is the base review baseline for PR #13. Its project-status document was last updated on 2026-09-30; it is treated as a historical baseline, not the active implementation status. It was not modified in this recovery because changing PR #13's target branch while that review is open would alter the review base. Reconcile it through a separately scoped change if work is assigned there.

## Open pull requests at snapshot

| PR | Head → base | State | Important relationship |
|---|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | `integration/free-hosting-architecture` → `foundation/architecture` | Open, ready for review | Separate legacy/free-hosting architecture review |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | `integration/models-dev-catalog-m6` → `integration/consolidated` | Open, Draft | Separate M6 manual-provider discovery work |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | `feature/models-dev-catalog-persistence` → `integration/consolidated` | Open, Draft | Catalog persistence and multi-user implementation |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | `fix/pr15-review-followups` → `feature/models-dev-catalog-persistence` | Open, Draft | **Stacked child of PR #15; not independent** |
| [#23](https://github.com/marcosbrandi/AI-Gateway/pull/23) | `governance/post-pr22-memory-snapshot` → `main` | Open, ready for review | Post-PR #22 global memory reconciliation; documentation-only |

### Merged governance pull requests

| PR | Head → base | Result |
|---|---|---|
| [#17](https://github.com/marcosbrandi/AI-Gateway/pull/17) | `governance/global-memory` → `main` | Merged; merge commit `cc3ba3a73daaa79427c2269daab956cc523e7c9d` |
| [#18](https://github.com/marcosbrandi/AI-Gateway/pull/18) | `governance/agent-preflight` → `integration/consolidated` | Merged; merge commit `f5737e6fc9d3aa30df23b171b9979dd38adfe1e3` |
| [#19](https://github.com/marcosbrandi/AI-Gateway/pull/19) | `governance/memory-workflow-recovery` → `main` | Merged; merge commit `6904cc298fef123feda2f234d88ad3c2c12e02c0` |
| [#20](https://github.com/marcosbrandi/AI-Gateway/pull/20) | `governance/consolidated-memory-sync` → `integration/consolidated` | Merged; merge commit `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` |
| [#21](https://github.com/marcosbrandi/AI-Gateway/pull/21) | `governance/post-merge-memory-snapshot` → `main` | Merged; merge commit `9bf4a12cb4dabab755d0b4a7e326d7351634a141` |
| [#22](https://github.com/marcosbrandi/AI-Gateway/pull/22) | `governance/finalize-main-snapshot` → `main` | Merged; merge commit `3f2e5bf993db26620bfd68439cafd5b16f76497a` |

PR #17 established the initial global governance layer. PR #18 added mandatory remote preflight to `integration/consolidated`. PR #19 completed the global memory/governance recovery, and PR #20 added automated documentation-contract validation to `integration/consolidated`. All six PRs (#17–#22) are merged and must not be described as open work.

## Base/head drift that must be respected

PR #14 and PR #15 still record base SHA `9e2e799701a646e3f4759c0193a7ae08d179dd6f`. The live `integration/consolidated` HEAD is now `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` after PR #20 merged. Both PRs have mergeability conflicts and require a fresh merge-base/diff analysis before further review or integration. Re-evaluate the merge base and diff before reviewing or changing either PR; do not assume the old base snapshot is current.

PR #16's recorded base SHA is `68ff254f29dfea5e96a3fe877494ed1a2e0946ca`, while the live PR #15 branch HEAD is `ca2ec53a886da3ca62b61534093bc53f2b6a5796`. This is base drift caused by documentation/workflow updates on PR #15. Preserve the stacked relationship and re-evaluate the merge base before any future review/integration; do not rebase or retarget implicitly.

## Validation evidence and limits

- PR #13 current head `25dc28f344f25215c35e4b247828769c1a828cc7`: Build #1076 passed on the pre-documentation code SHA `11dc072c15dc6f47ccf6ccec20438127af583e4d`. Build #1416 ran on intermediate documentation head `68d6013e3cad3a8bfab390d687f77efa8a4ffab4`; later AGENTS.md process-safety updates changed the branch head. No exact-current-head run was verified.
- PR #14 current head `6babc96a35642e3af907adb4af18087b8c0cd8ac`: no workflow run was found for its original code SHA `062f460dc55a07f20213d6ae1ac2c204529ee8d4`; documentation-only updates followed. No exact-current-head run was verified.
- PR #15 current head `ca2ec53a886da3ca62b61534093bc53f2b6a5796`: Build #1339 passed on the pre-documentation code SHA `68ff254f29dfea5e96a3fe877494ed1a2e0946ca` (build, 303 tests, research scripts, Compose and API/Admin image builds). The subsequent PR #15 branch commits are documentation/workflow-only (including its documentation guard); no exact-current-head run was found.
- PR #16 current head `34dd97ffa5f937708e07d70a19cca27c1f869d7a`: Build #1375 passed on pre-documentation code SHA `c90f88942b1010339174283f77c1ae211380758d` (build, tests, research scripts, Compose and API/Admin image builds). The subsequent PR #16 branch commits are documentation-only; no workflow run for the current head was found.
- `integration/consolidated` current HEAD `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`: Build #1398 passed on earlier parser code commit `766595751a6186d9c3a0cf0ad5aa73aa7dc5d2b9`. PR #20's Documentation Governance run #8 and Build #1421 passed on exact PR head `0fa3580f39fbc28abe4a77afe60ef447173adda7`, which was merged as `dc7aab2...`. The merge commit is not the same SHA as the tested PR head; do not claim a push-triggered run for the merge commit without separate evidence.
- PR #19 merged into `main` at `6904cc298fef123feda2f234d88ad3c2c12e02c0`. No workflow run was associated with its exact head; it is documentation/governance-only.
- PR #20 merged into `integration/consolidated` at `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`. Documentation Governance run #8 and Build #1421 both passed on exact PR head `0fa3580f39fbc28abe4a77afe60ef447173adda7` before merge. The merge commit is a new SHA; the PR-head checks are evidence for the reviewed content, not a claim that a push-triggered workflow ran on the merge commit.
- PR #21 merged into `main` at `9bf4a12cb4dabab755d0b4a7e326d7351634a141`. It changed only `README.md` and `docs/governance/CURRENT-STATE.md`. No workflow run was associated with exact PR head `8f0592d5a9b8e0b446db526978c10de94383c9c7` or the merge commit when queried; this documentation-only merge is not CI-verified.
- PR #22 merged into `main` at `3f2e5bf993db26620bfd68439cafd5b16f76497a`. It changed only `README.md` and `docs/governance/CURRENT-STATE.md`. No workflow run was associated with its exact head `0c2220e4e751f2c1924ac7d999dd3ef6b311563a` or merge commit `3f2e5bf993db26620bfd68439cafd5b16f76497a`; this documentation-only merge is not CI-verified.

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


## Supplemental live state — 2026-11-30 (after PR #25 creation)

This section supersedes conflicting branch/PR entries in the earlier snapshot above. It records only the changes and live references rechecked for this task; it is not a full replacement for the PR #24 reconciliation.

| Ref / PR | Verified state |
|---|---|
| `main` | HEAD `91618b3dbac9bf3c5badc6149a7faed519b1c8a5` |
| PR #23 | Merged into `main` at `91618b3dbac9bf3c5badc6149a7faed519b1c8a5` |
| PR #24 | Open; `governance/post-pr23-memory-snapshot` → `main`; documentation-only |
| `ci/manual-models-dev-validation` | Open PR #25 head (read live PR metadata); owns the manual selected-ref validation workflow |
| PR #25 | Open, Draft; `ci/manual-models-dev-validation` → `main`; independent of PRs #15/#16 and does not change their stack |

The live PR #15 head recorded during this task is `1c9864a8555d97b2a3554209488b93a0e1a94b25`; PR #16 remains `143fe31065e351ce076e06682a3ce0030f055b24`, stacked on PR #15. No changes were made to either branch.

### PR #25 validation boundary

- The workflow file is `.github/workflows/validate-selected-models-dev.yml`.
- It is manual-only and becomes dispatchable after the workflow exists on the default branch. It has not been dispatched from this PR.
- No CI run is claimed for the current PR #25 head; the workflow is manual-only and cannot be dispatched until it exists on the default branch.
- The workflow validates the selected ref's .NET build, full test suite, the committed gzip seed test asserting 10,162 provider-model records, research scripts, Compose configuration, and API/Admin Docker image builds.
- Provider credentials, OAuth, GHCR publication, production deployment, and production operational validation remain deferred.


## Supplemental live state — 2026-12-01 (comment-command dispatch)

- PR #25 was merged into `main` at `95396c134544cd69ec1ac99aa7ef6f16c1d21dff`; its manual workflow is now present on the default branch.
- The workflow currently exposes `workflow_dispatch`. This follow-up adds a narrowly scoped `issue_comment` command on PR #15: only a newly created top-level comment by the repository owner, on PR #15, beginning with `/validate-models-dev `, is accepted.
- Comment commands must supply exactly one 40-character hexadecimal commit SHA. The workflow checks out that exact SHA, logs the resolved checkout SHA, and retains read-only `contents` permissions and `persist-credentials: false`.
- Existing workflow validation steps are retained: .NET restore/build, full gzip-seed provenance test, complete test suite, PowerShell script checks, Compose configuration, and API/Admin Docker builds.
- No provider credentials, OAuth, GHCR publishing or production deployment are introduced.
- Implementation is on `ci/comment-command-validation`; PR and exact head SHA must be read from live GitHub metadata before claiming it is integrated or validated.


## Supplemental live state — 2026-12-06 (Auth-Gateway consumer integration)

This section supersedes conflicting branch and PR entries in earlier snapshots above. The refs below were queried live on 2026-12-06.

### Relevant branch heads

| Ref | Verified HEAD | Role |
|---|---|---|
| `main` | `b501f75a924e857982564e590e13c7a4aad9a9cb` | Global memory / governance |
| `integration/consolidated` | `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` | Consolidated implementation |
| `integration/models-dev-catalog-reconciliation` | `516549730905e9b9f9a73ffd0c81918a765acbc5` | PR #29 head and base of PR #30 |
| `feature/auth-gateway-integration` | `7941eda35b946603df2617d3a7a8a41cbbe48edc` | PR #30 head; Auth-Gateway consumer preparation |

### Relevant open pull requests

| PR | Head → base | State | Relationship / validation |
|---|---|---|---|
| [#24](https://github.com/marcosbrandi/AI-Gateway/pull/24) | `governance/post-pr23-memory-snapshot` → `main` | Open, ready | Recorded base SHA `91618b3dbac9bf3c5badc6149a7faed519b1c8a5` is behind current main `b501f75a924e857982564e590e13c7a4aad9a9cb`; re-evaluate base drift before review |
| [#27](https://github.com/marcosbrandi/AI-Gateway/pull/27) | `research/vps-market-review-2026-12-02` → `main` | Open, ready | Base matches current main |
| [#29](https://github.com/marcosbrandi/AI-Gateway/pull/29) | `integration/models-dev-catalog-reconciliation` → `integration/consolidated` | Open, Draft | Build and Documentation Contract checks passed on exact head `516549730905e9b9f9a73ffd0c81918a765acbc5` |
| [#30](https://github.com/marcosbrandi/AI-Gateway/pull/30) | `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation` | Open, Draft | Stacked child of PR #29; current head `0688d02687540db608be7872da7404fbcc517b57` |
| [#31](https://github.com/marcosbrandi/AI-Gateway/pull/31) | `governance/auth-gateway-integration-memory` → `main` | Open, ready | This documentation-only PR updates this snapshot; its own moving head is intentionally not duplicated here |

### Governance memory update

PR #31 records the live branch/PR stack in the global README and this file. It is documentation-only and does not modify implementation branches. Its head SHA is intentionally not copied into the self-updating snapshot; query PR #31 live metadata when needed.

### Stacked relationship

PR #30 is intentionally based on PR #29's current head. PR #29 remains based on `integration/consolidated`. PR #30 isolates Auth-Gateway consumer integration and must not be folded into PR #29's catalog/Playground scope. Preserve the stack and do not merge, rebase or retarget implicitly.

### Validation boundary

Build #1513 passed compilation, tests, research-script validation and production Compose validation on implementation head `2e6c5ae9afe4a80444bfcf78c4964ae103c31f40`; API/Admin image builds were still running. Build #1514 passed compilation, automated tests, research-script validation and production Compose validation on implementation head `5f4089fd7e64c21b0486e07a11a52b7f9a211266`; its API image build was still running. Current PR #30 head `0688d02687540db608be7872da7404fbcc517b57` adds a documentation clarification separating provider-wizard JSON from BFF runtime settings; Build #1516 has not yet completed on that exact head. Exact-head full CI is not yet complete.
