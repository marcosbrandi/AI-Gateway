# AI-Gateway

> **Canonical global repository memory and navigation**
>
> Read this file and the linked governance documents before every task and before every continuation (including a short “Siga”). This README records global context and points to the branch that owns implementation details. It is not a substitute for checking live GitHub state.

## 1. Product purpose

AI-Gateway is an OpenAI-compatible AI gateway that gives clients one stable API while discovering providers and models, evaluating offers, quotas and health, and making deterministic routing/fallback decisions.

The Gateway owns routing. Upstream providers and gateways are treated as providers, not as routing authorities.

The repository separates:
- **Product and runtime:** domain, application, API, persistence, provider discovery, catalog, routing, health and quota.
- **Control Plane:** browser-based Admin application.
- **Deployment:** local .NET Aspire orchestration and production Docker/Compose hosting.
- **Research:** provider/model/catalog discovery and candidate evaluation.
- **Real-world validation:** credentialed upstream calls, OAuth, production infrastructure and operational recovery.

## 2. Authority and persistent memory

The repository has two complementary memory layers:

| Information | Canonical source |
|---|---|
| Global repository purpose, rules, branch map, PR lineage and cross-branch status | This `main/README.md` plus `main/docs/governance/` |
| Approved global decisions | Global ADRs indexed by `docs/governance/DECISION-INDEX.md` |
| What a branch actually implements | Code/configuration and CI on that branch at a verified SHA |
| Implementation summary and current work | That branch's `docs/project-status.md` |
| Branch-specific design and execution details | That branch's architecture documents and plans |
| Work-in-progress scope and review state | The owning branch's PR and plan |
| Conversation summaries / assistant memory | Discovery hints only; never authoritative evidence |

**Do not create a second global memory in an implementation branch.** Branch READMEs should be navigation and branch-specific handoff documents that link back to this global memory. They must not redefine global rules or present a stale global branch/PR map as current.

The separate AI-gateway product research notes (including hosted gateway/provider comparisons) are research material, not the canonical memory of this software repository. Do not confuse those documents with this repository's implementation memory.

## 3. Branch map and ownership

The following live snapshot was refreshed on 2026-12-12. Recheck refs and PR metadata before acting; the table is a navigation aid, not a substitute for live verification.

| Branch / workstream | Responsibility | Relationship / constraint |
|---|---|---|
| `main` | Canonical global memory, governance and ADR index; HEAD `41bb616765708c4ffe7238c0d5b57d8c725e2437` | Not the implementation branch; no application Build on main |
| `integration/consolidated` | Consolidated implementation baseline; HEAD `ab3a55e019b727b59159267cefe3ef7cecbeff5b` | Stage 2 and Stage 3 are merged |
| `feature/github-workflow-mcp-2026-12-12` | Superseded standalone MCP attempt; branch retained | PR #45 closed unmerged after choosing the native PR-comment route |
| `feature/pr-comment-workflow-dispatch-2026-12-12` | Owner-authored PR-comment validation trigger; PR #46 head `3d2874c351c4405eff7525ee55adc2f3877d22d8` | Draft PR to `main`; exact PR HEAD is checked before checkout |
| `governance/github-workflow-mcp-2026-12-12` | Global branch/PR map update; PR #47 head `bbbb3e1b18cc11640279f631d0da6c8ccaa35535` | Draft governance PR to `main` |
| `integration/models-dev-catalog-reconciliation` | Models.dev reconciliation; PR #29 head `a21ffa00dca70438e3994393df220b1250fb369f` | PR #29 targets `integration/consolidated`; merge conflict/base drift |
| `feature/auth-gateway-integration` | Auth-Gateway identity mapping; PR #30 head `32d32f4026ef6a7487531fe874c2517baab59b0f` | **Stacked child of PR #29**; base is PR #29 head branch |
| `integration/models-dev-catalog-m6` | Manual-provider discovery proof; PR #14 head `317d832580209795591f51dfa707877cba38d9a2` | Draft PR to `integration/consolidated`; stale base |
| `feature/models-dev-catalog-persistence` | External catalog persistence and multi-user work; PR #15 head `7b77e0e294069ae3758b5de8a11707dbe745b023` | Draft PR to `integration/consolidated`; stale base |
| `fix/pr15-review-followups` | PR #15 follow-up fixes; PR #16 head `143fe31065e351ce076e06682a3ce0030f055b24` | **Stacked child of PR #15**; preserve base/head relationship |
| `integration/free-hosting-architecture` | Free-hosting architecture review; PR #13 head `25dc28f344f25215c35e4b247828769c1a828cc7` | PR #13 targets `foundation/architecture` |
| `foundation/architecture` | Foundation architecture review baseline | PR #13 base |
| `governance/post-pr23-memory-snapshot` | Global memory reconciliation; PR #24 head `c4380a10b892c574d11d72e46736f10049ecab75` | Open PR to `main`; stale base |
| `research/vps-market-review-2026-12-02` | VPS hosting market review; PR #27 head `2aa58cea70c1bb7067fee3dbc79ac62538835d71` | Open PR to `main`; stale base |
| `governance/auth-gateway-integration-memory` | Auth-Gateway integration memory; PR #31 head `552425b41073ed327ae728e88f8e6ee31f9b7193` | Open PR to `main`; divergent base |
| `governance/pr15-validation-status-2026-12-11` | PR #15 validation status; PR #34 head `f03fce7882bd4251cf34535116b7bf1f070d3596` | Open PR to `main`; divergent base |
| `deployment/free-hosting` | Earlier hosting research/workstream | Historical source; preserve as reference |

