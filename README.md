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

Branch ownership is task-specific. The following map is a navigation snapshot; the live refs and PR relationships in [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md) must be rechecked before acting.

| Branch / workstream | Responsibility at the snapshot | Relationship / constraint |
|---|---|---|
| `main` | Global memory, governance, ADR index and repository-wide rules | Not the default implementation branch |
| `integration/consolidated` | Consolidated product/deployment implementation workstream | Owns its own code, CI evidence, README, AGENTS.md and project status |
| `foundation/architecture` | Foundation architecture review baseline | PR #13 targets this branch |
| `integration/free-hosting-architecture` | Free-hosting architecture review work | PR #13 head; do not merge/retarget implicitly |
| `deployment/free-hosting` | Earlier hosting research/workstream | Historical source; preserve as reference |
| `integration/models-dev-catalog-m6` | M6 manual-provider discovery proof | PR #14 targets `integration/consolidated` |
| `feature/models-dev-catalog-persistence` | External catalog persistence and multi-user work | PR #15 targets `integration/consolidated` |
| `fix/pr15-review-followups` | Follow-up fixes for PR #15 | PR #16 is stacked on PR #15; its base is the PR #15 head branch |
| `integration/models-dev-catalog-reconciliation` | Reconciled PR #15/#16 catalog and Playground implementation | PR #29 targets `integration/consolidated`; open, Draft |
| `feature/auth-gateway-integration` | Auth-Gateway consumer identity integration | PR #30 is stacked on PR #29; open, Draft |
| `sync/pr29-into-pr30-2026-12-11` | Completed PR #29 → PR #30 stack synchronization | PR #36 merged through stack-sync commit `506e9666e6f3f6f865eeb8543b3c620039e4c403`; retain as history |
| `governance/pr15-validation-status-2026-12-11` | Global branch/PR status reconciliation | PR #34 open against `main`; documentation-only |
| `governance/global-memory` | Completed global governance change | PR #17 merged into `main`; retain as history |
| `governance/agent-preflight` | Completed preflight change | PR #18 merged into `integration/consolidated`; retain as history |
| `governance/memory-workflow-recovery` | Completed global memory/governance recovery | PR #19 merged into `main`; retain as history |
| `governance/consolidated-memory-sync` | Completed consolidated-branch documentation guard | PR #20 merged into `integration/consolidated`; retain as history |
| `governance/post-merge-memory-snapshot` | Completed post-merge global memory reconciliation | PR #21 merged into `main`; retain as history |
| `governance/finalize-main-snapshot` | Completed final main-HEAD snapshot correction | PR #22 merged into `main`; merge commit `3f2e5bf993db26620bfd68439cafd5b16f76497a` |
| `governance/post-pr22-memory-snapshot` | Post-PR #22 global memory reconciliation | PR #23 open against `main`; documentation-only |

**Never infer task ownership from the default branch, branch name, commit count, recency, or an old conversation.** Select the branch from the requested task, current PR lineage, live refs and its own status document.

## 4. Pull requests and lineage

The authoritative live snapshot is [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md).

Important relationship:
- PR #15: `feature/models-dev-catalog-persistence` → `integration/consolidated`.
- PR #16: `fix/pr15-review-followups` → `feature/models-dev-catalog-persistence`.
- PR #29: `integration/models-dev-catalog-reconciliation` → `integration/consolidated`.
- PR #30: `feature/auth-gateway-integration` → PR #29's branch; it inherits PR #29 through stack-sync merge commit `506e9666e6f3f6f865eeb8543b3c620039e4c403`.
- PR #34: `governance/pr15-validation-status-2026-12-11` → `main`; global documentation-only update.

**PR #16 is a stacked child of PR #15, not an independent PR.** Preserve that base/head relationship unless the repository owner explicitly authorizes a change.

PR #14 is a separate M6 workstream. PR #13 is a separate architecture review against `foundation/architecture`. PR #17, PR #18, PR #19 and PR #20 are already merged governance changes, not open review gates. PR #19 established the global memory and synchronization contract; PR #20 activated the documentation validator/workflow on `integration/consolidated`. PR #21 reconciled the global snapshot after those merges and is itself merged into `main`. PR #22 recorded the resulting `main` merge SHA and closed the self-referential snapshot gap; it merged into `main` at `3f2e5bf993db26620bfd68439cafd5b16f76497a`. No workflow run was found for its exact head or merge commit; it is not CI-verified. PR #23 is the current documentation-only reconciliation PR for the resulting `main` state.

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


## Supplemental live state — 2026-12-11 (PR #29/#30 stack synchronization)

