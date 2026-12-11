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


## Supplemental live state — 2026-12-11 (PR #15 validation and branch drift)

This update supersedes the earlier PR #15/PR #16 head and validation references above. Live refs were checked on 2026-12-11.

| Ref / PR | Verified state |
|---|---|
| `main` | HEAD `1042aedd535c3742a6a23905e1509d4899a666d9` |
| `integration/consolidated` | HEAD `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` |
| PR #15 / `feature/models-dev-catalog-persistence` | Open, Draft; current head `7b77e0e294069ae3758b5de8a11707dbe745b023`; recorded base `9e2e799701a646e3f4759c0193a7ae08d179dd6f` |
| PR #16 / `fix/pr15-review-followups` | Open, Draft; current head `143fe31065e351ce076e06682a3ce0030f055b24`; base branch remains PR #15's feature branch; recorded base `68ff254f29dfea5e96a3fe877494ed1a2e0946ca` |

### PR #15 exact-SHA validation

- Implementation SHA `a089043c4eb02e619bc042094d4eaaf41a664641` passed selected-ref workflow run [#8](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48854366471).
- The run checked out that exact SHA and passed .NET restore/build, the 10,162-model gzip seed test, 320 automated tests (0 failed, 0 skipped), research-script validation, production Compose validation, and API/Admin production image builds.
- The code SHA includes the Playground request-size/JSON validation correction and its focused TestServer tests.
- Later commits on PR #15 updated branch documentation only; current branch head is `7b77e0e294069ae3758b5de8a11707dbe745b023`. Do not claim run #8 tested these later documentation commits.
- Documentation Governance run [#121](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48854325626) was associated with implementation SHA `a089043c4eb02e619bc042094d4eaaf41a664641` but ended in `startup_failure` before creating a job. The documentation-contract check remains unverified.

### PR #15 / PR #16 integration boundary

- PR #15 targets `integration/consolidated`, whose live HEAD is `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`. Its recorded base and current merge base remain `9e2e799701a646e3f4759c0193a7ae08d179dd6f`. GitHub compare reports `diverged`, 210 commits ahead and 35 behind; PR metadata reports `mergeable=false`.
- PR #16 remains stacked on PR #15. Comparing current PR #15 head `7b77e0e294069ae3758b5de8a11707dbe745b023` with PR #16 head `143fe31065e351ce076e06682a3ce0030f055b24` reports merge base `68ff254f29dfea5e96a3fe877494ed1a2e0946ca`, 64 commits ahead and 51 behind; PR #16 also reports `mergeable=false`.
- Preserve the stacked relationship. Neither PR was marked ready, merged, rebased or retargeted. Resolve base divergence with explicit owner authorization before integration.
- No production migration or deployment was performed. Real OAuth and upstream-provider validation remain deferred.


## Supplemental live state — 2026-12-11 (PR #29/#30 stack synchronization)

This section supersedes the earlier supplemental PR #29/#30 snapshot. Live refs, PR metadata and ancestry were rechecked after the branch-to-branch synchronization.

| Ref / PR | Verified state |
|---|---|
| `main` | HEAD `1042aedd535c3742a6a23905e1509d4899a666d9` at the last read; PR #34 remains open against this base |
| `integration/consolidated` | HEAD `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` |
| PR #15 / `feature/models-dev-catalog-persistence` | Open, Draft; head `7b77e0e294069ae3758b5de8a11707dbe745b023`; recorded base unchanged; `mergeable=false` |
| PR #16 / `fix/pr15-review-followups` | Open, Draft; head `143fe31065e351ce076e06682a3ce0030f055b24`; stacked on PR #15; recorded base unchanged; `mergeable=false` |
| PR #29 / `integration/models-dev-catalog-reconciliation` | Open, Draft; head `a21ffa00dca70438e3994393df220b1250fb369f`; targets `integration/consolidated` at `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`; `mergeable=true` |
| PR #30 / `feature/auth-gateway-integration` | Open, Draft; head `32d32f4026ef6a7487531fe874c2517baab59b0f`; stacked on PR #29 head `a21ffa00dca70438e3994393df220b1250fb369f`; `mergeable=true` |
| PR #34 / `governance/pr15-validation-status-2026-12-11` | Open, non-Draft, documentation-only; targets `main` |
| PR #35 | Closed/merged; branch-to-branch fast-forward ancestry for PR #29 into the PR #30 branch; merge SHA `a21ffa00dca70438e3994393df220b1250fb369f` |
| PR #36 | Closed/merged; branch-to-branch synchronization PR; merge commit `506e9666e6f3f6f865eeb8543b3c620039e4c403` |

### Reconciliation and stack ancestry

- PR #29 reconciliation commit `9df7060ff1a7c0cec4d6ed2599b7384918334a9c` has first parent `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` (the consolidated baseline) and second parent `0a273ff34d34dbe6302503897941e91afda79f33` (the PR #15 + PR #16 reconciliation tree). PR #16's exact head `143fe31065e351ce076e06682a3ce0030f055b24` is an ancestor of PR #29.
- PR #15's current head is not an ancestor of PR #29. The latest Playground body-limit implementation is nevertheless present in PR #29's tree with the same `LimitedReadStream.cs` blob and equivalent endpoint behavior. The remaining test-coverage difference has now been addressed in PR #29.
- PR #29 test commit `902ceea4a26264f19bd895875a282d9fbdbc02aa` adds explicit zero-provider-invocation assertions for rejected/malformed/non-object requests, unsupported streaming, oversized bodies with and without Content-Length, and invalid request-size configuration. README and project-status closeout advance the branch to `a21ffa00dca70438e3994393df220b1250fb369f`.
- PR #29's last fully validated checkpoint is `cdc23e6d6cb402cf2078d71aab853cb491c3b224`: [Build #1536](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47648807201) passed 384 tests (0 failed, 0 skipped), 0 warnings / 0 errors, research scripts, FreeLLM semantic diff, production Compose and both production images; [Documentation Governance #102](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47648807302) passed on the same SHA. Exact-head Build #1590 (`48859560822`) and Documentation Governance #136 (`48859562460`) for head `a21ffa00dca70438e3994393df220b1250fb369f` both ended in `startup_failure` before jobs were created. No tests or documentation checks executed; no combined status is present. Earlier green checks do not validate the new commits.
- PR #30 stack-sync merge commit `506e9666e6f3f6f865eeb8543b3c620039e4c403` has first parent PR #30 pre-sync HEAD `fc1444fbb77a33dd7c5867d4b9a30c6350fb9fd6` and second parent sync branch HEAD `1242078e41c1920e2bddfc4ebd9bd84fdbdfa1a0`, based on PR #29 head `a21ffa00dca70438e3994393df220b1250fb369f`. It preserves PR #30's Auth-Gateway identity work and local-user test claim while incorporating the latest PR #29 tests and documentation.
- PR #30's last fully validated checkpoint is pre-sync HEAD `fc1444fbb77a33dd7c5867d4b9a30c6350fb9fd6`: [Build #1564](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48313333332) passed 412 tests (0 failed, 0 skipped), 0 warnings / 0 errors, research scripts, FreeLLM semantic diff, production Compose and both production images. Build #1594 (`48860710631`) for head `87a14d1fe2713534f13185c8aa09f2464313f79b` and Build #1597 (`48861325002`) for head `6ff6ba3bd084e5e7652fdef9a3a8df32b52e24e9` both ended in `startup_failure` before any job was created. No tests executed and no combined status is present. Current PR #30 head `32d32f4026ef6a7487531fe874c2517baab59b0f` has no exact-head workflow run in this session; Build #1564 does not validate the merge commit or later documentation commits.
- PR #15 and #16 remain open and Draft with their original source branch relationships; PR #14 remains a separate M6 workstream. PR #29 and PR #30 are still Draft; neither has been merged into `integration/consolidated`.

No original PR was marked ready or merged into `integration/consolidated`. No production migration, GHCR publication or production deployment was performed. Real OAuth, upstream credentials, HTTPS, backup/restore and rollback remain separate validation activities.
