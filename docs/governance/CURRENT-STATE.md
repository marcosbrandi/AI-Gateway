# AI-Gateway — Global Repository State

**Snapshot date:** 2026-11-30 (post-merge reconciliation)  
**Source:** live GitHub branch refs and pull-request metadata queried on this date.  
**Purpose:** navigation and governance snapshot only; revalidate live refs before every task.  
**Authority:** implementation is proven by code/configuration on the owning branch at a verified SHA. This file does not make unmerged PR work part of its base branch.

## Live branch snapshot

| Ref | Live HEAD at snapshot | Responsibility / note |
|---|---|---|
| `main` | `91618b3dbac9bf3c5badc6149a7faed519b1c8a5` | Canonical global memory and governance; includes PR #23 |
| `integration/consolidated` | `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` | Consolidated implementation workstream |
| `foundation/architecture` | `7fee494ef7e74d1fa0ec9817aed9210e131b5543` | Foundation architecture review baseline |
| `integration/free-hosting-architecture` | `25dc28f344f25215c35e4b247828769c1a828cc7` | Head of PR #13 after branch-memory reconciliation |
| `deployment/free-hosting` | `d02eec2981d8fe23c5885ae7ab041267456668bd` | Earlier hosting workstream/reference |
| `integration/models-dev-catalog-m6` | `317d832580209795591f51dfa707877cba38d9a2` | PR #14 M6 proof; reconciled docs to current consolidated baseline |
| `feature/models-dev-catalog-persistence` | `ca2ec53a886da3ca62b61534093bc53f2b6a5796` | Head of PR #15 after branch-specific documentation/guard updates |
| `fix/pr15-review-followups` | `143fe31065e351ce076e06682a3ce0030f055b24` | PR #16 stacked follow-up; includes downgrade-guard correction for providers missing per-user settings |
| `governance/post-merge-memory-snapshot` | `8f0592d5a9b8e0b446db526978c10de94383c9c7` | Completed PR #21 global snapshot correction; merged into `main` |
| `governance/finalize-main-snapshot` | `0c2220e4e751f2c1924ac7d999dd3ef6b311563a` | Completed PR #22 global snapshot correction; merged into `main` at `3f2e5bf993db26620bfd68439cafd5b16f76497a` |
| `governance/post-pr22-memory-snapshot` | `f701b9a0f0b5023aa46db59a1f0f738ae4e84b2e` | Completed PR #23 global snapshot reconciliation; merged into `main` at `91618b3dbac9bf3c5badc6149a7faed519b1c8a5` |
| `governance/post-pr23-memory-snapshot` | Open PR #24 head (read live PR metadata) | Documentation-only reconciliation after PR #23; SHA intentionally not duplicated in this self-updating snapshot |

Other branches exist. This table lists the refs material to the open review chain and current governance snapshot; it is not a complete branch inventory.

`foundation/architecture` is the base review baseline for PR #13. Its project-status document was last updated on 2026-09-30; it is treated as a historical baseline, not the active implementation status. It was not modified in this recovery because changing PR #13's target branch while that review is open would alter the review base. Reconcile it through a separately scoped change if work is assigned there.

## Open pull requests at snapshot

