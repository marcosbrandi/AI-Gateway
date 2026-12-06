# AI-Gateway — Global Repository State

**Snapshot date:** 2026-12-06  
**Source:** live GitHub branch refs, pull-request metadata and exact-SHA GitHub Actions checks queried on 2026-12-06.  
**Purpose:** canonical navigation snapshot; revalidate live refs and checks before every task.  
**Authority:** implementation is proven by code/configuration on the owning branch at a verified SHA. This file does not make unmerged PR work part of its base branch.

## Repository and active implementation state

The repository currently has 23 live branches. The main active implementation chain is:

1. **PR #29 — Models.dev/catalog and multi-user reconciliation.** Branch `integration/models-dev-catalog-reconciliation`, current HEAD `dba1e039dfefb4ccf19a7cf7b6ede2ec6e4e4fe9`, targeting `integration/consolidated` at `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`. Open, Draft. The current HEAD includes a documentation-only status refresh; its code parent `516549730905e9b9f9a73ffd0c81918a765acbc5` passed Build #1494 (384 tests, 0 failed, 0 skipped; restore/build, research scripts, production Compose and API/Admin image builds) and Documentation Governance #92.
2. **PR #30 — Auth-Gateway consumer integration.** Branch `feature/auth-gateway-integration`, current HEAD `e1eda98706265db038c1eb8cf7b1b529b7b693be`, targeting PR #29's branch. Open, Draft. Its recorded base SHA is `516549730905e9b9f9a73ffd0c81918a765acbc5`; PR #29 subsequently advanced to `dba1e039dfefb4ccf19a7cf7b6ede2ec6e4e4fe9` through a status-only documentation commit. This is documented base drift; preserve the stacked relationship and do not rebase/retarget implicitly. Its code parent `01ccec60b88b600bf558612dc58129faac131ea6` passed Build #1526 with 412 tests, 0 failed and 0 skipped, research-script validation, production Compose validation and both production image builds. The new current HEAD is a status-only documentation commit; no check on that new SHA was verified at snapshot time.
3. **PR #31 — global memory and process rules.** Branch `governance/auth-gateway-integration-memory` → `main`, open and ready for review. This PR updates the global branch/PR snapshot and adds a mandatory repository-wide rule requiring persistent memory to be maintained from every development branch. Its head SHA is intentionally not repeated here because this file is updated by that same PR; query the live PR/ref for its current SHA.

PR #29's current HEAD is also a documentation-only status refresh after Build #1494 and Documentation Governance #92 passed on its preceding code SHA. No merge, GHCR publication, production migration or deployment has been performed for PR #29 or #30.

## Live branch inventory

| Branch | Current HEAD | Responsibility / note |
|---|---|---|
| `ci/comment-command-validation` | `205bd57a5d107354c3d3b9b880f7bf7d1c89e5bb` | Historical CI comment-command workflow branch; PR #26 merged |
| `ci/manual-models-dev-validation` | `b8056ee41faf3eae1dbb222ee61020346c92b957` | Historical selected-ref validation workflow branch; PR #25 merged |
| `deployment/free-hosting` | `d02eec2981d8fe23c5885ae7ab041267456668bd` | Earlier free-hosting workstream/reference |
| `feature/auth-gateway-integration` | `e1eda98706265db038c1eb8cf7b1b529b7b693be` | PR #30; stacked on PR #29 |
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
| `integration/models-dev-catalog-reconciliation` | `dba1e039dfefb4ccf19a7cf7b6ede2ec6e4e4fe9` | PR #29; current reconciliation candidate |
| `integration/pr15-pr16-reconciliation` | `0a273ff34d34dbe6302503897941e91afda79f33` | Intermediate PR #15/#16 reconciliation history |
| `main` | `b501f75a924e857982564e590e13c7a4aad9a9cb` | Canonical global memory and governance |
| `research/vps-market-review-2026-12-02` | `2aa58cea70c1bb7067fee3dbc79ac62538835d71` | PR #27 VPS market review |

## Open pull requests and exact relationships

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
- PR #30 recorded base SHA `516549730905e9b9f9a73ffd0c81918a765acbc5`, while live PR #29 branch HEAD is `dba1e039dfefb4ccf19a7cf7b6ede2ec6e4e4fe9` after a status-only documentation commit. Do not rebase/retarget implicitly.
- PR #24 recorded base SHA `91618b3dbac9bf3c5badc6149a7faed519b1c8a5`, while live `main` is `b501f75a924e857982564e590e13c7a4aad9a9cb`. It is an older global-memory snapshot PR and needs review against the current base before any action.
- PR #13 targets the live `foundation/architecture` HEAD; PR #27 and PR #31 target `main` at its current HEAD.

## Exact-SHA CI evidence and boundaries

- **PR #29:** Build #1494 and Documentation Governance #92 both passed on exact code/documentation SHA `516549730905e9b9f9a73ffd0c81918a765acbc5`. Build #1494 reported 384 passed, 0 failed, 0 skipped tests, successful restore/build, research scripts, production Compose validation and API/Admin image builds. The current branch HEAD `dba1e039dfefb4ccf19a7cf7b6ede2ec6e4e4fe9` is a subsequent status-only documentation commit; no exact-HEAD run was verified for it at snapshot time.
- **PR #30:** Build #1526 passed on exact code SHA `01ccec60b88b600bf558612dc58129faac131ea6`, with 412 passed, 0 failed, 0 skipped tests, research scripts, production Compose validation and API/Admin image builds. The current branch HEAD `e1eda98706265db038c1eb8cf7b1b529b7b693be` is a subsequent status-only documentation commit; no exact-HEAD run was verified for it at snapshot time.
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

