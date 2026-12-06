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
| `integration/models-dev-catalog-reconciliation` | Models.dev catalog / Playground reconciliation and multi-user integration baseline | PR #29 targets `integration/consolidated`; current head is the base of stacked PR #30 |
| `feature/auth-gateway-integration` | Prepare AI-Gateway as an Auth-Gateway consumer | PR #30 is stacked on PR #29; do not retarget or merge independently without review |
| `governance/auth-gateway-integration-memory` | Global memory update for the Auth-Gateway workstream | PR #31 → `main`; documentation-only, self-updating snapshot branch |
| `foundation/architecture` | Foundation architecture review baseline | PR #13 targets this branch |
| `integration/free-hosting-architecture` | Free-hosting architecture review work | PR #13 head; do not merge/retarget implicitly |
| `deployment/free-hosting` | Earlier hosting research/workstream | Historical source; preserve as reference |
| `integration/models-dev-catalog-m6` | M6 manual-provider discovery proof | PR #14 targets `integration/consolidated` |
| `feature/models-dev-catalog-persistence` | External catalog persistence and multi-user work | PR #15 targets `integration/consolidated` |
| `fix/pr15-review-followups` | Follow-up fixes for PR #15 | PR #16 is stacked on PR #15; its base is the PR #15 head branch |
| `governance/global-memory` | Completed global governance change | PR #17 merged into `main`; retain as history |
| `governance/agent-preflight` | Completed preflight change | PR #18 merged into `integration/consolidated`; retain as history |
| `governance/memory-workflow-recovery` | Completed global memory/governance recovery | PR #19 merged into `main`; retain as history |
| `governance/consolidated-memory-sync` | Completed consolidated-branch documentation guard | PR #20 merged into `integration/consolidated`; retain as history |
| `governance/post-merge-memory-snapshot` | Completed post-merge global memory reconciliation | PR #21 merged into `main`; retain as history |
| `governance/finalize-main-snapshot` | Completed final main-HEAD snapshot correction | PR #22 merged into `main`; merge commit `3f2e5bf993db26620bfd68439cafd5b16f76497a` |
| `governance/post-pr22-memory-snapshot` | Post-PR #22 global memory reconciliation | PR #23 open against `main`; documentation-only |

**Never infer task ownership from the default branch, branch name, commit count, recency, or an old conversation.** Select the branch from the requested task, current PR lineage, live refs and its own status document.

## 4. Pull requests and lineage

The authoritative, dated live snapshot is [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md). It lists every live branch, active PR, exact head/base relationship and validation boundary. Recheck GitHub before every action; this document is a snapshot, not a substitute for live refs.

Active implementation/review chain:
- PR #29: `integration/models-dev-catalog-reconciliation` → `integration/consolidated`. It reconciles the Models.dev catalog, multi-user provider access, Dashboard and multi-turn Playground. It remains open and Draft.
- PR #30: `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation`. It prepares the consumer-side identity mapping/provisioning for Auth-Gateway. It remains open and Draft and is **stacked on PR #29**.
- PR #30's recorded base SHA is `516549730905e9b9f9a73ffd0c81918a765acbc5`; PR #29 has since advanced to `dba1e039dfefb4ccf19a7cf7b6ede2ec6e4e4fe9) with a status-only documentation commit. This is documented base drift. Preserve the stack; do not rebase or retarget implicitly.
- PR #31: `governance/auth-gateway-integration-memory` → `main`. It updates this global memory and the repository-wide maintenance rules; it is documentation-only.
- PR #15 → PR #16 remains a separate historical stacked chain. PR #16 targets the PR #15 branch, not `integration/consolidated`.
- PR #14 is a separate manual-provider-discovery workstream; PR #13 is a separate free-hosting architecture review against `foundation/architecture`.
- PR #24 is an older global-memory snapshot PR whose recorded base is behind current `main`; PR #27 is the VPS market-review PR.