This is the latest cross-branch snapshot. Recheck live PR metadata before any future action.

| PR / branch | Live state |
|---|---|
| PR #15 / `feature/models-dev-catalog-persistence` | Open, Draft; head `7b77e0e294069ae3758b5de8a11707dbe745b023`; original base relationship unchanged; `mergeable=false` |
| PR #16 / `fix/pr15-review-followups` | Open, Draft; head `143fe31065e351ce076e06682a3ce0030f055b24`; stacked on PR #15; `mergeable=false` |
| PR #29 / `integration/models-dev-catalog-reconciliation` | Open, Draft; current head `a21ffa00dca70438e3994393df220b1250fb369f`; targets `integration/consolidated` at `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`; `mergeable=true` |
| PR #30 / `feature/auth-gateway-integration` | Open, Draft; current head `32d32f4026ef6a7487531fe874c2517baab59b0f`; base is PR #29 head `a21ffa00dca70438e3994393df220b1250fb369f`; `mergeable=true` |
| PR #34 / `governance/pr15-validation-status-2026-12-11` | Open, non-Draft, documentation-only; targets `main` |
| PR #35 / #36 | Closed/merged synchronization PRs; PR #35 records PR #29 head as merged into the PR #30 branch; PR #36 records stack-sync merge commit `506e9666e6f3f6f865eeb8543b3c620039e4c403`. Neither targets `integration/consolidated`. |

### PR #29 and PR #30 lineage

- PR #29 reconciliation commit `9df7060ff1a7c0cec4d6ed2599b7384918334a9c` preserves `integration/consolidated` as first parent and the PR #15 + PR #16 reconciliation tree `0a273ff34d34dbe6302503897941e91afda79f33` as second parent. PR #16's exact head is an ancestor of PR #29.
- PR #29's last fully validated checkpoint is `cdc23e6d6cb402cf2078d71aab853cb491c3b224`: [Build #1536](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47648807201) passed 384 tests (0 failed, 0 skipped), 0 warnings / 0 errors, research scripts, FreeLLM semantic diff, production Compose and both production images; [Documentation Governance #102](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47648807302) passed on the same SHA.
- PR #29 test commit `902ceea4a26264f19bd895875a282d9fbdbc02aa` adds explicit assertions that rejected Playground requests do not invoke provider execution: invalid/malformed/non-object requests and unsupported streaming (400), oversized requests with and without Content-Length (413), and invalid body-limit configuration (503). README and project-status closeout advance the branch to `a21ffa00dca70438e3994393df220b1250fb369f`. Exact-head Build #1590 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48859560822)) and Documentation Governance #136 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48859562460)) were created for PR #29 head `a21ffa00dca70438e3994393df220b1250fb369f`, but both ended in `startup_failure` before any job was created. No tests or documentation checks executed and no combined status is present; these runs are not validation.
- PR #30 stack-sync merge commit `506e9666e6f3f6f865eeb8543b3c620039e4c403` has first parent PR #30 pre-sync HEAD `fc1444fbb77a33dd7c5867d4b9a30c6350fb9fd6` and second parent sync branch HEAD `1242078e41c1920e2bddfc4ebd9bd84fdbdfa1a0`, based on PR #29 head `a21ffa00dca70438e3994393df220b1250fb369f`. The merge preserves PR #30's Auth-Gateway identity changes and local-user claim test while incorporating the latest PR #29 regression tests and docs.
- PR #30's last fully validated checkpoint is pre-sync HEAD `fc1444fbb77a33dd7c5867d4b9a30c6350fb9fd6`: [Build #1564](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48313333332) passed 412 tests (0 failed, 0 skipped), 0 warnings / 0 errors, research scripts, FreeLLM semantic diff, production Compose and both production images. Build #1594 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48860710631)) for head `87a14d1fe2713534f13185c8aa09f2464313f79b` and Build #1597 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48861325002)) for head `6ff6ba3bd084e5e7652fdef9a3a8df32b52e24e9` both ended in `startup_failure` before any job was created. No tests executed and no combined status is present. Current PR #30 head `32d32f4026ef6a7487531fe874c2517baab59b0f` has no exact-head workflow run in this session; Build #1564 does not validate the merge or later documentation commits.
- PR #15 and #16 remain unchanged and open/Draft; PR #14 remains a separate M6 workstream. Do not infer that the reconciliation candidate is merged into `integration/consolidated`.

No original PR was marked ready or merged into `integration/consolidated`. No production migration, GHCR publication or production deployment was performed. Real OAuth, upstream credentials, production HTTPS, backup/restore and rollback remain separate validation activities.
