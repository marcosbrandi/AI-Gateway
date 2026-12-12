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


## Implementation stack synchronization — 2026-12-12

- **PR #29** — `integration/models-dev-catalog-reconciliation` → `integration/consolidated`; open/Draft. HEAD `30fc3b43f8bdc36dbcf87cdd9c6e02a7b6ece84a`; base `ab3a55e019b727b59159267cefe3ef7cecbeff5b`; 0 behind. Exact-head Build #1682 and Documentation Governance #225 passed.
- **PR #30** — `feature/auth-gateway-integration` → PR #29 branch; open/Draft. HEAD `05171ae53d779410ccdfa050faf047d731ba1e6c`; base equals PR #29 HEAD. Exact-head Build #1683 and Documentation Governance #226 passed.
- PR #29's HEAD is fully incorporated into PR #30. Neither implementation PR was merged into `integration/consolidated` or `main`.
- **PR #31** — this governance branch remains open and unmerged. Its synchronization commit incorporates the current `main` HEAD `332b89356cd1169b2783c5e9251a345f4ce3c76c` as the second parent, without rewriting either history. Exact-head CI for the resulting merge commit remains to be checked.
- No rebase, force-push, retarget, production migration, GHCR publication or deployment was performed.

See [CURRENT-STATE.md](docs/governance/CURRENT-STATE.md) for the dated cross-branch record. Always query the live PR for the self-updating PR #31 HEAD.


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
