## Live repository snapshot — 2027-01-02 (AWS hosting assessments)

**Live refs verified:** `master` at `f6b52e8cf88e7c7e6ed9da255ac31e05a7f26f38`; `integration/consolidated` at `02ea4b0c0676c3053e89df116177a0fd1b3981d9`. This snapshot records the hosting-documentation workstream only; older snapshots below are retained as historical records.

### Hosting decision documentation

| PR | State | Branch relationship / exact head | Validation and handling |
|---|---|---|---|
| [#131](https://github.com/marcosbrandi/AI-Gateway/pull/131) | Merged | `docs/aws-amplify-gen3-assessment` → `master`; head `c52de6955008634e4c166dd0f4ae00d78695a549`; merge commit `f6b52e8cf88e7c7e6ed9da255ac31e05a7f26f38` | Adds AWS Amplify Gen 3 and AWS Lightsail assessments to `docs/decisions/vps-hosting-comparison-2026-10-01.md`. Exact-head checks passed: Global Governance, Analyze (actions), Analyze (csharp), and CodeQL. Post-merge Global Governance push run #162 (53231002704) passed on the merge SHA. |
| [#113](https://github.com/marcosbrandi/AI-Gateway/pull/113) | Open, unmerged; mergeable | `docs/vps-additional-candidates-20261225` → `master`; reconciled head `16a603e8ba1812348f66119eb70057de20b8bc92`; base `f6b52e8cf88e7c7e6ed9da255ac31e05a7f26f38` | Reconciled against the post-#131 document. PR diff is limited to the 34-line SSD Nodes and SmarterASP.NET section. Exact-head Global Governance, Analyze (actions), Analyze (csharp), and CodeQL all passed. No merge performed. |

PR #131 preserves the provisional hosting positions: Oracle Always Free for development/homologation and Contabo as provisional production preference. Lightsail is documented as a credible alternative, not selected. Neither AWS assessment authorizes account creation, provisioning, purchase or migration.

### Post-merge branch cleanup

The post-merge Global Governance validation succeeded, but the triggered `Cleanup merged source branches` run #53231021454 failed before candidate evaluation. Its log shows a 404 from the malformed Actions API route `/actions/workflows//runs`: the local script called the workflow-scoped `listWorkflowRuns` method without a workflow ID.

Two existing cleanup proposals address this workstream and remain unmerged:

| PR | State | Branch relationship / exact head | Scope and validation |
|---|---|---|---|
| [#128](https://github.com/marcosbrandi/AI-Gateway/pull/128) | Open, unmerged | `fix/cleanup-list-workflow-runs-for-repo` → `master`; head `9191195a2e20233406b5b2ed5bcf6961f4e277f2`; recorded base `81d1d78f8865c2986f605cca1e032d1936a7ac49` | Replaces the incorrect API method with `listWorkflowRunsForRepo`. Exact-head Global Governance, Analyze (actions), Analyze (csharp), and CodeQL passed. |
| [#129](https://github.com/marcosbrandi/AI-Gateway/pull/129) | Open, unmerged; stacked on #128 | `fix/cleanup-suspend-automatic-triggers` → #128 branch; head `9d9302c7c3a344aefe5764edf760100941e5b82a`; base `9191195a2e20233406b5b2ed5bcf6961f4e277f2` | Temporarily comments out `workflow_run` and `schedule`, leaving manual dispatch, and adds ancestry/pre-deletion checks plus a dry-run inventory path. Exact-head checks passed. No cleanup simulation or deletion has been run for this proposal. |

AI-Gateway's adopted shared-governance baseline is Repo-Governance v1.5.0 at `40defd73fb4fbb11e5aa0f53969fd5989dab745b`; its pinned [Branch Lifecycle](https://github.com/marcosbrandi/Repo-Governance/blob/40defd73fb4fbb11e5aa0f53969fd5989dab745b/docs/governance/BRANCH-LIFECYCLE.md) recommends cleanup after successful exact-SHA post-merge validation and requires repository-local authorization. Newer changes on Repo-Governance `master` are not silently treated as adopted requirements.

The PR #131 source ref is absent; repository setting `delete_branch_on_merge=true` confirms GitHub's automatic-on-merge setting removed it, not the failed cleanup workflow. No manual branch deletion was performed. PRs #128 and #129 remain proposals; neither was merged, rebased, retargeted or closed.

### Documentation propagation boundary

The current README remains untouched because open PRs #96 and #103 already modify it; preserve those proposals and reconcile README navigation after their overlap is reviewed or explicitly superseded.

No runtime code, infrastructure, repository ruleset or production hosting decision was changed by this workstream.

---

## Live repository snapshot — 2026-12-25 (after PR #121 integration)

**Live refs verified:** `master` at `d64f46f133c2d6376796b5a3f89f8bf38f2512d1`; `integration/consolidated` at `02ea4b0c0676c3053e89df116177a0fd1b3981d9`.

### Completed SSE-only adoption and validation

| PR | State | Branch relationship | Exact validation |
|---|---|---|---|
| [#115](https://github.com/marcosbrandi/AI-Gateway/pull/115) | Merged | Governance adoption → `master`; merge commit `0404f632edd87c3ed426d761f22907a743732198` | Integrates AI-Gateway ADR-003 and the local decision index. |
| [#114](https://github.com/marcosbrandi/AI-Gateway/pull/114) | Closed, unmerged | `docs/adopt-sse-only-live-updates-2026-12-25` → `integration/consolidated`; head `06ec401a29d19dc03839425731e8169e6a04ef7f` | Superseded by PR #118; no merge. |
| [#118](https://github.com/marcosbrandi/AI-Gateway/pull/118) | Merged | `docs/adopt-sse-only-live-updates-rebased-2026-12-25` → `integration/consolidated`; merge commit `9a8f482f30166364ccdadc7a79868d30a93f8014` | Exact head passed Build #51860278483 and Documentation Governance #51860278509. Post-merge Build #51861269944 and Documentation Governance #51861270082 both passed. |
| [#119](https://github.com/marcosbrandi/AI-Gateway/pull/119) | Merged | `docs/reconcile-sse-merge-status-2026-12-25` → `integration/consolidated`; merge commit `670c341eb4465a9d7e00964295a952c078d28eb4` | Exact head `9d20b6435e0438cdbe10c4035ac84ba079ab4204` passed Build #51861415711 and Documentation Governance #51861415733. Post-merge Build #51862011083 and Documentation Governance #51862011049 both passed on the merge commit. |
| [#121](https://github.com/marcosbrandi/AI-Gateway/pull/121) | Merged | `docs/record-pr119-post-merge-validation-2026-12-25` → `integration/consolidated`; merge commit `02ea4b0c0676c3053e89df116177a0fd1b3981d9` | Exact head `af724ff09cfc6914f64cac4e5846f7b937c33e3a` passed Build #51862787471 and Documentation Governance #51862787475. Post-merge Build #51865980413 and Documentation Governance #51865980443 both passed on the merge commit. |

The owner-approved ecosystem decision remains sourced in Rockpedia ADR-006. AI-Gateway ADR-003 records the local adoption; HTTP remains authoritative for commands and reads; SignalR is rejected. The existing Playground token stream already uses SSE. PRs #118, #119 and #121 are documentation-only and do not add runtime endpoints or imply production readiness.

### Other active and deferred work — preserved

| PR | State | Branch relationship / head | Handling |
|---|---|---|---|
| #90 | Open | `docs/record-pr88-validation-in-project-status-2026-12-17` → `integration/consolidated`; head `17b2e4dbee565a1b61c2c44c8ea9dfa27be2e704`; recorded base `710d2d2ed60320cc00cc3b0974ba1252c0e67c12` | Existing branch relationship preserved; not retargeted or rebased. |
| #95 | Open | `docs/roadmap-2026-12-19` → `integration/consolidated`; head `13740fb3719d72e9b71f8d655d2c739420de3874`; recorded base `710d2d2ed60320cc00cc3b0974ba1252c0e67c12` | Existing roadmap proposal preserved; not retargeted or rebased. |
| #97 | Open | Dependabot branch → `integration/consolidated`; head `3b6776377ac4e8aa30676a1e8d6e71d4cd343fda`; recorded base `710d2d2ed60320cc00cc3b0974ba1252c0e67c12` | Dependency PR preserved unchanged. |
| #48 | Open Draft | `feature/github-workflow-mcp-2026-12-12` → `integration/consolidated`; head `cc7f3d4dc8075955148ad8c302b5a96ac9b99fc3`; recorded base `ab3a55e019b727b59159267cefe3ef7cecbeff5b` | Optional, stale/diverged; leave untouched. |
| #82 | Open, owner-deferred | Governance scheduler branch → `master`; head `a2c92bd6b5744b0c7450c63f118ee0b268f67e6a`; recorded base `5901bdb3347490bfda221725ba42c57e55082a52` | Do not merge or dispatch unless the owner explicitly resumes this scope. |
| #103 | Open | `governance/project-memory-separation-2026-12-22` → `master`; head `473b69786fcc3c4a4563578ff8df6505625cf045`; recorded base `5006bfedc4d74b3b6393db5f1af10496b50462be` | Existing governance proposal preserved; it overlaps global README and CURRENT-STATE. |
| #96 | Open | `docs/readme-roadmap-summary-2026-12-19` → `master`; head `d6045a911029f6371c456168784bbaffc0784401`; recorded base `3de2ad5bb0447e30c2088b2df0d07a94880cd03f` | Existing README proposal preserved; no retarget/rebase/merge. |
| #113 | Open | Independent documentation branch → `master`; head `be4012b597135cb8ebbae8b0ce76b7909b2c7634` | Separate workstream; unchanged by this reconciliation. |
| [#122](https://github.com/marcosbrandi/AI-Gateway/pull/122) | Open | `governance/reconcile-pr119-global-state-2026-12-25` → `master`; current head is being updated by this reconciliation | This PR carries the global CURRENT-STATE snapshot; rerun Global Governance on the resulting exact head before considering merge. |

PR #117 merged the YamlDotNet security fix into `integration/consolidated` at `52903abd26eff215ec2aa013ce574083cece7b15`; the transitive dependency is pinned to patched version `18.1.2`.

### Documentation propagation boundary

The global README still contains an earlier PR #118 pending-validation sentence. Its reconciliation is intentionally deferred because open PRs #103 and #96 both modify that README; do not silently synchronize or rewrite either branch. The live branch/PR/SHA and exact validation facts are recorded here. Reconcile the README after those overlapping proposals are reviewed or explicitly superseded.

PR #121 targets `integration/consolidated`. The current `cleanup-merged-branches.yml` automation is triggered only by successful Global Governance push validation on `master`; it does not cover PRs merged into `integration/consolidated`. The PR #121 source branch is therefore retained; do not delete it manually. Any future cleanup support for this target must follow the adopted Branch Lifecycle conditions.

All other listed PR head/base relationships and owner decisions remain preserved.
---

## Live repository snapshot — 2026-12-17 (after PR #87 and PR #88)

**Live refs verified:** `master` at `761051b8fcb6d63163697da96e8b23b6097330c0`; `integration/consolidated` at `710d2d2ed60320cc00cc3b0974ba1252c0e67c12`.

### Completed PRs

| PR | Result | Exact-head and post-merge validation |
|---|---|---|
| #87 — refresh global memory after PR #85 and #86 | Merged to `master` at `761051b8fcb6d63163697da96e8b23b6097330c0`. | Required Global Governance validation passed on exact PR head; post-merge master push governance and analysis workflows succeeded. |
| #88 — refresh implementation status after PR #86 | Documentation-only squash-merged into `integration/consolidated` at `710d2d2ed60320cc00cc3b0974ba1252c0e67c12`. | Exact PR head `43c046f14300a52955c11ffcf33c1f23a710bbe1`: Build run [50139139889](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50139139889) and Documentation Governance run [50139139901](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50139139901) passed. Post-merge Build [50168308225](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50168308225) and Documentation Governance [50168308232](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50168308232) also passed on the squash commit. |

PR #85 and #86 validation remains recorded in the preceding snapshot. PR #88 changes implementation documentation only; it does not alter runtime behavior or provider integration.

### Current deferred boundaries

PR #82 remains open, non-Draft and owner-deferred; do not merge or dispatch the FreeLLM scheduler unless the owner explicitly resumes that scope. PR #48 remains open Draft, optional, stale/diverged and untouched. The FreeLLM worker remains dormant; `models.dev` remains the authoritative catalog. Credentialed provider validation, real inference, Auth-Gateway OIDC/BFF browser/session cutover, production migration/deployment, GHCR, HTTPS/DNS, backup/restore and rollback remain deferred. Provider-independent implementation and deterministic tests may continue.

---

# AI-Gateway — Global Repository State

## Live repository snapshot — 2026-12-17 (after PR #85 and PR #86)

**Live refs verified:** `master` was at `9ddc736788cfaa1e3a721e436a658f1beea1da40` when this governance branch was created; `integration/consolidated` is at `59c01b335e0e8e2a6fe43c67a0772c3f8c9ecf3d`.

### Completed implementation-branch PRs

| PR | Result | Exact-head and post-merge validation |
|---|---|---|
| #85 — account-scoped operational provider offers | Squash-merged into `integration/consolidated` at `1daa93df214351ea7c6801d243378305e754b22e`. | Exact PR head `74126ff26f350bbacb84ecf530f2585a73921419`: Build and Documentation Governance passed. Post-merge Build and Documentation Governance both passed on the squash commit. |
| #86 — record operational offers integration | Documentation-only squash-merged into `integration/consolidated` at `59c01b335e0e8e2a6fe43c67a0772c3f8c9ecf3d`. | Exact PR head `0520ef7d9228ffbaa3d07524a86ff430220f37cd`: Build and Documentation Governance passed. Post-merge Documentation Governance passed; post-merge Build run [50137473868](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50137473868) was in progress when this snapshot was prepared. |

PR #85 adds the authenticated, read-only account-scoped `GET /account/offers` endpoint and the Blazor/MudBlazor Operational offers page. It reads persisted offers and only the signed-in user's settings/credential status; it does not trigger discovery or upstream requests, never returns credential material, and treats unknown prices as unknown rather than free. “Setup ready” is not a guarantee of runtime routing eligibility.

### Current open PR inventory and owner decisions

| PR | State | Branch / relationship | Decision |
|---|---|---|---|
| #82 — default-branch FreeLLM discovery scheduler | Open, non-Draft, deferred by owner | `governance/add-freellm-default-scheduler-2026-12-17` → `master`; based on the earlier master line and now stale. | Do not merge or dispatch unless the owner explicitly resumes FreeLLM automation. |
| #48 — optional GitHub Actions MCP controller | Open Draft, optional, stale/diverged | `feature/github-workflow-mcp-2026-12-12` → `integration/consolidated`. | Leave untouched; do not synchronize, retarget, activate, merge or close without explicit authorization. |

The FreeLLM reusable worker remains dormant and no recurring scan is operational. `models.dev` remains the primary authoritative model/provider catalog. Credentialed provider validation, real inference, Auth-Gateway OIDC/BFF browser/session cutover, production migration/deployment, GHCR publication, HTTPS/DNS, backup/restore and rollback remain deferred. Provider-independent work does not need to wait for those external validations.

Repository rulesets were re-read: `integration/consolidated protection` requires a PR plus `build` and `documentation-contract`; `master protection` requires a PR plus `Validate global memory and governance`. No bypass or ruleset change was used.

---

## Live repository snapshot — 2026-12-17 (after PR #80, #81, #82 and #83)

**Live refs verified:** default branch `master` at `5901bdb3347490bfda221725ba42c57e55082a52`; implementation branch `integration/consolidated` at `895f8043fe39ad054ab1faddc0268b63644ad24b`. The last implementation-validated commit is `1f78dadb917cabe8eff897ec95d71cbc1cc6fcd4`; PR #83 is documentation-only.

### Current open PR inventory

| PR | State | Branch / relationship | Exact-head validation / decision |
|---|---|---|---|
| #82 — default-branch FreeLLM discovery scheduler | Open, non-Draft, **deferred by owner** | `governance/add-freellm-default-scheduler-2026-12-17` → `master`; head `a2c92bd6b5744b0c7450c63f118ee0b268f67e6a`; base `5901bdb3347490bfda221725ba42c57e55082a52` | Proposes weekly/manual dispatcher that would activate FreeLLM scanning. Owner explicitly deferred it; do not merge or dispatch unless scope is resumed. |
| #48 — optional GitHub Actions MCP controller | Open, Draft, optional; untouched | `feature/github-workflow-mcp-2026-12-12` → `integration/consolidated`; head `cc7f3d4dc8075955148ad8c302b5a96ac9b99fc3`; recorded base `ab3a55e019b727b59159267cefe3ef7cecbeff5b` | Build and `documentation-contract` passed on exact head. Stale/diverged; do not synchronize, retarget, activate, merge or close without explicit authorization. |

### Completed PRs and current FreeLLM boundary

- **PR #80** merged into `integration/consolidated` at `1f78dadb917cabe8eff897ec95d71cbc1cc6fcd4` from exact head `405bbee3b9b7c821f64749308a9e123656e4c168`. Exact merge-commit checks `build`, `documentation-contract` and `validate` passed. It converts the scanner to a reusable `workflow_call` worker and removes direct pushes to the protected implementation branch.
- **PR #81** merged into `master` at `5901bdb3347490bfda221725ba42c57e55082a52`; exact PR head `265663fdf9a432d5901a32e9372cb6046b3a52c1` passed Global Governance, CodeQL, Analyze (actions) and Analyze (csharp).
- **PR #83** merged into `integration/consolidated` at `895f8043fe39ad054ab1faddc0268b63644ad24b`; exact PR head `753ad13f66a7009a365e859ae285a12416f65096` passed `build` and `documentation-contract`. It documents the deferral and current dormant state.
- The owner confirmed that `models.dev` remains the primary and authoritative AI-Gateway model/provider catalog source.
- FreeLLM.sh is an optional complementary research source for a future phase. Issue #2 records a deferred cadence; no recurring scan is scheduled or operational.
- The FreeLLM worker is integrated but dormant: `.github/workflows/freellm-scan.yml` exposes `workflow_call` only. PR #82 proposes the default-branch dispatcher, but it remains open and deferred; no scheduled dispatcher is active on `master`.
- Do not merge PR #82 or manually dispatch the worker unless the owner explicitly resumes this scope. No provider configuration, credentials, seed data, model eligibility or `AUTO` routing behavior may be changed by this deferred research work.

### Repository protections

The active rulesets were re-read:
- `master protection`: PR required; required check `Validate global memory and governance`; deletion and non-fast-forward updates blocked; no bypass actor.
- `integration/consolidated protection`: PR required; required checks `build` and `documentation-contract`; deletion and non-fast-forward updates blocked; no bypass actor.

No provider operation, scheduler activation, production migration, deployment or ruleset change was performed in this reconciliation.

---


## Live repository snapshot — 2026-12-17 (after PR #80 and owner scope clarification)

**Live refs verified:** default branch `master` at `5422f8ce4363691b67430a06e7617c48198445b6`; implementation branch `integration/consolidated` at `ba18374886a92743c6c58e03572118a29007dd37`.

### Current open PR inventory

| PR | State | Branch / relationship | Exact-head validation / decision |
|---|---|---|---|
| #80 — prepare reusable FreeLLM scan worker | Open, non-Draft, **deferred by owner** | `workflow/freellm-scan-protected-pr-2026-12-17` → `integration/consolidated`; head `405bbee3b9b7c821f64749308a9e123656e4c168`; base `ba18374886a92743c6c58e03572118a29007dd37` | Build, `documentation-contract` and `validate` passed on the exact head. Do not merge, extend, schedule or activate unless the owner explicitly resumes FreeLLM work. |
| #48 — optional GitHub Actions MCP controller | Open, Draft, optional; untouched | `feature/github-workflow-mcp-2026-12-12` → `integration/consolidated`; head `cc7f3d4dc8075955148ad8c302b5a96ac9b99fc3`; recorded base `ab3a55e019b727b59159267cefe3ef7cecbeff5b` | Build and `documentation-contract` passed on its exact head. Stale/diverged; do not synchronize, retarget, activate, merge or close without explicit authorization. |

### FreeLLM scope decision

- The owner confirmed that `models.dev` remains the primary and authoritative model/provider catalog source for AI-Gateway.
- FreeLLM.sh is only an optional complementary research source for a future phase; recurring scans and automation are deferred.
- Issue #2 was updated with this scope and safety boundary. PR #80 received an explicit deferral comment and remains open without being merged or closed.
- Any future FreeLLM work must remain research-only. It cannot modify provider configuration, credentials, seed data, model eligibility or `AUTO` routing automatically.
- The PR #80 checks passing do not override the owner's deferral decision and do not make the worker or weekly automation operational.

### Repository protections

The active rulesets were re-read:
- `master protection`: PR required; required check `Validate global memory and governance`; deletion and non-fast-forward updates blocked; no bypass actor.
- `integration/consolidated protection`: PR required; required checks `build` and `documentation-contract`; deletion and non-fast-forward updates blocked; no bypass actor.

No merge, branch deletion, ruleset change, provider operation or deployment was performed in this reconciliation.

---

**Snapshot date:** 2026-12-16 (live GitHub reconciliation)  
**Source:** live GitHub branch refs, pull-request metadata, exact-head check runs and repository rulesets queried on this date.  
**Purpose:** navigation and governance snapshot only; revalidate live refs before every task.  
**Authority:** implementation is proven by code/configuration on the owning branch at a verified SHA. This file does not make unmerged PR work part of its base branch.

## Live repository snapshot — 2026-12-17 (after PR #76 and PR #77)

**Live refs verified:** default branch `master` at `f09094f6b15b5f97ae189ea5aeca47c6542cf394`; consolidated implementation branch `integration/consolidated` at `d9954244c990f0e22ff661b76b477ff44e316628`.

### Pull requests completed in this reconciliation

| PR | Result | Exact validation evidence |
|---|---|---|
| #76 — record PR #75 merge in global memory | Merged to `master` at `f09094f6b15b5f97ae189ea5aeca47c6542cf394` | Exact pre-merge head `9cf9aeceadb2f524d2f5531287fd53bb9d3cf882`; CodeQL, Validate global memory and governance, Analyze (actions), and Analyze (csharp) passed. |
| #77 — reconcile consolidated implementation documentation | Merged to `integration/consolidated` at `d9954244c990f0e22ff661b76b477ff44e316628` | Exact pre-merge head `bf70b916f35f65aa002f27743385712540d29642`; required `build` and `documentation-contract` both completed successfully. Build included restore, build, tests, research-script validation, production Compose validation, API/Admin image builds and Docker-backed Aspire AppHost smoke test. |

### Current PR inventory

| PR | State | Branch / relationship |
|---|---|---|
| #48 — optional GitHub Actions MCP controller | Open, Draft, optional; untouched | `feature/github-workflow-mcp-2026-12-12` → `integration/consolidated`; stale/diverged from current implementation branch. No synchronization, retargeting, activation, merge or closure performed. |

PR #77 changes implementation-branch documentation and its documentation-contract validator only; it does not change runtime code, provider configuration, deployment workflows, branch protections or PR #48.

### Current implementation and validation boundary

The implementation branch's current documentation reconciliation is at `d9954244c990f0e22ff661b76b477ff44e316628`. Consult that branch's `README.md`, `AGENTS.md`, `docs/project-status.md`, architecture and plans for implementation detail.

Credentialed upstream-provider validation, real OAuth/Auth-Gateway OIDC/BFF callback and browser-session cutover, production migrations/deployment, GHCR publication, HTTPS/DNS, backup/restore and rollback remain deferred. These external validations do not block independent structural, documentation, governance, CI or other provider-independent work.

### Ruleset boundary

The last directly verified ruleset requirements remain: `master protection` requires `Validate global memory and governance`; `integration/consolidated protection` requires `build` and `documentation-contract`. No bypass was used. Re-query rulesets before any future protected action.

---

## Live repository snapshot — 2026-12-16 (supersedes older snapshots below)

**Live refs verified:** default branch `master` at `c13f71a53a706901b376ed71b3fa4d3b7cd9c487`; consolidated implementation branch `integration/consolidated` at `aa575d317ac153b2d1a956cd812759ce5ec1c15f`.

### Current pull-request state

| PR | State | Branch / result |
|---|---|---|
| #68 — global repository-memory refresh | Merged 2026-12-16 | `governance/refresh-memory-2026-12-14` → `master`; squash merge commit `f7141bb413d76e511125fc0b69b535d64e99649f` |
| #69 — live global repository-state reconciliation | Merged 2026-12-16 | `governance/reconcile-global-memory-2026-12-16` → `master`; squash merge commit `59e58f73635625813ddf9f8ebd51c0d439c0030f`; all four exact-head checks passed |
| #71 — global-memory follow-up after PR #69/#70 | Merged 2026-12-16 | `governance/record-pr70-and-pr69-2026-12-16` → `master`; squash merge commit `b16f58e72138485e0e491fb1d8200aeb031dcf1b`; CodeQL, Validate global memory and governance, Analyze (actions) and Analyze (csharp) passed on its exact pre-merge head |
| #73 — global-memory follow-up after PR #71/#72 | Merged 2026-12-16 | `governance/record-pr71-merge-pr72-2026-12-16` → `master`; squash merge commit `5eb8cdb080badd6b5cd8a19de93587412edbad6e`; all four exact-head checks passed on `58cb929b96469ec5e4767816a4a30da0849fce98`: CodeQL, Validate global memory and governance, Analyze (actions) and Analyze (csharp). |
| #72 — Build workflow path correction for documentation-only changes | Merged 2026-12-16 | `ci/include-docs-in-build-validation-2026-12-16` → `integration/consolidated`; squash merge commit `61f52e6c0c9991b60bc497ab3096e4f76509e665`. Build and documentation-contract both passed on exact head `905f380f7e80b338e6eb7afc499604a5d3603bbf`. |
| #67 — consolidated implementation documentation reconciliation | Merged 2026-12-16 | `docs/consolidated-status-2026-12-14` → `integration/consolidated`; squash merge commit `31ac35f7505c7448958975a70cad0667fd0a1015`. Both required checks (`build`, `documentation-contract`) passed on exact head `b9338281f9bc4f40d41873ee3e06feeee0bc3a0b`. |
| #70 — align branch agent instructions with master governance | Merged 2026-12-16 | `docs/fix-agent-governance-master-2026-12-16` → `integration/consolidated`; squash merge commit `aa575d317ac153b2d1a956cd812759ce5ec1c15f`. Both required checks (`build`, `documentation-contract`) passed on exact head `6be6cc2af7d0959ed82691ec74d33b992deb4ce3`. |
| #74 — global-memory follow-up after PR #73/#72/#67/#70 | Merged 2026-12-16 | `governance/record-pr73-merge-2026-12-16` → `master`; squash merge commit `73cf6b9319c1778ec9e155985926427331c570b7`; exact pre-merge head `d884de888f245790d9f6206f150a36c01aa7a378` passed CodeQL, Validate global memory and governance, Analyze (actions) and Analyze (csharp). |
| #75 — global-memory reconciliation after PR #74 | Merged 2026-12-16 | `governance/post-pr74-merge-2026-12-16` → `master`; squash merge commit `c13f71a53a706901b376ed71b3fa4d3b7cd9c487`; exact pre-merge head `366bb1a9b1409d5645f3b0d3afb5fa4a012dd772` passed CodeQL, Validate global memory and governance, Analyze (actions) and Analyze (csharp). |
| #48 — OAuth-protected GitHub Actions MCP controller | **Open, Draft, optional** | `feature/github-workflow-mcp-2026-12-12` → `integration/consolidated`; exact head `cc7f3d4dc8075955148ad8c302b5a96ac9b99fc3`, recorded base `ab3a55e019b727b59159267cefe3ef7cecbeff5b`. Exact current head passed Build and Documentation Governance. Compared with consolidated HEAD `aa575d317ac153b2d1a956cd812759ce5ec1c15f`, branch is stale/diverged and not synchronized, merged, deployed or activated. |

### Branch ruleset check requirements — verified 2026-12-16

The repository rulesets were queried directly. `master protection` requires only `Validate global memory and governance` for PRs targeting `master`; `integration/consolidated protection` requires `build` and `documentation-contract`. The three external app suites (Devin.ai Integration, Cursor and Freebuff Web) are not listed as required checks in either ruleset. Their queued state is reported accurately but does not itself establish a failed required check. The rulesets prohibit deletion and non-fast-forward updates and require PR-based changes; no bypass actor is configured. The separate branch-protection endpoint was unavailable to the connected integration, so this statement is limited to the repository rulesets returned by GitHub.

The current open PR set at this snapshot is #48 only; PRs #67, #68, #69, #70, #71, #72, #73, #74 and #75 are merged. Re-query live metadata before action.

### Documentation-only Build validation — 2026-12-16

PR #72 corrected `.github/workflows/build.yml` by adding `README.md`, `AGENTS.md` and `docs/**` to both the `pull_request` and `push` path filters. Its exact head `905f380f7e80b338e6eb7afc499604a5d3603bbf` passed both required checks and was squash-merged into `integration/consolidated` at `61f52e6c0c9991b60bc497ab3096e4f76509e665`.

PRs #67 and #70 were updated on their existing branches after PR #72 merged. Both required checks (`build` and `documentation-contract`) passed on their exact updated heads. PR #67 then squash-merged at `31ac35f7505c7448958975a70cad0667fd0a1015`; PR #70 squash-merged at `aa575d317ac153b2d1a956cd812759ce5ec1c15f`. No ruleset changes or bypasses were made.

### Consolidated implementation baseline

- PR #29 is merged: Models.dev catalog ingestion with a 10,162-model integrity-checked offline seed, source snapshots, synchronization queue, PostgreSQL lease/fencing, atomic publication, and last-known-good preservation; multi-user provider credentials and enablement; per-owner Gateway API keys; account Dashboard; multi-turn Playground with SSE streaming.
- PR #30 is merged: exact `(Issuer, Subject)` local identity mapping, explicit verified account linking/provisioning, trusted issuer/claim isolation and concurrency-safe resolution. This does **not** connect the Auth-Gateway OIDC/BFF callback, browser session lifecycle or login cutover; current Google/GitHub login remains.
- PR #52 security fixes are integrated: SSRF/provider endpoint and redirect protections, rate limits and per-account creation bounds, Development bypass/AppHost fail-closed protections, cookie-origin protections and Secure production cookies.
- PR #64 is merged: open registration with administrator approval; new accounts start Pending and cannot use gateway, credentials, Gateway API keys, Dashboard or Playground until Approved; Rejected remains blocked but may later be approved; existing accounts were grandfathered Approved by additive migration; bootstrap administrator and Development bypass are immediately Approved.
- Approved limits: authentication 20/min; account 120/min; gateway and Playground 60/min; expensive operations 30/min; at most 20 active Gateway API keys and 100 provider credentials per user.
- Provider endpoint policy: Antseed-only local endpoint allowlist in Development; no local-endpoint exception outside Development.
- DEV topology: individual-mode .NET Aspire AppHost with Docker-backed API, Admin and PostgreSQL. Integrated AppHost and shared PostgreSQL across AI-Gateway, Auth-Gateway and RockPedia remain undecided/deferred.

### Validation and deferred boundaries

PR #74's four successful checks apply to its exact pre-merge head `d884de888f245790d9f6206f150a36c01aa7a378`. PR #48's Build and Documentation Governance successes apply only to exact head `cc7f3d4dc8075955148ad8c302b5a96ac9b99fc3`. The earlier failed Build on `b91fe7d` is intermediate evidence, not the current head's verdict.

Still deferred/not claimed: real Google/GitHub OAuth and Auth-Gateway OIDC/BFF callback, browser/session lifecycle and login cutover; credentialed upstream provider validation and real inference; integrated DEV AppHost/shared PostgreSQL across the three projects; production database migration, GHCR publication, HML/PRD hosting/deployment, HTTPS/DNS, backup/restore and rollback; full operational validation of Pages, publish-images and FreeLLM scan workflows after Actions major-version updates.

### Next safe work

1. Treat PR #48 as optional and stale relative to the current implementation branch. Keep it untouched unless its scope is explicitly resumed; synchronization, retargeting, conversion from Draft, merge or closure are separate owner-authorized actions.
2. Continue implementation work from the live `integration/consolidated` HEAD after reading its current `AGENTS.md`, README, project status and relevant plans. PR #70 already reconciled the stale global-branch references in `AGENTS.md`; do not repeat that change.
3. Keep credentialed provider runtime validation in issue #8 for the designated later phase. It does not block structural, documentation, CI or provider-independent work.
4. Review issue #2 for the recurring FreeLLM discovery workflow; any scan must remain research-only and must never enable providers or AUTO automatically.
5. For Auth-Gateway integration, reconcile the public BFF consumer contract with current Auth-Gateway master before connecting callbacks or switching login.

### Memory synchronization

PR #68 is merged to `master`. This snapshot records its resulting master HEAD and the live PR #67/#48 state. The canonical process remains `DOCUMENTATION-SYNC.md §5A`: material cross-branch changes are propagated through a separate reviewable PR to `master`; that propagation does not authorize merging, retargeting, rebasing, closing or deleting implementation PRs/branches.

## Previous live repository snapshot — 2026-12-14 (superseded by the 2026-12-16 snapshot)

**Live refs verified:** default branch `master` at `5eb8cdb080badd6b5cd8a19de93587412edbad6e`; consolidated implementation branch `integration/consolidated` at `aa575d317ac153b2d1a956cd812759ce5ec1c15f`.

### Current pull-request state

| PR | State | Branch / result |
|---|---|---|
| #64 — open registration with account approval | Merged 2026-12-13 | `feature/product-decisions-approval` → `integration/consolidated`; merge commit `dbd77f43f83517bda23e5fe764f9f124926f9866` |
| #65 — product-decision memory sync | Merged 2026-12-13 | `governance/product-decisions-sync-2026-12-13` → `master`; merge commit `6aa3d9478d984899a0ce9303a3f497f98d338f13` |
| #66 — preserve PR #13/#27 content | Merged 2026-12-13 | `governance/preserve-pr13-pr27-2026-12-13` → `master`; merge commit `8ac878d31af42e2293e276904c2d75afe9baabd6` |
| #48 — GitHub Actions MCP controller | **Open, Draft, optional** | `feature/github-workflow-mcp-2026-12-12` → `integration/consolidated`; exact head `cc7f3d4dc8075955148ad8c302b5a96ac9b99fc3`; not merged, deployed or activated |

The live PR query returned PR #48 as the only open PR. Recheck before acting; this is a dated snapshot.

### Implementation baseline on `integration/consolidated`

- PR #29 is merged: Models.dev catalog ingestion (10,162-model offline seed), source-scoped catalog synchronization/publication, multi-user provider credentials and enablement, per-owner Gateway API keys, account Dashboard and multi-turn Playground with SSE streaming.
- PR #30 is merged at `3f16196a1a2886271fde445412a39405df6b6571`: exact `(iss, sub)` local identity mapping, explicit verified account linking/provisioning, trusted-issuer claim transformation and tests. It does **not** replace the current Google/GitHub login or connect the Auth-Gateway OIDC/BFF callback.
- PR #52 security high-finding fixes are integrated: provider endpoint/SSRF and redirect protections, rate limiting and per-account creation bounds, and fail-closed Development bypass/AppHost defaults.
- PR #64 is merged at the current consolidated HEAD: open registration with administrator approval; Pending/Rejected users cannot use gateway features until approved; existing accounts are grandfathered Approved; bootstrap administrator and Development bypass are immediately Approved.
- PR #64 records the approved limits: auth 20/min, account 120/min, gateway/Playground 60/min, expensive 30/min; maximum 20 active Gateway API keys and 100 provider credentials per user. Antseed-only local endpoint allowlist remains Development-only. Verified email is required for local account provisioning. One local account per central `(Issuer, Subject)` identity.
- Individual-mode DEV topology is implemented using .NET Aspire with Docker-backed API, Admin and PostgreSQL resources. Shared PostgreSQL/AppHost ownership across AI-Gateway, Auth-Gateway and RockPedia remains a cross-repository decision.

### Validation and deferred boundaries

PR #64 exact head `d7c0be5b938db06168f0b81afd0d3193a18d56e5` had `build` and `documentation-contract` green before merge. This is evidence for that exact PR head, not a substitute for checking CI on the current merge SHA. The PR #30 identity work has exact-head build/documentation evidence recorded in its PR; real browser/OIDC integration is not thereby validated.

Still deferred/not claimed: real Google/GitHub OAuth and Auth-Gateway BFF browser/session lifecycle; real credentialed upstream provider validation and inference; integrated three-project AppHost/shared PostgreSQL; production migrations, GHCR publication, HML/PRD deployment, HTTPS/DNS, backup/restore and rollback. CI build/image-build success does not prove these operational flows.

### Hosting research (not a purchase decision)

The preserved PR #27 research records Oracle Cloud Always Free as the preferred zero-cost DEV/HML option within its limits and Contabo as a provisional PRD preference subject to a fresh quote. Hosting remains deferred to the joint architecture and final-phase decision; historical prices are not current quotes.

### Memory synchronization

The canonical process remains `DOCUMENTATION-SYNC.md §5A`: material cross-branch changes (PR lifecycle/head/base, branch ownership, global decisions, exact-SHA CI verdicts and branch creation/retirement) are propagated by a separate reviewable PR to `master`. This snapshot itself does not merge, retarget, close or delete any implementation PR or branch.

## PRs #13 and #27 preserved and closed — 2026-12-13

By owner decision on 2026-12-13, the useful content of the two remaining
historical research/review PRs was preserved on `master` and both PRs
were closed unmerged, branches preserved:

- **PR #27 (VPS hosting market review, 2026-12-02):** its updated
  `docs/decisions/vps-hosting-comparison-2026-10-01.md` (branch
  `research/vps-market-review-2026-12-02` at `2aa58cea`) is now on
  `master` with a preservation header. Recorded as research, not as a
  final purchase decision: Oracle Cloud Always Free as the preferred
  zero-cost development/homologation environment within its limits,
  Contabo as the provisional production preference pending a fresh
  quote (October pricing is historical), new global candidates
  (netcup, OVHcloud, Nuvits, Nuvem Virtual, FTX, Servla), Gradsky and
  others retained as conditional candidates with open verification
  items, and provider location treated as neutral unless it creates a
  measurable cost/performance/availability impact. Hosting/HML/PRD
  stays a deferred final-phase decision.
- **PR #13 (legacy free-hosting architecture review, opened
  2026-10-02, branch `integration/free-hosting-architecture` at
  `25dc28f3`, base `foundation/architecture`):** a deterministic
  structural review gate over CI coverage, GHCR/manual publishing
  topology, production Docker Compose topology, the Aspire local-only
  boundary, the Admin WASM/browser security boundary,
  authentication/proxy path consistency and documentation consistency.
  Its nine original inline review threads were resolved; the final pass
  (2026-11-17) added forwarded headers trusted only from explicitly
  configured proxy IPs with a hop limit, Compose network separation
  (Nginx/API proxy network vs internal API/PostgreSQL data network,
  PostgreSQL off the web-facing network) and OAuth External tickets
  bound to the initiating provider. Build #1050 passed on
  `6c7d8ac3` at that time; the current head has no verified
  exact-head run. The implementation content is **superseded** by
  `integration/consolidated` (PR #29 onward: Compose/Nginx topology,
  catalog, multi-user access, security-audit fixes, identity mapping,
  product decisions); the branch remains the archive of that review.
  Explicitly deferred then and still deferred: real Google/GitHub
  OAuth/browser validation, credentialed provider inference, GHCR
  publication, Contabo deployment, HTTPS/DNS and rollback.

Open PRs now: #48 only. Entries below that still list #13/#27 as open
are historical snapshots superseded by this section.

## Product decisions implemented: open registration with approval — 2026-12-13

By owner decision on 2026-12-13, the five open product decisions were
closed and implemented by PR #64 (`feature/product-decisions-approval`,
exact head `d7c0be5b`, with `build` and `documentation-contract` green on
that exact head), merged into `integration/consolidated` on 2026-12-13
(merge commit `dbd77f43`, new `integration/consolidated` head; branch
preserved):

1. Open registration with approval — new local accounts start `Pending`
   and cannot use the gateway, provider credentials, Gateway API keys,
   dashboard or Playground until an administrator approves them;
   `Rejected` stays blocked and can be approved later. Master/bootstrap
   administrator and the Development bypass are approved immediately;
   existing accounts were grandfathered as `Approved` by the additive
   migration `20261213_AddAccountApprovalStatus`.
2. Rate and creation limits kept as decided values: auth 20/min, account
   120/min, gateway/Playground 60/min, expensive 30/min; 20 active
   Gateway API keys and 100 provider credentials per user.
3. Local endpoint allowlist stays Antseed-only and Development-only.
4. Verified email is required to provision a local account.
5. One local account per central identity (`iss` + `sub`).

Open PRs now: #13, #27 and #48. Entries below that still list these
product decisions as pending are historical snapshots superseded by this
section.

## Rename completed: Pages trigger and workflow build paths — 2026-12-13

PR #62 (`chore/pages-trigger-master`, exact head `78423fcd`, with
`build` and `documentation-contract` green on that exact head) was merged
into `integration/consolidated` on 2026-12-13 by owner decision (merge
commit `27b111c2`, new `integration/consolidated` head; branch preserved).
It corrected the remaining `pages.yml` push trigger from `main` to
`master` and added `.github/workflows/**` to the `build.yml` path filters
so workflow-only changes produce the required `build` check. With this,
the `main` to `master` rename is complete: default branch, governance
trigger, ruleset, retargeted PRs and workflow triggers all reference
`master`. Open PRs now: #13, #27 and #48.

## Default branch renamed `main` → `master` — 2026-12-13 (supersedes `main` references below)

By owner decision on 2026-12-13, the default branch was renamed from
`main` to `master`, matching the sibling projects (Rockpedia and
Auth-Gateway). The rename happened at head `6c0b7b23`; direct commit
`1e624e3` then corrected the `global-governance.yml` trigger to run on
`master`, the ruleset was renamed to `master protection` targeting
`master`, and PR #27 was retargeted to `master` by the rename.
`.github/dependabot.yml` lives on `master` with its five entries still
targeting `integration/consolidated`. Normative references in
`AGENTS.md`, `README.md`, `CONTRIBUTING.md` and `docs/governance/` now
say `master`; dated historical entries below that say `main` describe
the branch name at that time and are kept as history. Open PRs now:
#13, #27 and #48.

## Dependabot #44 closed via PR #59 — 2026-12-13 (supersedes PR #44 entries below)

By owner decision on 2026-12-13, the nine GitHub Actions major updates
from Dependabot PR #44 were applied on a regular branch by PR #59
(`chore/actions-dependabot-44-updates`, exact head `450f4499`, with
`build` and `documentation-contract` green on that exact head) and merged
into `integration/consolidated` on 2026-12-13 (merge commit `78e875f2`,
new `integration/consolidated` head; branch preserved). A regular branch
was used because the all-branches ruleset blocks Dependabot from rebasing
or recreating PR #44; no ruleset exception was created. The green checks
prove the updated checkout/setup-dotnet/cache actions in the real build;
the Pages, publish-images and freellm-scan workflows were not exercised
by the PR checks, so their updated actions remain unproven until their
next real run, with impact contained to CI/publishing and reversible by
reverting the pin. PR #44 is closed as superseded by #59, branch
preserved. Open PRs now: #13, #27 and #48. Entries below that still list
PR #44 as open or pending an owner decision are historical snapshots
superseded by this section.

## Dependabot #43/#44 treatment — 2026-12-13 (supersedes open-PR entries below)

PR #56 (documentation-contract exemption for `dependabot/*` branches) was
merged into `integration/consolidated` on 2026-12-13 (merge commit
`c7e00542`), with `build` and `documentation-contract` green on its exact
head `35c5ecab`. Dependabot could not rebase or recreate PR #43/#44: the
all-branches ruleset blocks the force-push and branch deletion those
operations need, and updating the branches through the GitHub App is
refused because the base merge touches workflow files. The 18 NuGet
updates from PR #43 were therefore applied on top of the current
`integration/consolidated` by PR #57 (head `9c96f27d`, required checks
green on that exact head; `Aspire.Hosting.Docker` aligned to 17.0.1 with
the other Aspire packages) and merged on 2026-12-13 (merge commit
`2fed2c4a`, new `integration/consolidated` head). PR #43 is closed as
superseded, branch preserved. PR #44 (GitHub Actions majors) remains open
for the owner's decision, unmerged; its rebase is blocked by the same
ruleset, so adopting it needs a regular branch applying the same action
updates or a ruleset exception for `dependabot/*`. Open PRs now: #13,
#27, #44 and #48.

## Cross-branch synchronization rule adopted; PR #31 closed — 2026-12-12 (supersedes PR #31 entries below)

By owner decision on 2026-12-12, the lean materiality-based cross-branch synchronization rule is adopted as canonical in `DOCUMENTATION-SYNC.md` §5A, with short pointers in `AGENTS.md`, `DEVELOPMENT-RULES.md` and `README.md`. It triggers on material cross-branch changes (merge; PR opened/closed/retargeted/Draft↔ready; active head/base change; CI verdict on a cited SHA; decision or owner change; branch created/retired), not on commits; propagation to global memory goes through a separate governance PR and may be grouped at the milestone/handoff; no-change conclusions are recorded in the task report only, without empty commits. Documentation synchronization still never authorizes merging, rebasing, cherry-picking, retargeting, force-pushing, closing or deleting implementation branches/PRs.

PR #31 is closed unmerged as superseded: its dated snapshot was absorbed by PR #51 (`cc5b4be7`) and PR #54 (`76b1123b`), and its stricter rule text was replaced by the lean rule above. Its branch `governance/auth-gateway-integration-memory` is preserved and the PR can be reopened. After this closure, 5 pull requests remain open: #13, #27, #43, #44 and #48. Entries below that still list PR #31 as open or pending an owner decision are historical snapshots superseded by this section.

## Historical/obsolete PR cleanup — 2026-12-12 (supersedes open-PR entries below)

With owner authorization, the following pull requests were closed unmerged on 2026-12-12, each with a closing comment citing the absorbing work; **all branches are preserved** and every PR can be reopened:

- Historical sources reconciled into `integration/consolidated` via PR #29 (`ad9b3cd2`): PR #14, PR #15 and PR #16.
- Superseded by the merged PR #49 comment trigger (`d2200cef`) and later governance refreshes: PR #46 and PR #47.
- Stale governance snapshots superseded by PR #51 (`cc5b4be7`): PR #24 and PR #34.

Kept open deliberately: PR #13 (legacy free-hosting architecture review), PR #27 (VPS hosting research; its updates are not on `main`), PR #31 (separate owner decision on its synchronization-rule proposal), Dependabot PRs #43/#44 and optional MCP PR #48 (not activated). After this cleanup, 6 pull requests remain open: #13, #27, #31, #43, #44 and #48. Entries below that still list the closed PRs as open are historical snapshots superseded by this section.

## Live repository snapshot — 2026-12-12 evening (supersedes earlier branch/PR snapshots)

**Live refs queried after PR #53 merged into `main` and PR #52 merged into `integration/consolidated`.** This section supersedes every earlier snapshot in this file where they conflict, including the "Repository security and community files" proposal section above (PR #53 is merged, not proposed) and the earlier PR #51-era snapshot that treated PR #29 as open/Draft. The repository has 49 branches; this table lists the refs material to current work, not a complete inventory.

| Ref | Live HEAD | Current role |
|---|---|---|
| `main` | `ef629eb6046309f039e440f76925af28276fddee` | Canonical global memory/governance; includes PR #53 security/community files |
| `integration/consolidated` | `7f602e20a6fe1ae2f6b31f637433bd175377c886` | Implementation branch; includes PR #29 (catalog/multi-user) and PR #52 (security high findings) |
| `integration/models-dev-catalog-reconciliation` | `d730736d7e431163da7c77708bf99a24c0c94b0e` | PR #29 head, merged; branch retained as history and as PR #30's recorded base branch |
| `feature/auth-gateway-integration` | `c0114b7f4d9ca9f7c2e187c8692e9294aaf9bafb` | PR #30 head; stacked on the merged PR #29 branch |
| `fix/security-audit-high-findings` | `42012ea5b028fbe41a1caaee572a0f2f17a75576` | PR #52 head, merged; branch retained |
| `governance/security-community-files-2026-12-12` | `ce3103a9d54973b923c7821ccbf50ec8ee18e130` | PR #53 head, merged; branch retained |
| `governance/refresh-main-branch-map-pr29-stack-2026-12-12` | read live PR #51 metadata | This governance refresh; self-updating head intentionally not duplicated here |
| `governance/auth-gateway-integration-memory` | `310a0afa12fe3d3c425d578112cb542f10f13b81` | PR #31 head; overlaps this refresh (see below) |
| `feature/github-workflow-mcp-2026-12-12` | `cc7f3d4dc8075955148ad8c302b5a96ac9b99fc3` | Optional PR #48 MCP proposal; not activated |
| `foundation/architecture` | `7fee494ef7e74d1fa0ec9817aed9210e131b5543` | PR #13 base; historical architecture baseline |

### Merged on 2026-12-12

| PR | Result | Exact-SHA evidence |
|---|---|---|
| #29 | Merged into `integration/consolidated` at `ad9b3cd27eff938f615dbb2d1d5699333ad7cb0a`; branch retained | Head `d730736d` Build run 49029445348 and Documentation Governance green; post-merge Build/Documentation Governance green on the merge SHA |
| #52 | Merged into `integration/consolidated` at `7f602e20a6fe1ae2f6b31f637433bd175377c886`; branch retained | Head `42012ea5` `build` + `documentation-contract` green; post-merge `build` run 49038212805 and `documentation-contract` run 49038212809 green on the merge SHA |
| #53 | Merged into `main` at `ef629eb6046309f039e440f76925af28276fddee`; branch retained | Head `ce3103a9` Global Governance + CodeQL green; post-merge governance run 49040066505 and CodeQL run 49040065563 green on the merge SHA |

PR #29 delivered the complete Models.dev catalog ingestion (10,162-model offline seed consumption/bootstrap), multi-user provider access, per-owner Gateway API keys, Dashboard and SSE Playground into `integration/consolidated`, including the Nginx variable-`proxy_pass` path fix (`3e9f222f`). PR #52 fixed the three high findings of the 2026-12-12 security audit (SSRF via provider `baseUrl`/redirects; open registration with zero rate limiting; DEV bypass/AppHost defaults not failing closed). Registration was **not** closed and the numeric limits/allowlist are proposals awaiting owner decisions, not recorded decisions. Real OAuth, credentialed inference, production migration/deployment, HTTPS, backup/restore and rollback remain deferred (issue #8); CI green is not evidence for those flows.

### Repository security settings — applied 2026-12-12

Verified after application (settings are not visible in git history; recheck in GitHub Settings before relying on them):

- Rulesets: `main protection` and `integration/consolidated protection` active — pull request required, 0 required approvals, force-push and deletion blocked, required status checks (`Validate global memory and governance` on `main`; `build` and `documentation-contract` on `integration/consolidated`). The pre-existing `Admin` ruleset (all branches: deletion/force-push blocked, Copilot review) is retained. Direct pushes to `main`/`integration/consolidated` are no longer possible for write access.
- Actions: workflow permissions read-only; fork pull-request workflow approval required for all external contributors; allowed actions restricted, full-length SHA pinning required.
- Code security: private vulnerability reporting, dependency graph, Dependabot alerts, Dependabot security updates, secret scanning, push protection and CodeQL default setup (Actions, C#) enabled. Open alerts reported as 0/0/0 (Dependabot/secret/code) at verification while initial scans ran; that count is a dated observation, not a standing guarantee.
- Collaborators at the settings audit: `marcosbrandi` (admin) and `marcostorres-enghouse` (write), the latter confirmed by the owner on 2026-12-12 to be his own account. No external collaborator.
- Dependabot version updates target `integration/consolidated`; Dependabot **security** updates follow GitHub's default-branch behavior and land against `main`, so carrying a security fix into `integration/consolidated` remains a manual step. PRs #43/#44 below are version updates, not security updates.

### Open pull requests (15 at this snapshot)

| PR | Head → base | State | Notes |
|---|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | `integration/free-hosting-architecture` (`25dc28f3`) → `foundation/architecture` | Open, ready | Legacy free-hosting architecture review; stopped since 2026-11-30 |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | `integration/models-dev-catalog-m6` (`317d8325`) → `integration/consolidated` (recorded base `9e2e7997`) | Open, Draft | Historical M6 source; reconciled into consolidated via PR #29 lineage; fate is an owner decision |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | `feature/models-dev-catalog-persistence` (`7b77e0e2`) → `integration/consolidated` (recorded base `9e2e7997`) | Open, Draft | Historical catalog/multi-user source of PR #29; original relationship preserved |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | `fix/pr15-review-followups` (`143fe310`) → `feature/models-dev-catalog-persistence` (recorded base `68ff254f`) | Open, Draft | Stacked child of PR #15; historical source |
| [#24](https://github.com/marcosbrandi/AI-Gateway/pull/24) | `governance/post-pr23-memory-snapshot` (`c4380a10`) → `main` (recorded base `91618b3d`) | Open, ready | Stale governance snapshot; superseded by later refreshes including this one |
| [#27](https://github.com/marcosbrandi/AI-Gateway/pull/27) | `research/vps-market-review-2026-12-02` (`2aa58cea`) → `main` | Open, ready | VPS hosting market research from 2026-12-02; revalidate before use |
| [#30](https://github.com/marcosbrandi/AI-Gateway/pull/30) | `feature/auth-gateway-integration` (`c0114b7f4`) → `integration/models-dev-catalog-reconciliation` (recorded base `30fc3b43`) | Open, Draft | Auth-Gateway identity mapping; parent PR #29 merged, retarget/sync to `integration/consolidated` pending owner authorization; no OIDC/BFF callback yet |
| [#31](https://github.com/marcosbrandi/AI-Gateway/pull/31) | `governance/auth-gateway-integration-memory` (`310a0afa`) → `main` (recorded base `332b8935`) | Open, ready | Overlaps this refresh; see relationship note below |
| [#34](https://github.com/marcosbrandi/AI-Gateway/pull/34) | `governance/pr15-validation-status-2026-12-11` (`f03fce78`) → `main` | Open, ready | Stale PR #15 validation snapshot |
| [#43](https://github.com/marcosbrandi/AI-Gateway/pull/43) | Dependabot NuGet (`f0ecc74c`) → `integration/consolidated` | Open, ready | Exact-head `build` success, `documentation-contract` failure at this snapshot |
| [#44](https://github.com/marcosbrandi/AI-Gateway/pull/44) | Dependabot GitHub Actions (`7146367b`) → `integration/consolidated` | Open, ready | Exact-head `build` success, `documentation-contract` failure at this snapshot |
| [#46](https://github.com/marcosbrandi/AI-Gateway/pull/46) | `feature/pr-comment-workflow-dispatch-2026-12-12` (`3d2874c3`) → `main` | Open, Draft | Superseded by merged PR #49 comment trigger |
| [#47](https://github.com/marcosbrandi/AI-Gateway/pull/47) | `governance/github-workflow-mcp-2026-12-12` (`d1944957`) → `main` | Open, Draft | Superseded by merged PR #49/#50 procedure |
| [#48](https://github.com/marcosbrandi/AI-Gateway/pull/48) | `feature/github-workflow-mcp-2026-12-12` (`cc7f3d4d`) → `integration/consolidated` (recorded base `ab3a55e0`) | Open, Draft | Optional OAuth MCP controller; not activated; activation needs its own security checklist |
| [#51](https://github.com/marcosbrandi/AI-Gateway/pull/51) | `governance/refresh-main-branch-map-pr29-stack-2026-12-12` → `main` | Open, ready | This governance refresh; merge is an owner decision |

Open issues: #8 (runtime validation for credentialed providers, deferred) and #2 (weekly FreeLLM rescan). Nothing in this snapshot closes, retargets or merges any PR above.

### PR #51 / PR #31 relationship

PR #31 contains two different things: (1) a dated cross-branch/Auth-Gateway snapshot, now stale (it predates the PR #29/#52/#53 merges, the settings application and the Auth-Gateway decisions below, and still describes Gate B as open and Auth-Gateway PR #1 as Draft); and (2) a **rule proposal** strengthening mandatory cross-branch memory synchronization (`AGENTS.md`, `DEVELOPMENT-RULES.md`, `DOCUMENTATION-SYNC.md`, README workflow section). This PR #51 refresh absorbs and supersedes part (1) with current facts. It deliberately does **not** absorb part (2): adopting that rule text is a separate owner decision, and PR #31 must not be closed as "absorbed" without it. If the owner adopts the rule, the clean path is updating PR #31 onto current `main` keeping only the rule changes; if not, PR #31 can be closed as superseded by this snapshot. Either way the decision is the owner's and is not taken here.

### Auth-Gateway coupled-project state — verified 2026-12-12

Source: live `marcosbrandi/Auth-Gateway` `master` at `836d1b1` and its `PROJECT_MEMORY.md`/`docs/project-status.md`, read for this snapshot. Auth-Gateway facts are recorded here only where they affect AI-Gateway integration; that repository remains authoritative for its own state.

- Architecture PR #1 merged into Auth-Gateway `master` on 2026-12-12 (`ca0b31d1`, foundation branch retained). The merge registered proposed architecture; it did not approve the Proposed contracts or authorize schema, packages, deployment or HML/PRD.
- Gate B (real Chromium Blazor/BFF) closed: POC CI #236 passed all jobs on exact `poc/openiddict-dotnet11` head `4a17dbc6`.
- Owner decisions recorded after the merge: ADR-003 OIDC core Accepted without fixing upstream providers (the ADR "Not decided" list remains open); OpenIddict 7.x (floor 7.10.1) selected as issuer library, Duende discarded absent explicit cost approval; SPA clients credentialed-only with an administrative block; token/session lifecycle decisions (item 4) recorded, with ID-token lifetime, claims/userinfo, cookies/CSRF/CORS, branding UX and client authentication/registration still open.
- The `AuthGateway.Bff` public contract remains Proposed and unfrozen, including the two consumer capabilities AI-Gateway PR #30 requires (pre-session local provisioning hook; one-time account linking preserving the original local session). No compiled package, login cutover or BFF callback exists on the AI-Gateway side yet.

### Pending owner decisions and next steps

1. Merge decision for this PR #51; fate of PR #31 (adopt its synchronization rule via an updated PR, or close as superseded).
2. PR #30 retarget/sync to `integration/consolidated` (re-verify conflicts live; earlier simulation expected only `README.md`/`docs/project-status.md`).
3. Product decisions: open registration; rate-limit/creation-limit values; local-provider allowlist contents. Current defaults are proposals.
4. Historical/obsolete PR cleanup completed 2026-12-12 (see top section; branches preserved). Remaining: Dependabot #43/#44 documentation-contract failures; optional MCP PR #48 activation; PR #13/#27 fate is a separate owner decision.
5. Medium/low security-audit findings and real credential/OAuth/production validation (issue #8) remain for their designated phases.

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


## Supplemental live PR state — 2026-12-11 (CI/CD review workstreams)

This section supersedes the earlier open-PR snapshot above. Live GitHub refs and open PR metadata were queried on 2026-12-11 local time.

### Current branch refs

| Ref | Verified HEAD |
|---|---|
| main | 1042aedd535c3742a6a23905e1509d4899a666d9 |
| integration/consolidated | dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421 |
| ci/restore-main-build-validation | f916ca5eec15b4a0a8ef625da84d424393bd990a |
| security/ci-hardening-2026-12-11 | c237d60ad17110913df119a79b58f75b79f8812a |
| security/dependabot-target-integration-2026-12-11 | 44f3477764bef8169b59f4a3d10868e6506eccd9 |
| ci/efficiency-2026-12-11 | ab22b015e351a243695600f68ac2b318219aa4e7 |
| integration/models-dev-catalog-reconciliation | a21ffa00dca70438e3994393df220b1250fb369f |
| feature/auth-gateway-integration | 32d32f4026ef6a7487531fe874c2517baab59b0f |

### Open PR inventory

| PR | Head → base | State |
|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | integration/free-hosting-architecture → foundation/architecture | Open, ready |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | integration/models-dev-catalog-m6 → integration/consolidated | Open, Draft |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | feature/models-dev-catalog-persistence → integration/consolidated | Open, Draft |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | fix/pr15-review-followups → feature/models-dev-catalog-persistence | Open, Draft; stacked on #15 |
| [#24](https://github.com/marcosbrandi/AI-Gateway/pull/24) | governance/post-pr23-memory-snapshot → main | Open, ready |
| [#27](https://github.com/marcosbrandi/AI-Gateway/pull/27) | research/vps-market-review-2026-12-02 → main | Open, ready |
| [#29](https://github.com/marcosbrandi/AI-Gateway/pull/29) | integration/models-dev-catalog-reconciliation → integration/consolidated | Open, Draft |
| [#30](https://github.com/marcosbrandi/AI-Gateway/pull/30) | feature/auth-gateway-integration → integration/models-dev-catalog-reconciliation | Open, Draft; stacked on #29 |
| [#31](https://github.com/marcosbrandi/AI-Gateway/pull/31) | governance/auth-gateway-integration-memory → main | Open, ready |
| [#33](https://github.com/marcosbrandi/AI-Gateway/pull/33) | ci/restore-main-build-validation → main | Open, ready |
| [#34](https://github.com/marcosbrandi/AI-Gateway/pull/34) | governance/pr15-validation-status-2026-12-11 → main | Open, ready |
| [#37](https://github.com/marcosbrandi/AI-Gateway/pull/37) | security/ci-hardening-2026-12-11 → integration/consolidated | Open, ready |
| [#38](https://github.com/marcosbrandi/AI-Gateway/pull/38) | security/dependabot-target-integration-2026-12-11 → main | Open, ready |
| [#39](https://github.com/marcosbrandi/AI-Gateway/pull/39) | ci/efficiency-2026-12-11 → integration/consolidated | Open, ready |

PR #23 is merged; PR #25 is no longer open. No PR in this inventory is implied to be approved or merged.

### Base/head drift and review dependencies

- PRs #14 and #15 retain recorded base SHA 9e2e799701a646e3f4759c0193a7ae08d179dd6f, while integration/consolidated is at dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421. Recompute merge bases and diffs before reviewing/integrating them.
- PR #16 remains stacked on PR #15, but recorded base SHA 68ff254f29dfea5e96a3fe877494ed1a2e0946ca differs from current PR #15 head 7b77e0e294069ae3758b5de8a11707dbe745b023. Preserve the stack and re-evaluate ancestry before action.
- PR #30 is stacked on PR #29 at base SHA a21ffa00dca70438e3994393df220b1250fb369f. Preserve the stack.
- PR #24's base SHA is 91618b3dbac9bf3c5badc6149a7faed519b1c8a5; PRs #27 and #31 use b501f75a924e857982564e590e13c7a4aad9a9cb. Current main is 1042aedd535c3742a6a23905e1509d4899a666d9; refresh merge bases before reviewing/integrating those PRs.

### CI/CD workstream separation

- PR #33 validates global governance on main; it deliberately does not run the application Build there.
- PR #37 is Stage 2 workflow security hardening, based on the consolidated implementation SHA above. Its exact final head c237d60ad17110913df119a79b58f75b79f8812a passed Build #1614 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098804)), Documentation Governance #157 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098816)) and FreeLLM Semantic Diff Validation #17 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098885)).
- PR #38 adds Dependabot configuration on main and directs scheduled updates to integration/consolidated.
- PR #39 is Stage 3 CI/CD efficiency, independently based on the same consolidated SHA. Its exact final head `ab22b015e351a243695600f68ac2b318219aa4e7` passed Build #1615 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906510372)), Documentation Governance #158 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906510389)) and FreeLLM Semantic Diff Validation #18 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906510380)). PR #39 remains open and unmerged for review.
- GHCR publication, production deployment, migrations and production-secret operations remain separate and are not authorized by these PRs.


PR #40 is the delivery PR for this snapshot and was opened after the inventory was captured; it is intentionally excluded from the inventory above. Its live metadata is authoritative for its own head/base and review state.


## Supplemental live CI/CD state — 2026-12-12

This section supersedes the December 11 CI/CD relationship and validation statements above. The following PR metadata and workflow results were rechecked on December 12.

### Stage 2 — PR #37

- State: open, unmerged, non-Draft, mergeable.
- Branch: `security/ci-hardening-2026-12-11` → `integration/consolidated`.
- Exact head: `c237d60ad17110913df119a79b58f75b79f8812a`.
- Exact-head checks: Build #1614 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098804)), Documentation Governance #157 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098816)), FreeLLM Semantic Diff Validation #17 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098885)); all succeeded.

### Stage 3 — PR #39

- State: open, unmerged, non-Draft, mergeable.
- Branch: `ci/efficiency-2026-12-11` → `security/ci-hardening-2026-12-11`.
- Exact head: `b34e83de026d1a365fc35cdea3598317e6ac45a2`.
- PR #39 is stacked on PR #37. Preserve the order: integrate #37 before #39.
- Exact-head checks: Build #1623 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967248607)), Documentation Governance #165 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967248652)), FreeLLM Semantic Diff Validation #25 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967248628)); all succeeded.
- The Build run included the API and Admin production-image builds. These were local CI builds only; no image was published.

### Dependabot — PR #38

- State: open, unmerged, non-Draft, mergeable.
- Branch: `security/dependabot-target-integration-2026-12-11` → `main`.
- Exact head: `44f3477764bef8169b59f4a3d10868e6506eccd9`.
- Scheduled version updates target `integration/consolidated`; the configuration remains inactive until merged into the default branch. Security-update PRs remain subject to GitHub's default-branch behavior and repository security settings.

### Governance snapshot — PR #40

PR #40 remains open and unmerged. The December 11 inventory above is historical and is not a claim that every listed PR state or branch ref remains current. Re-query live metadata and exact-head CI before future review or integration.

The earlier statement that PR #39 was independently based on `integration/consolidated` is superseded. Its base is now PR #37's branch, and the stack ancestry has been reconciled without force-pushing. No merge, GHCR publication, migration, production-secret operation or deployment was performed.


## CI/CD validation refresh — 2026-12-12

This supersedes the earlier December 12 supplemental reference to PR #39 head `b34e83de026d1a365fc35cdea3598317e6ac45a2`.

PR #39 current exact head is `1577ed705cbf35f7a025eff51d2ea19aaa1bdff2`, based on PR #37 branch `security/ci-hardening-2026-12-11`. All three exact-head checks passed:

- Build #1625 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48968366418)) — restore, Release build, tests, research scripts, Compose and both local production-image builds.
- Documentation Governance #167 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48968366473)).
- FreeLLM Semantic Diff Validation #27 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48968366440)).

PR #39 remains open, unmerged, non-Draft and mergeable. Preserve the integration order: PR #37 before PR #39. The prior `b34e83de...` exact-head checks remain valid for that predecessor only. No merge, GHCR publication, migration, production-secret operation or deployment was performed.


## Main governance activation — 2026-12-12

- PR #33 merged into `main` at `f96b3781aa6b1d7c19b2e0c7a4d7b2dd8a622fec`.
- Global Governance push run #4 passed on that exact merge commit: [run #4](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48968929405).
- PRs #38 and #40 predate the workflow's presence on `main`; no retroactive PR validation is inferred from the merge. Each must trigger and pass Global Governance on its own exact updated head before merge.
- PR #38 received a documentation-only comment in `.github/dependabot.yml` to create a new head and trigger the validator. PR #40 receives this snapshot refresh to do the same.
- PR #37 → #39 remains the implementation integration order. Neither implementation PR is merged here.


Global Governance validator correction: PR #41 merged into main at `c21f377a3ce5aeed66b224b136d1bc66239dc9bd`. The validator is loaded from the trusted target branch, while PR files are read from the exact PR head. Main push validation passed ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969296194)). PR #38 and PR #40 each require a new successful Global Governance run on their latest exact head after their synchronization commits; prior failures are historical diagnostics.


## Governance integration progress — 2026-12-12

This section supersedes earlier supplemental statements that PR #33/#38 were still open or that PR #40 could not be validated because the workflow was absent.

| PR | Result | Evidence |
|---|---|---|
| #33 — Global Governance workflow | Merged to `main` at `f96b3781aa6b1d7c19b2e0c7a4d7b2dd8a622fec` | Main push Global Governance run #4 passed |
| #41 — validator bootstrap fix | Merged to `main` at `c21f377a3ce5aeed66b224b136d1bc66239dc9bd` | PR Global Governance run #7 and main push run passed |
| #38 — Dependabot configuration | Merged to `main` at `a4ef5bb1f1677488ddaa9b6194caddb741b74660` | Exact PR-head Global Governance run #9 passed; post-merge main push run passed |

PR #38 now activates scheduled Dependabot version updates targeting `integration/consolidated`; no scheduled update run is claimed. PR #40 is the remaining governance snapshot proposal and must pass the corrected Global Governance workflow on its latest exact head before merge.

Implementation stack remains unchanged: PR #37 Stage 2 → PR #39 Stage 3. Both remain open and unmerged. Integrate #37 first, then retarget and revalidate #39.


## GitHub Actions dispatch capability — 2026-12-12

- PR #49 merged into `main` at `d2200cef402278bf1d8d31c61faf834fd7ba793e`, generalizing the owner-comment trigger for `.github/workflows/validate-selected-models-dev.yml` from a single PR to **any open PR** in this repository.
- The supported comment syntax is exactly `/validate-models-dev <40-character-commit-SHA>`. Only a newly created top-level comment authored by the repository owner is accepted. The workflow checks out and logs the exact requested/resolved commit SHA.
- The same workflow also exposes `workflow_dispatch`. ChatGPT can trigger repository workflows through the connected GitHub integration when the workflow has a supported trigger and the integration has the required permission; this is not a claim of arbitrary workflow dispatch.
- The selected-ref validation includes .NET restore/build, the full test suite and committed models.dev gzip-seed provenance test (10,162 provider models), research-script validation, Compose validation and local API/Admin Docker image builds. It is read-only for repository contents, does not persist checkout credentials, and does not publish/deploy images or use provider credentials.
- Confirmed use: comment-triggered run [#48988959907](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48988959907) completed successfully for selected SHA `b91fe7da3e8e64d2a584ff1db09b2f30d57e6b74`.
- Optional MCP proposal PR #48 remains open and Draft, branch `feature/github-workflow-mcp-2026-12-12` → `integration/consolidated`, exact head `cc7f3d4dc8075955148ad8c302b5a96ac9b99fc3`. Its exact-head Build #1673 passed, including the GitHub Workflow MCP Docker image: [run #48991507618](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48991507618). PR #48 has not been merged or deployed. It is optional and is not a prerequisite for ChatGPT to use the existing comment-command trigger.
- Operating rule: inspect the live workflow and authorization first; choose an existing trigger; submit through the GitHub integration; verify the run, exact checkout SHA and job conclusions; inspect logs and fix failures on the owning branch. Do not create extra infrastructure where the existing trigger already solves the task. Never claim a run or success without GitHub evidence.

## Repository security and community files — 2026-12-12

- Branch `governance/security-community-files-2026-12-12` was created from `main` at `332b89356cd1169b2783c5e9251a345f4ce3c76c` to propose repository-level security and contribution files through a Draft pull request targeting `main`. Live pull-request metadata is authoritative for its number, exact head, review state and checks.
- Proposed files: `SECURITY.md`, `CONTRIBUTING.md`, `.github/CODEOWNERS`, issue templates under `.github/ISSUE_TEMPLATE/`, and `.github/pull_request_template.md`.
- `SECURITY.md` directs vulnerability reports to GitHub private vulnerability reporting and explicitly prohibits posting real provider credentials, Gateway API keys, tokens or personal data in public issues. Enabling private vulnerability reporting itself is a repository setting handled separately from this documentation branch; the file does not by itself enable that setting.
- `.github/CODEOWNERS` is ownership routing only. It does not, by itself, require code-owner review; any required-review rule remains a separate repository-settings decision.
- This proposal does not change application code, workflows, branch protection, Actions settings or the stacked implementation PR relationships. It is not merged or approved merely because the branch or Draft PR exists.



## Branch cleanup workflow proposal — 2026-12-29

A proposal is open on `governance/validated-branch-cleanup-2026-12-29` to align master-target cleanup with the shared validated branch lifecycle. It validates successful exact-SHA push runs of Global Governance, requires exactly one merged same-repository PR targeting master, and preserves open-PR heads, protected/retained branches, and moved source refs. The proposal does not cover merges into `integration/consolidated`; those require a separately designed validation mapping and remain untouched.


## Branch cleanup workflow proposal — target-specific validation update (2026-12-29)

The open proposal on `governance/validated-branch-cleanup-2026-12-29` now supports two explicitly mapped merge targets: `master` requires a successful exact-SHA `Global Governance` run; `integration/consolidated` requires successful exact-SHA runs from both `Build` and `Documentation Governance`. Merges into `main` and other historical/stacked targets remain outside scope. The workflow preserves protected branches, and the current API inventory reports all 79 live branches as protected; no existing branch is eligible for automated deletion until protection is reviewed under the shared lifecycle policy. No branch has been deleted by this proposal.


## Branch cleanup PR validation — 2026-12-29

- PR #125 is open against `master`; current proposed head: `bbdc8b29fff068311cfa7f112f58602284e13759`.
- Exact-head GitHub Actions validation runs [52581079163](https://github.com/marcosbrandi/AI-Gateway/actions/runs/52581079163) and [52581072528](https://github.com/marcosbrandi/AI-Gateway/actions/runs/52581072528) completed successfully, including Global Governance, CodeQL, and both Actions/C# analysis jobs.
- This confirms the repository's configured CI for the current PR head only. The cleanup workflow has not yet been merged or executed; no branch deletion is claimed.
