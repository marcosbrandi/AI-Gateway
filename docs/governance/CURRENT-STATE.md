# AI-Gateway — Global Repository State

## Latest cross-branch verification — 2026-12-12

### Auth-Gateway POC refresh-gate follow-up — 2026-12-12

- The CI #233 browser refresh timeout was traced to test topology: the primary issuer intentionally delays successful refresh responses by 50 seconds for a crash-recovery test, while the BFF backchannel timeout is 30 seconds. Auth-Gateway POC commit `f934fe252198211d2f6a0844500e930f8fcc5336` routes the browser-test BFF's server-to-server backchannel to the no-delay issuer replica while preserving the primary public issuer for browser redirects.
- Auth-Gateway POC branch head after its memory/status follow-up: `83206081c24fdb86a305521855d4d2b4b1638547`. CI #234 failed before any job steps started; no tests or browser validation executed. Gate B remains open and the fix is unvalidated.
- Auth-Gateway architecture branch head after its memory/status follow-up: `93a2aa3211c68e656fedeea4d1aa5af2c388a77c`; its Proposed BFF contract includes pre-session consumer provisioning and one-time account-linking transaction requirements. No API signatures are frozen.
- AI-Gateway PR #30 docs follow-up head: `d056170245f74ae4a6d64c014cb6f29387f858b4`; no exact-head CI run found. Build #1683 and Governance #226 validate only its preceding head `05171ae53d779410ccdfa050faf047d731ba1e6c`.
- Global Governance #29 passed on exact PR #31 head `0a071f0e93e9fd87a5fd5719c23fe3153ea34c08`. This documentation update advances PR #31 again; recheck CI for the resulting head before claiming exact-head validation.



## Shared Auth-Gateway integration checkpoint — 2026-12-12

- Auth-Gateway architecture PR [#1](https://github.com/marcosbrandi/Auth-Gateway/pull/1) remains open/Draft. Its `foundation/identity-architecture` branch now has head `52070e2672c61428b4d0ba8e877461ef99179e53`; the Proposed `AuthGateway.Bff` contract includes pre-session consumer identity provisioning, protected one-time account-linking challenge/callback support, and preservation of the original consumer-local session after successful linking. Exact signatures remain open; no package is implemented or approved.
- Auth-Gateway POC branch `poc/openiddict-dotnet11` has code HEAD `f3c0fc9860ea2f965d189ea1a1a81042eb6797c6` and a memory/status-only follow-up. CI #233 passed build and 26 protocol/security tests but failed the Aspire/Chromium browser refresh test. Gate B remains open; do not claim real-browser BFF validation passed.
- AI-Gateway PR #30's consumer plan already defines both required flows. Its branch must continue to avoid reimplementing OIDC callback plumbing or depending on POC internals; integration waits for a reviewed, compiled public package contract and successful browser gate.
- No PR was merged, no API signature frozen, and no package extracted or published.



This checkpoint supplements the repository-wide CI/CD and governance updates below. Live refs, PR metadata and exact-head runs were checked before this synchronization.

- **PR #29** — `integration/models-dev-catalog-reconciliation` → `integration/consolidated`; open/Draft. HEAD `30fc3b43f8bdc36dbcf87cdd9c6e02a7b6ece84a`; base `ab3a55e019b727b59159267cefe3ef7cecbeff5`; 0 behind. Exact-head Build #1682 and Documentation Governance #225 passed: [Build](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48999510266), [Governance](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48999510277).
- **PR #30** — `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation`; open/Draft. HEAD `05171ae53d779410ccdfa050faf047d731ba1e6c`; base equals PR #29 HEAD. Exact-head Build #1683 and Documentation Governance #226 passed: [Build](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48999528924), [Governance](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48999528890).
- **PR #29 → PR #30:** synchronized; PR #29's complete history is incorporated into PR #30. Neither PR was merged.
- **PR #31** — `governance/auth-gateway-integration-memory` → `main`; remains open and unmerged. Synchronization merge commit: `fbb7cc9cdae7c806ca7deaa0ebe1b051efeb75e3`; first parent is previous PR #31 tip `c17c75a8f60abf7a89e15d77152dc0066538fdd3`, second parent is current `main` HEAD `332b89356cd1169b2783c5e9251a345f4ce3c76c`. This is branch-to-branch only; PR #31 remains open and unmerged. Exact-SHA Global Governance #26 passed: [run #49000960529](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49000960529). GitHub reports the PR mergeable/clean.
- **Safety boundary:** no rebase, force-push, retarget, implementation-PR merge, database migration, GHCR publication or deployment.

The self-updating PR #31 HEAD is intentionally read from live GitHub rather than duplicated in this document.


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


## Auth-Gateway / AI-Gateway integration — live reconciliation 2026-12-12

This update supersedes older cross-project branch and CI snapshots above where they conflict. All references below were checked against live GitHub metadata.

### Auth-Gateway

- POC branch `poc/openiddict-dotnet11` is now at `77931fc000791d0d48b1c334d55e9efa0284b4b1`; the executable browser-backchannel change remains `f934fe252198211d2f6a0844500e930f8fcc5336`.
- CI #233 passed build and 26 protocol/security tests but failed the real Chromium refresh assertion. Root cause was the browser-test BFF calling the primary issuer's injected 50-second refresh delay against a 30-second backchannel timeout. The missing-CSRF logout 400 was expected.
- CI #234 attempts 1–3 failed before any job steps: build/protocol jobs had no steps, Aspire smoke was skipped, and no test evidence was produced. The fix routing only the browser BFF's server-to-server backchannel to the no-delay issuer replica remains **unvalidated**; Gate B is open.
- Architecture PR [#1](https://github.com/marcosbrandi/Auth-Gateway/pull/1) is open/Draft at `cdc0619744c646a3d87220ce276e075999cbb7ae`, targeting `master` at `1c66d9541596971a9bde700d3bfea9b2a1682830`. Its Proposed BFF public contract now includes pre-session consumer identity resolution and explicit one-time account linking bound to the existing local user/session. It remains unapproved; exact signatures are open.

### AI-Gateway consumer integration

- PR [#29](https://github.com/marcosbrandi/AI-Gateway/pull/29) remains open/Draft at `30fc3b43f8bdc36dbcf87cdd9c6e02a7b6ece84a`.
- PR [#30](https://github.com/marcosbrandi/AI-Gateway/pull/30) remains open/Draft at `c0114b7f4d9ca9f7c2e187c8692e9294aaf9bafb`, stacked on PR #29. Its latest exact-head Build #1688 and Documentation Governance #231 were in progress when this snapshot was written; the preceding head `ddd8190021aaa4c9716629e9203de4710f16e1b9` passed Build #1687 and Documentation Governance #230.
- The consumer plan and Auth-Gateway proposal are aligned at the requirements level: validated identity provisioning must complete before BFF session issuance; local identity/roles/activation remain consumer-owned; email is never an account-linking key; linking is one-time and bound to the original local user/session; successful linking preserves the original consumer-local session.
- This alignment is design documentation only. No compiled public API, package extraction, login cutover or merge has occurred.

### Governance PR state

- This PR #31 branch remains open, non-Draft and unmerged, targeting `main` at `332b89356cd1169b2783c5e9251a345f4ce3c76c`.
- Global Governance #31 passed on the previous exact head `fb9a6a3d9276921002c1301b20d1af0ab660f025`. This documentation refresh advances the PR head and therefore requires a new exact-head governance run before merge.
- Preserve PR #29 → PR #30 stacking. Do not merge PR #30 independently or merge PR #31 without explicit authorization.
