# AI Gateway — Project Status

**Last updated:** 2026-11-29

The consolidated foundation is implemented on `integration/consolidated` (latest previously recorded full baseline CI: Build #1166). The active multi-user feature work is being delivered separately in **PR #15**, branch `feature/models-dev-catalog-persistence`; PR #15 remains open and Draft, not merged.

**Active feature branch:** `feature/models-dev-catalog-persistence`  
**Current code HEAD:** `770bd69d1791ff3e6cca02899080dd2b8f3d5592`  
**Current CI:** [Build #463123](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46312318144) — build and all 292 automated tests have passed; research-script and production Compose checks have passed; API and Admin production image builds are still running at the time of this update.  
**Previous CI failure:** Build #462722 had 3 failures (migration-order expectation and two tests still targeting removed global provider-enable routes). The migration expectation and tests were corrected in commit `770bd69`; the current CI run has passed those stages.

### Multi-user provider access, external API and Dashboard

The current feature work implements the multi-user model described in [Multi-user Provider Access and Dashboard](plans/multi-user-provider-access.md):

- Each user owns independent upstream provider credentials and per-provider Enabled settings.
- Each user may create Gateway API keys for VS Code and other external clients. A Gateway key identifies its owner; it is not an upstream provider key and does not grant Admin access.
- Playground and external inference share the same user-scoped eligibility rules: globally enabled provider, enabled by that user, and that user's own configured credential.
- `/v1/models`, Chat Completions and Responses derive the user from the validated Gateway API key; Playground derives the user from the browser session.
- Dashboard public provider/model totals are based on the active models.dev snapshot; operational totals and invalid-key details are scoped to the signed-in user. Each of the five indicators has a detail popup.
- Provider credential validity is observed during normal upstream execution; saving a key sets its status to Unknown and does not trigger a live validation request.

**Validation boundary:** the current CI is deterministic automated validation. Real Google/GitHub OAuth, real upstream credential checks, production migration, deployment and rollback remain deferred. No production migration, merge or deployment has been performed.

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


## Completed workstream — models.dev catalog ingestion

**Status:** implementation delivered in PR #15. The public models.dev catalog is separate from per-user operational provider configuration and inference eligibility.

Follow the standalone [models.dev Catalog Ingestion Plan](plans/models-dev-catalog-ingestion.md) for all scope, dependencies, work packages, technical decisions, tests, and acceptance gates. This project-status entry is intentionally only a pointer; the standalone plan is authoritative. The standalone plan remains the authority for design history and acceptance criteria. The catalog is implemented; real-provider and production validation remain deferred.

Latest evidence and work-package status are maintained in [models.dev Catalog Ingestion Plan](plans/models-dev-catalog-ingestion.md), especially §§17.10–17.12. The representative fixture and deterministic fixture-integrity tests are delivered. The committed production-candidate offline snapshot and provenance manifest are at `data/external-catalog/models-dev/2026-11-27/`; the capture is complete and records 328 providers, 661 independent models and 10,162 provider-model entries. The temporary capture workflow was removed after the artifact was committed. Build #1166 passed on code HEAD `a5e30f0c5e2ba002f53cfdceb129bd450ee32cdd`; the subsequent documentation-only commits `9607cda` and `24f46fb` have not yet had exact-HEAD CI. Remote baseline and CI evidence are revalidated; local worktree cleanliness/synchronization remains unconfirmed and is part of just-in-time M0. M3–M9 design/strategy has been analyzed, but importer, schema, PostgreSQL integration tests, Admin API/UI and deployment bootstrap are not implemented. The offline-seed policy is: import the repository seed only when no active snapshot exists, then attempt online refresh; never overwrite an existing active snapshot with the packaged seed. The seed's original capture time controls freshness.

## Current project status

The foundation includes offer-aware routing, model-level execution protocol eligibility, provider-specific discovery adapters where required, public OpenAI-compatible API slices, PostgreSQL persistence foundations, and the FreeLLM discovery/diff pipeline. The consolidated implementation targets .NET 11 / Aspire 17. H1-H4 hardening is implemented: streamed request bodies are bounded, upstream HTTP response ownership is explicit, liveness is independent from database readiness, and local/Compose PostgreSQL configuration is aligned on pinned version 18.7. These deterministic code/configuration changes do not replace deferred runtime and production validation.

Credential-dependent runtime validation remains consolidated under GitHub issue #8. Antseed buyer-proxy runtime validation remains separate because it can be performed locally without a provider API key when the buyer environment is available.

## Immediate next steps

1. Continue Group 2 provider/model validation. Deterministic duplicate model/offer identity handling is covered; credential-dependent upstream checks remain a separate, explicitly deferred activity.
2. Complete the local M0 branch/HEAD/worktree confirmation before any importer implementation.
3. Keep models.dev importer implementation separately gated; the offline seed artifact is committed, but image packaging, bootstrap executable, PostgreSQL integration job and deployment wiring are not yet implemented.
4. Keep external Google/GitHub OAuth validation deferred until its dedicated phase.
5. Keep GHCR publication, Contabo deployment, production HTTPS/browser checks, and rollback validation deferred to Group 3.
6. Keep credential-dependent runtime validation consolidated under GitHub issue #8.
7. Keep FreeLLM discovery as a research sensor; verify promising candidates against official provider sources before changing seed or AUTO policy.
8. Before any PostgreSQL 18.7 rollout, perform the deferred volume inventory, backup, persistence/restart and backup-restore checks listed in the deployment execution checklist.

The README and deployment checklist are the operational references for phase order and detailed validation criteria. The current branch also preserves [Cloud Platform Evaluations](research/cloud-platform-evaluations-2026-10-14.md); its historical prices and limits must be revalidated before provisioning or purchase. Do not infer runtime or upstream-provider success from CI alone.


## Consolidated branch and approved product architecture

The active working branch is `integration/consolidated`, created from `integration/free-hosting-architecture` and extended with the cloud-platform evaluation research from `deployment/free-hosting`. The research document was added without modifying its contents. The previous source branches remain intact. PR #13 remains open against `foundation/architecture` from the predecessor branch; it has not been merged or closed.

The consolidated branch includes implementation and hardening work beyond the original documentation-only branch creation. The historical H5 documentation baseline was validated by Build #1138 on commit `4cc43192293f29756ae7c13b1603d8080b5a4b0a`. Build #1157 validated the earlier code/documentation HEAD `68ffc48f061db8926c826004f8aca7ff80b491ec` with 222 automated tests and the deterministic research, Compose and production-image checks. The latest full CI, Build #1166, validated code HEAD `a5e30f0c5e2ba002f53cfdceb129bd450ee32cdd`; subsequent commits through the current branch tip are documentation-only and have not yet had exact-HEAD CI. None of these CI runs establishes real provider credentials, external OAuth, PostgreSQL runtime persistence, production deployment, HTTPS, backups, or rollback.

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


## Active workstream — multi-user provider access and Dashboard

**Status:** Approved target; implementation not yet validated. See [Multi-user Provider Access and Dashboard Plan](plans/multi-user-provider-access.md) for the authoritative scope, sequence, migration safety, and acceptance criteria.

The current PR #15 baseline still stores provider enablement and upstream credentials globally, and Gateway API-key validation currently returns only a boolean. Those are not sufficient for multi-user isolation. The next implementation must introduce user-owned Gateway API keys, user-scoped provider enablement and credentials, and a shared eligibility policy used by both Playground and external clients such as VS Code.

The Dashboard must distinguish the global public models.dev provider/model inventory from the current user's operational provider/model inventory and invalid provider credentials. Every indicator must have a detail popup backed by the same scoped query as its count. A configured key is Unknown until a real upstream authentication check establishes its status; real provider validation remains deferred.

Do not report this workstream as implemented until the schema migration, request identity propagation, user-scoped credential resolution, shared Playground/API policy, Dashboard details, automated isolation tests and exact-HEAD CI are complete. Do not apply production migrations, merge PR #15 or deploy without explicit authorization.
