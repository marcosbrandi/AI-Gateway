# AI-Gateway — Global Repository State

**Snapshot date:** 2026-12-12  
**Source:** live GitHub branch refs, pull-request metadata and exact-SHA GitHub Actions checks queried on 2026-12-12.  
**Purpose:** canonical navigation snapshot; revalidate live refs and checks before every task.  
**Authority:** implementation is proven by code/configuration on the owning branch at a verified SHA. This file does not make unmerged PR work part of its base branch.

## Latest cross-branch verification — 2026-12-12

This is the current verified checkpoint for the active implementation stack. It supersedes the dated 2026-12-09 and 2026-12-06 snapshots retained below. Exact branch refs, PR metadata and workflow runs were queried live on 2026-12-12.

- **PR #29** — `integration/models-dev-catalog-reconciliation` → `integration/consolidated`. Open, Draft; current HEAD `30fc3b43f8bdc36dbcf87cdd9c6e02a7b6ece84a`; base HEAD `ab3a55e019b727b59159267cefe3ef7cecbeff5b`. The base is fully incorporated (0 behind). Exact-HEAD Build #1682 and Documentation Governance #225 both completed successfully: [Build](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48999510266), [Governance](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48999510277).
- **PR #30** — `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation`. Open, Draft; current HEAD `05171ae53d779410ccdfa050faf047d731ba1e6c`; base HEAD `30fc3b43f8bdc36dbcf87cdd9c6e02a7b6ece84a`. PR #29's exact HEAD is fully incorporated (0 behind). Exact-HEAD Build #1683 and Documentation Governance #226 both completed successfully: [Build](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48999528924), [Governance](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48999528890).
- **Stack relationship:** PR #29 → PR #30 is synchronized. Both PRs remain open and Draft; neither was merged into `integration/consolidated` or `main`. No rebase, retarget or force-push was performed.
- **PR #31** — `governance/auth-gateway-integration-memory` → `main`. Open and non-Draft; current HEAD `366140ed4c0691483873c35dd0b26a6f8fe794e3`. Live comparison with `main` shows the branch is diverged: 42 commits ahead, 43 behind, merge base `b501f75a924e857982564e590e13c7a4aad9a9cb`; current `main` HEAD is `332b89356cd1169b2783c5e9251a345f4ce3c76c`. GitHub reports `mergeable=false`. No workflow run or combined status was found for the current PR #31 HEAD. Do not merge, rebase, retarget or force-push this branch without explicit authorization.
- **Scope boundary:** no PR was merged; no production migration, GHCR publication or deployment was performed.

The branch inventory, open-PR list and validation table below are retained as the historical 2026-12-09 snapshot. Use the current bullets above for PRs #29–#31 and query live GitHub refs before any further action.

## Historical cross-branch verification — 2026-12-09

This section is the authoritative live checkpoint. Older dated snapshots below are retained as history and must not be mistaken for current refs or CI state.

- **PR #29** — branch `integration/models-dev-catalog-reconciliation`, current HEAD `b231a4c438ef02361bba00cad0835753e12e3d9b`. PR remains open and Draft, targeting `integration/consolidated` at `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`. The new regression test for an already-existing configured Admin claiming ownerless legacy Gateway API keys was added in code commit `b8061ed6da05a5483ee73a997580417d78d5da1d`; docs checkpoint `b231a4c` records it. [Documentation Governance #108](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308194947) passed on exact HEAD; [Build #1549](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308195036) is in progress. Parent checkpoint `b567a80` passed Build #1544 (384 tests, 0 failed, 0 skipped; 0 warnings / 0 errors; FreeLLM semantic diff passed) and Governance #104.
- **PR #30** — branch `feature/auth-gateway-integration`, current HEAD `d824f44db4dd31f8674b864878b4760592f2a2b3`. PR remains open and Draft, targeting PR #29's current HEAD `b231a4c`. Latest stack-sync merge commit preserves PR #30's previous HEAD `ea4b434` as first parent and PR #29's docs checkpoint `b231a4c` as second parent. GitHub reports the PR as mergeable. Exact-head Build is queued as [#1550](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308303892); no exact-head Documentation Governance result is established yet. Parent Build #1545 passed on `ea4b434` (412 tests, 0 failed, 0 skipped; 0 warnings / 0 errors; FreeLLM semantic diff passed).
- **PR #29 → PR #30 stack** — PR #30 incorporates PR #29's latest code and docs checkpoint `b231a4c438ef02361bba00cad0835753e12e3d9b` through the two-parent stack-sync merge commit `d824f44db4dd31f8674b864878b4760592f2a2b3`. No rebase, retarget, PR merge or history rewrite was performed.
- **PR #31** — this global-memory synchronization PR remains open and ready for review; its branch is self-updating through this documentation change. No merge to `main` was performed.
- PRs #29 and #30 remain Draft. No production migration, GHCR publication or deployment was performed.

## Latest cross-branch documentation closeout — 2026-12-06 12:21 UTC

- PR #29 branch `integration/models-dev-catalog-reconciliation` now points to `b231a4c438ef02361bba00cad0835753e12e3d9b`. Documentation Governance #108 passed on this exact SHA; Build #1549 is in progress. It adds the existing-master/ownerless-key regression test.
- PR #30 branch `feature/auth-gateway-integration` now points to stack-sync merge commit `ea4b434e93e50b1e8a0aeff85f81091a43951bad`, which has PR #30 pre-sync HEAD `c4b09e3` first and PR #29 docs HEAD `b567a80` second. Build #1545 is queued/in progress on this exact SHA; prior Build #1542 passed on `00239fe`.
- PR #30 remains stacked on PR #29. Its merge commit includes PR #29 HEAD `cdc23e6`; PR #29's later docs-only HEAD `b567a80` is not yet included. No rebase, retarget, PR merge, or branch-history rewrite was performed.
- Both implementation PRs remain open and Draft. No production migration, publication, or deployment was performed.

## Historical repository and implementation snapshot — 2026-12-09

The repository currently has 23 live branches. The main active implementation chain is:

