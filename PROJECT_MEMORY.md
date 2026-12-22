# AI-Gateway — Canonical Project Memory

> **Canonical global memory:** this file on `master`. The root `README.md` is reserved for product presentation and navigation. Detailed governance policies remain under `docs/governance/`; implementation status and technical detail remain on the owning implementation branch.
>
> **Migration — 2026-12-22:** this file takes over the canonical global-memory role previously held by `README.md`. The original README content and historical records are preserved below, with canonical-source references updated where applicable.
>
> ## Live snapshot — 2026-12-22
>
> - `master`: `5006bfedc4d74b3b6393db5f1af10496b50462be` at pre-migration baseline.
> - `integration/consolidated`: `710d2d2ed60320cc00cc3b0974ba1252c0e67c12`.
> - PR #95: open, non-Draft, `docs/roadmap-2026-12-19` → `integration/consolidated`, head `13740fb3719d72e9b71f8d655d2c739420de3874`. Build run [50633482038](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50633482038) and Documentation Governance run [50633482057](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50633482057) passed on that exact head. The PR remains unmerged.
> - PR #96: open, non-Draft, `docs/readme-roadmap-summary-2026-12-19` → `master`, head `d6045a911029f6371c456168784bbaffc0784401`, recorded base `3de2ad5bb0447e30c2088b2df0d07a94880cd03f`. Global Governance run [50500296022](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50500296022) passed on that exact head. The PR remains untouched and unmerged; its base differs from the live `master` head at this snapshot. Preserve its branch and head/base relationship; do not retarget, rebase, close or merge it as part of this migration.
> - Credentialed provider/OAuth validation, real inference, production migration/deployment and operations remain deferred. FreeLLM automation remains owner-deferred; the reusable worker stays dormant and `models.dev` remains authoritative.
>
> The PR #95 implementation roadmap and PR #96 README summary are separate proposals. Their open state does not make either proposal part of its base branch.

## Historical README memory (preserved from the former canonical README)

