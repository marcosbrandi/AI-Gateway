# AI-Gateway — Global Repository State

**Snapshot date:** 2026-12-12  
**Source:** live GitHub branch refs and PR metadata queried on this date.  
**Purpose:** current branch/PR navigation and governance snapshot; revalidate live refs before every task.  
**Authority:** implementation is proven by code/configuration on the owning branch at a verified SHA. An open PR does not make its work part of the base branch.

## Live branch snapshot

| Ref | Live HEAD | Responsibility / note |
|---|---|---|
| `main` | `41bb616765708c4ffe7238c0d5b57d8c725e2437` | Canonical global memory and governance; no application Build |
| `integration/consolidated` | `ab3a55e019b727b59159267cefe3ef7cecbeff5b` | Consolidated implementation baseline; Stage 2 and Stage 3 merged |
| `feature/github-workflow-mcp-2026-12-12` | `a0eb4e430bd3185163c2e1ccea77fe877873d41e` | Superseded standalone MCP attempt; PR #45 closed unmerged; branch retained |
| `feature/pr-comment-workflow-dispatch-2026-12-12` | `3d2874c351c4405eff7525ee55adc2f3877d22d8` | PR #46 head; native owner-comment validation trigger to main |
| `governance/github-workflow-mcp-2026-12-12` | See live PR #47 head | Self-updating global branch/PR map snapshot |
| `integration/models-dev-catalog-reconciliation` | `a21ffa00dca70438e3994393df220b1250fb369f` | PR #29 head; base is integration/consolidated |
| `feature/auth-gateway-integration` | `32d32f4026ef6a7487531fe874c2517baab59b0f` | PR #30 head; stacked on PR #29 |
| `integration/models-dev-catalog-m6` | `317d832580209795591f51dfa707877cba38d9a2` | PR #14 head |
| `feature/models-dev-catalog-persistence` | `7b77e0e294069ae3758b5de8a11707dbe745b023` | PR #15 head |
| `fix/pr15-review-followups` | `143fe31065e351ce076e06682a3ce0030f055b24` | PR #16 head; stacked on PR #15 |
| `integration/free-hosting-architecture` | `25dc28f344f25215c35e4b247828769c1a828cc7` | PR #13 head |
| `foundation/architecture` | `7fee494ef7e74d1fa0ec9817aed9210e131b5543` | PR #13 base |
| `governance/post-pr23-memory-snapshot` | `c4380a10b892c574d11d72e46736f10049ecab75` | PR #24 head |
| `research/vps-market-review-2026-12-02` | `2aa58cea70c1bb7067fee3dbc79ac62538835d71` | PR #27 head |
| `governance/auth-gateway-integration-memory` | `552425b41073ed327ae728e88f8e6ee31f9b7193` | PR #31 head |
| `governance/pr15-validation-status-2026-12-11` | `f03fce7882bd4251cf34535116b7bf1f070d3596` | PR #34 head |

This is not a complete branch inventory. Historical source branches remain intact.

## Open pull requests

