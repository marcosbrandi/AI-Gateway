# AI Gateway — Project Status

**Last updated:** 2026-10-10

Admin Control Plane authentication and the Blazor WebAssembly Admin integration are implemented. Local runtime validation completed on 2026-10-07 using the development authentication bypass; external Google/GitHub OAuth remains deferred.  
**Active work branch:** `integration/free-hosting-architecture`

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

**Status:** plan finalized in `docs/research/ai-gateway-research-memory.md`; implementation is scheduled for the current branch after the current architecture/consolidation work and before the consolidated real-world validation phase. This is a planning entry, not authorization to start implementation.

### Scope
- Configure `models.dev` as the initial catalog source.
- Load/reconcile the catalog during deployment after schema/migrations are ready, and expose a source-specific Admin refresh using the same application service.
- Design an extensible catalog-source registry/adapter pipeline so future sources can be added without rewriting reconciliation.
- Preserve manual provider/model registration independently of external catalog membership.
- Keep provider-specific model discovery separate from source refresh.
- Audit and reuse existing model/provider offer, economics, discovery and AUTO eligibility paths rather than duplicating them.
- Preserve source provenance, field ownership, canonical identity conflict handling, status/history and last-known-good data on refresh failures.

### Execution order
1. Complete the current architecture/consolidation work.
2. Reconfirm branch/HEAD/PR/worktree and audit current entities, migrations, seed/bootstrap, discovery, offers, Admin and routing consumers.
3. Validate a versioned `models.dev` fixture/schema contract, including `catalog.json?type=all` and canonical identity behavior.
4. Implement the approved catalog plan and deterministic tests on `integration/free-hosting-architecture` once explicitly authorized.
5. Require build, automated tests and CI to be green before proceeding to live checks.
6. Add credential-dependent provider calls, live quota/availability, production startup/deployment and other external validations to the already planned consolidated real-world validation phase.

### Acceptance gates
- Catalog refresh is idempotent, observable, safe to retry and does not delete data on partial/failed snapshots.
- Source data cannot overwrite manual provider configuration, internal economics or AUTO policy.
- Catalog presence does not imply execution readiness or free access.
- A provider absent from `models.dev` can still be registered manually and discovered.
- Existing offer-level routing, quota, health, fallback and streaming behavior remains covered by regression tests.
- No GitHub Actions/deployment workflow file is changed until the deployment topology is audited and workflow edits are separately reviewed and explicitly approved.

Detailed work packages, source contract, failure policy, test matrix and workflow gates are maintained in the research-memory plan linked above.

## Current project status

The foundation includes offer-aware routing, model-level execution protocol eligibility, provider-specific discovery adapters where required, public OpenAI-compatible API slices, PostgreSQL persistence foundations, and the FreeLLM discovery/diff pipeline.

Credential-dependent runtime validation remains consolidated under GitHub issue #8. Antseed buyer-proxy runtime validation remains separate because it can be performed locally without a provider API key when the buyer environment is available.

## Immediate next steps

1. Keep the deterministic Group 0 hardening gate closed only while its evidence remains green; consolidated Build #873 passed for commit `909a16990cfabc736a4167b7882e59f605b52808`.
2. Continue Group 2 provider/model validation with deterministic tests first; credential-dependent upstream checks remain a separate, explicitly deferred activity.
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