## 4. Pull requests and lineage

### Open pull requests — refreshed 2026-12-12

| PR | Head → base | State | Current head SHA | Mergeability / relationship |
|---|---|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | `integration/free-hosting-architecture` → `foundation/architecture` | Open, ready | `25dc28f344f25215c35e4b247828769c1a828cc7` | Mergeable; separate architecture review |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | `integration/models-dev-catalog-m6` → `integration/consolidated` | Open, Draft | `317d832580209795591f51dfa707877cba38d9a2` | Not mergeable; base SHA is stale |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | `feature/models-dev-catalog-persistence` → `integration/consolidated` | Open, Draft | `7b77e0e294069ae3758b5de8a11707dbe745b023` | Not mergeable; base SHA is stale |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | `fix/pr15-review-followups` → `feature/models-dev-catalog-persistence` | Open, Draft | `143fe31065e351ce076e06682a3ce0030f055b24` | Not mergeable; stacked on #15 |
| [#24](https://github.com/marcosbrandi/AI-Gateway/pull/24) | `governance/post-pr23-memory-snapshot` → `main` | Open | `c4380a10b892c574d11d72e46736f10049ecab75` | Mergeable; base SHA is stale |
| [#27](https://github.com/marcosbrandi/AI-Gateway/pull/27) | `research/vps-market-review-2026-12-02` → `main` | Open | `2aa58cea70c1bb7067fee3dbc79ac62538835d71` | Mergeable; base SHA is stale |
| [#29](https://github.com/marcosbrandi/AI-Gateway/pull/29) | `integration/models-dev-catalog-reconciliation` → `integration/consolidated` | Open, Draft | `a21ffa00dca70438e3994393df220b1250fb369f` | Not mergeable; base SHA is stale |
| [#30](https://github.com/marcosbrandi/AI-Gateway/pull/30) | `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation` | Open, Draft | `32d32f4026ef6a7487531fe874c2517baab59b0f` | Mergeable; **stacked on #29** |
| [#31](https://github.com/marcosbrandi/AI-Gateway/pull/31) | `governance/auth-gateway-integration-memory` → `main` | Open | `552425b41073ed327ae728e88f8e6ee31f9b7193` | Not mergeable; divergent base |
| [#34](https://github.com/marcosbrandi/AI-Gateway/pull/34) | `governance/pr15-validation-status-2026-12-11` → `main` | Open | `f03fce7882bd4251cf34535116b7bf1f070d3596` | Not mergeable; divergent base |
| [#46](https://github.com/marcosbrandi/AI-Gateway/pull/46) | `feature/pr-comment-workflow-dispatch-2026-12-12` → `main` | Open, Draft | `3d2874c351c4405eff7525ee55adc2f3877d22d8` | Mergeable; native PR-comment validation trigger |
| [#47](https://github.com/marcosbrandi/AI-Gateway/pull/47) | `governance/github-workflow-mcp-2026-12-12` → `main` | Open, Draft | `bbbb3e1b18cc11640279f631d0da6c8ccaa35535` | Mergeable; global branch/PR memory update |

**Preserve both stacked chains:** PR #16 remains based on PR #15's branch; PR #30 remains based on PR #29's branch. Do not retarget, rebase, merge or synchronize either chain implicitly.

PRs #14, #15 and #29 record older `integration/consolidated` base SHAs than its live HEAD `ab3a55e019b727b59159267cefe3ef7cecbeff5b`; they require fresh merge-base/diff analysis. PRs #24, #27, #31 and #34 also record older `main` base SHAs than live `main` HEAD `41bb616765708c4ffe7238c0d5b57d8c725e2437`. Mergeability metadata alone is not approval.

### Recently merged implementation and governance work

- PR #37 — Stage 2 CI security hardening — merged into `integration/consolidated` at `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad`.
- PR #39 — Stage 3 CI efficiency — merged into `integration/consolidated` at `ab3a55e019b727b59159267cefe3ef7cecbeff5b`, preserving its merge ancestry.
- PR #38 — Dependabot configuration — merged into `main`; scheduled updates are configured, not presumed to have executed.
- PRs #33, #40 and #41 — global governance/memory and validator bootstrap — merged into `main`.

PR #45 was closed unmerged as superseded; its branch is retained. PR #46 is the active implementation of the native PR-comment route. PR #47 updates this global branch/PR map. Global Governance passed for PR #46 exact head `3d2874c351c4405eff7525ee55adc2f3877d22d8` ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48972481594)) and PR #47 exact head `bbbb3e1b18cc11640279f631d0da6c8ccaa35535` ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48972576604)). No branch was deleted.
## 4.1 Trigger validation from ChatGPT

The default-branch workflow `.github/workflows/validate-selected-models-dev.yml` accepts an owner-authored comment on any **open pull request**:

```text
/validate-models-dev <exact-current-40-character-PR-head-SHA>
```

The workflow checks that the comment is authored by the repository owner, that the issue is an open PR, that the command contains exactly one 40-character SHA, and that the SHA equals the PR's current HEAD before checking it out. It then runs restore, build, the full test suite, research-script validation, Compose validation and local API/Admin image builds.

The ChatGPT GitHub app can post this PR comment through its existing `add_comment_to_issue` operation. This is the supported trigger path from this conversation; it avoids requiring a missing `workflow_dispatch` connector action, a separate MCP server, OAuth hosting or new credentials. The workflow has only `contents: read` and `pull-requests: read`; it cannot publish GHCR, update the baseline, deploy or migrate.

After PR #46 is merged to `main`, request a validation by asking ChatGPT to comment on the intended PR with the exact current HEAD SHA. Then inspect the resulting Actions run and verify the checkout SHA. A branch update invalidates an earlier SHA; obtain the new PR HEAD and issue a new command.

## 5. Technology and architecture baseline

The current approved technology baseline is recorded in [ADR-001](docs/decisions/ADR-001-dotnet11-aspire17.md):
- .NET 11 / C#
- .NET Aspire 17 for local orchestration
- ASP.NET Core Minimal APIs
- PostgreSQL and EF Core
- Blazor WebAssembly and MudBlazor for Admin
- Docker / Docker Compose and Nginx for production hosting
- GitHub Actions for CI/CD
- PowerShell-oriented Windows development workflow

Aspire is for local orchestration, not the production hosting platform. The hosting comparison/selection record is [vps-hosting-comparison-2026-10-01.md](docs/decisions/vps-hosting-comparison-2026-10-01.md); revalidate prices and infrastructure details before provisioning.

### Core runtime flow

```text
Provider / Model identity
        ↓
Quota / Rate Limits
        ↓
Health / Retirement
        ↓
Routing Eligibility
        ↓
AUTO Router
        ↓
Gateway execution
```

Registration or discovery does not imply valid credentials, operational availability, or AUTO eligibility.

### Security boundaries

- Control Plane authentication and Data Plane Gateway API-key authentication are distinct.
- Gateway API keys authenticate inference callers; they do not grant Admin privileges.
- Never expose secrets or Gateway API keys in Blazor WebAssembly or browser-visible configuration.
- Provider credentials must be encrypted at rest and resolved within the correct ownership boundary.
- Real OAuth, upstream credentials and production security require their designated real-validation phase; deterministic CI is not proof of those external flows.

## 6. Persistent product and engineering rules

- Work in small, reusable vertical slices.
- Keep startup composition small; prefer extension classes over a large `Program.cs`.
- Avoid unnecessary JavaScript; prefer C# and platform-native capabilities.
- Keep UI/application boundaries reusable; do not unnecessarily couple business logic to Blazor.
- Preserve separation between research, discovery, validation, runtime observation and operational policy.
- FreeLLM is a discovery/research sensor only; it must not automatically enable providers or AUTO.
- A provider's free offer does not itself establish runtime eligibility.
- Do not claim credentialed provider, OAuth, production deployment, backup/restore or rollback validation without actual evidence.
- External-service/API-key validations remain deferred to the explicitly designated real-validation phase.
- Diagnose root cause and wider impact before retrying; do not add superficial retry loops or catch-and-ignore behavior.
- Keep secrets out of source control.

## 7. Mandatory workflow

Before **every** task or continuation, including a one-word instruction:
1. Read this live `main/README.md` and the current global governance documents.
2. Identify the requested task and its owning branch.
3. Read the live remote branch ref and exact HEAD SHA.
4. Inspect every open PR involving that branch; record head, base, draft/open state, review state and CI for the exact head SHA. Preserve stacked PRs.
5. Read that branch's `AGENTS.md`, README, `docs/project-status.md`, and relevant architecture/plan documents.
6. Inspect relevant code, configuration, package versions and workflows. Treat the code at the verified SHA as implementation evidence.
7. Report material discrepancies and stop dependent work until they are resolved.

During and after work:
1. Change only the assigned branch.
2. Update that branch's project status and relevant plan/architecture docs whenever implementation, validation, scope or next steps change.
3. Review whether the change affects global decisions, branch ownership, PR lineage, cross-branch status or repository-wide rules.
4. If global memory changes, create a separate reviewable PR to `main`; do not silently copy commits or files between divergent branches.
5. Verify links, references, status wording and exact-SHA CI evidence.
6. Report branch, resulting SHA, changed files, CI evidence and unresolved items. Do not say documentation is synchronized unless it was actually checked.

**A task is not complete while its required branch documentation or global-memory impact remains unresolved.** If a source is unavailable or contradictory, record the limitation and stop rather than guessing.

## 8. Governance and authoritative documents

- [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md) — dated branch/PR/SHA snapshot; always revalidate live refs.
- [BRANCH-STRATEGY.md](docs/governance/BRANCH-STRATEGY.md) — branch authority, PR lineage and synchronization rules.
- [DEVELOPMENT-RULES.md](docs/governance/DEVELOPMENT-RULES.md) — mandatory preflight, closeout and conflict protocol.
- [DOCUMENTATION-SYNC.md](docs/governance/DOCUMENTATION-SYNC.md) — required memory/documentation synchronization contract.
- [DECISION-INDEX.md](docs/governance/DECISION-INDEX.md) — global ADR index.
- [ADR-001](docs/decisions/ADR-001-dotnet11-aspire17.md) — .NET 11 / Aspire 17 baseline.
- [ADR-002](docs/decisions/ADR-002-repository-governance.md) — two-layer repository governance and mandatory preflight.
- [Hosting comparison](docs/decisions/vps-hosting-comparison-2026-10-01.md) — historical comparison/selection record.

---

**Repository memory principle:** start from this global memory, then use the task-owning branch's live code and branch-specific documentation. Neither one replaces the other.


## Historical live PR update — 2026-11-30 (superseded by the 2026-12-12 branch/PR map)

This update supersedes the older PR #23/open-PR snapshot above. The live `main` HEAD is `91618b3dbac9bf3c5badc6149a7faed519b1c8a5`.

- PR #23 is merged into `main` at `91618b3dbac9bf3c5badc6149a7faed519b1c8a5`.
- PR #24 (`governance/post-pr23-memory-snapshot`) is open against `main`; it is a documentation-only reconciliation.
- PR #25 (`ci/manual-models-dev-validation`) is open as a Draft against `main`; it adds a manual selected-ref validation workflow.
- The PR #15 → PR #16 stacked relationship is unchanged. Neither implementation PR was modified by PR #25.

The live PR list and exact branch SHAs must still be rechecked before subsequent work. PR #25's workflow is manual-only and cannot be dispatched until the workflow file is present on the default branch.


## Manual models.dev validation

The existing default-branch workflow currently accepts an owner-authored comment on PR #15 using:

```text
/validate-models-dev <40-character-commit-SHA>
```

PR #46 proposes expanding this trigger to any open PR, while checking that the supplied SHA exactly matches that PR's current HEAD before checkout. **Until PR #46 is merged, the comment trigger remains restricted to PR #15.** After merge, the same command will work on any open PR through the connected GitHub app's comment operation.

The workflow checks out the exact SHA and runs .NET restore/build, the full gzip-seed test, the complete test suite, PowerShell research-script checks, Docker Compose validation, and API/Admin image builds. It has only `contents: read` and `pull-requests: read` permissions and does not publish images or access provider credentials. The existing `workflow_dispatch` entry point remains available for manual UI/API dispatch with a branch, tag, or SHA.



## Historical live PR update — 2026-12-11 (superseded by the 2026-12-12 branch/PR map)

This section supersedes older supplemental PR snapshots above. Live GitHub refs and open PR metadata were rechecked on 2026-12-11 local time. The global main HEAD is **1042aedd535c3742a6a23905e1509d4899a666d9**; the implementation branch integration/consolidated remains at **dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421**.

Open PRs at this refresh:

| PR | Head → base | State / scope |
|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | integration/free-hosting-architecture → foundation/architecture | Open, ready; legacy architecture review |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | integration/models-dev-catalog-m6 → integration/consolidated | Open, Draft; M6 manual-provider discovery |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | feature/models-dev-catalog-persistence → integration/consolidated | Open, Draft; catalog persistence / multi-user |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | fix/pr15-review-followups → feature/models-dev-catalog-persistence | Open, Draft; stacked child of #15 |
| [#24](https://github.com/marcosbrandi/AI-Gateway/pull/24) | governance/post-pr23-memory-snapshot → main | Open, ready; global memory reconciliation |
| [#27](https://github.com/marcosbrandi/AI-Gateway/pull/27) | research/vps-market-review-2026-12-02 → main | Open, ready; hosting research |
| [#29](https://github.com/marcosbrandi/AI-Gateway/pull/29) | integration/models-dev-catalog-reconciliation → integration/consolidated | Open, Draft; catalog reconciliation |
| [#30](https://github.com/marcosbrandi/AI-Gateway/pull/30) | feature/auth-gateway-integration → integration/models-dev-catalog-reconciliation | Open, Draft; stacked on #29 |
| [#31](https://github.com/marcosbrandi/AI-Gateway/pull/31) | governance/auth-gateway-integration-memory → main | Open, ready; global Auth-Gateway integration memory |
| [#33](https://github.com/marcosbrandi/AI-Gateway/pull/33) | ci/restore-main-build-validation → main | Open, ready; global governance validation on main |
| [#34](https://github.com/marcosbrandi/AI-Gateway/pull/34) | governance/pr15-validation-status-2026-12-11 → main | Open, ready; PR #15 validation/stack status |
| [#37](https://github.com/marcosbrandi/AI-Gateway/pull/37) | security/ci-hardening-2026-12-11 → integration/consolidated | Open, ready; Stage 2 CI security hardening |
| [#38](https://github.com/marcosbrandi/AI-Gateway/pull/38) | security/dependabot-target-integration-2026-12-11 → main | Open, ready; Dependabot targeting integration |
| [#39](https://github.com/marcosbrandi/AI-Gateway/pull/39) | ci/efficiency-2026-12-11 → integration/consolidated | Open, ready; Stage 3 CI/CD efficiency |

PR #23 is merged. PR #25 is no longer open. The PR #15 → #16 and PR #29 → #30 stacked relationships must be preserved.

Base/head drift to retain as explicit review gates:
- PRs #14 and #15 still record base SHA 9e2e799701a646e3f4759c0193a7ae08d179dd6f, not the live consolidated HEAD dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421.
- PR #16 remains stacked on PR #15, but its recorded base SHA 68ff254f29dfea5e96a3fe877494ed1a2e0946ca differs from live PR #15 head 7b77e0e294069ae3758b5de8a11707dbe745b023.
- PR #24 records base SHA 91618b3dbac9bf3c5badc6149a7faed519b1c8a5; PRs #27 and #31 record b501f75a924e857982564e590e13c7a4aad9a9cb; all differ from current main 1042aedd535c3742a6a23905e1509d4899a666d9.
- PR #30 is stacked on PR #29 at base SHA a21ffa00dca70438e3994393df220b1250fb369f; preserve that parent-child relationship.

Stage 2 PR #37 and Stage 3 PR #39 are separate review proposals based on integration/consolidated SHA dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421. PR #37 exact head c237d60ad17110913df119a79b58f75b79f8812a passed Build #1614, Documentation Governance #157 and FreeLLM Semantic Diff Validation #17. PR #39 exact head ab22b015e351a243695600f68ac2b318219aa4e7 passed Build #1615, Documentation Governance #158 and FreeLLM Semantic Diff Validation #18. PR #38 separately configures Dependabot on main to target integration/consolidated. None of these PRs is merged by this update. Consult each live PR and exact-head checks before review or integration.


PR #40 is the delivery PR for this snapshot and was opened after the inventory was captured; it is intentionally excluded from the inventory above. Its live metadata is authoritative for its own head/base and review state.


## Supplemental live CI/CD review update — 2026-12-12

This update supersedes the December 11 CI/CD branch relationship and validation statements above. Live PR metadata and exact-head workflow runs were rechecked on December 12.

- **PR #37 — Stage 2 security:** open, unmerged, non-Draft, mergeable. Branch `security/ci-hardening-2026-12-11` → `integration/consolidated`; head `c237d60ad17110913df119a79b58f75b79f8812a`. Exact-head checks passed: [Build #1614](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098804), [Documentation Governance #157](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098816), [FreeLLM Semantic Diff Validation #17](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098885).
- **PR #39 — Stage 3 efficiency:** open, unmerged, non-Draft, mergeable. Branch `ci/efficiency-2026-12-11` → `security/ci-hardening-2026-12-11`; head `b34e83de026d1a365fc35cdea3598317e6ac45a2`. It is deliberately stacked on PR #37; integrate #37 before #39. All exact-head checks passed: [Build #1623](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967248607), [Documentation Governance #165](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967248652), [FreeLLM Semantic Diff Validation #25](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967248628).
- **PR #38 — Dependabot:** remains open, unmerged, non-Draft, mergeable; branch `security/dependabot-target-integration-2026-12-11` → `main`, head `44f3477764bef8169b59f4a3d10868e6506eccd9`. Scheduled version updates target `integration/consolidated`; configuration is not active until merged into `main`.
- **PR #40:** this global governance snapshot remains open and unmerged. Its inventory above is a dated December 11 snapshot, not a live exhaustive PR list; consult GitHub before any subsequent integration.

The former statement that PR #39 was independently based on `integration/consolidated` is superseded. PR #39 now has PR #37 as its base, and its ancestry was reconciled without force-pushing. Both implementation PRs remain open. No merge, GHCR publication, migration, production-secret operation or deployment was performed.


## CI/CD review validation refresh — 2026-12-12

The following supersedes the earlier December 12 supplemental PR #39 head reference above. PR #39 received a documentation-only closeout commit to correct the staged plan and operational references.

- PR #39 current exact head: `1577ed705cbf35f7a025eff51d2ea19aaa1bdff2`, based on PR #37 branch `security/ci-hardening-2026-12-11`.
- Exact-head checks all succeeded: [Build #1625](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48968366418), [Documentation Governance #167](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48968366473), [FreeLLM Semantic Diff Validation #27](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48968366440).
- The Build included restore, Release compilation, tests, research-script validation, Compose validation and local API/Admin production-image builds.
- PR #39 remains open, unmerged, non-Draft and mergeable. PR #37 remains its parent and must be integrated first.
- The code-bearing predecessor head `b34e83de026d1a365fc35cdea3598317e6ac45a2` also passed Build #1623, Documentation Governance #165 and FreeLLM Semantic Diff Validation #25; these are historical predecessor checks, not a substitute for the final-head runs above.

No PR was merged. No GHCR image was published and no deployment or migration was performed.


## Main governance activation — 2026-12-12

PR #33 was merged into `main` at merge commit `f96b3781aa6b1d7c19b2e0c7a4d7b2dd8a622fec`. The Global Governance workflow is now active on the default branch; the push-triggered validation on that merge commit passed as run [#4](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48968929405).

PR #38 and PR #40 were opened before the workflow existed on `main`, so neither received a retroactive pull-request run merely because PR #33 merged. Each PR must produce a new head commit and pass Global Governance on that exact head before integration. PR #38 received a documentation-comment closeout commit to trigger a fresh PR validation. PR #40 receives this state refresh for the same reason.

The implementation stack remains separate: PR #37 Stage 2 precedes PR #39 Stage 3. No implementation PR is merged by this governance update.


Global Governance validator correction: PR #41 was merged into main at `c21f377a3ce5aeed66b224b136d1bc66239dc9bd`. PR validation now runs the trusted validator script from the target branch while checking the PR head's content and exact base-to-head diff. The push-triggered Global Governance run on the merge commit passed ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969296194)). PR #38 and this PR were each advanced with a documentation-only commit after that fix to trigger fresh exact-head validation; their earlier failed runs are retained as historical diagnostics, not current validation results.


## Governance integration progress — 2026-12-12

This section supersedes the earlier supplemental status where it conflicts.

- PR #33 (Global Governance workflow) merged into `main` at `f96b3781aa6b1d7c19b2e0c7a4d7b2dd8a622fec`; its push validation passed.
- PR #41 fixed the validator bootstrap issue by loading the script from the trusted target branch for PR runs. It merged into `main` at `c21f377a3ce5aeed66b224b136d1bc66239dc9bd`; its PR check and the main push check passed.
- PR #38 (Dependabot configuration) merged into `main` at `a4ef5bb1f1677488ddaa9b6194caddb741b74660`. Global Governance passed on exact PR head `7a721ad27291dc3866c1f41b8fa69b8f46a84186` ([run #9](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969349919)); the main push validation after merge also passed ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969403349)). This activates the Dependabot configuration on the default branch; it does not claim that a scheduled update has already run.
- PR #40 is the remaining governance snapshot proposal. Its current content is being refreshed to record these merges and must pass Global Governance on its new exact head before merge.
- Implementation PRs #37 (Stage 2) and #39 (Stage 3) remain open and unmerged. Preserve #37 → #39; do not integrate #39 before #37.