| PR | Head → base | State | Exact head | Mergeability / relationship |
|---|---|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | `integration/free-hosting-architecture` → `foundation/architecture` | Open, ready | `25dc28f344f25215c35e4b247828769c1a828cc7` | Mergeable; separate architecture review |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | `integration/models-dev-catalog-m6` → `integration/consolidated` | Open, Draft | `317d832580209795591f51dfa707877cba38d9a2` | Not mergeable; stale base |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | `feature/models-dev-catalog-persistence` → `integration/consolidated` | Open, Draft | `7b77e0e294069ae3758b5de8a11707dbe745b023` | Not mergeable; stale base |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | `fix/pr15-review-followups` → `feature/models-dev-catalog-persistence` | Open, Draft | `143fe31065e351ce076e06682a3ce0030f055b24` | Not mergeable; stacked child of #15 |
| [#24](https://github.com/marcosbrandi/AI-Gateway/pull/24) | `governance/post-pr23-memory-snapshot` → `main` | Open | `c4380a10b892c574d11d72e46736f10049ecab75` | Mergeable; stale base |
| [#27](https://github.com/marcosbrandi/AI-Gateway/pull/27) | `research/vps-market-review-2026-12-02` → `main` | Open | `2aa58cea70c1bb7067fee3dbc79ac62538835d71` | Mergeable; stale base |
| [#29](https://github.com/marcosbrandi/AI-Gateway/pull/29) | `integration/models-dev-catalog-reconciliation` → `integration/consolidated` | Open, Draft | `a21ffa00dca70438e3994393df220b1250fb369f` | Not mergeable; stale base |
| [#30](https://github.com/marcosbrandi/AI-Gateway/pull/30) | `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation` | Open, Draft | `32d32f4026ef6a7487531fe874c2517baab59b0f` | Mergeable; stacked child of #29 |
| [#31](https://github.com/marcosbrandi/AI-Gateway/pull/31) | `governance/auth-gateway-integration-memory` → `main` | Open | `552425b41073ed327ae728e88f8e6ee31f9b7193` | Not mergeable; divergent base |
| [#34](https://github.com/marcosbrandi/AI-Gateway/pull/34) | `governance/pr15-validation-status-2026-12-11` → `main` | Open | `f03fce7882bd4251cf34535116b7bf1f070d3596` | Not mergeable; divergent base |
| [#46](https://github.com/marcosbrandi/AI-Gateway/pull/46) | `feature/pr-comment-workflow-dispatch-2026-12-12` → `main` | Open, Draft | `3d2874c351c4405eff7525ee55adc2f3877d22d8` | Mergeable; native PR-comment validation trigger |
| [#47](https://github.com/marcosbrandi/AI-Gateway/pull/47) | `governance/github-workflow-mcp-2026-12-12` → `main` | Open, Draft | See live PR head (self-updating snapshot branch) | Global branch/PR memory update |

### Stacked PR constraints

- PR #16 is a child of PR #15. Preserve its base/head relationship.
- PR #30 is a child of PR #29. Preserve its base/head relationship.
- PR #14, #15 and #29 record base SHAs older than live `integration/consolidated` HEAD `ab3a55e019b727b59159267cefe3ef7cecbeff5b`; perform fresh merge-base/diff analysis before review or integration.
- PR #24, #27, #31 and #34 record base SHAs older than live `main` HEAD `41bb616765708c4ffe7238c0d5b57d8c725e2437`; refresh their diffs before review or integration.
- PR #45 was closed unmerged as superseded by PR #46; its branch remains intact. No branch was deleted. PR #46 is the active implementation. Mergeability metadata is not approval.

## Merged implementation and governance work

- PR #37 — Stage 2 CI security hardening — merged into `integration/consolidated` at `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad`.
- PR #39 — Stage 3 CI efficiency — merged into `integration/consolidated` at `ab3a55e019b727b59159267cefe3ef7cecbeff5b`, preserving the two-parent merge ancestry.
- PR #38 — Dependabot configuration — merged into `main`; scheduled version updates are configured, not presumed to have run.
- PRs #33, #40 and #41 — global governance/memory and validator bootstrap — merged into `main`.

Post-merge validation passed on exact implementation HEAD `ab3a55e019b727b59159267cefe3ef7cecbeff5b`:
- Build #1632 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48970230254)).
- Documentation Governance #174 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48970230178)).
- FreeLLM Semantic Diff Validation #34 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48970230189)).

## ChatGPT-triggered PR validation — PR #46

PR #46 (`feature/pr-comment-workflow-dispatch-2026-12-12`) expands the existing `/validate-models-dev <SHA>` issue-comment trigger from PR #15 to any open pull request. Only the repository owner can invoke it, and the workflow verifies the supplied 40-character SHA against the PR's live HEAD before checkout. The workflow's GitHub token is limited to `contents: read` and `pull-requests: read`.

The existing validation pipeline then runs restore, build, full tests, research-script validation, Compose validation and local API/Admin image builds. It does not publish GHCR, update the FreeLLM baseline, deploy or migrate. ChatGPT can trigger it using the already-connected GitHub app's `add_comment_to_issue` operation.

PR #46 is open as a Draft, base `main`, exact head `3d2874c351c4405eff7525ee55adc2f3877d22d8`. Global Governance run #48972481594 passed on that exact head ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48972481594)). The comment-trigger path cannot be exercised until PR #46 is merged because GitHub evaluates `issue_comment` workflows from the default branch.

PR #45, the separate .NET MCP server attempt, was closed unmerged as superseded. Its branch is retained for historical reference. No GitHub App, OAuth provider, private key, MCP bearer token or hosting resource was created.

PR #47 updates this canonical state snapshot. Global Governance run #48972576604 passed on the preceding PR #47 snapshot head `bbbb3e1b18cc11640279f631d0da6c8ccaa35535` ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48972576604)); the final snapshot commit requires its own fresh check.