| PR | Head → base | State | Important relationship |
|---|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | `integration/free-hosting-architecture` → `foundation/architecture` | Open, ready for review | Separate legacy/free-hosting architecture review |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | `integration/models-dev-catalog-m6` → `integration/consolidated` | Open, Draft | Separate M6 manual-provider discovery work |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | `feature/models-dev-catalog-persistence` → `integration/consolidated` | Open, Draft | Catalog persistence and multi-user implementation |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | `fix/pr15-review-followups` → `feature/models-dev-catalog-persistence` | Open, Draft | **Stacked child of PR #15; not independent** |
| [#24](https://github.com/marcosbrandi/AI-Gateway/pull/24) | `governance/post-pr23-memory-snapshot` → `main` | Open, ready for review | Post-PR #23 global memory reconciliation; documentation-only |

### Merged governance pull requests

| PR | Head → base | Result |
|---|---|---|
| [#17](https://github.com/marcosbrandi/AI-Gateway/pull/17) | `governance/global-memory` → `main` | Merged; merge commit `cc3ba3a73daaa79427c2269daab956cc523e7c9d` |
| [#18](https://github.com/marcosbrandi/AI-Gateway/pull/18) | `governance/agent-preflight` → `integration/consolidated` | Merged; merge commit `f5737e6fc9d3aa30df23b171b9979dd38adfe1e3` |
| [#19](https://github.com/marcosbrandi/AI-Gateway/pull/19) | `governance/memory-workflow-recovery` → `main` | Merged; merge commit `6904cc298fef123feda2f234d88ad3c2c12e02c0` |
| [#20](https://github.com/marcosbrandi/AI-Gateway/pull/20) | `governance/consolidated-memory-sync` → `integration/consolidated` | Merged; merge commit `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` |
| [#21](https://github.com/marcosbrandi/AI-Gateway/pull/21) | `governance/post-merge-memory-snapshot` → `main` | Merged; merge commit `9bf4a12cb4dabab755d0b4a7e326d7351634a141` |
| [#22](https://github.com/marcosbrandi/AI-Gateway/pull/22) | `governance/finalize-main-snapshot` → `main` | Merged; merge commit `3f2e5bf993db26620bfd68439cafd5b16f76497a` |
| [#23](https://github.com/marcosbrandi/AI-Gateway/pull/23) | `governance/post-pr22-memory-snapshot` → `main` | Merged; merge commit `91618b3dbac9bf3c5badc6149a7faed519b1c8a5` |

PR #17 established the initial global governance layer. PR #18 added mandatory remote preflight to `integration/consolidated`. PR #19 completed the global memory/governance recovery, and PR #20 added automated documentation-contract validation to `integration/consolidated`. All seven PRs (#17–#23) are merged and must not be described as open work.

## Base/head drift that must be respected

PR #14 and PR #15 still record base SHA `9e2e799701a646e3f4759c0193a7ae08d179dd6f`. The live `integration/consolidated` HEAD is now `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` after PR #20 merged. Both PRs have mergeability conflicts and require a fresh merge-base/diff analysis before further review or integration. Re-evaluate the merge base and diff before reviewing or changing either PR; do not assume the old base snapshot is current.

PR #16's recorded base SHA is `68ff254f29dfea5e96a3fe877494ed1a2e0946ca`, while the live PR #15 branch HEAD is `ca2ec53a886da3ca62b61534093bc53f2b6a5796`. This is base drift caused by documentation/workflow updates on PR #15. Preserve the stacked relationship and re-evaluate the merge base before any future review/integration; do not rebase or retarget implicitly.

## PR #15 integration conflict inventory

The common ancestor of PR #15 and `integration/consolidated` is `9e2e799701a646e3f4759c0193a7ae08d179dd6f`. The live target is 35 commits ahead and PR #15 is 177 commits ahead. A file-level comparison identifies eight paths changed on both sides. These are the explicit reconciliation points; the remaining PR #15 paths are not file-level overlaps, but still require semantic review after the base drift is resolved.

| Overlapping path | Reconciliation requirement |
|---|---|
| `.github/workflows/documentation-governance.yml` | Preserve the consolidated target's PR/push triggers and add the PR #15 feature branch and PR #16 stacked-child triggers. Do not replace one branch's workflow scope with the other's. |
| `AGENTS.md` | Combine consolidated repository rules with PR #15/PR #16 preflight and stacked-branch safeguards. Remove stale wording that PR #19 is still pending; PR #19 is merged. |
| `README.md` | Retain the consolidated root README/global-memory handoff and add a clearly labeled PR #15 feature summary. Do not replace the target README with the feature branch's shortened status-only version. |
| `docs/plans/models-dev-catalog-ingestion.md` | Preserve the target's parser contract and historical implementation sections (§§17.13–17.17); append/reconcile PR #15's persistence/importer implementation evidence without erasing the parser history or changing its scope boundary. |
| `docs/project-status.md` | Preserve the consolidated branch's current implementation status and add PR #15 as an in-progress, unmerged feature workstream. Do not present PR #15 implementation as already present in the target. |
| `src/AiGateway.Tests/AiGateway.Tests.csproj` | Keep the target's source catalog and synthetic nested-shapes fixtures; add PR #15's compressed seed and manifest as additional content items. |
| `src/AiGateway.Tests/ModelsDevCatalogParserTests.cs` | Keep the target's Infrastructure parser tests. PR #15 adds another class with the same `AiGateway.Tests.ModelsDevCatalogParserTests` name but tests `AiGateway.Application.Catalog.ModelsDevCatalogParser`; rename the PR #15 test class (for example, `ModelsDevCatalogApplicationParserTests`) so both parser suites remain. |
| `tools/validation/Validate-DocumentationSync.ps1` | Preserve the target's `Active work branch` status contract while accepting the feature branch's `Owning feature branch` label; retain both preflight checks and implementation-to-status diff enforcement. |

The workflow/validator and documentation changes must be tested on the eventual reconciled head. The parser test-class and fixture changes require a full test build. This inventory is a reconciliation plan, not a merge, rebase, cherry-pick, retarget or claim that PR #15 is integrated.

### Additional semantic gate: approved models.dev parser contract

The eight-file inventory is not the whole integration risk. The two branches currently contain separate parsers for the same models.dev v1 source contract:

- The consolidated target has `AiGateway.Infrastructure.ExternalCatalog.ModelsDev.ModelsDevCatalogParser`, with deterministic validation of the approved nested shapes and source-contract rules.
- PR #15 adds `AiGateway.Application.Catalog.ModelsDevCatalogParser`, which implements manifest/hash validation, gzip-seed handling and the import DTO projection.

A review of the PR #15 parser against the approved [M3 mapping contract](https://github.com/marcosbrandi/AI-Gateway/blob/integration/consolidated/docs/plans/models-dev-mapping-contract-v1.md) found material validation/projection gaps:

| Contract area | Approved M3 / consolidated parser | PR #15 application parser |
|---|---|---|
| `modalities` | Requires both `input` and `output`; validates values against `text`, `audio`, `image`, `video`, `pdf` | Allows either array to be absent and accepts arbitrary strings |
| `limit` | Requires `context`; supports optional `input`; requires `output` for provider-model records; accepts non-negative JSON numbers | Projects only `context` and `output`; omits `input`; requires integer values but does not enforce the approved required-member rules |
| `weights` | Requires absolute URL; preserves optional `label`, `format`, and `quantization` | Projects only `label` and `url`; does not enforce the full approved URL/optional-member rules |
| `cost` | Validates the approved cost, `context_over_200k`, and tier shapes and retains cost as reference metadata only | Excludes cost from the projection rather than retaining the approved reference metadata |
| `reasoning_options` | Validates the source v1 discriminated variants and their relationship to `reasoning`, without persisting the field | The reviewed application parser does not implement the approved validation-only rules |

Do not resolve this by merely renaming the duplicate test class. Preserve the PR #15 manifest/provenance and bounded gzip-seed responsibilities, but make its source payload pass through the approved strict parser/contract (or port the same complete validation without divergence) before mapping to persistence DTOs. Cost must remain reference metadata and must never update operational offers, internal economics, free/paid classification, quota or routing. Keep the existing source and synthetic fixtures and test both the strict parser and the import projection. This is a code-level integration gate, not an authorization to expand the catalog contract.


## Validation evidence and limits

- PR #13 current head `25dc28f344f25215c35e4b247828769c1a828cc7`: Build #1423 passed on this exact head (GitHub Actions run [#46519244486](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46519244486)).
- PR #14 current head `317d832580209795591f51dfa707877cba38d9a2`: M6 test and validation documentation remain isolated on the PR branch; no exact-head workflow run was verified. The original test commit `062f460dc55a07f20213d6ae1ac2c204529ee8d4` also has no workflow run found. Its docs were reconciled to the current consolidated README/status/plan baseline without merging or synchronizing histories.
- PR #15 current head `ca2ec53a886da3ca62b61534093bc53f2b6a5796`: Build #1339 passed on the pre-documentation code SHA `68ff254f29dfea5e96a3fe877494ed1a2e0946ca` (build, 303 tests, research scripts, Compose and API/Admin image builds). The subsequent PR #15 branch commits are documentation/workflow-only (including its documentation guard); no exact-current-head run was found.
- PR #16 current head `143fe31065e351ce076e06682a3ce0030f055b24`: Build #1375 passed on earlier code SHA `c90f88942b1010339174283f77c1ae211380758d` (build, tests, research scripts, Compose and API/Admin image builds). Since that run, the branch added a migration downgrade guard for globally enabled providers that lack the legacy master user's per-provider configuration row, plus a regression assertion and documentation updates. No exact-head workflow run was verified for the new code; rerun Build and Documentation Governance before claiming this head validated.
- `integration/consolidated` current HEAD `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`: Build #1398 passed on earlier parser code commit `766595751a6186d9c3a0cf0ad5aa73aa7dc5d2b9`. PR #20's Documentation Governance run #8 and Build #1421 passed on exact PR head `0fa3580f39fbc28abe4a77afe60ef447173adda7`, which was merged as `dc7aab2...`. The merge commit is not the same SHA as the tested PR head; do not claim a push-triggered run for the merge commit without separate evidence.
- PR #19 merged into `main` at `6904cc298fef123feda2f234d88ad3c2c12e02c0`. No workflow run was associated with its exact head; it is documentation/governance-only.
- PR #20 merged into `integration/consolidated` at `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`. Documentation Governance run #8 and Build #1421 both passed on exact PR head `0fa3580f39fbc28abe4a77afe60ef447173adda7` before merge. The merge commit is a new SHA; the PR-head checks are evidence for the reviewed content, not a claim that a push-triggered workflow ran on the merge commit.
- PR #21 merged into `main` at `9bf4a12cb4dabab755d0b4a7e326d7351634a141`. It changed only `README.md` and `docs/governance/CURRENT-STATE.md`. No workflow run was associated with exact PR head `8f0592d5a9b8e0b446db526978c10de94383c9c7` or the merge commit when queried; this documentation-only merge is not CI-verified.
- PR #22 merged into `main` at `3f2e5bf993db26620bfd68439cafd5b16f76497a`. It changed only `README.md` and `docs/governance/CURRENT-STATE.md`. No workflow run was associated with its exact head `0c2220e4e751f2c1924ac7d999dd3ef6b311563a` or merge commit `3f2e5bf993db26620bfd68439cafd5b16f76497a`; this documentation-only merge is not CI-verified.
- PR #23 merged into `main` at `91618b3dbac9bf3c5badc6149a7faed519b1c8a5`. It changed only `README.md` and `docs/governance/CURRENT-STATE.md`. No workflow run was associated with its exact head `f701b9a0f0b5023aa46db59a1f0f738ae4e84b2e` or merge commit `91618b3dbac9bf3c5badc6149a7faed519b1c8a5`; this documentation-only merge is not CI-verified.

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