1. **PR #29 — Models.dev/catalog and multi-user reconciliation.** Branch `integration/models-dev-catalog-reconciliation`, current HEAD `cdc23e6d6cb402cf2078d71aab853cb491c3b224`, targeting `integration/consolidated` at `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`. Open, Draft. The current HEAD includes documentation closeout updates. Build #1536 is in progress and Documentation Governance #102 passed on this exact SHA. Its immediately preceding checkpoint `20f3dc7b1feb061d6e6edcc389c770fdcf84f2fa` has Build #1533 in progress and Documentation Governance #99 passed. Earlier Build #1528 / Documentation Governance #94 evidence applies to `dba1e039dfefb4ccf19a7cf7b6ede2ec6e4e4fe9` only.
2. **PR #30 — Auth-Gateway consumer integration.** Branch `feature/auth-gateway-integration`, current HEAD `2fee40b8ff88e0e187bd7ad8ab49deeeada8acbf`, targeting PR #29's branch. Open, Draft. Its recorded base SHA is `516549730905e9b9f9a73ffd0c81918a765acbc5`; PR #29 has advanced to `cdc23e6d6cb402cf2078d71aab853cb491c3b224`. This is documented base drift; preserve the stacked relationship and do not rebase/retarget implicitly. Its code parent `01ccec60b88b600bf558612dc58129faac131ea6` passed Build #1526 with 412 tests, 0 failed and 0 skipped, research-script validation, production Compose validation and both production image builds. The current HEAD is a documentation closeout commit; no Build or Documentation Governance run was found on that exact SHA.
3. **PR #31 — global memory and process rules.** Branch `governance/auth-gateway-integration-memory` → `main`, open and ready for review. This PR updates the global branch/PR snapshot and adds a mandatory repository-wide rule requiring persistent memory to be maintained from every development branch. Its head SHA is intentionally not repeated here because this file is updated by that same PR; query the live PR/ref for its current SHA.

PR #29's current HEAD is also a documentation-only status refresh after Build #1494 and Documentation Governance #92 passed on its preceding code SHA. No merge, GHCR publication, production migration or deployment has been performed for PR #29 or #30.

## Branch inventory snapshot — 2026-12-09 (historical)

| Branch | Current HEAD | Responsibility / note |
|---|---|---|
| `ci/comment-command-validation` | `205bd57a5d107354c3d3b9b880f7bf7d1c89e5bb` | Historical CI comment-command workflow branch; PR #26 merged |
| `ci/manual-models-dev-validation` | `b8056ee41faf3eae1dbb222ee61020346c92b957` | Historical selected-ref validation workflow branch; PR #25 merged |
| `deployment/free-hosting` | `d02eec2981d8fe23c5885ae7ab041267456668bd` | Earlier free-hosting workstream/reference |
| `feature/auth-gateway-integration` | `d824f44db4dd31f8674b864878b4760592f2a2b3` | PR #30; stack-sync includes latest PR #29 regression test; Build #1550 queued |
| `feature/models-dev-catalog-m6` | `5f8f2d28db4ae91da8ffff0d051c34152f16df70` | Earlier M6 feature branch; retained as history |
| `feature/models-dev-catalog-persistence` | `1c9864a8555d97b2a3554209488b93a0e1a94b25` | PR #15 source branch |
| `fix/pr15-review-followups` | `143fe31065e351ce076e06682a3ce0030f055b24` | PR #16 source; stacked on PR #15 |
| `foundation/architecture` | `7fee494ef7e74d1fa0ec9817aed9210e131b5543` | Foundation review baseline for PR #13 |
| `governance/agent-preflight` | `79a4c906082143c8ff175b4e3f5b2e09c775f8dd` | Historical governance branch; PR #18 merged |
| `governance/auth-gateway-integration-memory` | Self-updating PR #31 head | Global memory/rule update; query live ref |
| `governance/consolidated-memory-sync` | `0fa3580f39fbc28abe4a77afe60ef447173adda7` | Historical governance branch; PR #20 merged |
| `governance/finalize-main-snapshot` | `0c2220e4e751f2c1924ac7d999dd3ef6b311563a` | Historical governance branch; PR #22 merged |
| `governance/global-memory` | `ffbd73fb50b887a1cf1029b7c015c15938f0ee6e` | Historical governance branch; PR #17 merged |
| `governance/memory-workflow-recovery` | `8f8871255e74f0d975775be0128759d1bd11ce22` | Historical governance branch; PR #19 merged |
| `governance/post-merge-memory-snapshot` | `8f0592d5a9b8e0b446db526978c10de94383c9c7` | Historical governance branch; PR #21 merged |
| `governance/post-pr22-memory-snapshot` | `f701b9a0f0b5023aa46db59a1f0f738ae4e84b2e` | Historical snapshot branch; PR #23 merged |
| `governance/post-pr23-memory-snapshot` | `c4380a10b892c574d11d72e46736f10049ecab75` | PR #24; open, base behind main |
| `integration/consolidated` | `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` | Consolidated implementation baseline |
| `integration/free-hosting-architecture` | `25dc28f344f25215c35e4b247828769c1a828cc7` | PR #13 head; targets foundation/architecture |
| `integration/models-dev-catalog-m6` | `317d832580209795591f51dfa707877cba38d9a2` | PR #14 manual-provider discovery |
| `integration/models-dev-catalog-reconciliation` | `b231a4c438ef02361bba00cad0835753e12e3d9b` | PR #29; existing-master legacy-key regression test added; Build #1549 in progress; Governance #108 passed |
| `integration/pr15-pr16-reconciliation` | `0a273ff34d34dbe6302503897941e91afda79f33` | Intermediate PR #15/#16 reconciliation history |
| `main` | `b501f75a924e857982564e590e13c7a4aad9a9cb` | Canonical global memory and governance |
| `research/vps-market-review-2026-12-02` | `2aa58cea70c1bb7067fee3dbc79ac62538835d71` | PR #27 VPS market review |

## Open pull requests and exact relationships — 2026-12-09 (historical)