> **Live project snapshot — 2026-12-17 (after PR #87 and PR #88):** default branch `master` is at `761051b8fcb6d63163697da96e8b23b6097330c0`; implementation branch `integration/consolidated` is at `710d2d2ed60320cc00cc3b0974ba1252c0e67c12`. PR #88 merged documentation-only at `710d2d2ed60320cc00cc3b0974ba1252c0e67c12`; exact PR head `43c046f14300a52955c11ffcf33c1f23a710bbe1` passed Build run `50139139889` and Documentation Governance run `50139139901`. Post-merge Build run [50168308225](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50168308225) and Documentation Governance run [50168308232](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50168308232) both passed on the exact squash commit. PR #87 merged global memory to `master` at `761051b8fcb6d63163697da96e8b23b6097330c0`; revalidate live refs and exact-SHA CI before every task. PR #82 remains open, non-Draft and explicitly deferred; do not merge or dispatch its FreeLLM scheduler unless the owner resumes that scope. PR #48 remains optional, open Draft, stale/diverged and untouched. The FreeLLM worker remains dormant; `models.dev` remains authoritative. Credentialed provider/OAuth validation and production migration/deployment/operations remain deferred.>

>
> **Live project snapshot — 2026-12-17 (after PR #80, #81, #82 and #83):** default branch `master` is at `5901bdb3347490bfda221725ba42c57e55082a52`; implementation branch `integration/consolidated` is at `895f8043fe39ad054ab1faddc0268b63644ad24b`. PR #80 merged into the implementation branch at `1f78dadb917cabe8eff897ec95d71cbc1cc6fcd4`; its reusable FreeLLM worker is dormant. PR #83 merged documentation-only deferral/handoff updates at `895f8043fe39ad054ab1faddc0268b63644ad24b`; its exact PR head `753ad13f66a7009a365e859ae285a12416f65096` passed `build` and `documentation-contract`. PR #81 merged global memory at `5901bdb3347490bfda221725ba42c57e55082a52`; exact-head governance, CodeQL and Analyze checks passed. PR #82 is open, non-Draft, and explicitly deferred: it proposes a `master` scheduler that would activate FreeLLM scans; do not merge or dispatch it unless the owner resumes that scope. PR #48 remains open Draft, optional, stale/diverged and untouched. `models.dev` remains the primary and authoritative catalog source. Provider-credential/OAuth validation and production migration/deployment/operations remain deferred. See [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md) and the implementation branch's [project status](https://github.com/marcosbrandi/AI-Gateway/blob/integration/consolidated/docs/project-status.md). Revalidate live refs and exact-SHA CI before every task.
>
> **Canonical global repository memory and navigation**
>
> Read this file and the linked governance documents before every task and before every continuation (including a short “Siga”). This README records global context and points to the branch that owns implementation details. It is not a substitute for checking live GitHub state.

> **Cross-branch synchronization rule — adopted 2026-12-12:** by owner decision, the lean materiality-based rule in [DOCUMENTATION-SYNC.md §5A](docs/governance/DOCUMENTATION-SYNC.md) is canonical: global memory is propagated via a separate governance PR when a material cross-branch fact changes (merge; PR opened/closed/retargeted/Draft↔ready; active head/base change; CI verdict on a cited SHA; decision or owner change; branch created/retired), groupable at the milestone/handoff, with no-change conclusions recorded in the task report only. PR #31, whose dated snapshot was absorbed by PR #51/#54 and whose stricter rule text was not adopted, is closed as superseded with its branch preserved.
>
> **PR cleanup — 2026-12-12:** with owner authorization, historical PRs #14/#15/#16 (reconciled via PR #29), superseded PRs #46/#47 (merged PR #49) and stale governance snapshots #24/#34 (superseded by PR #51) were closed unmerged with explanatory comments; all branches are preserved. Remaining open PRs after the PR #31 closure: #13, #27, #43, #44 and #48. Older entries below listing the closed PRs as open are historical snapshots; see [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md).


> **Default branch renamed `main` → `master` — 2026-12-13:** by owner decision, the default branch was renamed from `main` to `master` (same standard as Rockpedia/Auth-Gateway) at head `6c0b7b23`; commit `1e624e3` corrected the `global-governance.yml` trigger to `master`, the ruleset is now `master protection` targeting `master`, and PR #27 was retargeted to `master`. Normative references below now say `master`; dated historical entries that say `main` describe the branch name at that time and are kept as history.
>
> **Dependabot #44 closed via PR #59 — 2026-12-13:** by owner decision, the nine GitHub Actions major updates from PR #44 were applied on a regular branch by PR #59 (exact head `450f4499`, required checks green on that exact head) and merged to `integration/consolidated` (`78e875f2`), because the all-branches ruleset blocks Dependabot rebase/recreate and no ruleset exception was created. PR #44 is closed as superseded, branch preserved. Pages, publish-images and freellm-scan were not exercised by the PR checks; their updated actions remain unproven until their next real run. Open PRs: #13, #27 and #48. See [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md).
>
> **Dependabot treatment — 2026-12-13:** PR #56 (documentation-contract exemption for `dependabot/*`) merged to `integration/consolidated` (`c7e00542`). Dependabot cannot rebase/recreate PR #43/#44 under the all-branches ruleset (force-push and branch deletion blocked), so the 18 NuGet updates from PR #43 were applied on the current consolidated branch by PR #57 and merged (`2fed2c4a`); PR #43 is closed as superseded, branch preserved. PR #44 (Actions majors) stays open for the owner's decision. Open PRs: #13, #27, #44 and #48. See [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md).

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
| Global repository purpose, rules, branch map, PR lineage and cross-branch status | This `master/PROJECT_MEMORY.md` plus `master/docs/governance/` |
| Approved global decisions | Global ADRs indexed by `docs/governance/DECISION-INDEX.md` |
| What a branch actually implements | Code/configuration and CI on that branch at a verified SHA |
| Implementation summary and current work | That branch's `docs/project-status.md` |
| Branch-specific design and execution details | That branch's architecture documents and plans |
| Work-in-progress scope and review state | The owning branch's PR and plan |
| Conversation summaries / assistant memory | Discovery hints only; never authoritative evidence |

**Do not create a second global memory in an implementation branch.** Branch READMEs should be navigation and branch-specific handoff documents that link back to `PROJECT_MEMORY.md` and the applicable governance documents. They must not redefine global rules or present a stale global branch/PR map as current.

The separate AI-gateway product research notes (including hosted gateway/provider comparisons) are research material, not the canonical memory of this software repository. Do not confuse those documents with this repository's implementation memory.

## 3. Current branch map and ownership

Branch ownership remains task-specific. Live refs must be revalidated before work.

| Branch / workstream | Current role | State |
|---|---|---|
| `master` | Canonical global memory, governance and ADR index | Default branch; HEAD recorded in [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md) |
| `integration/consolidated` | Consolidated product and deployment implementation | Current implementation workstream; PR #29, #30, #52 and #64 work is integrated |
| `docs/consolidated-status-2026-12-14` | Implementation-branch documentation reconciliation | PR #67 merged into `integration/consolidated` at `31ac35f7505c7448958975a70cad0667fd0a1015`; branch preserved |
| `docs/fix-agent-governance-master-2026-12-16` | Correct global governance branch references in `AGENTS.md` | PR #70 merged into `integration/consolidated` at `aa575d317ac153b2d1a956cd812759ce5ec1c15f`; branch preserved |
| `ci/include-docs-in-build-validation-2026-12-16` | Run required Build check for documentation-only changes | PR #72 merged into `integration/consolidated` at `61f52e6`; branch preserved |
| `governance/record-pr71-merge-pr72-2026-12-16` | Global-memory follow-up after PR #71 merge and PR #72 CI correction | PR #73 merged into `master` at `5eb8cdb`; branch preserved |
| `governance/record-pr73-merge-2026-12-16` | Global-memory follow-up after PR #73 merge and PR #72 integration | PR #74 merged into `master` at `73cf6b9319c1778ec9e155985926427331c570b7`; branch preserved |

| `governance/record-pr70-and-pr69-2026-12-16` | Global-memory follow-up after PR #69/#70 | PR #71 merged into `master` at `b16f58e`; branch preserved |
| `feature/github-workflow-mcp-2026-12-12` | Optional OAuth-protected GitHub Actions MCP controller | PR #48 open Draft; exact head `cc7f3d4` Build and Documentation Governance passed; branch is stale/diverged from current consolidated HEAD; not activated |
| `workflow/freellm-scan-protected-pr-2026-12-17` | Historical FreeLLM reusable-worker preparation | PR #80 merged into `integration/consolidated` at `1f78dadb917cabe8eff897ec95d71cbc1cc6fcd4`; worker is dormant (`workflow_call` only), with no `master` dispatcher; owner deferred future activation |
| `governance/add-freellm-default-scheduler-2026-12-17` | Default-branch FreeLLM scheduled-discovery dispatcher | PR #82 open, non-Draft, exact head `a2c92bd6b5744b0c7450c63f118ee0b268f67e6a` → `master`; explicitly deferred by owner; do not merge or dispatch unless resumed |
| `feature/auth-gateway-integration` | Historical source branch for identity mapping/provisioning work | PR #30 merged; branch preserved |
| `feature/product-decisions-approval` | Historical source branch for registration/product decisions | PR #64 merged; branch preserved |
| `governance/*` | Historical or current documentation/governance work | Check live PR metadata; merged branches are retained as history |

Do not infer task ownership from branch recency, default status or commit count. Use task scope, live PR lineage and the branch's own instructions/status.

## 4. Pull requests and lineage

The live snapshot in [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md) is authoritative.

- PR #29 delivered the Models.dev catalog ingestion, per-user provider access and Gateway API keys, Dashboard and multi-turn SSE Playground; merged into `integration/consolidated`.
- PR #30 delivered the consumer-side Auth-Gateway identity mapping/provisioning preparation; merged into `integration/consolidated`. It does not connect the OIDC/BFF callback or replace the current login path.
- PR #64 implemented open registration with administrator approval and closed the associated product decisions; merged into `integration/consolidated`.
- PR #65 synchronized those product decisions into global memory; merged into `master`.
- PR #66 preserved the useful content of historical PRs #13 and #27 on `master`; both source PRs were closed unmerged with branches preserved.
- PR #67 reconciled the implementation-branch README and project status; squash-merged into `integration/consolidated` at `31ac35f7505c7448958975a70cad0667fd0a1015` after `build` and `documentation-contract` passed on exact head `b9338281f9bc4f40d41873ee3e06feeee0bc3a0b`.
- PR #48 is an optional open Draft MCP controller proposal. Its current exact head has green Build and Documentation Governance checks, but its base is stale relative to `integration/consolidated`; it is not activated and is not needed for the already available owner-comment workflow trigger.
- PR #80 merged the reusable FreeLLM `workflow_call` worker into `integration/consolidated` at `1f78dadb917cabe8eff897ec95d71cbc1cc6fcd4`; its exact merge commit passed Build, `documentation-contract` and `validate`. The owner deferred this complementary research source; no `master` dispatcher or recurring scan is active.
- PR #83 reconciled the implementation-branch documentation after PR #80 and merged at `895f8043fe39ad054ab1faddc0268b63644ad24b`; its exact PR head passed `build` and `documentation-contract`.
- PR #81 refreshed global memory after PR #80 was opened and merged into `master` at `5901bdb3347490bfda221725ba42c57e55082a52`; exact-head Global Governance, CodeQL and both Analyze checks passed.
- PR #68 refreshed global memory and merged to `master` at `f7141bb`.
- PR #69 reconciled the live global repository map after PR #68; merged to `master` at `59e58f7`.
- PR #70 corrected stale global-branch references in the implementation branch's `AGENTS.md`; squash-merged into `integration/consolidated` at `aa575d317ac153b2d1a956cd812759ce5ec1c15f` after `build` and `documentation-contract` passed on exact head `6be6cc2af7d0959ed82691ec74d33b992deb4ce3`.
- PR #71 recorded the PR #69 merge and PR #70 status in global memory; it was squash-merged into `master` at `b16f58e`.
- PR #72 corrected Build path filters for documentation-only changes and merged into `integration/consolidated` at `61f52e6` after both required checks passed.
- PR #73 recorded the PR #71 merge and PR #72 CI correction; it merged into `master` at `5eb8cdb` after the required global-memory governance check passed.
- PR #74 reconciled the global snapshot after PR #73/#72 and the subsequent #67/#70 merges; it was squash-merged into `master` at `73cf6b9319c1778ec9e155985926427331c570b7` after all four exact-head checks passed.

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
1. Read this live `master/PROJECT_MEMORY.md` and the current global governance documents.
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
4. If global memory changes, create a separate reviewable PR to `master`; do not silently copy commits or files between divergent branches.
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


## Supplemental live PR update — 2026-11-30

This update supersedes the older PR #23/open-PR snapshot above. The live `main` HEAD is `91618b3dbac9bf3c5badc6149a7faed519b1c8a5`.

- PR #23 is merged into `main` at `91618b3dbac9bf3c5badc6149a7faed519b1c8a5`.
- PR #24 (`governance/post-pr23-memory-snapshot`) is open against `main`; it is a documentation-only reconciliation.
- PR #25 (`ci/manual-models-dev-validation`) is open as a Draft against `main`; it adds a manual selected-ref validation workflow.
- The PR #15 → PR #16 stacked relationship is unchanged. Neither implementation PR was modified by PR #25.

The live PR list and exact branch SHAs must still be rechecked before subsequent work. PR #25's workflow is manual-only and cannot be dispatched until the workflow file is present on the default branch.


## Manual models.dev validation

The selected-ref validation workflow can be started from PR #15 by the repository owner using a top-level conversation comment:

```text
/validate-models-dev <40-character-commit-SHA>
```

The command accepts a full commit SHA only. The workflow checks out that exact commit and runs the .NET restore/build, full gzip-seed test, complete test suite, PowerShell research-script checks, Docker Compose validation, and API/Admin image builds. The comment trigger is restricted to PR #15 and the repository owner's GitHub login. The workflow keeps read-only repository permissions and does not publish images or access provider credentials.

The existing Actions `workflow_dispatch` entry point remains available for manual UI/API dispatch with a branch, tag, or SHA.


## Supplemental live PR update — 2026-12-11 (CI/CD review workstreams)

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


## GitHub Actions dispatch from ChatGPT / repository automation

ChatGPT can operate GitHub Actions through the connected GitHub integration. This is a usable capability, not merely a proposed future integration. Use the repository's existing, explicitly authorized trigger before considering new infrastructure.

### Required procedure

1. Read the live repository memory and inspect the target workflow on its default branch. Confirm its triggers, accepted inputs/ref format, authorization conditions and permissions.
2. Identify the owning branch and the exact commit to validate. Prefer a full 40-character SHA when the goal is to validate a particular code state.
3. Use the connected GitHub integration to invoke an existing supported trigger:
   - Prefer `workflow_dispatch` when the workflow exposes it and the GitHub integration supports dispatching that workflow.
   - Otherwise use the repository's documented PR-comment command, if its authorization and scope match the task.
4. Confirm that GitHub accepted the trigger and created a workflow run. Capture its run ID/URL, requested ref and resolved checkout SHA.
5. Poll the run/jobs until completion; inspect failed-step logs when needed. Report success only when the run concludes successfully on the intended SHA.
6. If it fails, diagnose the root cause, make a scoped change on the owning branch, and rerun the same supported validation path. Do not silently change branches or validate a different SHA.
7. If no authorized trigger exists, explain the concrete limitation and propose a repository-native, least-privilege mechanism as a separately reviewable change.

### Current built-in selected-ref validation trigger

The workflow is `.github/workflows/validate-selected-models-dev.yml`. It supports both `workflow_dispatch` and a PR `issue_comment` trigger.

For a comment-triggered run, post this exact top-level comment on **any open PR** in this repository:

```text
/validate-models-dev <40-character-commit-SHA>
```

The comment must be newly created by the repository owner, and the SHA must be exactly 40 hexadecimal characters. The workflow checks out that exact SHA, records the resolved checkout SHA, and runs restore/build, the full test suite (including the committed 10,162-model gzip-seed provenance test), research-script validation, production Compose validation, and local API/Admin Docker image builds. The workflow uses read-only `contents` permission and checkout with `persist-credentials: false`; it does not publish images, access provider credentials, or deploy.

This comment command became available on any open PR after PR #49 merged into `main`. It is the preferred immediate route when ChatGPT needs to validate a selected commit and avoids requiring a custom MCP server, OAuth setup, browser automation, or new credentials.

### Boundaries

- This does **not** mean ChatGPT can dispatch every arbitrary workflow. A workflow must expose a supported trigger, and the connected GitHub integration must have the necessary permission.
- Do not invent workflow names, inputs, commands, SHA values, run IDs or success states.
- Do not build or activate a separate MCP service merely to perform a task already supported by an existing repository trigger.
- The optional OAuth-protected GitHub Workflow MCP proposal in PR #48 is separate work; it is not required for the comment-command validation path.


## Live state refresh — 2026-12-12 (evening; supersedes earlier snapshots)

This section supersedes every earlier branch/PR snapshot above where they conflict. Live refs and open PR metadata were rechecked on 2026-12-12 (America/Sao_Paulo) after PR #53 merged. `main` is at `ef629eb6046309f039e440f76925af28276fddee`; the implementation branch `integration/consolidated` is at `7f602e20a6fe1ae2f6b31f637433bd175377c886`. The repository has 49 branches and 15 open PRs; the full inventory, heads and relationships are in [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md).

### Merged on 2026-12-12

- **PR #29** (`integration/models-dev-catalog-reconciliation` → `integration/consolidated`, merge commit `ad9b3cd27eff938f615dbb2d1d5699333ad7cb0a`, branch retained): complete Models.dev catalog ingestion with the 10,162-model offline seed, multi-user provider access, per-owner Gateway API keys, Dashboard and multi-turn SSE Playground. The unlock included a real Nginx proxy fix (`3e9f222f`): with a variable `proxy_pass` URI the location prefix was not substituted and same-origin API paths reached the API as `/`. Post-merge Build and Documentation Governance passed on the exact merge SHA. This does not establish production readiness: real OAuth, credentialed provider inference, production migration/deployment, HTTPS, backup/restore and rollback remain deferred (issue #8).
- **PR #52** (`fix/security-audit-high-findings` → `integration/consolidated`, merge commit `7f602e20a6fe1ae2f6b31f637433bd175377c886`, branch retained): fixes for the three high findings of the 2026-12-12 security audit (below). Post-merge `build` and `documentation-contract` passed on the exact merge SHA.
- **PR #53** (`governance/security-community-files-2026-12-12` → `main`, merge commit `ef629eb6046309f039e440f76925af28276fddee`, branch retained): `SECURITY.md`, `CONTRIBUTING.md`, `.github/CODEOWNERS` (ownership routing only) and issue/PR templates. Post-merge Global Governance and CodeQL passed on the exact merge SHA.

### Security state — 2026-12-12

- A read-only security audit covered all branches and the full Git history: **no critical finding and no real secret anywhere in history**. The three high findings were SSRF/credential leak via provider `baseUrl` and redirects, open registration with zero rate limiting, and the DEV bypass/AppHost known defaults not failing closed outside Development. PR #52 fixed all three in `integration/consolidated`: `ProviderEndpointGuard` (HTTPS required, explicit local allowlist only in Development, private/metadata IP and DNS-rebinding blocking, no automatic redirects, endpoint-path traversal rejected), configurable rate limiting and per-account creation limits **without closing registration**, and explicit DEV-bypass opt-in with AppHost/API failing closed outside Development. The Playground rate-limit partition is by authenticated user; `/v1/*` partitions by remote IP plus key hash.
- The numeric limits (auth 20/min per IP, account 120/min, expensive 30/min, gateway/playground 60/min; 20 active API keys and 100 provider credentials per account) and the local-provider allowlist contents are **conservative proposals/defaults, not recorded owner decisions**. Whether registration stays open is a pending owner product decision.
- Repository settings were brought to the same standard as the sibling projects (Rockpedia/Auth-Gateway) on 2026-12-12: active rulesets `main protection` (PR required, 0 required approvals, required check `Validate global memory and governance`, force-push/deletion blocked) and `integration/consolidated protection` (PR required, 0 required approvals, required checks `build` and `documentation-contract`, force-push/deletion blocked), with the pre-existing `Admin` ruleset (deletion/force-push blocked on all branches, Copilot review) retained; Actions workflow permissions read-only; fork workflow approval required for all external contributors; allowed actions restricted with full-SHA pinning required; private vulnerability reporting, dependency graph, Dependabot alerts and security updates, secret scanning with push protection, and CodeQL default setup (Actions and C#) enabled. Zero open Dependabot/secret-scanning/code-scanning alerts were reported at verification time while the initial scans were still running; recheck live alerts before relying on that count.
- Medium/low audit findings remain open for a later phase (master-key KDF/rotation/AAD, executor timeout/response-cap/header policy, global provider health, TLS/compose hardening, session lifetime/revocation, API-key expiry/scopes). They are not fixed by PR #52/#53 and must not be described as closed.

### Auth-Gateway (coupled project) — verified 2026-12-12

- Auth-Gateway architecture PR #1 merged into its `master` on 2026-12-12 (`ca0b31d1`); the merge registered the proposed architecture and did not by itself approve the Proposed contracts. Gate B (real Chromium Blazor/BFF) is closed: POC CI #236 passed all jobs on exact head `4a17dbc6` of `poc/openiddict-dotnet11`.
- Owner decisions recorded in Auth-Gateway since: ADR-003 OIDC core **Accepted** without fixing upstream providers (its "Not decided" list remains the open queue); **OpenIddict** (7.x line, floor 7.10.1) selected as the issuer library; SPA clients are credentialed-only with an administrative block; token/session lifecycle decisions (item 4) recorded. None of this approves the remaining Proposed BFF contract points, freezes `AuthGateway.Bff` signatures, or authorizes schema/packages/deployment.
- On this side, PR #30 (identity mapping: exact `iss`+`sub`, provisioning, local claim, fail-closed claim transformation) remains open/Draft, stacked on the now-merged PR #29 branch at recorded base `30fc3b43f8bdc36dbcf87cdd9c6e02a7b6ece84a`, head `c0114b7f4d9ca9f7c2e187c8692e9294aaf9bafb`. It does not connect the OIDC/BFF callback and does not replace the current Google/GitHub login. Retarget/sync to `integration/consolidated` is pending owner authorization; earlier simulation expected only documentation conflicts (`README.md`, `docs/project-status.md`), which must be re-verified live before acting.

### Open work and pending owner decisions

- PR #30 retarget/sync; PR #31 fate (its cross-branch memory-synchronization rule proposal is not absorbed by this refresh — see CURRENT-STATE); research PR #27 and legacy review PR #13 (fate is a separate owner decision); historical/superseded/stale PRs #14/#15/#16/#24/#34/#46/#47 were closed in the 2026-12-12 cleanup with branches preserved; optional MCP PR #48 (activation needs its own security checklist); Dependabot PRs #43/#44 (exact-head `build` green, `documentation-contract` failing at this snapshot).
- Owner product decisions pending: open registration, rate/creation limit values, local-provider allowlist. Real credential/OAuth/production validation remains deferred (issue #8); FreeLLM rescan tracking is issue #2.
- This governance refresh (PR #51) does not merge, retarget, close or delete any branch/PR and does not authorize production operations. Its own merge is an owner decision.

## Rockpedia ecosystem membership — owner-confirmed (2026-12-22)

This repository is an active component of the **Rockpedia ecosystem**. The
complete active component set is:

- **Rockpedia** — central catalog/product.
- **Auth-Gateway** — shared authentication component.
- **MusicHub** — reusable music-provider integration and discovery component.
- **AI-Gateway** — AI gateway component.
- **Sentinel** — marketplace-monitoring component.

This is an ecosystem-membership statement, not a claim that every component
has a direct runtime dependency on every other component. Each repository
retains its own product scope and authoritative project decisions; cross-repo
dependencies and integration contracts must be explicit and verified.

**Out of scope:** Forge is not part of the Rockpedia ecosystem or this
ecosystem-governance scope. A possible future adaptation of Forge to shared
practices would require a separate decision and does not make it a current
member. Historical/reference repositories RockLibV2, RockLib-V1, RockLibNew
and RockCatalog are not active ecosystem components.

When consulting or updating cross-repository context, use this exact
five-repository membership list. Do not infer membership from architectural
similarity, shared tooling, or historical lineage.
