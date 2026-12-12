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


## Supplemental live state — 2026-12-06 (verified repository snapshot)

The full live inventory, all 23 branch HEADs, open PR relationships, base drift, exact-SHA CI evidence and remaining validation boundaries are maintained in [docs/governance/CURRENT-STATE.md](docs/governance/CURRENT-STATE.md). That file supersedes stale branch/PR snapshots elsewhere in this README; always query live refs before acting.

Current implementation chain:
- **PR #29:** `integration/models-dev-catalog-reconciliation` → `integration/consolidated`, open/Draft. HEAD `cdc23e6d6cb402cf2078d71aab853cb491c3b224`; Build #1536 and Documentation Governance #102 passed on that exact SHA.
- **PR #30:** `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation`, open/Draft. Its merge commit `91580b5d4fbd7f02689d400e7885e4a23a807599` has PR #30's prior head as first parent and PR #29's head as second parent. Current branch HEAD `00239fe6aec61088cba01d4b674f685d65baa12e` is mergeable. Build #1539 is in progress on prior docs-only SHA `31a4d967d899fd3b90eed4ebe1f1f8a5625b2b9b`; the latest HEAD has no exact-head Build or Documentation Governance result yet.
- **PR #31:** `governance/auth-gateway-integration-memory` → `main`, open/ready. Documentation-only global memory and process-rule update; self-updating branch, query live ref.

The Auth-Gateway branch implements identity mapping/provisioning foundations, but the BFF callback/session, explicit account linking, real OIDC/browser validation and migration execution remain pending. The PR #29 branch still has a DEV compliance gap: API/Admin run as host processes while PostgreSQL runs in Docker, so Docker-only application execution remains pending.

**Repository-wide mandatory rule:** work on any active development branch must update that branch's status/plan and assess global-memory impact at each meaningful milestone, before handoff/workstream switches and before completion. Material changes to branch state, HEAD, CI, PR lineage, dependencies, validation or next steps must be propagated through a separate reviewable PR to `main`. The global memory is a concise map linking to branch-owned implementation detail; never copy divergent code histories. See [DEVELOPMENT-RULES.md](docs/governance/DEVELOPMENT-RULES.md) and [DOCUMENTATION-SYNC.md](docs/governance/DOCUMENTATION-SYNC.md).

## Supplemental repository-wide synchronization rule — 2026-12-06

This is a mandatory operating rule for every active branch. Any meaningful work on any branch triggers an update to that branch's own status/plan documentation and, in the same task, a refresh of global README.md and docs/governance/CURRENT-STATE.md for material branch, PR, dependency and exact-SHA CI changes. Do not wait for a request or defer this to a later conversation. Use an appropriate existing governance PR where possible; otherwise open a dedicated PR to main. Never merge or rewrite implementation branches as a side effect. The detailed enforcement contract is in docs/governance/DOCUMENTATION-SYNC.md and docs/governance/DEVELOPMENT-RULES.md.

## Latest full repository snapshot — 2026-12-06

The complete 24-branch inventory, all 9 open PRs, current PR #29/#30 heads, exact-SHA CI evidence, the completed PR #29 → PR #30 branch merge and remaining validation boundaries are recorded in docs/governance/CURRENT-STATE.md under “Full live repository snapshot — 2026-12-06”. PR #29 Build #1528 and Documentation Governance #94 both passed on exact current head dba1e039.... PR #30 current head e1eda987... had no exact-head run; Build #1526 passed only on previous SHA 01ccec60.... PR #30's recorded base SHA also lagged the live PR #29 head.

## Latest verified implementation-stack state — 2026-12-12

Live GitHub metadata and exact-head Actions runs were rechecked on 2026-12-12:

- **PR #29** — `integration/models-dev-catalog-reconciliation` → `integration/consolidated`, open/Draft. HEAD `30fc3b43f8bdc36dbcf87cdd9c6e02a7b6ece84a`; base `ab3a55e019b727b59159267cefe3ef7cecbeff5b`; 0 commits behind. Exact-head Build #1682 and Documentation Governance #225 passed.
- **PR #30** — `feature/auth-gateway-integration` → PR #29 branch, open/Draft. HEAD `05171ae53d779410ccdfa050faf047d731ba1e6c`; base PR #29 HEAD `30fc3b43f8bdc36dbcf87cdd9c6e02a7b6ece84a`; 0 commits behind. Exact-head Build #1683 and Documentation Governance #226 passed.
- PR #29's current HEAD is fully incorporated into PR #30. Neither PR has been merged into `integration/consolidated` or `main`.
- **PR #31** remains open and non-Draft, but its branch is diverged from current `main`: 42 commits ahead and 43 behind (merge base `b501f75a924e857982564e590e13c7a4aad9a9cb`; current `main` HEAD `332b89356cd1169b2783c5e9251a345f4ce3c76c`). GitHub reports `mergeable=false`; no workflow run or combined status exists for its current HEAD `366140ed4c0691483873c35dd0b26a6f8fe794e3`. No rebase, merge, retarget or force-push was performed.

See [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md) for the full dated record. The older branch inventory and PR snapshots in that file are explicitly historical; always query live refs before acting. No production migration, GHCR publication or deployment was performed.