Merged governance/history PRs: #17, #18, #19, #20, #21, #22 and #23. Merged CI workflow PRs: #25 and #26. PR #28 reconciled PR #16 follow-ups into the reconciliation workstream. Their branches remain in the repository as history; do not treat them as active implementation targets merely because they still exist.

Never merge, rebase, cherry-pick, retarget, close or delete branches/PRs without explicit authorization. Preserve all stacked relationships and report base drift before any dependent action.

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

During and after work — mandatory persistent-memory maintenance from every development branch:
1. Change only the assigned branch.
2. Update that branch's `docs/project-status.md` and relevant plan/architecture docs whenever implementation, validation, scope or next steps change.
3. At every meaningful milestone, before handing off, before switching workstreams and before declaring a task complete, assess the effect on global memory. This rule applies regardless of which branch is being developed; no implementation branch is exempt.
4. When a branch's implementation state, exact HEAD, CI evidence, pending/deferred work, ownership, dependency, PR state or head/base relationship materially changes, update the canonical global memory on a separate governance branch/PR targeting `main`. Update `README.md` for navigation/rules and `docs/governance/CURRENT-STATE.md` for the dated branch/PR/SHA snapshot. Keep detailed implementation facts in the owning branch's status/plan and link to them from global memory.
5. If the global memory PR is already open, update that PR when it is the correct workstream; otherwise create a new separate governance PR. Never silently copy commits or files between divergent branches.
6. Preserve unmerged work as in progress; a green build or open PR does not make its implementation part of the target branch.
7. Verify links, references, status wording and exact-SHA CI evidence. State clearly when a docs-only commit has advanced a branch beyond the code SHA tested by CI.
8. Report branch, resulting SHA, changed files, global-memory PR, CI evidence and unresolved items. Do not say documentation is synchronized unless it was actually checked.

**A task is not complete while its branch memory and required global-memory propagation remain unresolved.** If a source is unavailable or contradictory, record the limitation and stop rather than guessing.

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


## Supplemental live state — 2026-12-06 (Auth-Gateway consumer integration)

This section supersedes conflicting branch and PR entries in earlier snapshots above. It is a focused update to the live workstreams verified for the Auth-Gateway consumer integration; recheck refs and checks before future work.

| Ref / PR | Verified state |
|---|---|
| `main` | HEAD `b501f75a924e857982564e590e13c7a4aad9a9cb` |
| `integration/consolidated` | HEAD `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` |
| PR #24 | Open, ready for review; `governance/post-pr23-memory-snapshot` → `main`; recorded base SHA `91618b3dbac9bf3c5badc6149a7faed519b1c8a5` is behind current main |
| PR #27 | Open, ready for review; `research/vps-market-review-2026-12-02` → `main`; base matches current main |
| PR #29 | Open, Draft; `integration/models-dev-catalog-reconciliation` → `integration/consolidated`; head `516549730905e9b9f9a73ffd0c81918a765acbc5`; Build and Documentation Contract checks passed on this exact head |
| PR #30 | Open, Draft; `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation`; head `0688d02687540db608be7872da7404fbcc517b57`; stacked child of PR #29 |
| PR #31 | Open, ready for review; `governance/auth-gateway-integration-memory` → `main`; documentation-only update of this live branch/PR snapshot |

PR #30 is a separate consumer-integration workstream. It preserves PR #29's Models.dev/Playground scope and uses PR #29's current head as its base. The PR #30 branch must remain stacked until the repository owner chooses the consolidation sequence. Do not merge, rebase or retarget either PR implicitly.

For PR #30, Build #1513 passed compilation, tests, research-script validation and production Compose validation on implementation head `2e6c5ae9afe4a80444bfcf78c4964ae103c31f40`; the API/Admin image build steps were still running. Build #1514 passed compilation, automated tests, research-script validation and production Compose validation on implementation head `5f4089fd7e64c21b0486e07a11a52b7f9a211266`; its API image build was still running. The current head `0688d02687540db608be7872da7404fbcc517b57` adds a documentation clarification separating provider-wizard JSON from BFF runtime settings; Build #1516 has not yet completed on that exact head. Exact-head full CI is not yet complete.