| PR | Head → base | State | Notes |
|---|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | `integration/free-hosting-architecture` → `foundation/architecture` | Open, ready | Separate free-hosting architecture review |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | `integration/models-dev-catalog-m6` → `integration/consolidated` | Open, Draft | Manual provider discovery workstream |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | `feature/models-dev-catalog-persistence` → `integration/consolidated` | Open, Draft | Catalog persistence and multi-user source |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | `fix/pr15-review-followups` → `feature/models-dev-catalog-persistence` | Open, Draft | **Stacked child of PR #15** |
| [#24](https://github.com/marcosbrandi/AI-Gateway/pull/24) | `governance/post-pr23-memory-snapshot` → `main` | Open, ready | Recorded base `91618b3dbac9bf3c5badc6149a7faed519b1c8a5` is behind live main |
| [#27](https://github.com/marcosbrandi/AI-Gateway/pull/27) | `research/vps-market-review-2026-12-02` → `main` | Open, ready | VPS research update; base matches current main |
| [#29](https://github.com/marcosbrandi/AI-Gateway/pull/29) | `integration/models-dev-catalog-reconciliation` → `integration/consolidated` | Open, Draft | Current reconciliation candidate |
| [#30](https://github.com/marcosbrandi/AI-Gateway/pull/30) | `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation` | Open, Draft | **Stacked child of PR #29**; recorded base SHA is behind the live base branch |
| [#31](https://github.com/marcosbrandi/AI-Gateway/pull/31) | `governance/auth-gateway-integration-memory` → `main` | Open, ready | This documentation-only global memory/rules update |

### Merged pull requests retained as history

- PR #17 (global memory), #18 (branch preflight), #19 (memory/workflow recovery), #20 (consolidated documentation guard), #21 and #22 (global snapshot corrections), and #23 (post-PR22 snapshot) are merged.
- PR #25 (manual Models.dev validation workflow), #26 (comment-command validation workflow), and #28 (PR #16 reconciliation into the integration candidate) are merged.
- Merged branches remain visible in the branch inventory; do not treat them as active work or delete them without explicit authorization.

## Base/head drift and review constraints

- PR #14 and PR #15 recorded base SHA `9e2e799701a646e3f4759c0193a7ae08d179dd6f`, while live `integration/consolidated` is `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`. Recompute merge-base/diff before review or integration; do not assume the original base is current.
- PR #16 recorded base SHA `68ff254f29dfea5e96a3fe877494ed1a2e0946ca`, while live PR #15 head is `1c9864a8555d97b2a3554209488b93a0e1a94b25`. Preserve the stacked relationship and re-evaluate base drift before review.
- PR #30 latest stack-sync merge commit `d824f44db4dd31f8674b864878b4760592f2a2b3` includes PR #29 latest HEAD `b231a4c438ef02361bba00cad0835753e12e3d9b` as its second parent; stack is synchronized.
- PR #24 recorded base SHA `91618b3dbac9bf3c5badc6149a7faed519b1c8a5`, while live `main` is `b501f75a924e857982564e590e13c7a4aad9a9cb`. It is an older global-memory snapshot PR and needs review against the current base before any action.
- PR #13 targets the live `foundation/architecture` HEAD; PR #27 and PR #31 target `main` at its current HEAD.

## Exact-SHA CI evidence and boundaries — 2026-12-09 (historical)

- **PR #29:** Current HEAD `cdc23e6d6cb402cf2078d71aab853cb491c3b224` has Build #1536 in progress and Documentation Governance #102 passed on the exact SHA. The immediately preceding docs checkpoint `20f3dc7b1feb061d6e6edcc389c770fdcf84f2fa` has Build #1533 in progress and Documentation Governance #99 passed. Earlier Build #1528 / Documentation Governance #94 passed on `dba1e039dfefb4ccf19a7cf7b6ede2ec6e4e4fe9`; that evidence is historical for the current HEAD.
- **PR #30:** Current HEAD `d824f44db4dd31f8674b864878b4760592f2a2b3` has Build #1550 queued. Parent `ea4b434` passed Build #1545 (412 tests, 0 failed, 0 skipped; 0 warnings / 0 errors). Earlier Build #1542 and #1526 are historical.
- PR #15 Build evidence passed on its exact branch head `1c9864a8555d97b2a3554209488b93a0e1a94b25`; PR #16 Build and Documentation Governance passed on exact head `143fe31065e351ce076e06682a3ce0030f055b24`.
- PR #14 has a successful Build check on its current head `317d832580209795591f51dfa707877cba38d9a2`.
- PR #13 has prior successful builds on earlier code/documentation SHAs; no exact-current-head run was verified in this query.
- No exact-current-head validation was verified for PRs #24, #27 or #31.
- CI success proves only the checks run on the exact SHA. It does not prove real Google/GitHub OAuth, real upstream provider credentials/inference, production database migrations, GHCR publication, VPS deployment, production HTTPS, backup/restore or rollback.

## Active implementation notes and unresolved boundaries

- PR #29 is the current reconciliation candidate for Models.dev catalog ingestion, multi-user provider access, Dashboard and multi-turn Playground. It has not been merged into `integration/consolidated`.
- PR #30 adds the Auth-Gateway consumer identity foundation: exact issuer/subject mapping, local user resolution/provisioning policy, local Admin authority, explicit account-link-required behavior and additive migrations. It does **not** yet replace the temporary Google/GitHub login path or complete the BFF/OIDC browser/session integration.
- PR #30 pending work includes the AuthGateway.Bff callback/session integration, explicit existing-account linking journey, consumer-safe provider configuration, same-origin BFF routing, isolated durable BFF session persistence/Data Protection keys, OIDC audience/scope/resource-server trust validation, and eventual removal of the legacy login after end-to-end validation.
- The accepted DEV baseline is .NET 11 + Aspire 17 and Docker for application/infrastructure execution. PR #29 status records a compliance gap: PostgreSQL runs as a container, but API and Admin still run as host processes via `AddDotnetProject`; Docker-only application execution and its Compose/AppHost/build/test/migration workflow remain pending.
- Real provider credentials, real OAuth/session flows, production migrations/deployment, GHCR publication, HTTPS, backup/restore and rollback remain deferred to their designated real-validation phase. No production migration, deployment or merge of PR #29/#30 has been performed.

## Technology baseline

- .NET 11 and .NET Aspire 17, per [ADR-001](../decisions/ADR-001-dotnet11-aspire17.md).
- ASP.NET Core Minimal APIs, PostgreSQL/EF Core, Blazor WebAssembly/MudBlazor, Docker/Compose/Nginx, GitHub Actions and PowerShell-oriented Windows workflow.
- Aspire is local orchestration; it is not the production hosting platform.

## Authority and operating rules

- Global repository memory and cross-branch map: live `main/README.md` and `main/docs/governance/`.
- Branch implementation truth: code/configuration on the owning branch at its verified SHA.
- Branch-specific progress and validation: that branch's `docs/project-status.md` and detailed plans.
- Approved global decisions: applicable ADR with explicit repository-owner approval.
- Conversation summaries are discovery aids only, never authoritative evidence.
- Every development branch must maintain its own status and propagate material cross-branch state to global memory through a separate PR to `main`. See [Development Rules](DEVELOPMENT-RULES.md) and [Documentation Sync Contract](DOCUMENTATION-SYNC.md).
- Do not merge, rebase, cherry-pick, retarget, close or delete branches/PRs without explicit authorization. Do not synchronize divergent implementation histories implicitly.
- Always verify exact SHA before claiming CI or implementation status.

## Full live repository snapshot — 2026-12-06

Snapshot refreshed after the 12:21 UTC documentation closeout updates to PRs #29 and #30. Source: all live GitHub branch refs, open PR metadata and Actions runs. Coverage: all 23 branches returned by GitHub and every open PR. This section supersedes earlier branch/PR snapshots in this file.

### All live branches

| Branch | Verified HEAD | Role / relationship |
|---|---|---|
| ci/comment-command-validation | 205bd57a5d107354c3d3b9b880f7bf7d1c89e5bb | Comment-triggered selected-ref validation |
| ci/manual-models-dev-validation | b8056ee41faf3eae1dbb222ee61020346c92b957 | Manual selected-ref validation |
| deployment/free-hosting | d02eec2981d8fe23c5885ae7ab041267456668bd | Earlier hosting workstream |
| feature/auth-gateway-integration | e1eda98706265db038c1eb8cf7b1b529b7b693be | PR #30 head |
| feature/models-dev-catalog-m6 | 5f8f2d28db4ae91da8ffff0d051c34152f16df70 | Additional M6 branch; no open PR observed |
| feature/models-dev-catalog-persistence | 1c9864a8555d97b2a3554209488b93a0e1a94b25 | PR #15 head |
| fix/pr15-review-followups | 143fe31065e351ce076e06682a3ce0030f055b24 | PR #16 head; stacked on PR #15 |
| foundation/architecture | 7fee494ef7e74d1fa0ec9817aed9210e131b5543 | PR #13 base |
| governance/agent-preflight | 79a4c906082143c8ff175b4e3f5b2e09c775f8dd | Merged governance history, PR #18 |
| governance/auth-gateway-integration-memory | Self-updating; query live ref | PR #31; this global-memory branch |
| governance/consolidated-memory-sync | 0fa3580f39fbc28abe4a77afe60ef447173adda7 | Merged governance history, PR #20 |
| governance/finalize-main-snapshot | 0c2220e4e751f2c1924ac7d999dd3ef6b311563a | Merged governance history, PR #22 |
| governance/global-memory | ffbd73fb50b887a1cf1029b7c015c15938f0ee6e | Merged governance history, PR #17 |
| governance/memory-workflow-recovery | 8f8871255e74f0d975775be0128759d1bd11ce22 | Merged governance history, PR #19 |
| governance/post-merge-memory-snapshot | 8f0592d5a9b8e0b446db526978c10de94383c9c7 | Merged governance history, PR #21 |
| governance/post-pr22-memory-snapshot | f701b9a0f0b5023aa46db59a1f0f738ae4e84b2e | Merged governance history, PR #23 |
| governance/post-pr23-memory-snapshot | c4380a10b892c574d11d72e46736f10049ecab75 | PR #24 head; stale base SHA |
| integration/consolidated | dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421 | Consolidated implementation; PR #29 base |
| integration/free-hosting-architecture | 25dc28f344f25215c35e4b247828769c1a828cc7 | PR #13 head |
| integration/models-dev-catalog-m6 | 317d832580209795591f51dfa707877cba38d9a2 | PR #14 head |
| integration/models-dev-catalog-reconciliation | 60ff283ecc4eeadfde1c1101b268fd1e33eee173 | PR #29 head; PR #30 target |
| integration/pr15-pr16-reconciliation | 0a273ff34d34dbe6302503897941e91afda79f33 | Earlier PR #15/#16 reconciliation |
| main | b501f75a924e857982564e590e13c7a4aad9a9cb | Canonical global memory |
| research/vps-market-review-2026-12-02 | 2aa58cea70c1bb7067fee3dbc79ac62538835d71 | PR #27 hosting review |

### All open pull requests

| PR | Head → base | State | Verified detail |
|---|---|---|---|
| #13 | integration/free-hosting-architecture → foundation/architecture | Open, ready | Separate hosting architecture review |
| #14 | integration/models-dev-catalog-m6 → integration/consolidated | Open, Draft | M6 manual discovery work |
| #15 | feature/models-dev-catalog-persistence → integration/consolidated | Open, Draft | Catalog persistence and multi-user work |
| #16 | fix/pr15-review-followups → feature/models-dev-catalog-persistence | Open, Draft | Stacked child of PR #15 |
| #24 | governance/post-pr23-memory-snapshot → main | Open, ready | Recorded base SHA 91618b3dbac9bf3c5badc6149a7faed519b1c8a5 is behind current main b501f75a924e857982564e590e13c7a4aad9a9cb; base-drift review required |
| #27 | research/vps-market-review-2026-12-02 → main | Open, ready | Base matches current main |
| #29 | integration/models-dev-catalog-reconciliation → integration/consolidated | Open, Draft | Head 60ff283ecc4eeadfde1c1101b268fd1e33eee173; base dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421 |
| #30 | feature/auth-gateway-integration → integration/models-dev-catalog-reconciliation | Open, Draft | Head e1eda98706265db038c1eb8cf7b1b529b7b693be; PR metadata reports base SHA 516549730905e9b9f9a73ffd0c81918a765acbc5, behind current PR #29 head; stack reconciliation required |
| #31 | governance/auth-gateway-integration-memory → main | Open, ready | This global-memory PR; its head changes as this update is committed |

### Latest exact-head validation

- PR #29 current head dba1e039...: Build #1528 (run https://github.com/marcosbrandi/AI-Gateway/actions/runs/47647845718) completed successfully on this exact head. Documentation Governance #94 (run https://github.com/marcosbrandi/AI-Gateway/actions/runs/47647845657) also passed on the same SHA. Both current-head checks are green.
- PR #29 previous head 516549730...: Build #1494 (run https://github.com/marcosbrandi/AI-Gateway/actions/runs/47591838179) and Documentation Governance #92 (run https://github.com/marcosbrandi/AI-Gateway/actions/runs/47591838283) passed on that previous SHA. Historical evidence only.
- PR #30 current head e1eda987...: no pull-request workflow run was found for this exact SHA at snapshot time.
- PR #30 previous validated SHA 01ccec60...: Build #1526 (run https://github.com/marcosbrandi/AI-Gateway/actions/runs/47644752811) passed on that previous SHA, including compilation, 412 automated tests (zero failed, zero skipped), research-script validation, production Compose validation and both production image builds. This does not validate current head e1eda987...
- CI evidence must always be tied to the exact SHA tested. A green run on an ancestor is historical evidence, not current-head validation.

### Implementation state and boundaries

PR #29 contains the reconciled Models.dev catalog and multi-user work from PRs #15/#16, plus account-scoped multi-turn Playground, API request validation and catalog bootstrap/snapshot lifecycle hardening. It remains open and Draft; it is not merged into integration/consolidated.

PR #30 adds the Auth-Gateway consumer identity foundation: strict issuer/subject mapping, local-user provisioning, separation of central identity claims from local authorization, additive identity-link migrations and preservation of the legacy Google/GitHub login path. BFF OIDC callback/session integration, explicit existing-account linking, reusable AuthGateway.Bff package integration, browser same-origin BFF boundary, Data Protection/session persistence, resource-server trust validation and real end-to-end OAuth remain pending. It is not merged into PR #29 or the consolidated base.

Development environment: current project status identifies a gap between the Docker-first DEV requirement and the existing Aspire AppHost use of host processes for API/Admin while PostgreSQL runs in a container. Do not describe DEV as fully Docker-only until API, Admin and dependencies are orchestrated as required and validated.

Real-world validation remains separate: real OAuth/browser sessions, upstream provider credentials/inference, applying migrations to a real database, GHCR publication, VPS deployment, HTTPS, backup/restore and rollback have not been proven by these CI builds.

### Required next steps

1. Let PR #29 Build #1528 finish and record its result against exact head dba1e039...
2. Reconcile PR #30's base against the current PR #29 head without changing the stack automatically; inspect diff/merge-base before any rebase or retarget.
3. Run and verify full CI on PR #30's exact current head e1eda987...
4. Synchronize branch-specific project status, README, plans and AGENTS on PR #29 and PR #30 so they do not retain stale SHAs or validation claims.
5. Refresh this global snapshot whenever any active branch or PR changes.


## Live repository refresh — 2026-12-06 12:23 UTC (supersedes earlier snapshots)

This refresh was captured from live GitHub refs after the PR #29 documentation closeout. The repository has **24 live branches** and **9 open pull requests**. Verify refs and checks again before the next operation.

### All live branches

| Branch | HEAD | Role / relationship |
|---|---|---|
| `ci/comment-command-validation` | `205bd57a5d107354c3d3b9b880f7bf7d1c89e5bb` | Merged PR #26 workflow history |
| `ci/manual-models-dev-validation` | `b8056ee41faf3eae1dbb222ee61020346c92b957` | Merged PR #25 workflow history |
| `deployment/free-hosting` | `d02eec2981d8fe23c5885ae7ab041267456668bd` | Earlier hosting workstream |
| `feature/auth-gateway-integration` | `2fee40b8ff88e0e187bd7ad8ab49deeeada8acbf` | PR #30 head; stacked on PR #29 |
| `feature/models-dev-catalog-m6` | `5f8f2d28db4ae91da8ffff0d051c34152f16df70` | Earlier M6 branch |
| `feature/models-dev-catalog-persistence` | `1c9864a8555d97b2a3554209488b93a0e1a94b25` | PR #15 head |
| `fix/pr15-review-followups` | `143fe31065e351ce076e06682a3ce0030f055b24` | PR #16 head; stacked on PR #15 |
| `foundation/architecture` | `7fee494ef7e74d1fa0ec9817aed9210e131b5543` | PR #13 base |
| `governance/agent-preflight` | `79a4c906082143c8ff175b4e3f5b2e09c775f8dd` | Merged governance history |
| `governance/auth-gateway-integration-memory` | Self-updating; query live ref | PR #31; global memory/rules |
| `governance/consolidated-memory-sync` | `0fa3580f39fbc28abe4a77afe60ef447173adda7` | Merged governance history |
| `governance/finalize-main-snapshot` | `0c2220e4e751f2c1924ac7d999dd3ef6b311563a` | Merged governance history |
| `governance/global-memory` | `ffbd73fb50b887a1cf1029b7c015c15938f0ee6e` | Merged governance history |
| `governance/memory-workflow-recovery` | `8f8871255e74f0d975775be0128759d1bd11ce22` | Merged governance history |
| `governance/post-merge-memory-snapshot` | `8f0592d5a9b8e0b446db526978c10de94383c9c7` | Merged snapshot history |
| `governance/post-pr22-memory-snapshot` | `f701b9a0f0b5023aa46db59a1f0f738ae4e84b2e` | Merged snapshot history |
| `governance/post-pr23-memory-snapshot` | `c4380a10b892c574d11d72e46736f10049ecab75` | PR #24; open, base behind main |
| `integration/consolidated` | `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` | Consolidated implementation baseline |
| `integration/free-hosting-architecture` | `25dc28f344f25215c35e4b247828769c1a828cc7` | PR #13 head |
| `integration/models-dev-catalog-m6` | `317d832580209795591f51dfa707877cba38d9a2` | PR #14 head |
| `integration/models-dev-catalog-reconciliation` | `cdc23e6d6cb402cf2078d71aab853cb491c3b224` | PR #29 head |
| `integration/pr15-pr16-reconciliation` | `0a273ff34d34dbe6302503897941e91afda79f33` | Historical reconciliation tree |
| `main` | `b501f75a924e857982564e590e13c7a4aad9a9cb` | Canonical default branch; unchanged |
| `research/vps-market-review-2026-12-02` | `2aa58cea70c1bb7067fee3dbc79ac62538835d71` | PR #27 head |

### All open pull requests

| PR | Head → base | State | Exact note |
|---|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | `integration/free-hosting-architecture` → `foundation/architecture` | Open, ready | Base matches live foundation HEAD |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | `integration/models-dev-catalog-m6` → `integration/consolidated` | Open, Draft | Recorded base behind live consolidated HEAD |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | `feature/models-dev-catalog-persistence` → `integration/consolidated` | Open, Draft | Recorded base behind live consolidated HEAD |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | `fix/pr15-review-followups` → `feature/models-dev-catalog-persistence` | Open, Draft | Stacked child; recorded base behind live PR #15 head |
| [#24](https://github.com/marcosbrandi/AI-Gateway/pull/24) | `governance/post-pr23-memory-snapshot` → `main` | Open, ready | Recorded base `91618b3dbac9bf3c5badc6149a7faed519b1c8a5` behind main |
| [#27](https://github.com/marcosbrandi/AI-Gateway/pull/27) | `research/vps-market-review-2026-12-02` → `main` | Open, ready | Base matches live main |
| [#29](https://github.com/marcosbrandi/AI-Gateway/pull/29) | `integration/models-dev-catalog-reconciliation` → `integration/consolidated` | Open, Draft | HEAD `cdc23e6d6cb402cf2078d71aab853cb491c3b224` |
| [#30](https://github.com/marcosbrandi/AI-Gateway/pull/30) | `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation` | Open, Draft | HEAD `2fee40b8ff88e0e187bd7ad8ab49deeeada8acbf`; mergeability reports `dirty` |
| [#31](https://github.com/marcosbrandi/AI-Gateway/pull/31) | `governance/auth-gateway-integration-memory` → `main` | Open, ready | Global memory and cross-branch sync rules |

### PR #29 / #30 stack analysis

- PR #29 is open, Draft, and mergeable/clean against `integration/consolidated` at `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`.
- PR #29 Build #1536 passed on exact HEAD `cdc23e6d6cb402cf2078d71aab853cb491c3b224`: [run #47648807201](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47648807201). Documentation Governance #102 also passed on that exact SHA: [run #47648807302](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47648807302).
- PR #30's recorded base is `516549730905e9b9f9a73ffd0c81918a765acbc5`, which is the merge base with PR #29's current HEAD. Comparing that old base to PR #29 HEAD shows six commits ahead, and only `README.md` plus `docs/project-status.md` changed in those six commits.
- Comparing PR #29 current HEAD `cdc23e6d6cb402cf2078d71aab853cb491c3b224` to PR #30 HEAD `2fee40b8ff88e0e187bd7ad8ab49deeeada8acbf` reports 43 commits ahead and 6 behind, with merge base still `516549730905e9b9f9a73ffd0c81918a765acbc5`. The compare lists overlapping README/status changes. GitHub currently reports PR #30 `mergeable=false`, `mergeable_state=dirty`; do not assume a clean merge.
- PR #30 has no Build or Documentation Governance workflow run associated with exact HEAD `2fee40b8ff88e0e187bd7ad8ab49deeeada8acbf`. Build #1526 passed only on the earlier SHA `01ccec60b88b600bf558612dc58129faac131ea6` (412 tests, 0 failed, 0 skipped, research scripts, production Compose validation and both production image builds); this is historical evidence, not validation of the current HEAD.
- No merge, rebase, retarget, cherry-pick, force-push or implementation branch rewrite was performed. PR #30's base conflict/overlap requires an explicit integration strategy before proceeding.

### Exact-SHA validation and safety boundaries

- CI is evidence only for the exact SHA reported by the workflow. Prior runs on ancestors are historical.
- PR #29's Build #1536 and Documentation Governance #102 passed on its exact current HEAD at the time of this snapshot.
- PR #30's current HEAD has no verified CI. Real Auth-Gateway OIDC login, browser session lifecycle, durable session persistence, production migration and deployment remain unvalidated.
- The 24-branch inventory and all nine open PRs above supersede prior inventory tables in this file. No branch was deleted or merged, and `main` remains unchanged.


## Latest live repository refresh — 2026-12-06 (supersedes earlier branch/PR snapshots)

All **24 live branches** and all **9 open PRs** were re-queried from GitHub after the PR #29/#30 branch integration. The `main` branch remains unchanged at `b501f75a924e857982564e590e13c7a4aad9a9cb`.

### Live branch HEADs

| Branch | Exact HEAD |
|---|---|
| `ci/comment-command-validation` | `205bd57a5d107354c3d3b9b880f7bf7d1c89e5bb` |
| `ci/manual-models-dev-validation` | `b8056ee41faf3eae1dbb222ee61020346c92b957` |
| `deployment/free-hosting` | `d02eec2981d8fe23c5885ae7ab041267456668bd` |
| `feature/auth-gateway-integration` | `00239fe6aec61088cba01d4b674f685d65baa12e` |
| `feature/models-dev-catalog-m6` | `5f8f2d28db4ae91da8ffff0d051c34152f16df70` |
| `feature/models-dev-catalog-persistence` | `1c9864a8555d97b2a3554209488b93a0e1a94b25` |
| `fix/pr15-review-followups` | `143fe31065e351ce076e06682a3ce0030f055b24` |
| `foundation/architecture` | `7fee494ef7e74d1fa0ec9817aed9210e131b5543` |
| `governance/agent-preflight` | `79a4c906082143c8ff175b4e3f5b2e09c775f8dd` |
| `governance/auth-gateway-integration-memory` | `23707a28bc39208511c2973734dabbccc45f0d7b` |
| `governance/consolidated-memory-sync` | `0fa3580f39fbc28abe4a77afe60ef447173adda7` |
| `governance/finalize-main-snapshot` | `0c2220e4e751f2c1924ac7d999dd3ef6b311563a` |
| `governance/global-memory` | `ffbd73fb50b887a1cf1029b7c015c15938f0ee6e` |
| `governance/memory-workflow-recovery` | `8f8871255e74f0d975775be0128759d1bd11ce22` |
| `governance/post-merge-memory-snapshot` | `8f0592d5a9b8e0b446db526978c10de94383c9c7` |
| `governance/post-pr22-memory-snapshot` | `f701b9a0f0b5023aa46db59a1f0f738ae4e84b2e` |
| `governance/post-pr23-memory-snapshot` | `c4380a10b892c574d11d72e46736f10049ecab75` |
| `integration/consolidated` | `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` |
| `integration/free-hosting-architecture` | `25dc28f344f25215c35e4b247828769c1a828cc7` |
| `integration/models-dev-catalog-m6` | `317d832580209795591f51dfa707877cba38d9a2` |
| `integration/models-dev-catalog-reconciliation` | `cdc23e6d6cb402cf2078d71aab853cb491c3b224` |
| `integration/pr15-pr16-reconciliation` | `0a273ff34d34dbe6302503897941e91afda79f33` |
| `main` | `b501f75a924e857982564e590e13c7a4aad9a9cb` |
| `research/vps-market-review-2026-12-02` | `2aa58cea70c1bb7067fee3dbc79ac62538835d71` |

### All open PRs

| PR | Head → base | State | Exact note |
|---|---|---|---|
| #13 | `integration/free-hosting-architecture → foundation/architecture` | Open, ready | Base matches live foundation HEAD |
| #14 | `integration/models-dev-catalog-m6 → integration/consolidated` | Open, Draft | Recorded base behind live consolidated HEAD |
| #15 | `feature/models-dev-catalog-persistence → integration/consolidated` | Open, Draft | Recorded base behind live consolidated HEAD |
| #16 | `fix/pr15-review-followups → feature/models-dev-catalog-persistence` | Open, Draft | Stacked child; recorded base behind live PR #15 head |
| #24 | `governance/post-pr23-memory-snapshot → main` | Open, ready | Recorded base `91618b3dbac9bf3c5badc6149a7faed519b1c8a5` behind main |
| #27 | `research/vps-market-review-2026-12-02 → main` | Open, ready | Base matches live main |
| #29 | `integration/models-dev-catalog-reconciliation → integration/consolidated` | Open, Draft | HEAD `cdc23e6d6cb402cf2078d71aab853cb491c3b224`; Build #1536 and Documentation Governance #102 passed exact SHA |
| #30 | `feature/auth-gateway-integration → integration/models-dev-catalog-reconciliation` | Open, Draft | HEAD `00239fe6aec61088cba01d4b674f685d65baa12e`; mergeable true; Build #1539 is in progress on prior docs-only SHA `31a4d967d899fd3b90eed4ebe1f1f8a5625b2b9b`; latest HEAD has no exact-SHA run |
| #31 | `governance/auth-gateway-integration-memory → main` | Open, ready | This global-memory PR; self-updating branch |

### PR #29 → PR #30 branch integration

- Authorized branch-to-branch merge completed; no pull request was merged.
- Merge commit: `91580b5d4fbd7f02689d400e7885e4a23a807599`.
- First parent: PR #30 pre-merge HEAD `2fee40b8ff88e0e187bd7ad8ab49deeeada8acbf`.
- Second parent: PR #29 exact HEAD `cdc23e6d6cb402cf2078d71aab853cb491c3b224`.
- Documentation follow-ups on PR #30 reconciled `README.md` and `docs/project-status.md`; current exact branch HEAD is `00239fe6aec61088cba01d4b674f685d65baa12e`.
- PR #30 is open/Draft and GitHub reports `mergeable=true`; compare confirms PR #29 HEAD is an ancestor (46 commits ahead, 0 behind). PR #29 remains open/Draft and unchanged.
- PR #30 Build #1539 ([run #47650145472](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47650145472)) is in progress on docs-only SHA `31a4d967d899fd3b90eed4ebe1f1f8a5625b2b9b`. The latest branch HEAD `00239fe6aec61088cba01d4b674f685d65baa12e` has no exact-head Build or Documentation Governance result yet. PR #29's Build #1536 and Governance #102 are historical evidence for its exact pre-merge HEAD only.
- No production/local database migration, image publication, deployment, PR merge, branch deletion, rebase or force-push was performed. `main` remains unchanged.

## Exact-head validation closeout — 2026-12-09 (latest live refs)

This section supersedes the earlier in-progress checkpoint above. Live GitHub metadata was re-queried after branch documentation updates and stack synchronization.

- **PR #29**: `integration/models-dev-catalog-reconciliation` → `integration/consolidated`; current head `08668e358387b56c3bc98a0b776a0f6f793044e8`; open, Draft, mergeable. Build #1549 passed on its parent code/docs checkpoint `b231a4c438ef02361bba00cad0835753e12e3d9b`: 385 tests passed, 0 failed, 0 skipped; build had 0 warnings / 0 errors; research scripts, production Compose, FreeLLM semantic diff and both production image builds passed. Documentation Governance #108 passed on that same exact SHA. The latest docs-only head `08668e3` has Documentation Governance run [Documentation Governance #112](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311564299) completed successfully; Build run [Build #1554](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311564500) is in progress. Do not attribute Build #1549 to the later docs-only head.
- **PR #30**: `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation`; current head `b5d38091658bc4e79d00a3481c302bd566d1edc0`; base now matches PR #29 head `08668e3`; open, Draft, mergeable. Build #1550 passed on the immediately preceding stack-sync head `d824f44db4dd31f8674b864878b4760592f2a2b3`: 412 tests passed, 0 failed, 0 skipped; build had 0 warnings / 0 errors; research scripts, production Compose, FreeLLM semantic diff and both production image builds passed. The current head `b5d3809` is a documentation/merge-only synchronization with PR #29; no exact-head workflow result is yet available for it.
- **PR #29 → PR #30 stack**: PR #30 contains PR #29's latest docs checkpoint as its second parent via merge commit `b5d38091658bc4e79d00a3481c302bd566d1edc0`. First parent is PR #30 pre-sync head `ed9f6213f96938a18dd511284c9113094c939c1c`; second parent is PR #29 head `08668e358387b56c3bc98a0b776a0f6f793044e8`. The merge is branch-to-branch only; neither PR was merged. No rebase, force-push or retarget was performed.
- **PR #31** remains open and ready for review, targeting `main`; this update advances only its own documentation branch.
- PRs #29 and #30 remain Draft. No production migration, GHCR publication or deployment was performed.

Exact-SHA rule: Build #1549 validates only `b231a4c`; Build #1550 validates only `d824f44`; Governance #108 validates only `b231a4c`. For the latest docs/merge heads, use the separate run statuses above.

## Latest live refs after documentation reconciliation — 2026-12-09

This is the newest cross-branch checkpoint and supersedes the immediately preceding 13:23 UTC closeout above.

- **PR #29**: `integration/models-dev-catalog-reconciliation` → `integration/consolidated`; HEAD `48767c9b5de1d29ace522f74e3e935e1191cf8d5`; open, Draft, mergeable. The exact prior validation checkpoint `b231a4c438ef02361bba00cad0835753e12e3d9b` passed [Build #1549](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308195036) (385 tests; 0 failed/skipped; 0 warnings/errors; research scripts, production Compose, FreeLLM semantic diff and both production images passed) and Documentation Governance #108. On current docs-only HEAD `48767c9`, [Documentation Governance #115](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311893399) passed; [Build #1558](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311893406) is in progress. Build #1549 does not validate the later documentation-only SHA.
- **PR #30**: `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation`; HEAD `ea8f4ecaeb601d8d2b447c05eadd44dc5a093984`; base matches PR #29 HEAD `48767c9`; open, Draft. GitHub compare confirms the PR #29 head is the merge base and PR #30 is 60 commits ahead, 0 behind; GitHub reports mergeable. [Build #1559](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311943892) is in progress on this exact head. Earlier Build #1550 passed on `d824f44` and Build #1555 was on the previous docs/merge head; neither substitutes for #1559.
- **Latest stack synchronization**: merge commit `ea8f4ecaeb601d8d2b447c05eadd44dc5a093984`; first parent PR #30 pre-sync head `b7dcb9529bb0c8d73b0d5916f07e60b32cdbb9d1`, second parent PR #29 current head `48767c9b5de1d29ace522f74e3e935e1191cf8d5`. PR #30 base is aligned with PR #29. This was a branch-to-branch merge only; no PR was merged, no rebase or force-push was performed.
- **PR #31** remains open and ready for review, targeting unchanged `main`. This state update is documentation-only.
- PRs #29 and #30 remain Draft. No local/production migration, GHCR publication or deployment was performed.

The current exact-head Build runs #1558 and #1559 must complete before the documentation closeout is considered validated. Keep credential-dependent OAuth, production database migration, publication and deployment in their separately authorized validation phases.

## Final validation and synchronized stack — 2026-12-09 (latest checkpoint)

This is the authoritative latest snapshot; older status blocks above are retained as historical checkpoints.

- **PR #29** — branch `integration/models-dev-catalog-reconciliation`, base `integration/consolidated`; HEAD `23c3457c2c62654fb0fb78222915ef034133a8dc`; open, Draft, mergeable. The preceding exact code/documentation checkpoint `48767c9b5de1d29ace522f74e3e935e1191cf8d5` passed [Build #1558](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311893406): 385/385 tests, 0 failed, 0 skipped, 0 warnings, 0 errors; FreeLLM semantic diff, research scripts, production Compose and both production image builds passed. [Documentation Governance #115](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311893399) passed on that same checkpoint. The new final documentation-only HEAD `23c3457` has Build #1563 in progress and Documentation Governance #119 passed.
- **PR #30** — branch `feature/auth-gateway-integration`, base `integration/models-dev-catalog-reconciliation`; HEAD `fc1444fbb77a33dd7c5867d4b9a30c6350fb9fd6`; open, Draft, mergeable. The preceding exact stack-sync checkpoint `ea8f4ecaeb601d8d2b447c05eadd44dc5a093984` passed [Build #1559](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311943892): 412/412 tests, 0 failed, 0 skipped, 0 warnings, 0 errors; FreeLLM semantic diff, research scripts, production Compose and both production image builds passed. Current docs/merge-only HEAD `fc1444f` has [Build #1564](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48313333332) in progress.
- **Stack relationship**: PR #30's HEAD `fc1444f` is a two-parent synchronization commit: first parent `3b65fdb2099034f10a31ee53926dc81dd2d8c45f` (PR #30's previous tip), second parent `23c3457c2c62654fb0fb78222915ef034133a8dc` (latest PR #29 tip). PR #30 base is the latest PR #29 branch head. Branch comparison previously confirmed PR #29 is the merge base and PR #30 is ahead, not behind. This does not merge either PR.
- **PR #31** remains open, non-Draft and mergeable, targeting `main`; this update changes only its governance documentation.
- PRs #29 and #30 remain Draft. No PR merge, rebase, force-push, production/local database migration, GHCR publication or deployment occurred.

Exact-SHA discipline: #1558 validates `48767c9`, not the newer docs-only PR #29 HEAD; #1559 validates `ea8f4ec`, not the newer PR #30 HEAD. #1563 and #1564 are the required current-head builds and must finish successfully before the closeout is fully complete.


## Exact-head CI closeout — 2026-12-09 (latest)

This checkpoint supersedes the immediately preceding in-progress validation note. Both implementation PR builds completed successfully after the documentation-only updates and stack synchronization.

- **PR #29** — `integration/models-dev-catalog-reconciliation` → `integration/consolidated`; HEAD `23c3457c2c62654fb0fb78222915ef034133a8dc`; open, Draft, mergeable. [Build #1563](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48313295645) completed successfully. Results: build succeeded with 0 warnings and 0 errors; 385 tests passed, 0 failed, 0 skipped; FreeLLM semantic diff passed; research-script validation passed; production Docker Compose configuration validation passed; API and Admin web production image builds passed. GitHub Actions executed the PR validation against its generated merge ref `a56fbadbff8babb49e12f3e7a5de6a0dd97055c8`, incorporating this exact PR head.
- **PR #30** — `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation`; HEAD `fc1444fbb77a33dd7c5867d4b9a30c6350fb9fd6`; open, Draft, mergeable. [Build #1564](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48313333332) completed successfully. Results: build succeeded with 0 warnings and 0 errors; 412 tests passed, 0 failed, 0 skipped; FreeLLM semantic diff passed; research-script validation passed; production Docker Compose configuration validation passed; API and Admin web production image builds passed. GitHub Actions executed the PR validation against its generated merge ref `3f222c753b0cd3f2cbfa9503bf04bc49f5c768f1`, incorporating this exact PR head and its current base.
- **Stack relationship** — PR #30 HEAD `fc1444f` preserves PR #30's previous tip `3b65fdb2099034f10a31ee53926dc81dd2d8c45f` as first parent and PR #29 HEAD `23c3457c2c62654fb0fb78222915ef034133a8dc` as second parent. PR #30 remains stacked on PR #29; neither PR has been merged.
- **PR #31** — this global-memory PR remains open, non-Draft and mergeable, targeting `main`. This commit updates only global governance documentation.
- PRs #29 and #30 remain open and Draft. No PR merge, rebase, force-push, database migration, GHCR publication or deployment occurred. Real OAuth/provider credentials and end-to-end Auth-Gateway BFF session validation remain unclaimed and deferred.

Exact-SHA discipline: Build #1563 validates the PR #29 head in the generated merge context, and Build #1564 validates the PR #30 head in its generated merge context. Earlier Build #1558 and #1559 results apply only to their respective parent checkpoints and are historical.
