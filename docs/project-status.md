# AI Gateway — Project Status

**Last updated:** 2026-11-17

Admin Control Plane authentication and the Blazor WebAssembly Admin integration are implemented. Development uses the dedicated fixed-user bypass; external Google/GitHub OAuth remains a separate validation gate for Staging/Production.  
**Active work branch:** `integration/free-hosting-architecture`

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

Latest read-only baseline: [2026-11-17 M0/M1 refresh checkpoint](plans/validation/2026-11-17-models-dev-m0-m1-refresh.md). M1's current code audit is complete; M0's local worktree check and M2's complete source captures remain open.

## Current project status

The foundation includes offer-aware routing, model-level execution protocol eligibility, provider-specific discovery adapters where required, public OpenAI-compatible API slices, PostgreSQL persistence foundations, and the FreeLLM discovery/diff pipeline.

Credential-dependent runtime validation remains consolidated under GitHub issue #8. Antseed buyer-proxy runtime validation remains separate because it can be performed locally without a provider API key when the buyer environment is available.

## Immediate next steps

1. Build #1056 passed for implementation snapshot `7bbf699581c7269ab35eb5c0f4bf6899a5f1ae0b` ([workflow run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/44094018425)): 203/203 tests, build, research validation, Compose validation, and both production image builds. It includes trusted-proxy/network isolation, OAuth provider-ticket binding, and duplicate catalog-identity rejection. Subsequent documentation updates require CI revalidation. This is deterministic evidence only and does not complete real provider, OAuth, or production validation.
2. Continue Group 2 provider/model validation. Deterministic duplicate model/offer identity handling is now covered; credential-dependent upstream checks remain a separate, explicitly deferred activity.
3. Keep external Google/GitHub OAuth validation deferred until its dedicated phase.
4. Keep GHCR publication, Contabo deployment, production HTTPS/browser checks, and rollback validation deferred to Group 3.
5. Keep credential-dependent runtime validation consolidated under GitHub issue #8.
6. Keep FreeLLM discovery as a research sensor; verify promising candidates against official provider sources before changing seed or AUTO policy.

The README and deployment checklist are the operational references for phase order and detailed validation criteria. Do not infer runtime or upstream-provider success from CI alone.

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
