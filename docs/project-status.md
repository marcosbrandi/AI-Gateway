# AI Gateway — Project Status

**Last updated:** 2026-12-12  
**Active implementation branch:** `integration/consolidated`  
**Live implementation HEAD:** `ab3a55e019b727b59159267cefe3ef7cecbeff5b`  
**Current feature work:** `feature/github-workflow-mcp-2026-12-12` (independent GitHub Actions MCP; PR/CI pending).

Stage 2 CI security hardening (PR #37) and Stage 3 CI efficiency (PR #39) are merged into `integration/consolidated`. The final merge HEAD `ab3a55e019b727b59159267cefe3ef7cecbeff5b` passed all three post-merge workflows on that exact SHA: Build #1632 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48970230254)), Documentation Governance #174 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48970230178)), and FreeLLM Semantic Diff Validation #34 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48970230189)). Build included tests, research scripts, Compose validation and local API/Admin image builds.

### GitHub Workflow MCP — 2026-12-12

A standalone .NET 11 MCP server is implemented on `feature/github-workflow-mcp-2026-12-12`. It uses a dedicated GitHub App installation token and a separate MCP bearer token. Its tools dispatch the existing manual validation workflow against an approved branch or exact commit SHA, inspect validation runs, read run status and rerun only completed unsuccessful runs from an explicit safe allowlist.

The implementation excludes the FreeLLM baseline scan and GHCR publication workflows. It has no deployment, migration, arbitrary workflow-dispatch or repository-write capability. The MCP service is not yet active: exact-HEAD CI, GitHub App creation/installation, protected secret configuration, HTTPS hosting and remote MCP registration remain pending. See [GitHub Workflow MCP plan](plans/github-workflow-mcp.md) and [service setup guide](../tools/github-workflow-mcp/README.md).

The GitHub dispatch workflow is executed from `main` because GitHub requires a `workflow_dispatch` workflow file on the default branch. The selected implementation ref is passed as an input and checked out by the workflow. Its manual run is not a PR check attached to the target SHA; the exact checked-out SHA must be verified in the run logs.

No GitHub App, private key, MCP bearer token, hosted service, GHCR publication, Contabo deployment or migration was created/performed during this implementation slice.

### Environment and authentication policy

| Environment | Admin authentication | Credential encryption |
|---|---|---|
| Development | Development-only bypass is permitted; keep the fixed test identity isolated from external identity flows. | Local fallback or .NET User Secrets. |
| Staging / Production | Real external authentication; development bypass must remain unavailable. | Required `AI_GATEWAY_CREDENTIAL_MASTER_KEY` environment variable from a protected secret source. No Development fallback. |

.NET User Secrets are a local Development configuration mechanism, not a production secret store. Deployments must inject the same required values through a protected secret source. The master key must remain stable while encrypted provider credentials exist; rotating it requires an explicit re-encryption/migration procedure.

Development bypass is not evidence that Google/GitHub OAuth, real-user lifecycle, or production session behavior has been validated. Likewise, CI success does not prove those external flows.

## FreeLLM research

- [x] Source registry
- [x] Source schema
- [x] Initial scan
- [x] Baseline snapshot
- [x] PowerShell scanner
- [x] Weekly GitHub Actions scan
- [x] Discovery-only policy
- [x] Semantic signal capture
- [x] Semantic candidate diff
- [x] Normalized candidate history
- [x] Review-friendly added/removed/changed/new-API/new-coding/expiring classifications
- [x] Automatic research issue updates based on semantic deltas


## Planned workstream — models.dev catalog ingestion

**Execution phase:** isolated implementation slices are underway on this branch after the architecture/consolidation work and before the consolidated real-world validation phase. The parser/validation foundation is implemented; importer and persistence slices remain separately gated.

Follow the standalone [models.dev Catalog Ingestion Plan](plans/models-dev-catalog-ingestion.md) for all scope, dependencies, work packages, technical decisions, tests, and acceptance gates. This project-status entry is intentionally only a pointer; the standalone plan is authoritative. Implementation still requires its stated pre-implementation gates and explicit authorization.

Latest evidence and work-package status are maintained in [models.dev Catalog Ingestion Plan](plans/models-dev-catalog-ingestion.md), especially §§17.10–17.15. The source-derived representative fixture, deterministic fixture-integrity tests, committed offline snapshot/manifest, nested-shape specification, synthetic nested fixture, and isolated parser/validation foundation are delivered. The 2026-11-30 M3 mapping contract is approved as a design decision. The parser implementation and deterministic tests are recorded in plan §17.15 and were validated by Build #1398 on exact code commit `766595751a6186d9c3a0cf0ad5aa73aa7dc5d2b9`. This does not validate the later documentation-only branch HEAD. No importer workflow, persistence entities/schema, migrations, PostgreSQL integration, source registry, Admin API/UI, online refresh, deployment bootstrap, recurring scheduler or operational provider/model/offer changes have been implemented. Importer/persistence implementation remains a separate authorization and acceptance gate. The offline-seed policy remains: import the repository seed only when no active snapshot exists, then attempt online refresh; never overwrite an existing active snapshot with the packaged seed. The seed's original capture time controls freshness. Remote-only preflight remains in force; local checkout state is user-owned and is not a gate.

## Current project status

The foundation includes offer-aware routing, model-level execution protocol eligibility, provider-specific discovery adapters where required, public OpenAI-compatible API slices, PostgreSQL persistence foundations, and the FreeLLM discovery/diff pipeline. The consolidated implementation targets .NET 11 / Aspire 17. H1-H4 hardening is implemented: streamed request bodies are bounded, upstream HTTP response ownership is explicit, liveness is independent from database readiness, and local/Compose PostgreSQL configuration is aligned on pinned version 18.7. These deterministic code/configuration changes do not replace deferred runtime and production validation.

Credential-dependent runtime validation remains consolidated under GitHub issue #8. Antseed buyer-proxy runtime validation remains separate because it can be performed locally without a provider API key when the buyer environment is available.

## Immediate next steps

1. Continue Group 2 provider/model validation. Deterministic duplicate model/offer identity handling is covered; credential-dependent upstream checks remain a separate, explicitly deferred activity.
2. Continue the authorized models.dev implementation in isolated slices, beginning from the deterministic parser/validation foundation recorded in plan §17.15. Before expanding into persistence/publication, verify the existing persistence conventions and preserve the external-catalog/operational-catalog boundary.
3. Keep image packaging, bootstrap executable, PostgreSQL integration job, Admin API/UI, online refresh and deployment wiring as later explicit implementation slices.
4. Keep external Google/GitHub OAuth validation deferred until its dedicated phase.
5. Keep GHCR publication, Contabo deployment, production HTTPS/browser checks, and rollback validation deferred to Group 3.
6. Keep credential-dependent runtime validation consolidated under GitHub issue #8.
7. Keep FreeLLM discovery as a research sensor; verify promising candidates against official provider sources before changing seed or AUTO policy.
8. Before any PostgreSQL 18.7 rollout, perform the deferred volume inventory, backup, persistence/restart and backup-restore checks listed in the deployment execution checklist.

The README and deployment checklist are the operational references for phase order and detailed validation criteria. The current branch also preserves [Cloud Platform Evaluations](research/cloud-platform-evaluations-2026-10-14.md); its historical prices and limits must be revalidated before provisioning or purchase. Do not infer runtime or upstream-provider success from CI alone.


## Consolidated branch and approved product architecture

The active working branch is `integration/consolidated`, created from `integration/free-hosting-architecture` and extended with the cloud-platform evaluation research from `deployment/free-hosting`. The research document was added without modifying its contents. The previous source branches remain intact. PR #13 remains open against `foundation/architecture` from the predecessor branch; it has not been merged or closed.

The consolidated branch includes implementation and hardening work beyond the original documentation-only branch creation. Historical CI evidence includes Build #1138 on `4cc43192293f29756ae7c13b1603d8080b5a4b0a`, Build #1157 on `68ffc48f061db8926c826004f8aca7ff80b491ec`, and Build #1166 on `a5e30f0c5e2ba002f53cfdceb129bd450ee32cdd`. Later parser implementation was validated by Build #1398 on exact code commit `766595751a6186d9c3a0cf0ad5aa73aa7dc5d2b9`. The live branch HEAD at this reconciliation is `9e54b17deac7881487ec5600f5d0f60de4690d27`; later documentation commits followed the parser commit, and no exact-HEAD CI run was verified. None of these CI runs establishes real provider credentials, external OAuth, PostgreSQL runtime persistence, production deployment, HTTPS, backups, or rollback.

The multi-user product architecture has been approved but is not implemented yet. The target includes public ordinary-user registration, a configured non-demotable master administrator, user-owned Gateway API keys and upstream provider credentials, Admin-only provider homologation, user-scoped model visibility/routing/credential resolution, and no billing or per-user quota enforcement. See [Architecture](architecture.md), [Security](security.md), [Provider and Model Discovery](provider-model.md), [Model Availability](model-availability.md), [Routing](routing.md), and [Quota and Policy](quota-policy.md) for the target details. Do not report these as delivered until code, migrations and tests establish them.

### Current vs. target implementation boundary

| Capability | Current baseline | Approved target |
|---|---|---|
| Identity | Admin-oriented identity model | Multi-user identities with stable external provider/subject links |
| Admin bootstrap | Existing first-user/bootstrap implementation | Master configured by `AdminUser:Email`; public registration never grants Admin |
| Gateway API keys | No user ownership in current schema | Every key owned by one user; legacy keys assigned to master |
| Provider credentials | Global provider credential store | One active user-owned credential per provider/user pair |
| Provider governance | Operational flags only | Separate Admin-only homologation state |
| Model visibility | Global catalog behavior | Filtered by authenticated user's own provider credentials |
| Quotas | Provider/model observations | Upstream-account scoped; no per-user Gateway quotas |
| Playground / Developer Portal | Not delivered as approved public-user flows | Public user-scoped Playground and API-key Developer Portal |


## Project rules

- Preserve provider-specific semantics when a generic OpenAI-compatible abstraction is insufficient.
- Keep research separate from runtime provider policy.
- Verify provider contracts against official sources before changing provider policy.
- Treat seed metadata as hints; runtime state determines operational eligibility.
- Keep provider economics separate from model capabilities.
- Keep model identity separate from provider offers.
- Treat execution protocol support as model-level metadata when the upstream catalog exposes it.
- Prefer deterministic, explainable routing decisions.
- Keep selection, execution, health, quota and persistence as separate responsibilities.
- Do not enable a provider in AUTO solely because it advertises free access.
- Treat promotional credits/offers separately from recurring free quota.
- Do not mark runtime validation complete without an actual runtime test.
- Do not mark CI green without a successful workflow for the current code state.


## Models.dev implementation update — 2026-11-30

The user explicitly authorized implementation after approval of the M3 mapping contract and completion of the nested-shape specification. The first implementation slice is now present on `integration/consolidated`: deterministic UTF-8 catalog parsing, source-scoped provider/model identities, exact same-snapshot canonical reference resolution, allowlisted metadata projection, nested shape validation and diagnostics for ignored fields. Deterministic tests cover the source-derived fixture, synthetic nested-shape fixture and representative invalid payloads.

Build #1398 passed on exact HEAD `766595751a6186d9c3a0cf0ad5aa73aa7dc5d2b9`. The parser does not fetch the live source, persist snapshots, alter operational providers/models/offers, or implement Admin/API/UI, bootstrap, scheduling or deployment. Those remain subsequent slices under the approved architecture and validation gates.


## CI/CD security hardening — 2026-12-11

A separate security-hardening slice is in progress on `security/ci-hardening-2026-12-11`, based on the verified `integration/consolidated` HEAD `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`. It is proposed for review against `integration/consolidated`; it is not part of the base branch until merged.

- Pin all Actions used by the implementation-branch workflows to verified full commit SHAs with version comments.
- Restrict workflow/job token permissions; repository-content write is limited to the scheduled/manual FreeLLM baseline update job, Pages deployment permissions to the Pages job, and `packages: write` to the manual GHCR publish job.
- Remove the unused `issues: write` permission from the FreeLLM scan workflow.
- Disable persisted checkout credentials in jobs that do not push to the repository.
- Add Dependabot scheduled version updates in separate PR #38 to `main`, targeting `integration/consolidated` (Dependabot reads configuration from the repository default branch). Security-update PRs always target `main`; repository security-update settings were not changed or verified.
- Preserve GHCR publication as manual-only and use SHA-addressed image tags. No GHCR publication, secret provisioning, migration or deployment was performed.

Build #1601, Documentation Governance #144 and FreeLLM Semantic Diff Validation #4 passed on exact PR head `8c72dfaaa1ce1007e05a3b156f8ad1301c34cacc` ([Build](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48885420551), [Governance](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48885420539), [FreeLLM](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48885420578)). Build covered restore, compilation, tests, research scripts, Compose and both local production image builds. The subsequent documentation-only closeout commit must be validated on its own exact SHA; do not attribute these runs to a later HEAD. PR #37 remains open for review. PR #38 proposes default-branch Dependabot configuration for scheduled version updates targeting `integration/consolidated`; it is not active until merged. Security-update PRs remain default-branch-only and were not configured or verified here. See [CI/CD Hardening Plan](deployment/ci-cd-hardening-plan.md) for the staged work and acceptance boundaries.

## CI/CD efficiency — Stage 3 (2026-12-11)

Stage 3 is implemented on the dedicated review branch `ci/efficiency-2026-12-11`, stacked on Stage 2 PR #37, whose head is `c237d60ad17110913df119a79b58f75b79f8812a`. PR #39 remains open for review with PR #37 as its base; integrate #37 before #39. Neither PR is merged by this work.

- Build now runs only for implementation branches and relevant source, project, research, Docker and workflow changes. The global-memory `main` branch is excluded from application Build; its governance check remains separate.
- Obsolete Build, documentation-governance and FreeLLM semantic-diff runs are cancelled by concurrency group. The scheduled/manual FreeLLM scan and manual GHCR publication are serialized rather than cancelled while active.
- Explicit job timeouts bound every implementation workflow.
- NuGet package caching is keyed by project/package/build configuration inputs. The repository has no `packages.lock.json`; therefore the cache uses the centrally managed project/package files rather than enabling setup-dotnet's lock-file-dependent cache mode.
- GitHub Pages uses Ubuntu because its workflow is composed only of supported Pages actions and static artifact operations.
- GHCR publication remains `workflow_dispatch` only. No image publication or deployment was executed.

The efficiency plan is [CI/CD Efficiency Plan](deployment/ci-cd-efficiency-plan.md). PR #39 is stacked on PR #37. Reconciled code head `87816e48e8b39fdfe8ba7ca7b440dddf61d0b887` passed Build #1622 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967013858)), Documentation Governance #164 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967013842)) and FreeLLM Semantic Diff Validation #24 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967013852)). These results apply to that exact code SHA.


## Supplemental CI/CD review state — 2026-12-12

This section supersedes the older CI/CD status paragraphs above where they describe Stage 3 as independently based on `integration/consolidated`, and supersedes their older run/head references.

- **Stage 2 / PR #37:** `security/ci-hardening-2026-12-11` → `integration/consolidated`; exact head `c237d60ad17110913df119a79b58f75b79f8812a`. Build #1614, Documentation Governance #157 and FreeLLM Semantic Diff Validation #17 passed on that exact head.
- **Stage 3 / PR #39:** `ci/efficiency-2026-12-11` → `security/ci-hardening-2026-12-11` (PR #37). It is stacked on Stage 2; integrate #37 before #39. Exact head `b34e83de026d1a365fc35cdea3598317e6ac45a2` passed Build #1623, Documentation Governance #165 and FreeLLM Semantic Diff Validation #25.
- **Dependabot / PR #38:** separate proposal to `main`; scheduled version updates target `integration/consolidated`. It is not active until merged to the default branch.

All three implementation checks for each listed PR passed on the exact SHA stated. Both PR #37 and #39 remain open and unmerged. No GHCR publication, migration, production-secret operation or deployment was performed. A later documentation-only commit requires fresh exact-head validation.


## CI/CD integration state — 2026-12-12

Stage 2 security PR #37 has been integrated into `integration/consolidated` at `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad`. The exact PR #37 head `c237d60ad17110913df119a79b58f75b79f8812a` passed Build #1614, Documentation Governance #157 and FreeLLM Semantic Diff Validation #17 before merge.

Stage 3 efficiency PR #39 is now retargeted directly to `integration/consolidated`. A merge commit `1272563a6b2d47192930326dfa5a3fcfac469591` records the new base as an ancestor without changing the Stage 3 tree. Comparison against the new base is ahead-only (24 commits ahead, zero behind), and the PR diff contains only the 11 Stage 3 workflow/documentation files.

The retargeted PR #39 exact head passed:
- Build #1628 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634642)).
- Documentation Governance #170 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634625)).
- FreeLLM Semantic Diff Validation #31 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634626)).

PR #39 remains open and unmerged pending final documentation closeout validation. No GHCR publication, deployment, migration or production-secret operation was performed.
