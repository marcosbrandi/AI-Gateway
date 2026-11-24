# AI Gateway — Project Status

**Last updated:** 2026-11-24

Admin Control Plane authentication and the Blazor WebAssembly Admin integration are implemented. Development uses the dedicated fixed-user bypass; external Google/GitHub OAuth remains a separate validation gate for Staging/Production.  
**Active work branch:** `integration/consolidated`

### Environment and authentication policy

| Environment | Admin authentication | Credential encryption |
|---|---|---|
| Development | Development-only bypass is permitted; keep the fixed test identity isolated from external identity flows. | Local fallback or .NET User Secrets. |
| Staging / Production | Real external authentication; development bypass must remain unavailable. | Explicit master key from protected environment configuration (for example, deployment secrets). No Development fallback. |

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

**Execution phase:** after the current architecture/consolidation work and before the consolidated real-world validation phase.

Follow the standalone [models.dev Catalog Ingestion Plan](plans/models-dev-catalog-ingestion.md) for all scope, dependencies, work packages, technical decisions, tests, and acceptance gates. This project-status entry is intentionally only a pointer; the standalone plan is authoritative. Implementation still requires its stated pre-implementation gates and explicit authorization.

Latest evidence is recorded in [models.dev Catalog Ingestion Plan §17.1](plans/models-dev-catalog-ingestion.md): M0 baseline evidence, M1 domain/data-flow audit, and M2 complete source capture/analysis are complete for the recorded baseline. This does not mean the importer is implemented or ready to implement: the plan still requires a representative versioned fixture, deterministic fixture tests, and just-in-time baseline revalidation before implementation. M3 and later work remain pending.

## Current project status

The foundation includes offer-aware routing, model-level execution protocol eligibility, provider-specific discovery adapters where required, public OpenAI-compatible API slices, PostgreSQL persistence foundations, and the FreeLLM discovery/diff pipeline.

Credential-dependent runtime validation remains consolidated under GitHub issue #8. Antseed buyer-proxy runtime validation remains separate because it can be performed locally without a provider API key when the buyer environment is available.

## Immediate next steps

1. The latest successful full CI run on the parent baseline is Build #1076 for `11dc072c15dc6f47ccf6ccec20438127af583e4d` ([workflow run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/44351109020)). The current consolidated HEAD includes a documentation-only research-file addition after that baseline; no workflow run is currently recorded for the exact current HEAD. Run CI on the current branch before describing it as validated. CI evidence does not complete real provider, OAuth, or production validation.
2. Continue Group 2 provider/model validation. Deterministic duplicate model/offer identity handling is now covered; credential-dependent upstream checks remain a separate, explicitly deferred activity.
3. Keep external Google/GitHub OAuth validation deferred until its dedicated phase.
4. Keep GHCR publication, Contabo deployment, production HTTPS/browser checks, and rollback validation deferred to Group 3.
5. Keep credential-dependent runtime validation consolidated under GitHub issue #8.
6. Keep FreeLLM discovery as a research sensor; verify promising candidates against official provider sources before changing seed or AUTO policy.

The README and deployment checklist are the operational references for phase order and detailed validation criteria. The current branch also preserves [Cloud Platform Evaluations](research/cloud-platform-evaluations-2026-10-14.md); its historical prices and limits must be revalidated before provisioning or purchase. Do not infer runtime or upstream-provider success from CI alone.


## Consolidated branch and approved product architecture

The active working branch is `integration/consolidated`, created from `integration/free-hosting-architecture` and extended with the cloud-platform evaluation research from `deployment/free-hosting`. The research document was added without modifying its contents. The previous source branches remain intact. PR #13 remains open against `foundation/architecture` from the predecessor branch; it has not been merged or closed.

The new branch commit is documentation-only. The parent baseline's Build #1076 is historical evidence, not a CI result for the current HEAD. No tests or runtime validation were performed as part of this documentation update; CI must run against the exact resulting commit.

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
