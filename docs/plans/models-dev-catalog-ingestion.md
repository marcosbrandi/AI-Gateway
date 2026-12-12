# models.dev Catalog Ingestion Plan

**Status (2026-12-04):** The models.dev ingestion workstream is implemented in the reconciliation candidate `integration/models-dev-catalog-reconciliation`, including additive persistence, fenced durable runs/publication, parser and offline seed import, one-shot bootstrap, online refresh attempt, hosted queue worker/recovery, authenticated Admin API and Admin UI. PR #29 also includes the account-scoped multi-turn Playground. Corrective hardening is implemented at validated code HEAD `f7486843122a1e8279200e1ea04f436eec9af98a`. Exact-SHA Build #47379378474 passed 382 tests, research scripts, production Compose validation and both production image builds; Documentation Governance #47379366254 also passed. PR #29 remains open and Draft; no merge, production migration or deployment has been performed.
**Owner branch for current reconciliation candidate:** `integration/models-dev-catalog-reconciliation`
**Planning date:** 2026-11-28
**Authoritative plan:** this file. The general project plan should link here rather than duplicate this plan's details.
**Baseline rule:** all repository/codebase observations in this plan are provisional until revalidated immediately before implementation. The general architecture/consolidation work is actively changing the project, so do not treat the planning date, current branch snapshot, existing entity names, migrations, CI evidence, or assumptions in this document as the implementation baseline.

**Latest baseline artifact:** [2026-11-17 M0/M1 refresh checkpoint](validation/2026-11-17-models-dev-m0-m1-refresh.md). The later local M0/M1/M2 evidence and complete decision set are consolidated in §17; the 2026-11-17 checkpoint is historical and is superseded where §17 records newer verified evidence.

## 1. Purpose and intended outcome

Integrate `models.dev` as the initial external reference source for AI-Gateway's provider/model catalog. The catalog must load during deployment after the database schema and migrations are ready, and administrators must be able to request a refresh through the Admin UI. Both paths must use the same application-level ingestion and reconciliation service.

This is a catalog-ingestion workstream, not a replacement for provider-specific discovery and not proof that any provider/model is executable, available, compatible, or free.

## 2. Scope and non-goals

### In scope

- Configure `models.dev` as the initial external catalog source.
- Inspect the real responses from `api.json?type=all`, `models.json?type=all`, and `catalog.json?type=all` before choosing the import contract. Do not decide based on endpoint names or illustrative JSON alone.
- Prefer a single combined response only if its real structure contains the provider-specific records and model-only metadata required by AI-Gateway, with relationships that can be interpreted safely. Otherwise use the separate responses and define/test an explicit join.
- Check in a representative, versioned fixture for the chosen source contract and deterministic tests before implementation relies on its shape.
- Load/reconcile the catalog during deployment after the database schema and migrations are ready.
- Provide Admin source status/history and an on-demand refresh action using the same application-level ingestion/reconciliation service.
- Design an extensible source registry/adapter contract so future catalog sources can be added without hard-coding `models.dev` throughout the domain.
- Preserve manual provider/model registration independently of external catalog membership.
- Keep source ingestion separate from provider-specific model discovery.
- Reuse and audit existing provider, discovered-model, offer, economics, persistence, routing, and AUTO eligibility paths before proposing new entities or synchronizers.
- Record provenance, reconciliation outcomes, source status, and actionable errors.
- Ensure failed or partial refreshes do not delete valid catalog data and that a last-known-good snapshot is retained.

### Out of scope

- Importing source prices/costs into AI-Gateway economics or inferring that a model is free.
- Treating catalog membership as proof of credentials, live availability, supported protocol, quota, health, or AUTO eligibility.
- Importing provider endpoint URLs, authentication environment-variable names, credentials, provider enablement, discovery settings, or AUTO policy from the source.
- Making normal runtime requests or routing depend on a live `models.dev` request.
- Adding an unrequested recurring refresh scheduler.
- Changing deployment/GitHub Actions workflows before topology audit and separate explicit approval.
- Real provider credentials, live quota/availability, GHCR publication, production deployment/startup, OAuth/browser checks; those belong to the consolidated real-world validation phase.

### Deferred follow-up: persisted catalog query in the Admin UI

After this workstream has been executed and validated, the general AI-Gateway plan should incorporate a separate future UI capability: a read-only query that lists models, the providers in which each model is recorded as available, and the cost/offer information currently stored in PostgreSQL.

This follow-up is **not part of the current models.dev ingestion implementation**. The query must read persisted AI-Gateway data only. It must not call providers or external catalog sources in real time, and it must not trigger either source refresh or provider discovery. Those background routines remain independently responsible for updating stored data at their own later execution times.

The UI must distinguish known cost, explicitly free/conditional offers, and unknown cost; missing price data must never be interpreted as zero. The displayed availability and costs describe the last persisted state, not a real-time guarantee.

A second deferred Admin UI capability is source management: administrators should be able to register and maintain additional external catalog ingestion sources similar to `models.dev`. This belongs to the general AI-Gateway plan as a future task, not to the current implementation scope. The UI should manage source definitions/configuration and lifecycle through a generalized source-adapter contract; it must not imply that every source has the same schema or can be reconciled without source-specific validation. Source registration must not automatically import operational provider configuration, credentials, pricing policy, or routing eligibility. Each source must use the same validated ingestion/reconciliation boundaries and observability/failure guarantees defined by this plan.

## 3. Source contract and data ownership

### 3.1 What the source endpoints mean

The official `models.dev` README describes three related JSON views:

| Endpoint | Meaning | What it contributes to our decision |
|---|---|---|
| `/api.json?type=all` | Provider-oriented catalog: provider records with their provider-specific model implementations | Candidate source for provider IDs and the model identifiers/configuration that a particular provider lists |
| `/models.json?type=all` | Provider-agnostic model metadata | Candidate source for facts about an underlying model independent of where it is served |
| `/catalog.json?type=all` | Combined view intended to expose provider data and model-only metadata together | Candidate single download, if the actual response contains all required records and a reliable relationship between them |

Official reference: [models.dev README/API documentation](https://github.com/anomalyco/models.dev).

These are **remote JSON documents**, not PostgreSQL tables and not proposed AI-Gateway database schemas. The PostgreSQL database remains the persistent store for the reconciled data used by the application.

### 3.2 Illustrative concepts—not literal endpoint schemas

Conceptually, the source distinguishes:

- **Model-only metadata:** “What is this underlying model?” Examples of attributes can include display name, capabilities, modalities, and context limits.
- **Provider-specific model entry:** “How does this provider expose that model?” It can have a provider-specific ID and provider-specific limits or metadata.

A provider may serve a model created by another lab, and a model name alone is not a safe key for matching entries across providers.

The examples above explain the concepts only. They are **not** an approved JSON schema, not a promise about top-level property names, and not a database design. The importer must be written against the real, versioned payload fixture, not these descriptions.

### 3.3 Endpoint selection is an explicit M2 decision

M2 must fetch/inspect all three actual responses and record:

1. The top-level JSON shape and the path to provider records, model records, and their nested model entries.
2. The stable IDs for providers and provider-specific models.
3. Which fields describe the underlying model versus a provider's implementation.
4. Whether and how a provider-specific entry can be linked to a model-only record.
5. Whether the combined endpoint contains both sides and preserves the relationship needed for a safe join.
6. Payload size, type coverage, required/optional/null fields, duplicate IDs, and behavior when fields are absent or unknown.
7. Whether the source changes shape or meaning between the endpoints.

**Selection rule:** choose `catalog.json?type=all` only if the fixture and tests prove it contains everything required and an unambiguous mapping for the intended import. Otherwise choose `api.json?type=all` plus `models.json?type=all` and implement an explicit, deterministic join. If neither path gives a safe mapping for some records, retain those as unresolved source records or report them; do not guess based on display names.

### 3.4 Canonical identity must be verified, not assumed

The repository documentation describes `base_model` as an authoring-time relationship in source TOML, but public discussions and generated API behavior indicate that this field may not be present in the generated JSON. The plan therefore does **not** assume that `base_model` or `canonical_model_id` is universally available or sufficient for matching.

M2 must inspect actual current payloads and tests for any canonical-link field, establish its coverage and semantics, and document a fallback strategy. Missing canonical mapping must not cause a provider-specific ID to be silently treated as a globally canonical model. Never match records solely by display name.

### 3.5 PostgreSQL mapping and data ownership

After M0/M1 revalidate the current codebase, produce an explicit mapping table from each selected source field to an existing AI-Gateway entity/property or to a documented unresolved/ignored field. Do not design this mapping against a presumed schema.

| Source concept | AI-Gateway handling |
|---|---|
| Source provider ID/name and provenance | Reconcile with existing provider/catalog concepts only after M1 confirms their current meaning; source presence does not auto-configure or enable a provider |
| Provider-specific model ID | Preserve as a provider-scoped source identifier; do not assume it equals canonical model identity |
| Model-only metadata | Map to canonical model metadata only when the join/identity is supported by evidence |
| Provider-specific capabilities/limits | Treat as provider-specific values and define precedence against model-only defaults; do not silently overwrite manually managed values |
| Prices/costs in source data | Exclude from AI-Gateway economic policy; never infer free eligibility from this import |
| Endpoint/auth/env/configuration fields | Do not import as operational configuration |
| Unmapped, conflicting, or ambiguous records | Report and retain provenance; do not guess, silently merge, or delete existing records |

The audit must identify the actual PostgreSQL entities, tables, migrations, constraints, seeds, synchronizers, and consumers before the final mapping is approved. Do not create a second offer table or duplicate synchronizer merely to fit the source.

### 3.6 Source ownership boundaries

| Data / decision | Authority |
|---|---|
| External provider/model reference metadata and source identifiers | Catalog source, subject to validation and provenance |
| Internal canonical model identity and conflict resolution | AI-Gateway reconciliation policy |
| Provider configuration, endpoint, credentials, enablement and discovery settings | AI-Gateway / administrator |
| Provider-specific discovery results and current upstream exposure | Configured provider's discovery adapter |
| Provider offer, pricing/economics, free/promo/plan classification and cost policy | AI-Gateway |
| Protocol compatibility, health, quota and runtime eligibility | AI-Gateway execution/eligibility pipeline |
| AUTO policy and routing/fallback rules | AI-Gateway |


## 4. Required workflows

1. **Deployment bootstrap:** after schema/migrations are ready, load and reconcile the configured catalog source. Avoid running duplicate bootstrap work independently in every API replica; verify deployment topology and choose a single controlled execution point.
2. **Admin refresh:** an administrator can request a source-specific refresh through the same ingestion/reconciliation service used by bootstrap. Show last attempt, last success, status, history, change counts, and actionable errors.
3. **Provider discovery:** a separate action queries a configured provider's own discovery interface. Refreshing the catalog must not imply provider discovery.
4. **Manual maintenance:** administrators can register providers/models absent from `models.dev` or any other source. These records must remain valid and usable by the normal provider-discovery workflow without external catalog membership.
5. **Normal runtime:** catalog reads and routing use persisted AI-Gateway data and do not require the external source to be reachable.

## 5. Reconciliation, identity and failure policy

- Reconciliation must be deterministic, idempotent, observable, and safe to retry.
- Establish explicit field allowlists, source provenance, identity mappings, field ownership/precedence, and conflict behavior.
- Handle missing, conflicting, or ambiguous canonical identity without silently merging unrelated models.
- Validate that a snapshot is complete and structurally valid before applying destructive or replacement operations.
- A partial, malformed, truncated, or failed snapshot must not delete catalog data.
- On first-ever bootstrap, use bounded retries. If no valid baseline can be loaded, fail clearly rather than claiming successful initialization.
- On later refresh failure, preserve the last-known-good catalog and report a failed/degraded refresh with actionable diagnostics.
- Use appropriate transaction/concurrency controls; cancellations and exceptions must not leave partial reconciliation.
- Persist a run summary with source/snapshot identity, start/end time, outcome, counts inserted/updated/unchanged/unmapped/conflicting, and whether changes were committed. Reuse existing audit/status conventions where possible.
- Never overwrite manually managed provider settings, internal economics, free classification, or AUTO policy from external metadata.

## 6. Work packages and dependencies

| ID | Work package | Required output / exit criterion |
|---|---|---|
| M0 | Mandatory just-in-time baseline revalidation | Immediately before implementation, re-read the latest general project plan/status and relevant architecture/consolidation decisions; verify active branch, HEAD, PR/base branch and merge status, worktree/diff, latest CI, and all relevant source files/migrations. Produce a dated baseline note and update this plan where assumptions or dependencies changed. No implementation starts if this gate is incomplete. |
| M1 | Current domain/data-flow audit | Against the freshly revalidated HEAD (not a historical snapshot), trace current Provider, DiscoveredModel, ProviderOffer, migrations, keys/joins, seed/bootstrap, discovery, economics, AUTO, Admin and routing consumers; document responsibilities before adding entities |
| M2 | Source fixture and schema contract | Inspect and compare all three real endpoint responses; check in versioned fixture(s) for the chosen contract; document top-level shapes, provider/model ID semantics, field ownership, canonical-link coverage, type coverage, null/unknown/missing fields, duplicate IDs and payload limits. Prove whether combined `catalog.json` is sufficient; otherwise specify and test the explicit `api.json` + `models.json` join. |
| M3 | Domain and field-ownership decision | Document source registry/mapping, canonical identity, conflict handling, provenance and field precedence based on M1/M2 |
| M4 | Bootstrap/refresh orchestration | One reusable application service; define deployment stage, Admin action, concurrency, transaction, first-bootstrap failure and last-known-good behavior |
| M5 | Reconciliation and migration | Dry-run existing-data mapping; preserve provider-scoped IDs, offers and economics; report collisions/unmapped rows; document recovery/rollback |
| M6 | Manual registration/provider discovery | Deterministic proof that a provider absent from the catalog can be manually registered and discovered |
| M7 | Offer/economics/AUTO integration | Reuse existing offer/eligibility pipeline; catalog-only records are not classified as free or executable |
| M8 | Admin/API and observability | Source list/status/history/refresh with stable result/error contract; distinct provider-discovery action |
| M9 | Deterministic automated validation | Tests for import, reconciliation, migrations, failures, manual registration, conflicts, Admin/API and routing regressions; build and CI green |
| M10 | General-plan handoff | General plan links to this file in the appropriate phase; no duplicated detailed plan |
| M11 | Consolidated real-world validation | Later phase for real credentials, live provider calls/quota/availability, GHCR/production startup and other external checks as applicable |
| M12 | Future Admin UI catalog query (deferred) | After this workstream is executed and validated, incorporate into the general project plan a read-only UI query over PostgreSQL for models, recorded provider availability and stored costs/offers; no real-time external calls and no refresh/discovery side effects |
| M13 | Future Admin UI catalog source management (deferred) | After this workstream is executed and validated, the general project plan schedules UI support for registering and maintaining additional external catalog ingestion sources; use the generalized source-adapter contract, validate each source independently, and preserve the provider configuration/economics/eligibility boundaries |

## 7. Deterministic test matrix (before real-world validation)

At minimum, test:

- First import; repeated no-op import; added, changed and unchanged records; provider/model mappings.
- Chosen source contract using real, versioned fixtures; compare `api.json`, `models.json`, and `catalog.json` shapes and prove the endpoint selection/join decision.
- Full `type=all` fixture handling, nullable and unknown fields, missing required fields, malformed/truncated responses and unexpected schema changes.
- Missing/conflicting/ambiguous canonical identity, missing link fields, and duplicate source records describing the same entity.
- Source refresh cannot overwrite manual provider configuration or manually maintained catalog records.
- A provider absent from `models.dev` can still be manually registered and provider-discovered.
- Source prices do not overwrite internal economics; unknown is not free; catalog presence does not imply AUTO eligibility.
- First-bootstrap failure versus failure when a last-known-good snapshot exists.
- Repeated/concurrent refresh, cancellation, transaction rollback, accurate history/counters and recovery after the next successful refresh.
- Migration/backfill counts, uniqueness, foreign keys, collision handling, recovery and existing offer/routing parity.
- Deployment ordering after migrations without runtime dependence on the external source.
- Regression coverage for discovery, quota, health, fallback and streaming.

Real provider credentials and live upstream behavior are not covered by this matrix; they remain in M11.

## 8. Acceptance gates

The workstream is complete only when all of the following are evidenced:

- [ ] M0–M2 artifacts reviewed, including current domain audit, actual versioned endpoint fixture(s), explicit endpoint-selection decision, proven model/provider join and canonical-identity policy.
- [ ] Source field ownership, canonical identity/conflict policy, economics boundary, manual-registration independence and failure behavior are explicit.
- [ ] Deployment bootstrap and Admin refresh use the same ingestion/reconciliation service and run only after schema/migrations are ready.
- [ ] Provider-specific discovery remains a separate workflow.
- [ ] Import is idempotent, observable, safe to retry, and preserves last-known-good data on failed/partial snapshots.
- [ ] Existing offers, economics, routing, quota, health, fallback and streaming behavior pass regression tests.
- [ ] Build, automated tests, research-script checks and applicable deterministic CI gates are green.
- [ ] General project planning links to this file rather than copying its detailed contents.
- [ ] Record M12 as a deferred follow-up in the general AI-Gateway plan after this workstream is executed and validated; do not expand the current implementation scope to include the UI query.
- [ ] Record M13 as a deferred follow-up in the general AI-Gateway plan after this workstream is executed and validated; do not expand the current implementation scope to include Admin UI source management.
- [ ] Real-world validation remains deferred to the agreed consolidated phase.

## 9. Execution order and change control

1. Finish the currently active architecture/consolidation work to the agreed gate.
2. **Immediately before implementation**, rerun M0 against the latest general plan and actual repository state. The codebase may have changed since this plan was authored; earlier audits and snapshots are not sufficient.
3. Record the baseline: date/time, branch and HEAD, PR/base/merge state, worktree status, latest relevant CI, latest project-status/planning sections, and paths/commits inspected. Summarize changes since the prior planning snapshot that affect models, providers, offers, migrations, bootstrap, discovery, Admin, routing, deployment topology, or tests.
4. Revalidate or redo M1/M2 against that exact HEAD. If architecture decisions, entities, migrations, consumers, or deployment topology changed, update this standalone plan and its acceptance criteria before implementation; do not force the code to match stale assumptions.
5. Execute M0–M9 in dependency order. Do not guess schema or add entities before current M1/M2 evidence.
6. Make implementation changes only after the workstream is scheduled and explicitly authorized.
7. Keep deterministic validation green before M11.
8. Perform M11 with the project's other deferred real-world validations, then return to the normal backlog.
9. After this workstream is executed and validated, hand off M12 to the general project plan as a separate future UI task. M12 reads persisted PostgreSQL data only and must not trigger source refresh or provider discovery.
10. Hand off M13 to the general project plan as a separate future UI task for registering and maintaining catalog ingestion sources. Keep source-specific schema validation and adapter/reconciliation behavior explicit; source registration alone must not create or enable operational providers.

Deployment workflow edits are separate from this plan and require a topology audit, a separately reviewed change, and explicit approval. This plan does not authorize runtime, schema, or workflow changes by itself.

## 10. Current readiness statement

The plan itself is maintained as a standalone artifact and defines the intended behavior, work packages, tests, and acceptance gates. It is **not a frozen specification of the current codebase**. The general project plan and architecture branch may change before this workstream starts. M0 is therefore a mandatory just-in-time gate: the implementer must inspect the latest general-plan state and actual code at the exact implementation baseline, record the evidence, and update this plan if necessary. The actual versioned source fixture/contract test and current repository/domain audit also remain pre-implementation gates. Passing architecture CI is evidence only for the checks in that CI run; it is not evidence that catalog ingestion has been implemented or exercised.


## 11. Validation log — 2026-10-12

This log records a plan-validation pass, not an implementation authorization.

### M0 — baseline snapshot

- Repository: `marcosbrandi/AI-Gateway`
- Branch: `integration/free-hosting-architecture`
- HEAD inspected: `bd76ecf77f9bac1c074c739a6910633a5c099825`
- PR: [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13), open against `foundation/architecture`; not merged.
- CI: [Build #921](https://github.com/marcosbrandi/AI-Gateway/actions/runs/38255346686), successful for the inspected HEAD.
- The green CI is evidence for the architecture/consolidation checks only; it does not validate `models.dev` ingestion.

### M1 — current domain/data-flow audit (partial; not closed)

Files inspected on the above branch include:

- `src/AiGateway.Domain/Models/DiscoveredModel.cs`
- `src/AiGateway.Domain/Providers/Provider.cs`
- `src/AiGateway.Domain/Providers/ProviderOffer.cs`
- `src/AiGateway.Infrastructure/Models/ModelIdentityResolver.cs`
- `src/AiGateway.Infrastructure/Models/ModelCatalogSynchronizer.cs`
- `src/AiGateway.Infrastructure/Models/CatalogSynchronizer.cs`
- `src/AiGateway.Infrastructure/Providers/OfferCatalogSynchronizer.cs`
- `src/AiGateway.Infrastructure/Providers/ProviderBootstrapHostedService.cs`
- `src/AiGateway.Infrastructure/Persistence/AiGatewayDbContext.cs`
- `src/AiGateway.Infrastructure/Persistence/Migrations/20261001_InitialCreate.cs`
- `src/AiGateway.Infrastructure/Persistence/Migrations/AiGatewayDbContextModelSnapshot.cs`
- `docs/provider-model.md`

Preliminary findings:

1. PostgreSQL currently persists `providers`, `discovered_models`, and `provider_offers`; the inspected DbContext does not show a dedicated provider-agnostic canonical-model table.
2. `discovered_models` is keyed by `(ProviderId, ModelId)` and stores `VendorId` and `CanonicalModelId` on each provider-scoped record. The current `ModelIdentityResolver` derives identity from `VendorHint` or provider/model-ID syntax; it does not resolve identity from models.dev.
3. `ModelCatalogSynchronizer` is runtime provider discovery: it queries configured enabled providers and can mark previously discovered models unavailable when a provider no longer returns them. It must not be reused as the external reference-catalog importer without a separate contract.
4. `OfferCatalogSynchronizer` is also provider discovery and updates existing offer economics/state. Source catalog ingestion must not call it as a substitute for source reconciliation or overwrite its operational/economic data.
5. `ProviderBootstrapHostedService` inserts provider seed entries only when the provider ID does not exist. A models.dev provider record is not sufficient to create operational provider configuration; no source record may implicitly set endpoints, credentials, enablement or discovery policy.
6. Existing generic `CatalogSynchronizer` orchestrates model discovery and offer discovery; its name does not make it a source-ingestion abstraction.
7. The source-to-PostgreSQL mapping is not approved yet. We must decide, based on the full consumer/migration audit, whether existing provider-scoped model records are sufficient for all desired source metadata or whether a separate canonical metadata structure is justified. Do not add a table until that decision is evidence-based.

M1 remains open: complete the consumer audit (Admin/API, routing/classification, provider seed semantics, startup/migration ordering, constraints/foreign keys, tests, and all reads/writes of `CanonicalModelId`) and record a final source-field-to-existing-entity mapping.

### M2 — source contract and endpoint choice (first source-evidence gate; not yet closed)

- The official README describes `api.json` as provider-oriented, `models.json` as provider-agnostic model metadata, and `catalog.json` as the combined view. It documents `?type=all` as including specialized model types. Reference: [official README](https://github.com/anomalyco/models.dev).
- The repository's checked-in root `models.json` at inspected upstream ref `dev` has a different apparent shape: a top-level `data` array with fields such as `id`, `canonical_slug`, `context_length`, `architecture`, and `pricing`. This does not match the README's conceptual description of model-only metadata without further explanation.
- The upstream generator source in `packages/sdk/script/generate.ts` builds a combined object with `providers` and `models`, which is another useful source of evidence but does not by itself prove the exact public endpoint response.
- Upstream issue [#2098](https://github.com/anomalyco/models.dev/issues/2098) reports that `base_model` is stripped from generated JSON and asks how to link provider entries to canonical models. Therefore do not assume `base_model` or `canonical_model_id` is present and reliable in every response.
- The live JSON endpoints could not be retrieved directly through the available inspection channel during this pass. Consequently, no actual endpoint payload has yet been accepted as the versioned fixture and no endpoint has been selected.

M2 exit criteria still required:

1. Retrieve the actual public responses for `api.json?type=all`, `models.json?type=all`, and `catalog.json?type=all` from a network-capable environment.
2. Capture representative, versioned fixtures (with a recorded retrieval date and source URL); validate top-level structure, provider/model paths, stable IDs, field semantics, type coverage, null/unknown/missing fields, duplicates, payload size and response completeness.
3. Prove how provider-specific model IDs map to model-only metadata. Test the mapping; do not join by display name. If no reliable source relationship exists, document an explicit fallback and unresolved-record policy.
4. Select the endpoint strategy only after these results. The combined endpoint is not selected yet.

### Remaining gates before the plan can be called fully validated

- [ ] Finish M1 against the current HEAD, including all consumers and migration/deployment ordering.
- [ ] Close M2 with real payload fixtures and a tested identity/join decision.
- [ ] Complete M3's PostgreSQL field mapping, precedence rules, provenance and conflict policy using M1/M2 evidence.
- [ ] Reconfirm the deployment execution point and Admin refresh integration after the current architecture/consolidation gate; no workflow edits are authorized by this validation.
- [ ] Review the revised plan against these findings and mark acceptance gates only when evidence is linked.

**Current validation result:** the workstream plan is well-defined as a set of requirements and decision gates, but it is not yet technically validated. In particular, endpoint selection and canonical identity mapping remain open. Do not begin implementation until the gates above are closed and implementation is explicitly authorized.

## 12. Final handover to the general AI-Gateway plan

This section defines the final handover from this standalone workstream to `docs/project-status.md` and the general AI-Gateway plan. It is a handover contract, not authorization to implement changes or to edit other repository files.

### Handover timing and authority

- Keep this file as the authoritative source for models.dev ingestion scope, technical decisions, work packages, and detailed acceptance criteria. The general plan should link here rather than duplicate these details.
- The plan may be scheduled and executed while M1/M2 are open, because closing them is explicit work in the sequence. Do not begin importer implementation or approve schema/identity decisions until M1/M2 exit criteria pass with evidence. Update statuses only when supported by evidence.
- At the end of the audit and again at the implementation handoff, capture the exact repository, branch, HEAD, PR/base/merge state, relevant CI runs, inspected paths, and outstanding validation limitations. Revalidate against the then-current HEAD rather than treating earlier snapshots as current.
- Separate confirmed defects from architectural risks, unverified hypotheses, and optional improvements. Link each confirmed finding to code, tests, schema/migration evidence, or a reproducible validation result.
- The handover itself does not authorize runtime code, database schema, workflow, deployment, or other document changes. Such changes require their own explicit approval.

### Required handover package

Before incorporating recommendations into the general plan, provide a concise table with these fields:

| Field | Required content |
| --- | --- |
| Finding | A concise statement of the issue or improvement |
| Evidence and confidence | Exact paths/tests/CI or reproduction; label facts, inferences, and unresolved questions |
| Impact | Runtime, data integrity, security, operations, maintainability, or user impact |
| Recommendation | The smallest reusable change that addresses the root cause |
| Priority and dependencies | Criticality, prerequisite decisions, and whether it blocks ingestion or can follow later |
| Acceptance criteria | Deterministic test or observable evidence that proves the change |
| General-plan handoff | Proposed phase/task and whether it belongs to the ingestion workstream or cross-cutting architecture backlog |

### Cross-cutting topics to resolve before recommending plan changes

The current read-only audit has raised the following topics for confirmation; they are not all established defects and must not be promoted into mandatory implementation tasks without evidence:

1. **Cross-replica coordination and idempotency:** the current catalog synchronization gate is an in-process semaphore. Confirm which operations can overlap across API replicas and identify the minimal reliable coordination and retry strategy.
2. **Logical uniqueness of provider offers:** assess whether the business identity `(ProviderId, ModelId, PeerId, NetworkId)` needs database-enforced uniqueness or another reconciliation safeguard. Account for nullable fields and existing duplicates before recommending a migration.
3. **Referential integrity:** review provider references from models, offers, health, and quota observations; recommend foreign keys only where lifecycle semantics and historical retention are understood.
4. **Startup, migration, and bootstrap ordering:** verify behavior with multiple replicas, missing configuration, failed migrations, and partial startup. Do not infer production safety from unit tests or CI alone.
5. **Provider registry cache consistency:** confirm how administrative provider changes would refresh the singleton registry, including behavior when persistence succeeds but cache refresh fails.
6. **Regression and failure testing:** evaluate deterministic coverage for concurrent/repeated refresh, cancellation, transaction rollback, partial-source failure, last-known-good preservation, recovery, and routing/offer parity.

For each topic, record whether it is a confirmed issue, an accepted limitation, a test gap, or a deferred enhancement. Prefer a generalized solution that benefits the wider AI-Gateway architecture over a models.dev-specific workaround.

### Items to consider for the general plan after validation

Once the relevant gates are closed and the final audit recommendations are reviewed:

- Keep a single pointer to this standalone plan in the models.dev execution phase; do not copy its detailed work packages into `docs/project-status.md`.
- Retain M12 as a separate deferred Admin UI task for read-only queries over persisted PostgreSQL data. It must not call external sources or trigger refresh/discovery.
- Retain M13 as a separate deferred Admin UI task for catalog-source registration and maintenance, using the generalized source-adapter and validation contract. Registering a source must not create or enable an operational provider or change credentials, economics, routing, or AUTO policy.
- Add only the cross-cutting improvements supported by the final evidence to the appropriate general-plan phase/backlog, with dependencies and acceptance criteria. Do not pull deferred live-provider, credential, deployment, OAuth, or production-browser validation into deterministic ingestion work.
- Update the general plan only after the handover table has been reviewed. Record accepted, deferred, and rejected recommendations explicitly so the same audit does not need to be repeated without cause.

### Handover completion criteria

- [ ] M1 is closed against a recorded current HEAD, with consumers, startup ordering, persistence constraints, and test coverage reviewed.
- [ ] M2 is closed with dated/versioned real endpoint fixtures, a tested endpoint-selection decision, and a proven provider/model mapping or an explicit unresolved-record policy.
- [ ] Each proposed improvement is classified as confirmed, inferred, or unverified and has evidence and acceptance criteria.
- [ ] Dependencies and priorities are agreed; the general plan contains only concise handoff tasks and a link to this detailed plan.
- [ ] M12 and M13 remain deferred follow-ups and do not expand the current ingestion implementation scope.
- [ ] No implementation or unrelated repository changes are made without explicit authorization.

## 13. Audit closure and recommendation register — 2026-10-12

This section closes the current **read-only repository audit and planning handoff**, not the Models.dev implementation workstream. No source code, migrations, workflows, deployment configuration, or general project-status document were changed as part of this audit. M1 remains partial and M2 remains blocked; their exit criteria below are mandatory and cannot be inferred from this audit.

### 13.1 Audited baseline

- Repository: `marcosbrandi/AI-Gateway`
- Branch: `integration/free-hosting-architecture`
- Inspected HEAD: `b0c72e654aa02ac3135703aee7cd6d9d41400e7a`
- Planning authority: this file.
- General status pointer: `docs/project-status.md`
- Implementation status: not authorized by this audit; no implementation changes were made.
- Limitation: live Models.dev endpoint payloads could not be captured completely in this environment. No endpoint has been selected and no complete fixture has been validated.

Revalidate the branch, HEAD, PR/base/merge state, and CI status immediately before implementation. Historical CI results do not establish that a later HEAD passed.

### 13.2 Findings and proposed handoff

The classifications below distinguish code/document facts from risks inferred from code. A risk is not a confirmed defect until a deterministic test or reproduction demonstrates it.

| Finding | Evidence and confidence | Impact | Smallest reusable change proposed | Priority / dependency | Acceptance criteria | General-plan handoff |
| --- | --- | --- | --- | --- | --- | --- |
| External catalog contract and identity mapping are unresolved | M2 records that complete public payloads for all three endpoints were not captured; high confidence that the gate is open | Data integrity and catalog correctness | Capture dated, complete fixtures; validate schema and the source-specific relationship before choosing an adapter | **Blocker** for ingestion; precedes M3 | Fixtures cover real payload shape, IDs, missing/null values, duplicates, type coverage and completeness; deterministic mapping tests pass | Keep in this workstream; do not implement before M2 closes |
| Current model identity is provider-scoped, not a proven global canonical registry | DbContext/model audit shows `DiscoveredModel` keyed by `(ProviderId, ModelId)`; resolver uses existing provider/model hints and syntax | Incorrect merges or duplicate conceptual models if source identity is guessed | Define field mapping and canonical identity policy from real source evidence; add a new structure only if required fields cannot be represented safely | **Blocker** for M3; depends on M1/M2 | No join by display name; ambiguous/unmatched records have explicit deterministic handling | Ingestion workstream |
| Bootstrap implementations have different ID comparison behavior | `ProviderBootstrapper` uses `OrdinalIgnoreCase`; hosted bootstrap uses database equality in `AnyAsync`; code fact, consequence depends on database collation and inputs | Duplicate/colliding IDs or inconsistent registry behavior | Establish one provider-ID normalization/equality contract and use it at input, persistence and cache boundaries | P2; resolve before expanding provider-source registration | Case-variant IDs are rejected or normalized consistently; tests cover both bootstrap paths and PostgreSQL behavior | Cross-cutting provider configuration |
| API-key bootstrap can race across replicas | Read-then-insert in `GatewayApiKeyBootstrapper` with unique hash index; race is code-evident, not reproduced | Startup failure under concurrent first bootstrap | Make the operation idempotent under the database uniqueness constraint and handle the expected conflict safely | P1 if multi-replica startup is supported; test before production scale-out | Concurrent bootstrap with same configured key leaves exactly one row and all replicas start or report a controlled outcome | Persistence/startup hardening |
| First health-state creation can race | `PostgresProviderHealthTracker.GetAsync` queries then inserts a row keyed by provider; race not reproduced | A request can fail during concurrent first access | Use conflict-safe initialization/upsert or equivalent transaction-safe operation | P2; validate with real PostgreSQL | Concurrent first reads produce one state row without unexpected request failures | Persistence/startup hardening |
| Offer reconciliation is serialized only inside one process | Singleton synchronization gate plus logical identity comparison; no database-enforced logical uniqueness was observed; cross-replica duplicate is a risk, not reproduced | Duplicate offers or inconsistent reconciliation under overlapping replicas | First inspect existing duplicates and nullable-key semantics; then choose DB uniqueness or another durable coordination strategy | P1 if multiple replicas can synchronize; depends on data/NULL policy | Two concurrent synchronizations on PostgreSQL preserve logical uniqueness, recover from conflicts, and retain last-known-good data on failure | Catalog/persistence hardening |
| Provider health, quota and offer/model references need lifecycle review | Some provider references in the inspected DbContext have no explicit FK; impact depends on deletion and history-retention semantics | Orphaned records or overly destructive cascades | Document lifecycle/retention first; add only constraints that match the agreed policy | P2; not an automatic migration request | Tests define provider deletion, historical records and retention behavior | Data-integrity backlog |
| Provider-wide quota observations may be excluded from model-specific lookup | `PostgresQuotaTracker.GetAsync` filters by model when a model ID is supplied; intended cumulative semantics are not yet proven | Incorrect eligibility if provider-wide and model-specific limits should combine | Specify quota-scope composition and encode it in a shared policy | P2; requires policy decision | Tests cover provider-wide exhausted/model available and inverse cases with expected results documented | Routing/quota hardening |
| Forwarded-header trust boundary lacks real-path validation | API clears known proxy/network lists and consumes forwarded headers; Nginx does not explicitly overwrite X-Forwarded-Host; exploitability not proven | OAuth callback/host trust and security boundary | Trust only the intended proxy chain and explicitly set/forward the required headers | P1 security review; before external OAuth production validation | Integration test through actual Nginx→API path proves spoofed client headers cannot control trusted host/protocol/prefix | Security/deployment phase |
| First-admin creation can race | Existence check followed by insert; current unique identity key only prevents duplicate same external identity; concurrency not reproduced | More than one initial administrator may be admitted in a race | Make first-admin bootstrap an atomic database-enforced decision | P1 security review | Concurrent first-admin attempts with different identities result in at most one initial admin | Admin-auth hardening |
| External identity contract does not centrally express verified-email semantics | GitHub-specific flow selects verified emails in its fallback, while common normalizer does not enforce a verified-email contract; provider semantics differ | Account-linking or bootstrap policy ambiguity | Define a normalized, provider-aware trusted identity contract instead of assuming identical claims | P2; before adding further identity providers | Tests cover verified/unverified/missing email and provider-specific subject normalization | Authentication architecture |
| Production encryption-key documentation conflicts | `docs/architecture.md` describes a production configuration key path while `docs/security.md` and code require `AI_GATEWAY_CREDENTIAL_MASTER_KEY` | Incorrect deployment configuration | Align architecture documentation to the enforced configuration contract | P2, low effort | Docs and configuration tests describe the same accepted production setting | Documentation maintenance |
| Missing database connection configuration fails indirectly | `AddPersistence` returns without registering the factory, while hosted consumers are still registered; code path is evident | Confusing startup failure and diagnosis | Validate required persistence configuration before registering dependent services | P2; independent of M2 | Missing configuration fails early with a clear, deterministic message | Startup/configuration hardening |
| Gateway API-key documentation may overstate current management endpoints | `docs/security.md` lists create/rename/rotate/revoke; inspected management routes did not show a corresponding API-key management surface; broader route coverage should be checked before asserting absence | Documentation/API contract mismatch | Verify full route and UI surface, then document only supported operations or create a separately scoped task | P2; confirmation required | Every documented operation maps to a tested supported path, or is explicitly marked planned | Admin/API backlog |

### 13.3 Decisions and non-negotiable boundaries

1. Do not select `api.json`, `models.json`, or `catalog.json` until M2 has complete, versioned fixtures and a tested source relationship.
2. Do not join source records by display name. Define deterministic handling for missing, ambiguous and unmatched identities.
3. Do not reuse provider discovery or offer synchronization as a substitute for external reference-catalog ingestion.
4. External catalog membership must not configure endpoints, authentication, credentials, provider enablement, discovery settings, pricing/economics, offers, routing policy or AUTO eligibility.
5. Missing price is unknown, never proof of free access.
6. Failed or partial source refresh must preserve the last-known-good persisted catalog.
7. Manual provider/model registration remains independent of external catalog membership.
8. The future Admin catalog query (M12) reads persisted PostgreSQL state only and must not trigger refresh or discovery. Source management (M13) remains a separate future task.
9. In-memory database tests and CI do not replace PostgreSQL concurrency/integrity tests or deferred real-world validation.
10. Do not add schema constraints or migrations until existing data, nullable identity fields, duplicate records and lifecycle/retention rules have been reviewed.

### 13.4 Remaining exit gates

- [ ] **M1:** Close the current consumer/data-flow audit with the exact source-field-to-existing-entity mapping, including Admin/API reads, routing/classification consumers, provider seed behavior, startup/migration order, constraints, and all reads/writes of canonical identity.
- [ ] **M2:** Capture complete real payloads for all three public endpoints, record retrieval date and URL, version fixtures, validate the schema and choose an endpoint/join strategy with tests.
- [ ] **M3:** Approve identity, precedence, provenance, conflict and unmatched-record rules based on M1/M2 evidence.
- [ ] **Cross-cutting:** For each proposed issue, record confirmed defect, inferred risk, test gap, accepted limitation or deferred enhancement; do not promote unverified risks to mandatory changes without evidence.
- [ ] **Handoff:** Review the recommendations and add only accepted, evidence-backed tasks to the general AI-Gateway plan. Keep detailed ingestion tasks in this plan and retain one pointer from `docs/project-status.md`.
- [ ] **Implementation authorization:** Obtain explicit approval before changing code, schema/migrations, workflows, deployment configuration or unrelated documents.

### 13.5 Audit outcome

The read-only audit and recommendation register are complete to the extent supported by the inspected repository snapshot. The plan is **ready to execute as a gated sequence**; the importer is not yet ready to implement because M1 is partial, M2 source evidence is incomplete, and M3 depends on those gates. This distinction is intentional: the team should start at M0/M1 and the source-capture work package below without waiting for another planning decision, but must not implement the importer or commit schema/identity decisions until the evidence gates pass. All code, migration, workflow and deployment changes remain subject to the project's normal implementation authorization.



## 14. Execution-ready runbook and decision rules

This section makes the workstream executable without requiring another planning round. Execute the work packages in order, recording evidence in the repository. A failed gate returns to the named decision task; it does not authorize guessing or silently skipping the gate.

### 14.1 Execution contract

- Start at M0 on the then-current approved work branch. Do not assume the historical HEAD in Section 13.1 is still current.
- The first work session is M0 + M1 closure and the M2 source-capture task. These are planning/evidence tasks, not importer implementation.
- Treat the three endpoint captures as a required source-contract experiment. The inability of an inspection tool to return a multi-megabyte response is not evidence that the source itself is truncated; use a network-capable local/CI environment to download each full response to a temporary file, validate it, and record byte count and SHA-256.
- If a live source cannot be fetched, returns non-success status, fails JSON parsing, changes shape unexpectedly, or appears incomplete, mark that capture failed and retry with bounded backoff. Do not create a fixture from a clipped response and do not mark M2 complete.
- After two bounded attempts for each URL in one run, record the failure details and continue with M1 tasks that do not depend on the payload. Retry M2 in a later run. This is a controlled retry, not a reason to block all independent audit work.
- Do not require user input for ordinary source-capture retries, test runs, or evidence recording. Escalate only if an irreversible product decision is required that cannot be resolved by the decision rules below; otherwise document the unresolved case and apply the safe fallback.

### 14.2 M0/M1 evidence outputs

Create or update a dated validation note under `docs/plans/validation/` (create the directory if needed) containing:
1. Repository, branch, exact HEAD, working-tree/diff state, PR/base/merge state, and latest applicable CI result.
2. Current entity/schema/migration inventory for providers, discovered models, offers, health, quota, credentials, and API keys.
3. Every read/write of provider ID, provider model ID, vendor ID, canonical model ID, offers/economics, and availability state across discovery, Admin/API, routing and AUTO eligibility.
4. Startup and deployment ordering for migrations, provider seed bootstrap, registry population, source bootstrap, and background discovery.
5. Existing indexes/constraints, known duplicate/null identity cases, and the database behaviors that unit tests do not exercise.
6. A field mapping worksheet with columns: source field/path, source meaning, target entity/property, owner (external/manual/provider-discovery/internal policy), null/unknown behavior, update precedence, and consumer.
7. A finding register classifying each item as confirmed defect, inferred risk, test gap, accepted limitation, or deferred enhancement.

M1 passes only when every field intended for ingestion has an owner and known consumers, and the mapping does not overwrite manually or operationally owned fields. Unknown fields may be explicitly ignored; no field may be imported merely because it exists in source JSON.

### 14.3 M2 source capture procedure

Capture these exact URLs independently:
- `https://models.dev/api.json?type=all`
- `https://models.dev/models.json?type=all`
- `https://models.dev/catalog.json?type=all`

For each response:
1. Save the unmodified response temporarily outside the repository; record UTC retrieval time, URL, HTTP status, content type, byte count and SHA-256.
2. Require HTTP success, non-empty body, successful full JSON parse, expected top-level kind, and no evidence of truncation. Record redirects and final URL.
3. Enumerate top-level keys/counts, provider/model record counts, duplicate IDs, null/missing fields, and type/status distributions without logging secrets (the source is public, but fixtures should still avoid unrelated bulk).
4. Compare all three shapes and locate an explicit, stable provider-model-to-underlying-model relationship. Do not infer a join from display name, family, matching suffix, or a guessed canonical ID.
5. Build a small, committed fixture derived from the real response that includes representative positive cases and edge cases: at least two providers sharing a model concept, provider-specific ID differences, model-only metadata, null/missing optional fields, unknown fields, a deprecated or non-chat model type if present, duplicate/conflicting identity if present, and a record with no safe link if present. If an edge case does not occur in the real source, add a clearly labelled synthetic unit-test case rather than misrepresenting it as source evidence.
6. Preserve source provenance in a fixture manifest: retrieval time, source URL, full-response SHA-256, source schema/shape version if exposed, extraction script/version, fixture path, selection rationale, and whether each record is source-derived or synthetic.
7. Do not commit the entire large live payload unless repository policy and fixture size justify it. The fixture is a reproducible contract sample; the manifest hash proves which full response was inspected. Keep full raw payloads in a temporary artifact or CI artifact if repository size policy disallows committing them.
8. Add deterministic tests against the committed fixture and validate that a changed/missing required path fails loudly rather than silently importing zero records.

**Endpoint decision rule:**
- Choose `catalog.json` only if the complete response contains the provider records and model-only metadata required by the approved mapping, with a proven stable relationship and no required information loss.
- Otherwise choose `api.json` plus `models.json` only if a tested, documented stable join exists and its coverage/ambiguity is quantified.
- If neither strategy provides a safe link for every record, import only the independently identifiable records, quarantine/unmap the rest with explicit diagnostics, and document the limitation. Never merge by display name and never fabricate canonical IDs.
- Record the decision, rejected alternatives, measured coverage, unresolved-record policy and test evidence in this plan before M3 is approved.

### 14.4 M3–M9 implementation order and deliverables

1. **M3 — Mapping decision:** approve the source adapter contract, provider/model identity mapping, field allowlist, precedence, provenance and unmatched/conflict policy. Output: decision record and deterministic mapping tests. No migration design is approved before this output.
2. **M4 — Orchestration:** implement one application-level ingestion/reconciliation service reused by startup/deployment bootstrap and Admin-triggered refresh. Define the controlled deployment execution point from the actual deployment topology; avoid uncoordinated per-replica refresh. Add run status/history and actionable errors. Source fetch, parse/validate, reconcile and commit must have clear boundaries.
3. **M5 — Persistence/reconciliation:** run a dry-run against existing data; report collisions, unmatched records, duplicate logical identities and affected counts. Only then design the minimum schema/migration change, if one is proven necessary. Require transaction-safe commit, idempotent retries and last-known-good preservation.
4. **M6 — Manual/provider discovery boundary:** add a test proving manually registered providers absent from Models.dev remain registerable and discoverable. Do not seed operational provider configuration from catalog source records.
5. **M7 — Offers/economics/AUTO:** test that external source fields cannot update provider offers, internal economics, free classification, credentials, endpoint/auth configuration, discovery flags or AUTO policy. Unknown price remains unknown.
6. **M8 — Admin/API:** add source status, last attempt/success, run history/counts and on-demand refresh. The refresh must call the same application service as bootstrap. Provider discovery remains a distinct action. Protect operations with existing Admin authorization and stable result/error contracts.
7. **M9 — Deterministic validation:** run the full test matrix below, migration checks, solution build, relevant scripts/CI and regressions. Record exact commands, commit SHA, exit codes and CI URLs in the validation note. A green build alone does not pass this gate.

### 14.5 Retry, rollback and stop rules

- Source fetch/HTTP/transient errors: bounded retries with backoff; retain the previous persisted snapshot.
- Parse/schema/identity validation errors: do not retry blindly as if transient; fail the run, preserve last-known-good state, record a useful diagnostic and require fixture/contract review.
- Database transient/serialization/unique conflicts: retry only the idempotent transaction boundary; do not rerun external fetch unnecessarily if the validated snapshot is already available.
- Cancellation or process termination before commit: no partial catalog changes. If the current persistence model cannot guarantee this, implement staging/transactional reconciliation before declaring acceptance.
- First-ever bootstrap with no valid snapshot: report failed/degraded initialization and do not report success. Choose startup blocking versus degraded API startup only after the existing deployment/readiness contract is inspected and documented; default to fail readiness rather than serve a falsely initialized catalog.
- Successful source fetch with zero records, unexpected large record-count collapse, missing required root sections, or a changed schema fingerprint: treat as suspicious/invalid, not as an instruction to delete all existing records.
- Any unresolved canonical identity, provider collision, or unexpected economics change stops destructive reconciliation and goes to the unmapped/conflict report.
- Never delete or mark provider-discovered availability unavailable solely because an external catalog record disappeared. Source membership and runtime availability are separate state machines.

### 14.6 Final release gate

The workstream is ready to hand off as implemented only after all M0–M9 acceptance gates pass with recorded evidence and the current HEAD is revalidated. M10 then updates the general plan with a concise pointer/status and accepted cross-cutting tasks only. M11 remains a separate real-world validation phase. M12 and M13 remain deferred.

**Execution status at plan closure:** the plan is ready to run from M0/M1 and the M2 source-capture experiment. This does not claim that source payload validation or importer implementation has already succeeded.


## 15. Execution checkpoint — 2026-10-14

The dated evidence note `docs/plans/validation/2026-10-14-models-dev-m0-m1.md` records the current execution results.

- **M0:** remote branch/HEAD/PR and exact-HEAD CI were revalidated. Local working-tree status cannot be established through the GitHub API and remains a required just-in-time local check.
- **M1:** partial domain/data-flow mapping is recorded. The full gate remains open pending the complete migration/index/constraint inventory, all relevant consumers/readers/writers, and deployment/migration/hosted-service startup ordering.
- **M2:** two bounded attempts were made for each of the three required live endpoints. The remote scraping output clipped the original response bodies at about 39 KB; this is a tooling limitation, not evidence that the source is truncated. No clipped payload was used as a fixture, and no endpoint or join strategy was selected. Retry from a network-capable local/CI environment and record full-response validation and hashes.
- **Implementation remains blocked:** no importer, schema/migration, CI workflow, deployment or provider-policy changes are authorized by this checkpoint. M3 remains blocked on complete M1 and M2 evidence.


## 16. M2 capture helper — 2026-10-14

Added `tools/research/capture-models-dev.ps1` to make the required full-response capture reproducible from PowerShell 7+. It writes payloads to a timestamped directory under `$env:TEMP` by default and records requested/final URL, retrieval timestamp, HTTP status, content type, byte count, SHA-256, top-level keys/counts, parse status and artifact paths in a manifest. It rejects non-success HTTP status, empty bodies, non-JSON content types, non-object roots and invalid JSON. It deliberately does not choose an endpoint, join records, or create fixtures.

Manual invocation:

```powershell
pwsh -NoProfile -File .\tools\research\capture-models-dev.ps1
```

The helper is a capture aid, not evidence that M2 has passed. It has not yet been run against the live endpoints here. PR CI run #948 completed successfully for the existing pipeline, including .NET build/tests, `Validate research scripts`, production Compose validation, and both production image builds. However, the `Validate research scripts` step parses only `scan-freellm.ps1`, `compare-freellm.ps1`, and `test-freellm-diff.ps1`; it does **not** parse or execute `capture-models-dev.ps1`. Thus the new helper still lacks CI syntax validation, and the live capture/endpoint contract remain unverified. No workflow was changed for this task. After a successful capture, review the full JSON shapes, then add endpoint-specific duplicate/null/identity coverage analysis and a fixture manifest as specified in §14.3. Do not commit the full payloads or use incomplete captures as fixtures.


## 17. Consolidated evidence and approved architecture decisions — 2026-11-18

This section is the current authoritative decision addendum. Where earlier sections or dated checkpoints describe gates as open, provisional, or undecided, this section supersedes those statements for the evidence and decisions explicitly recorded here. Historical checkpoints remain unchanged as historical records.

### 17.1 Evidence status

- **M0 — baseline:** complete for the approved planning baseline. Branch: `integration/free-hosting-architecture`; validated HEAD: `03933a4ae543fe9a29150d79ce9d85347b8bbcfe`; PR #13 remains open and unmerged. The local worktree was clean and synchronized at that HEAD. CI runs [#1072](https://github.com/marcosbrandi/AI-Gateway/actions/runs/44098063904) and [#1073](https://github.com/marcosbrandi/AI-Gateway/actions/runs/44098075574) passed on that exact HEAD: 203 tests, zero failures and zero skipped tests in each run, plus the applicable build, research-script, production Compose and API/Admin image validations. Do not infer that these results validate any later code changes.
- **M1 — domain/data-flow audit:** complete against HEAD `03933a4...`. `Provider` is operational configuration; `DiscoveredModel` is provider-scoped; `ProviderOffer` is runtime offer/economics state. There is no independent canonical external-catalog entity, source registry, provenance/snapshot/run-history entity, or distributed catalog lease in the audited baseline. Provider discovery and offer discovery are separate from external catalog ingestion. The existing `ModelIdentityResolver` is not a safe cross-provider canonical join. Runtime routing/AUTO consumes operational provider, model, offer, credential, health, quota, protocol and economics state; external catalog ingestion must not populate or imply any of these.
- **M2 — complete source capture and analysis:** complete. The uploaded `models-dev-m2.zip` was independently checked against its manifest: byte counts, SHA-256 hashes and full JSON parsing all matched. `catalog.json` is the exact combined union of `api.json` and `models.json`, so a single combined capture is sufficient for the initial import contract; do not redundantly ingest the two component payloads as separate sources.
- M2 observed 326 providers, 643 independent model records and 10,021 provider-specific model records. Of the provider-specific records, 8,564 (85.46%) contain `canonical_model_id`; 1,457 do not. There are 669 distinct canonical IDs; 66 do not resolve to a key in the independent model set, affecting 94 provider-model records. Forty independent model records are not referenced by provider-specific records. These unresolved, absent and unreferenced cases must be preserved/reported, not guessed or silently discarded.
- All provider, provider-model and independent-model map keys matched their record IDs in the capture. Provider-model records have a stable explicit `canonical_model_id` where present, but it is optional and not universally resolvable. Do not join by display name, family, suffix, or similarity. The capture's exact hashes and full field/type distributions are recorded in the M2 validation evidence from this workstream; the raw multi-megabyte payloads are not to be committed wholesale.
- **Representative versioned fixture and deterministic fixture tests remain prerequisites** before implementation relies on the contract. The successful full capture does not mean fixture creation or importer implementation has occurred.
- **M3–M9:** design/strategy decisions are recorded below; no implementation or automated validation of the future importer is claimed.

### 17.2 Domain, identity, provenance and reconciliation boundaries

1. External catalog data is a separate reference-data domain. It must not be imported into or conflated with operational `Provider`, `DiscoveredModel`, `ProviderOffer`, credentials, health, quota, internal economics, protocol compatibility, free classification, or AUTO eligibility.
2. Conceptual persistence responsibilities are source registry, source-run history, immutable/versioned snapshots, source-scoped providers, source-scoped model definitions, source-scoped provider-model entries, and a PostgreSQL-backed source lease. These are conceptual responsibilities, not approved literal table/entity names or a completed schema.
3. Identity is source-scoped. Provider identity is `SourceId + ExternalProviderId`; independent model identity is `SourceId + ExternalModelId`; provider-model identity is `SourceId + ExternalProviderId + ExternalModelId`. A canonical ID is optional and source-scoped. Never infer a global identity from a name or provider-specific ID.
4. Preserve missing canonical IDs, unresolved canonical references, and model-only records without provider references. Keep model-only metadata separate from provider-specific implementation metadata.
5. Use explicit source-field allowlists and field ownership. Unknown optional fields may be ignored; missing optional values mean unknown, not guessed. Provider endpoint, auth/environment configuration, credentials, operational enablement/discovery settings, source costs and routing policy are not imported.
6. External source costs never update internal economics or establish free status. Missing/partial price information is not proof of zero cost. Catalog membership never establishes availability, credentials, protocol compatibility, quota, health or routing eligibility.
7. Preserve source provenance: source identity, retrieval time, source URL, content hash, contract/schema version or fingerprint, run outcome and record counts. Keep run summaries/history and last-known-good snapshots. Do not persist full raw payloads indefinitely.
8. A complete valid snapshot is staged and validated before publication. Publish by atomically switching the active snapshot pointer in a short database transaction. Consumers read only the active snapshot. Failed, partial, malformed, incompatible or suspicious snapshots never replace it.
9. A successful full snapshot may mark source records absent from the new snapshot as no longer current, while preserving snapshot history. Failed/incomplete snapshots cannot do so. No source may overwrite another source's records.
10. Hash-identical input is idempotent and does not republish. Fetch/parse/validation is outside a long-running database transaction; only publication is atomic.

### 17.3 Approved startup, readiness and bootstrap behavior

- API startup must be non-blocking with respect to models.dev. Runtime providers and unrelated features continue operating when the source is unavailable.
- Preserve the implemented health contract: `/health/live` is process liveness; `/health/ready` checks operational readiness (including PostgreSQL); `/health` remains a backward-compatible readiness alias. External catalog availability does not affect these endpoints.
- External catalog status/readiness is reported independently. `NeverSynchronized`, `Stale`, or a latest failed run does not remove the API from service. If no valid snapshot exists, the catalog itself is unavailable/not ready; if a previous valid snapshot exists, it remains available even when stale or when the latest refresh failed.
- Initial staleness threshold is **7 days**, configurable per source in application settings/environment configuration. Staleness is calculated from the last successfully published snapshot; stale data remains available and is not automatically discarded.
- Bootstrap is a **separate deployment job**, executed after database migrations. It invokes the same application synchronization service used by manual Admin refresh and must not run independently in every API replica. The API can start independently of the job.
- The Admin frontend initializes independently of bootstrap but displays a blocking modal overlay until the public initialization-status endpoint confirms an active snapshot. This does not change API liveness/readiness or delay Web startup.
- The repository carries a versioned offline initial snapshot for each configured source. For models.dev, this is the reviewed combined capture described in §17.12. The deployment image must include the snapshot and provenance manifest; bootstrap resolves its path from explicit configuration or a stable application-relative default, never from the process working directory.
- If a source has **no active snapshot**, bootstrap validates and imports the repository snapshot first, preserving its original source-capture timestamp and content hash. It then attempts an online refresh. If the online refresh succeeds and passes all validation/publication gates, it becomes active; if it fails or is unavailable, the offline snapshot remains active.
- If an active snapshot already exists, bootstrap **never imports or republishes the repository snapshot over it**, regardless of the packaged file's age. It attempts the normal online refresh; failure preserves the active last-known-good snapshot.
- Freshness is based on the source snapshot's original capture/publication time, not its later import time. An old seed can therefore be immediately reported as Stale while remaining available.
- Offline import and online refresh use the same source-scoped lease, validation, reconciliation and atomic publication service. The offline path does not bypass count-reduction, empty-snapshot, identity, provenance or last-known-good protections.
- The bootstrap job uses the same PostgreSQL lease and fencing-token mechanism as manual refresh, is safe to rerun, and a failure does not block operational provider functionality. If no prior snapshot exists, catalog state remains unavailable; if one exists, it remains active.
- A distributed PostgreSQL lease provides exclusivity across replicas. The lease has expiry, renewal, unique executor identity and a monotonically increasing fencing token. Publication must verify the current fencing token so an expired/stale executor cannot publish after a newer executor has taken over.

### 17.4 Approved validation, retention and retry policy

- Reject empty snapshots by default.
- Compare provider, independent-model and provider-model record counts independently with the last valid snapshot. Reject a reduction greater than 50% in any one of these sets; the initial configurable `MinimumRetainedPercentage` is 50. A rejected snapshot does not replace the last valid snapshot.
- These checks also apply with no previous baseline insofar as empty-snapshot rejection and structural/contract validation can be applied.
- Always retain the active snapshot and at least one previous valid snapshot. Retain summarized run history for **90 days**, configurable in application settings. Cleanup must never delete the active snapshot. Do not retain full raw payloads indefinitely.
- Use bounded retries with exponential backoff and jitter for transient failures; respect `Retry-After` where supplied. Do not blindly retry invalid JSON, incompatible schema, or permanent contract errors.
- A valid empty response is not treated as a successful instruction to erase data; it is rejected under the default empty-snapshot policy. Large count reductions are evaluated independently for all three record sets.
- Keep the last-known-good snapshot on any fetch, parse, validation, persistence or publication failure. Record a useful run outcome and diagnostic without logging raw payloads or secrets.

### 17.5 Approved manual-refresh and Admin API contract

All endpoints below require the existing Admin authorization policy. DTOs are separate from persistence entities; IDs are stable; timestamps are UTC; raw source payloads are never returned.

| Endpoint | Approved behavior |
|---|---|
| `GET /internal/external-catalog` | Return current source state and active snapshot metadata |
| `GET /internal/external-catalog/runs` | Return paginated run history |
| `GET /internal/external-catalog/runs/{runId}` | Return one run's execution details |
| `POST /internal/external-catalog/synchronize` | Request a refresh through the shared application service |

- A newly accepted refresh returns **202 Accepted**, a `runId`, a `statusUrl`, and an HTTP `Location` header.
- If the source already has an active run, return **409 Conflict** with code `catalog_sync_already_running`, the `activeRunId`, and its `statusUrl`. Do not queue a duplicate or wait for the active run.
- Proposed catalog state values are `NeverSynchronized`, `Running`, `Available`, `Stale`, and `Failed`. Latest run outcome is a separate dimension from current snapshot availability/staleness.
- Run records include source and contract version, start/end UTC, content hash, outcome/reason, counts, published/preserved snapshot, duration and retry count. Avoid raw payloads and sensitive data in logs.
- Metrics should cover duration, success/failure, age of last valid snapshot and imported record counts. The existing `/health` liveness behavior must not be changed by catalog state.

### 17.6 Approved contract compatibility and multi-source architecture

- Build a multi-source architecture from the beginning, but implement only the models.dev adapter initially.
- Each source has independent identity, configuration, validation, staleness policy, retention/validation thresholds, history and active snapshot. Data and publication are isolated by source.
- Source-specific adapters implement shared internal contracts; adding a source must not require changing the synchronization core or persistence semantics. Do not build speculative generic features without a demonstrated need.
- Each adapter explicitly declares the source contract versions it supports. Record the contract version and schema fingerprint for each run/snapshot.
- Additive unknown optional fields may be ignored. Missing required fields, incompatible types/structure, or an unsupported contract version fail validation and prevent publication. No silent coercion or guessed defaults.
- On contract incompatibility, preserve the active last-known-good snapshot and report a failed run requiring adapter/fixture review. Do not make a source schema change look like a successful empty import.

### 17.7 Approved PostgreSQL integration-test strategy

- Use a real PostgreSQL service container in GitHub Actions for integration tests, with a configurable connection string so the same tests can run locally against a PostgreSQL instance.
- Do not add a Testcontainers NuGet dependency at this stage.
- Keep EF Core InMemory tests for fast unit-level behavior, but do not treat them as proof of PostgreSQL transaction, locking, constraint or concurrency behavior.
- PostgreSQL integration tests must cover distributed lease exclusivity, lease expiry/takeover, renewal, monotonically increasing fencing tokens, stale-executor publication rejection, atomic active-snapshot publication, rollback, uniqueness/foreign-key/index constraints and concurrent refresh behavior.

### 17.8 Test acceptance matrix

Before importer implementation is considered complete, deterministic tests must cover at least:

- Real, versioned representative fixture; full parsing; required/optional/null/unknown fields; missing canonical IDs; unresolved canonical references; unreferenced model-only records.
- Source-scoped identity isolation, identical external IDs across different sources, provider-specific model IDs, and proof that no name/suffix-based joins occur.
- Empty and populated database migrations, repeated/idempotent import, active and previous snapshot retention, run-history retention and cleanup safety.
- Atomic publication, failed publication rollback, last-known-good preservation and hash-identical no-op behavior.
- Lease exclusivity across independent database connections/replicas, expiry/takeover, renewal, fencing-token monotonicity and stale executor rejection.
- Transient timeout, HTTP 429 with `Retry-After`, 5xx, malformed/truncated JSON, unsupported/incompatible schema, empty snapshot, suspicious count reductions and recovery on a later valid run.
- Isolation tests proving catalog ingestion does not mutate operational providers, discovered models, offers, credentials, health, quota, economics, free classification or AUTO eligibility.
- A provider absent from models.dev remains manually registerable and discoverable through its configured provider discovery adapter.
- Admin authorization (anonymous/non-admin denied, Admin accepted), status/history/detail, 202 and 409 semantics, duplicate refresh behavior, cancellation and no raw payload/secret exposure.
- Catalog outage or first-bootstrap failure does not block runtime providers or overall application readiness.
- InMemory tests remain useful but do not replace PostgreSQL integration coverage.

Existing test patterns identified in the audited baseline include xUnit, ASP.NET Core TestServer, EF Core InMemory and tests around catalog synchronization, identity resolution, migrations, Admin authentication, provider creation, offer discovery and AUTO routing. No Testcontainers package was identified in the test project at the time of audit.

### 17.9 Explicitly deferred and prohibited work

- No importer, domain entities, migrations, source registry, persistence schema, API endpoints, Admin UI, CI workflow, deployment job, runtime code, or provider policy has been implemented by this documentation update.
- Do not implement until representative versioned fixtures and deterministic fixture tests are present, the final implementation baseline is revalidated, and the user explicitly authorizes implementation.
- Do not modify existing operational provider/discovery/offer/economics/AUTO behavior as part of external catalog ingestion.
- Do not make catalog availability a dependency of API liveness/readiness or runtime routing.
- Do not add Testcontainers at this stage.
- Admin UI source management and the broader persisted catalog query remain separate deferred follow-up tasks as described earlier in this plan.
- The separate issue in the existing OpenAI-compatible offer discovery parser—partial missing price fields potentially being treated as zero/free—was identified during M7 review. It is pre-existing and out of scope for this catalog workstream; track/fix it separately with tests for missing, partial, explicit-zero and positive price values.

### 17.10 Current gate and next action — 2026-11-27

The representative versioned fixture and deterministic fixture-integrity tests have been delivered on integration/consolidated. The recorded remote baseline is HEAD 68ffc48f061db8926c826004f8aca7ff80b491ec. Build [#1157](https://github.com/marcosbrandi/AI-Gateway/actions/runs/45861335994) completed successfully for this exact HEAD: 222 tests passed, zero failed and zero skipped; build reported zero warnings and zero errors, and research-script, Compose and production API/Admin image validation jobs were green.

- **M0:** remote branch/HEAD and exact-HEAD CI evidence were revalidated. PR #13 remains open and unmerged. The local worktree state has not been confirmed in this review, so local clean/synchronized status remains an outstanding M0 check.
- **M1:** the static domain/data-flow audit was revisited against the consolidated implementation baseline. It is not live PostgreSQL or runtime validation.
- **M2:** the complete original source capture and its provenance/hashes remain verified as recorded in §17.1.
- **Fixture gate:** delivered. The representative fixture and manifest are checked in under docs/plans/validation/fixtures/models-dev/catalog-v1/; executable deterministic tests are in src/AiGateway.Tests/ModelsDevCatalogFixtureTests.cs. They validate fixture structure, map-key/record-ID consistency, canonical-ID edge cases, the unreferenced independent model, provider model entries, and fixture/manifest integrity.
- **M3–M9:** design decisions and validation strategy have been analyzed and consolidated, but importer implementation, PostgreSQL integration tests, and execution of the future importer test matrix are not complete.
- **M10:** the handoff into the general project plan is aligned by this documentation update. The offline-seed/bootstrap decision is specified in §17.12 and referenced in §17.3.

The next technical gate is to obtain local M0 branch/HEAD/worktree confirmation, then perform a just-in-time review of the exact implementation baseline before separately authorizing importer implementation. Build #1157 does not validate code changes made after its exact HEAD.

### 17.11 Fixture and deterministic-test delivery — 2026-11-27

The preparation contract dated 2026-11-25 has been fulfilled for the representative source fixture and its deterministic integrity tests:

- The selected source remains the single combined https://models.dev/catalog.json?type=all capture. The original archive was independently checked against its manifest; the combined capture is the exact union of api.json and models.json.
- The checked-in fixture is validation/fixtures/models-dev/catalog-v1/catalog.json, with its provenance manifest at validation/fixtures/models-dev/catalog-v1/manifest.json.
- The representative fixture contains 1 provider, 2 independent models and 9 provider-model records. It preserves a resolved canonical reference, a missing canonical ID, an unresolved canonical reference, and an independent model not referenced by provider-specific entries.
- Fixture SHA-256: ec07cfa57b16ce2ab2de774d6d3a7a2b321b7346c179d5f9fe142d26c82f1afc.
- Original M2 archive SHA-256: 1d5a0a2a60cdd99c6f0662dc9d0d255313ef61403097e270e1296199fed6fe1b; combined source catalog SHA-256: 3fc76d9b0ebec0052cb97fcaf27c3b7df40bf9f59b0a434f3270c0c3e3cc689d.
- Tests are offline and deterministic. They validate fixture parsing and selected source identity/canonical-reference cases, plus byte count and hash against the manifest.
- Synthetic malformed/incompatible payload tests, duplicate-identity parser tests, and importer/reconciliation/transaction tests remain future work for the adapter and importer implementation. Their absence is not concealed by the fixture-integrity test result.

The 2026-11-25 contract note remains as historical preparation evidence and is updated to distinguish completed fixture delivery from deferred negative/parser/importer tests.

### 17.12 Committed repository snapshot and offline bootstrap policy — 2026-11-27

#### Purpose

A new Staging/Production installation must be able to initialize the external reference catalog without requiring models.dev to be reachable at deployment time. The reviewed offline capture is therefore a versioned deployment input, not merely a developer-local Library artifact.

#### Versioned artifact — committed

- The repository now carries one complete, combined models.dev catalog snapshot plus its provenance manifest. It is the response from `https://models.dev/catalog.json?type=all`; do not add `api.json` and `models.json` as separate overlapping sources.
- Committed artifact paths:
  - `data/external-catalog/models-dev/2026-11-27/catalog.json.gz`
  - `data/external-catalog/models-dev/2026-11-27/manifest.json`
- The manifest is `manifestVersion=1.0.0`, `sourceContractVersion=1.0.0`, and `status=complete`. It records source ID `models.dev`, the requested and final URL, capture time `2026-11-27T14:56:15.094950+00:00`, HTTP 200, content type `application/json`, original response size 7,469,416 bytes, and original response SHA-256 `3b1c7ac483fdabed3ff88aa30856442d04122e0b8de8076a7dfc3ec9842047b2`.
- The gzip artifact is 782,948 bytes with SHA-256 `a8ffcc297283c8d75ca2ba98e6eb67f99bf46c1d76374e08d430773f77ee3f29`. Its uncompressed size is 7,469,416 bytes and its uncompressed SHA-256 matches the original response: `3b1c7ac483fdabed3ff88aa30856442d04122e0b8de8076a7dfc3ec9842047b2`.
- The captured catalog contains 328 providers (all 328 with models), 661 independent models, and 10,162 provider-model entries. Of the provider-model entries, 8,830 have a canonical model ID; the manifest records 679 distinct canonical IDs, 69 unresolved distinct canonical IDs, and 51 unreferenced independent models. These are source-capture counts, not counts of operationally configured or executable AI-Gateway providers/models.
- The temporary workflow used to capture and validate this artifact was removed after the snapshot was committed. No permanent snapshot-capture workflow was added.
- Do not commit redundant component payloads or an indefinite history of every full raw response. Retain the reviewed seed needed for reproducible bootstrap and use database snapshot/run retention for operational history.
- The committed artifact is not yet packaged into the deployment image/build context. The eventual deployment image/build context must include the versioned seed and manifest. Bootstrap must locate it using explicit configuration or a stable application-relative path; it must not depend on the developer's Library, a mounted workstation directory, or the current working directory.

#### Bootstrap decision table

| PostgreSQL state | Required behavior |
|---|---|
| No active snapshot for the source | Validate and import the packaged offline seed; then attempt an online refresh |
| Offline seed invalid/missing and no active snapshot | Record bootstrap failure; catalog remains unavailable; API and operational providers continue |
| Offline seed imported; online refresh succeeds and validates | Publish the online snapshot atomically; retain the offline snapshot as previous valid history |
| Offline seed imported; online refresh fails, is unavailable or is rejected | Keep the offline snapshot active |
| An active snapshot already exists | Never import the packaged seed over it; attempt online refresh only |
| Existing active snapshot and online refresh fails | Preserve the existing active snapshot |

#### Temporal and state semantics

- Preserve the source capture timestamp. Import time and database publication time are separate timestamps and must not rewrite source age.
- Staleness is computed from the last successfully published snapshot's source freshness timestamp under the configured seven-day threshold. The committed seed was captured on 2026-11-27; if no newer valid online snapshot is published, its age must be evaluated from that capture timestamp, not from a later import time.
- A later deployment must not make an old seed appear fresh merely because it was imported again. An identical hash to the currently active snapshot is an idempotent no-op.
- The offline seed and online adapter share source identity, contract validation, count safeguards, staging, lease/fencing, atomic publication, provenance and last-known-good rules. The seed path is not a privileged bypass.

#### Operational boundaries

- Bootstrap remains a separate one-shot deployment job after migrations, not an API hosted service and not one job per API replica.
- API startup/readiness and operational provider discovery/routing do not wait for models.dev or depend on catalog availability.
- Manual Admin refresh and deployment bootstrap use the same application-level synchronization/publication service and PostgreSQL source lease.
- The committed repository artifact is a deterministic bootstrap seed. It does not authorize a recurring scheduler, automatic periodic refresh, changes to operational provider/model/offer records, or import of credentials, endpoints, costs, free status or routing policy.
- Adding the binary/compressed artifact to deployment images, implementing the bootstrap executable, and changing CI/CD/Compose remain separate implementation/deployment scopes. The artifact's presence in Git does not imply that it is already available inside a production image or consumed by a deployment job.

#### Acceptance criteria for the artifact/bootstrap implementation

- The committed seed and manifest are verified in CI by byte count and SHA-256 after decompression.
- A fresh PostgreSQL database imports the seed and records its original source timestamp/provenance.
- A valid online response replaces the seed through the normal atomic publication path.
- An unavailable or invalid online source preserves the seed as active.
- A database with an active newer snapshot never regresses to the packaged seed.
- Repeated bootstrap is idempotent and does not reset freshness.
- The packaged artifact is present in the exact Staging/Production deployment image or artifact consumed by the job.
- Bootstrap failure does not block API liveness/readiness or operational provider functionality.


### 17.14 M3 persistence model implementation — 2026-11-27

**Status:** Initial additive EF Core persistence model and migration implemented on `feature/models-dev-catalog-persistence`; CI validation pending. No deployment or database migration has been executed.

**Tables added (seven):**
- `external_catalog_sources`: source configuration, freshness threshold, timestamps and nullable active-snapshot pointer.
- `external_catalog_snapshots`: immutable snapshot provenance, contract versions, hashes, independent population counts, validation summary and publication/failure state.
- `external_catalog_sync_runs`: durable execution history and published/preserved snapshot references.
- `external_catalog_sync_leases`: source-scoped owner, expiry and monotonically increasing fencing token.
- `external_catalog_providers`: provider records scoped by snapshot.
- `external_catalog_independent_models`: provider-independent model records scoped by snapshot.
- `external_catalog_provider_models`: provider-specific model records scoped by snapshot and provider.

**Identity and safety properties:**
- External records have no relationship to operational `Provider`, `DiscoveredModel` or `ProviderOffer`.
- Provider-model rows require a provider record in the same snapshot.
- Canonical IDs are nullable, indexed for lookup, and deliberately have no FK to independent-model rows; unresolved and absent canonical references remain representable.
- JSONB metadata columns are intended only for explicit allowlisted projections, never raw source payload retention.
- The source's active pointer is nullable during initialization and constrained to a snapshot belonging to that same source.
- The schema change is additive; no operational table, existing row, provider credential, economic value or routing policy is modified.

**Implementation boundary:** this increment establishes persistence structure only. It does not yet implement source parsing, source adapters, snapshot staging/publication, distributed lease operations, Admin endpoints, bootstrap, retention or recovery.

**Validation gate:** exact-commit CI must pass. PostgreSQL integration tests for additive migration and operational-data preservation remain a later M5 gate. Production migration and deployment are explicitly not performed here.


### 17.15 M4 distributed lease foundation — 2026-11-27

**Status:** Initial implementation committed to `feature/models-dev-catalog-persistence`; exact-commit CI and PostgreSQL concurrency validation pending.

- Added the application contract `IExternalCatalogLeaseStore` and immutable `ExternalCatalogLease` capability.
- Added a PostgreSQL implementation using a single atomic `INSERT ... ON CONFLICT ... WHERE ... RETURNING` statement. Only one executor can acquire an unexpired source lease; expired leases can be taken over.
- The fencing token increments on every successful acquisition. Renewal requires matching source, owner, token and a lease that has not already expired.
- Release expires the row instead of deleting it, preserving the fencing-token sequence and preventing token reuse after reacquisition.
- Lease operations use the shared `IDbContextFactory<AiGatewayDbContext>` registration. Lease expiry, acquisition, renewal and release timestamps are generated and compared with PostgreSQL `clock_timestamp()`, avoiding replica-local clock skew.
- The lease store does not yet publish snapshots or write sync-run state. Every later publication transaction must verify the current owner and fencing token in PostgreSQL in the same transaction as the active-snapshot pointer swap; merely holding an in-memory lease object is not sufficient.
- No source adapter, retry policy, parser/importer, snapshot staging, Admin API, worker, bootstrap executable, or recurring scheduler is included in this increment.
- Validation required before relying on this implementation: exact-commit CI; PostgreSQL tests with independent connections proving exclusive acquisition, expiry/takeover, monotonically increasing fencing tokens, renewal rejection after expiry/takeover, and stale-owner release rejection.


### 17.16 M4 durable synchronization-run lifecycle — 2026-11-27

**Status:** Persistence contracts and PostgreSQL implementation committed for CI validation. No importer, snapshot staging/publication, background worker, or Admin API is included.

- Added `IExternalCatalogSyncRunStore` with fenced run creation/completion and interrupted-run recovery.
- Run creation requires an enabled source and the current, unexpired lease owner/fencing token. A PostgreSQL transaction-scoped advisory lock serializes duplicate start requests for the same source; an active `Pending`/`Running` run blocks another start.
- The lease row is locked and revalidated with `clock_timestamp()` during start and completion. This prevents a lease takeover from racing a run-state transition. All lease timestamps and expiration checks now use PostgreSQL's clock, not replica-local clocks or transaction-start `CURRENT_TIMESTAMP`.
- A run records the active snapshot present at start as `PreservedSnapshotId`. Failure/cancellation updates run history and source error state without changing the active snapshot pointer.
- Recovery marks sufficiently old `Pending`/`Running` runs as `Failed/Interrupted` only when no unexpired lease exists for that source. Lease acquisition, run start and recovery serialize on a source-scoped PostgreSQL advisory transaction lock; recovery rechecks and locks the lease row before closing runs, then updates source error state. It uses PostgreSQL time and preserves the active snapshot.
- The run store does not yet mark a snapshot as published or change `ActiveSnapshotId`; that operation must be implemented separately as a single fenced transaction with snapshot publication.
- Required validation still includes PostgreSQL integration tests for simultaneous starts, lease takeover races, stale-owner completion rejection, interruption recovery with and without a live lease, and active-snapshot preservation. Existing CI tests exercise EF model shape and DI registration only.


### 17.17 M4 fencing and PostgreSQL integration validation — 2026-11-27

**Status:** Implemented on the PR branch; PostgreSQL integration tests and exact-commit CI pending.

- Each durable run now stores the exact fencing token that created it. Completion requires both the currently valid lease and the same token persisted on that run; a replacement lease cannot complete an earlier run.
- Lease acquisition, run start and interrupted-run recovery use the same source-scoped PostgreSQL advisory transaction lock. Recovery rechecks and locks any lease row before marking runs interrupted, including when no lease row existed when recovery began.
- Recovery now updates the source last-error and update timestamps when it closes interrupted runs.
- CI provisions PostgreSQL 17 and sets `AI_GATEWAY_TEST_POSTGRES` for integration tests.
- Added isolated-schema integration tests that apply the real EF migrations and exercise lease takeover/fencing, concurrent run starts, stale completion rejection, interrupted-run recovery with and without a live lease, and preservation of the active snapshot after a failed run.
- Each integration test creates and drops its own schema; no shared test data or production database is used.


### 17.18 M4 fenced snapshot staging and atomic publication — 2026-11-27

**Status:** Implemented on the PR branch; PostgreSQL integration validation pending.

- Added an application contract separating staging from publication. Staging writes one immutable snapshot and its provider, independent-model and provider-model rows with status `Staging`; it does not modify the active pointer.
- Staging validates source provenance hashes, contract versions, bounded metadata JSON projections, duplicate source identities and provider-model references before persistence. Canonical model references remain nullable/unresolved and are not required to match the independent-model list. Each synchronization run owns at most one staged snapshot; retries with identical hashes return the existing staged snapshot rather than duplicating catalog rows.
- Both staging and publication require the current, unexpired lease owner and fencing token and the same token persisted on the Running synchronization run.
- Publication is a single PostgreSQL transaction. It marks the staged snapshot Published, swaps the source active-snapshot pointer only if it still equals the run's preserved snapshot, updates source success/freshness state, and marks the run Succeeded with provenance and counts.
- Any failed guard rolls the transaction back; the previous active snapshot remains unchanged. Staging failure also rolls back the new snapshot and its child rows.
- The operation writes only `external_catalog_*` tables. It does not create or modify operational providers, discovered models, offers, credentials, pricing, availability or routing policy.
- A staged snapshot abandoned after lease loss is not publishable by a replacement executor because its run and fencing token do not match. Retention/cleanup of abandoned staging snapshots is a separate recovery concern.

### 17.19 Operational-data isolation test — 2026-11-27

**Status:** Initial PostgreSQL persistence-boundary test added on the PR branch. This is partial M7 evidence, not completion of the full M7 gate.

- The integration test seeds an independently managed operational provider, discovered model, provider offer with non-zero economics, and active encrypted credential.
- It stages and publishes a separate external catalog snapshot for a distinct external provider/model identity.
- It verifies that the operational provider's endpoint and credential reference, enablement, AUTO candidacy, paid-fallback policy, discovery flag, classification hints, discovered-model identity/classification, offer pricing/free classification, and encrypted credential remain unchanged.
- It also verifies that the manual operational provider/model/offer/credential row counts remain unchanged and that the external provider identity is stored only in the external-catalog snapshot.
- External metadata in the test is limited to benign allowlisted-style catalog facts. The persistence store is not a source parser and does not itself prove that a future parser will discard endpoint, credential, price, free-status, or policy fields.
- **Remaining M7 gate:** once the source adapter/parser and shared ingestion service exist, add tests proving prohibited source fields are excluded from projections and cannot influence operational offers, economics, free classification, credentials, endpoint/auth configuration, discovery flags, or AUTO policy. Unknown prices must remain unknown. Do not treat this persistence-boundary test as sufficient evidence for that future mapping boundary.

**CI evidence:**
- Commit `119703e5be8da396e458d633a8a260375db351ec`, run [#1187](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46065441840), completed successfully across build, tests, research scripts, Compose validation, and both production images.
- The test and documentation additions are in commit `8c6d3ee0959b68009b9147b644190a7f9d4abd80`; exact-commit run [#1189](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46065868334) is pending. Run [#1188](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46065804659) validates the intermediate test commit, not the latest documentation commit.

### 17.20 models.dev parser, source transport and offline seed reader — 2026-11-27

**Status:** Implemented on the PR branch; full parser/seed validation passed CI on the parser-only commit. The latest combined synchronization/seed-import commit is still being validated.

- Added the shared `IExternalCatalogSourceParser` contract and registered the models.dev parser as a source-specific implementation.
- The parser accepts only manifest version `1.0.0` and source contract version `1.0.0`, source id `models.dev`, complete captures, HTTP 200, JSON content type and the official `https://models.dev/catalog.json?type=all` requested/final URL.
- Validates UTF-8 payload byte count and SHA-256, UTC retrieval timestamp, duplicate JSON property names, map key/record ID equality, required root maps and non-empty provider/independent/provider-model populations.
- Preserves absent and unresolved `canonical_model_id` values. It does not infer canonical IDs from display names and does not discard unreferenced independent models.
- Builds bounded allowlisted metadata projections only. Provider API, environment, package and documentation fields are not persisted as provider configuration; source cost fields are excluded. Nested modalities, limits and weights are projected field-by-field. Unknown optional fields are ignored and counted in validation summary.
- When a manifest declares population counts, the parser checks them against the parsed catalog, including distinct/unresolved canonical IDs and unreferenced independent models.
- Gzip seed handling verifies the compressed artifact SHA-256, declared compressed/uncompressed lengths and uncompressed SHA-256 before bounded decompression. Limits: 16 MiB compressed artifact, 32 MiB uncompressed payload and 256 KiB manifest.
- Added the HTTP fetcher for the official combined catalog. It bounds the response at 32 MiB, requires JSON content type, records provenance, retries 429/5xx/network/timeouts up to four attempts, respects bounded Retry-After and uses exponential backoff with jitter. API HttpClient timeout is 30 seconds.
- Added an offline seed loader with configurable seed/manifest paths. Relative paths resolve from `AppContext.BaseDirectory`; the default manifest is adjacent to the seed. It does not depend on the process working directory.
- Parser tests include the committed full gzip seed and assert 328 providers, 661 independent models, 10,162 provider models, 69 unresolved canonical IDs and 51 unreferenced independent models. CI run [#1202](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46066818203) completed fully green for that parser/seed implementation.

### 17.21 Shared synchronization orchestration — 2026-11-27

**Status:** Application service implemented; PostgreSQL integration tests added.

- Added `IExternalCatalogSynchronizationService` and a shared implementation used with a caller-supplied source-document loader. This permits online refresh and offline bootstrap to use the same lease/run/parse/stage/publish path.
- The service resolves a parser by source ID, acquires a ten-minute PostgreSQL lease, starts a durable run, loads and parses the source document, stages the snapshot, and invokes the atomic publication transaction.
- A held lease returns `AlreadyRunning` without invoking the source loader. Invalid payloads fail the durable run. Cancellation is recorded when possible. Lease release is attempted in all execution paths; an expired executor remains fenced by the persistence layer.
- The service records source hash, record counts and retry count when available. Failure codes distinguish invalid payload, source unavailable, lease loss, publication rejection and general synchronization failures.
- Added PostgreSQL tests for successful parse/stage/publish, failed source hash preserving the last-known-good active snapshot, and a busy source not being fetched.
- Added a full offline-seed-to-PostgreSQL integration test that loads the committed gzip seed through the seed loader and the same synchronization service, checks all 328/661/10,162 catalog row counts, and verifies operational Provider, DiscoveredModel, ProviderOffer and ProviderCredential tables remain empty.
- **Not yet implemented:** the one-shot bootstrap executable/Compose service, durable Pending-run queue and Admin API/worker. The source loader and shared service are prerequisites, not substitutes for those delivery components.

### 17.22 Validation checkpoint — 2026-11-27

- CI [#1203](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46066907330), [#1204](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46066994164), [#1205](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46067165231), [#1206](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46067226629), [#1207](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46067462506), [#1208](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46067521180) and [#1209](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46067619865) completed successfully at their respective commits.
- Runs #1210, #1211 and #1212 failed during Build because `InfrastructureRegistration.cs` did not import the namespace containing `ModelsDevCatalogSeedLoader`. No tests ran in those attempts; the import was added in commit `d76fd0f9bac1153d8727ac868270546f9f7c65ed`.
- Run #1213 and documentation follow-up run #1214 then failed during Build because `ModelsDevCatalogSeedLoaderTests.cs` lacked the `AiGateway.Application.Catalog` import for `ModelsDevCatalogParser`. Fixed in commit `9bf5e69a6ead84cf251381c74ae519e3f9875e33`.
- Exact-code CI [#1215](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46068211746) is pending. The documentation-only follow-up at current branch HEAD also requires its exact-commit CI.
- No production migration, merge, deployment or operational provider/model/economics mutation has been performed.


### 17.23 Source-state query foundation — 2026-11-27

**Status:** Implemented on the PR branch; exact-commit CI pending.

- Added the read-only `IExternalCatalogSourceStateReader` application contract and PostgreSQL implementation.
- The query returns source enablement, active snapshot provenance/counts, last attempt/success/error, and the latest synchronization run outcome.
- Source, active snapshot and latest run are read in one SQL statement (including a lateral latest-run lookup), avoiding an application-side combination of independently timed reads.
- Missing source IDs return null; a registered source with no active snapshot is represented explicitly and is distinguishable from a missing source.
- Added PostgreSQL integration coverage for a source with no active snapshot and for a source with an active snapshot plus a running refresh. The reader is registered through infrastructure DI.
- This is the read-side prerequisite for a one-shot bootstrap decision. It does not yet implement the bootstrap executable, Compose dependency ordering, or Admin endpoints.


### 17.24 One-shot offline bootstrap and deployment packaging — 2026-11-27

**Status:** Implemented and validated by exact-commit CI [#1219](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46075283790). No deployment executed.

- Added a one-shot `--catalog-bootstrap` command to the API assembly. It runs as a separate process/container from the API host and uses the same registered PostgreSQL lease, durable run, parser, snapshot staging and atomic publication services.
- The command reads source state first and fails closed for a missing or disabled source. If no active snapshot exists, it imports the packaged seed through the shared synchronization service before attempting an online refresh. If an active snapshot already exists, it never republishes the packaged seed and attempts online refresh only. A competing executor is retried with a bounded wait; it is not reported as success unless an active snapshot is observed.
- API database initialization now registers the `models.dev` source after migrations using `INSERT ... ON CONFLICT DO NOTHING`. Existing operator-controlled source enablement and freshness settings are not overwritten.
- The seed gzip and manifest are copied to the API publish output and included in the API production image. The bootstrap command therefore consumes the same immutable release artifact as the API; it does not depend on a host-mounted seed path or process working directory.
- Added a Compose `catalog-bootstrap` one-shot service using the API image. It waits for `api` to become healthy, then exits. The API does not depend on bootstrap, and the web service continues to depend only on API health; a failed bootstrap cannot block API startup or operational provider functionality.
- Repeated Compose starts are safe: once an active snapshot exists, bootstrap never re-imports the packaged seed. A failed/unavailable online refresh preserves the active last-known-good snapshot. Concurrent bootstrap attempts are fenced by the existing PostgreSQL lease.
- This is a one-shot initializer with one online refresh attempt per invocation, not a recurring scheduler. Bootstrap is separate from the API queue worker, which processes only explicitly enqueued Admin refreshes. No periodic refresh schedule, production migration execution, merge or deployment is included.
- **Validation:** exact-commit CI [#1219](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46075283790) completed successfully. Build, all tests (including PostgreSQL integration tests), research scripts, production Compose validation, API image build and Admin web image build all passed. This validates the packaged bootstrap artifact and deployment configuration; it does not represent a deployment or production migration.


### 17.25 Durable Pending-run queue — status correction — 2026-11-27

**Historical status at reviewed commit `d7ef64908c0beacacb2630884393420a86a589ff` (2026-11-27):** Not implemented at that point. This was a correction to an earlier draft that had overstated queue support. The durable Pending-run queue, Admin endpoints and hosted worker were implemented in subsequent sections of this plan and are present in the current PR #29 candidate.

- At the reviewed commit, the Pending enum value alone did not constitute a durable queue; the store had no enqueue/claim operations or queued timestamp.
- Subsequent implementation added durable enqueue and atomic claim operations, queued/started timestamps, per-source serialization and fencing, Admin status/history/enqueue endpoints, and the hosted queue worker. See the following implementation sections.
- Current PostgreSQL integration coverage includes pending-queue probing, disabled sources, lease contention, fencing, worker interruption and recovery.
- No production migration, merge or deployment executed.


### 17.26 Authenticated external-catalog Admin API — 2026-11-28

**Status:** Implemented and validated on the PR branch.

- Added authenticated endpoints under `/internal/external-catalog`, all protected by the existing `Admin` authorization policy:
  - `GET /internal/external-catalog` — source enablement, active snapshot, last attempt/success/error and latest-run summary.
  - `GET /internal/external-catalog/runs` — paginated run history with optional source filter; page size is bounded to 100.
  - `GET /internal/external-catalog/runs/{runId}` — run details, provenance, counts and failure information.
  - `POST /internal/external-catalog/synchronize` — validates source existence, enablement and registered adapter, enqueues a durable run and returns `202 Accepted` with run ID and status URL.
- Added the read-only PostgreSQL run reader. It uses no-tracking projections into application DTOs and stable ordering for pagination; it does not expose persistence entities.
- Added endpoint tests for anonymous rejection, authenticated non-admin rejection, successful enqueue/202 response, missing/disabled/unsupported source rejection, pagination forwarding and invalid pagination.
- Exact-commit CI [#1239](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46193207479) completed successfully: build, all tests, research-script validation, production Compose validation and both production images passed.

### 17.27 External-catalog Admin UI — 2026-11-28

**Status:** Implemented and validated on the PR branch.

- Added the `/external-catalog` Blazor Admin page and a typed client contract for the source-state, run-history, run-detail and enqueue endpoints.
- The page displays source enablement, active snapshot identity and counts, last attempt/success, last error, paginated synchronization history and selected run provenance/outcome details.
- Administrators can enqueue a synchronization for an enabled source and manually refresh status/history. The UI does not introduce a recurring refresh timer or bypass the durable queue.
- The existing provider catalog page links to the external-catalog page. The browser client uses the existing authenticated cookie-backed API client; authorization remains enforced by the API.
- Updated Admin documentation to describe the new page and client methods.
- Exact-commit CI [#1240](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46193606561) completed successfully: build, all tests, research-script validation, production Compose validation and both production images passed.
- No production migration, merge or deployment has been performed.


### 17.28 Review hardening — pagination bounds and HTTP 408 retry — 2026-11-29

**Status:** Implemented and validated on the PR branch.

- Run-history pagination now rejects offsets that exceed the supported Int32 range. The API validates the calculated offset using a wider integer before querying; the PostgreSQL reader independently enforces the same boundary so direct callers cannot bypass it.
- The Admin API test matrix now covers page zero, page size zero, page size above the maximum, and an overflowing offset (`page=2147483647&pageSize=100`).
- The models.dev HTTP fetcher now treats HTTP 408 Request Timeout as transient alongside HTTP 429 and 5xx responses, retaining the existing bounded retry policy and Retry-After/backoff behavior.
- Added a deterministic test proving that HTTP 408 is retried and that the retry count is recorded.
- Exact-commit CI [#1242](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46216912795) completed successfully on 419544d878dde354853475af5318e9c780422ca7: restore, build, all tests, research-script validation, production Compose validation, API image build and Admin Web image build passed.
- No production migration, merge or deployment has been performed.


### 17.29 Long-lived catalog HTTP client connection rotation — 2026-11-29

**Status:** Implemented and validated by exact-commit CI [#1245](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46261082524) on `0da4b412bc68d8969a390576e26a6a0b0e2053f9`.

- The queue worker is a singleton and retains its registered source fetchers, including the typed models.dev HttpClient. This is a long-lived client by design, so relying only on IHttpClientFactory handler rotation would not refresh the handler while the worker keeps the same client instance.
- Configured the primary SocketsHttpHandler with a five-minute PooledConnectionLifetime. This periodically retires pooled connections and allows DNS changes to be observed without introducing per-poll scopes or repeatedly constructing fetchers.
- The change is limited to the external catalog HTTP client; request timeout and retry behavior remain unchanged.
- CI #1244 initially failed at Build because the handler namespace was incorrect. The reference was corrected to `System.Net.Http.SocketsHttpHandler` in commit `0da4b412bc68d8969a390576e26a6a0b0e2053f9`.
- Exact-commit CI [#1245](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46261082524) completed successfully: restore, build, all tests, research-script validation, production Compose validation, API image build and Admin Web image build passed.
- No production migration, merge or deployment has been performed.


## Follow-up validation — 2026-11-29

- CI run [#1247](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46262001959) passed on commit `464a9a850863c96cf1d282951f0cd0370b54237a`, including build, tests, research-script validation, production Compose validation, and API/Admin production image builds.
- Added coverage for a rejected lease renewal cancelling the claimed execution and releasing its lease.
- PR #15 remains open and draft; no merge or deployment was performed.

## Provider website links follow-up

- Provider records now have a dedicated optional `websiteUrl`, distinct from the API `baseUrl` and research/documentation `source`.
- The provider seed schema, domain mapping, management API, credentials response, and Admin provider credentials view expose the website link.
- Website URLs are restricted to absolute HTTP(S) URIs; providers without a verified site remain without a link rather than receiving a guessed destination.
- A nullable database migration is included; it has not been applied to any environment.
- Automated CI validation is pending for this follow-up commit.

- The provider seed now supplies a website/account destination for all 36 registered providers; the seed-loader test asserts that every provider has one.


## Provider enablement and credential filtering — follow-up

- The Admin provider list filters providers by API-key state: all, configured, or missing. Filtering does not change provider configuration.
- Each provider row exposes an enable/disable switch backed by the existing `Provider.Enabled` flag.
- A top-level switch bulk-enables or bulk-disables all providers in one database save operation.
- Both individual and bulk changes refresh the shared provider registry immediately.
- Provider credential status includes the current enabled state.
- Routing eligibility excludes disabled providers, even when previously discovered models, offers, and credentials remain stored. Model and offer discovery already restrict their work to enabled and discovery-enabled providers.
- No new database column or migration is required for these controls.
- CI validation for this follow-up is pending.

### 17.30 Strict M3 parser-contract conformance — 2026-11-30

**Status:** Implemented on PR #15 branch; exact-head CI pending.

The application catalog parser now validates and projects the approved nested models.dev v1 contract before a source snapshot can be staged:

- `modalities`: provider-model records require both `input` and `output`; both arrays contain only `text`, `audio`, `image`, `video`, or `pdf`. Independent-model modalities remain optional, but when present have the same complete shape.
- `limit`: requires non-negative JSON numbers, not integer-only values. `context` is required; `input` is optional; `output` is required only for provider-model records. Original JSON numeric values are preserved.
- `weights`: accepted only on independent model definitions; each entry requires an absolute URL and preserves optional non-empty `label`, `format`, and `quantization`.
- `cost`: accepted only on provider-specific model entries; validates required non-negative `input`/`output`, optional scalar costs, `context_over_200k`, tier structures and unique non-negative integer tier sizes. The approved reference fields are retained in external-catalog metadata only.
- `reasoning_options`: validates the `toggle`, `effort`, and `budget_tokens` variants and the relationship to the provider model's `reasoning` flag, but is not persisted.
- Unknown nested members are omitted and their source paths are included in the bounded validation-summary diagnostics. Unknown top-level fields are also listed; the count remains exact and the path sample is capped to avoid exceeding the persistence JSON size limit.
- Provider `doc` is retained in the provider's source-scoped metadata. Provider `api`, `env`, and `npm` remain excluded. No provider endpoint, credential, SDK configuration, operational enablement, offer, quota or routing policy is imported.

The application parser's test class is named `ModelsDevCatalogApplicationParserTests` to avoid colliding with the consolidated Infrastructure parser's `ModelsDevCatalogParserTests` during later branch reconciliation.

Deterministic tests now cover fractional limits, full weights metadata, retained reference cost, validation-only reasoning options, nested unknown-field diagnostics, provider documentation metadata and invalid nested mutations (wrong types, missing members, unsupported modalities, negative cost, malformed weight URL, duplicate tier sizes and reasoning-option inconsistencies).

**Important boundary:** cost remains external reference metadata. It must never populate `ProviderOffer`, internal economics, free/paid classification, quota, routing or operational provider state. This parser change does not alter provider discovery or runtime behavior.

**Validation:** no CI result is claimed for this implementation yet. The previous Build #1339 evidence on `68ff254f29dfea5e96a3fe877494ed1a2e0946ca` predates this parser change and does not validate it. The full seed parser test, solution build, all tests, research-script validation, Compose validation and API/Admin image builds must pass on the final exact head before this work is considered validated.

**Parser correction code SHA:** `7e0a6d1fd35d7370b8d886d67edf35f0702973cb`. Subsequent documentation-only commits advanced the branch; query the live remote ref for its current HEAD. The earlier Build #1339 on `68ff254f29dfea5e96a3fe877494ed1a2e0946ca` predates the strict M3 parser correction and must not be cited as validation of it.

## 18. M3 mapping contract and reconciliation — 2026-12-02

The approved [Models.dev mapping contract v1](models-dev-mapping-contract-v1.md) is preserved as the normative source-mapping decision. Its synthetic nested-shape fixture is included in the test output and exercised by the Application parser tests. The Application parser in `AiGateway.Application.Catalog` is the single runtime parser; the earlier Infrastructure prototype was removed to avoid duplicate implementations.

The user authorized implementation after approving the M3 mapping decision. The parser, provenance manifest, bounded gzip seed validation, metadata projection, source-scoped persistence, fenced synchronization/publication, offline bootstrap, Admin API and Admin UI remain the implemented workstream described in §§17.15–17.30. Operational provider/model/offer state remains isolated from the external reference catalog. The two-parent reconciliation code commit `9df7060ff1a7c0cec4d6ed2599b7384918334a9c` passed exact-SHA Build #1452 (337 tests, research scripts, Compose and both production images) and Documentation Governance #50. CI used PostgreSQL 18.7, aligned with production Compose.


## 19. Corrective hardening and Playground — 2026-12-04

**Validated code HEAD:** `f7486843122a1e8279200e1ea04f436eec9af98a` on `integration/models-dev-catalog-reconciliation`; PR #29 remains Draft.

### Catalog synchronization and bootstrap

- The queue worker now checks for an enabled Pending run before acquiring a source lease. An empty queue no longer transiently blocks the separate deployment bootstrap job.
- Failure and cancellation completion update any Staging snapshot associated with the same run in the same fenced PostgreSQL transaction. Snapshot statuses are terminal `Failed` or `Cancelled`, with the run's failure details.
- Interrupted-run recovery marks associated Staging snapshots `Failed` with `Interrupted` provenance before completing the run. An executor that has lost its lease still cannot mutate its snapshot; recovery performs cleanup only after the old lease is no longer live.
- Bootstrap imports the packaged offline seed only when no active snapshot exists, then attempts an online refresh through the same synchronization service. When an active snapshot already exists, the seed is never republished; online refresh is attempted directly. Failed online refresh preserves the last-known-good snapshot.
- A competing executor is not considered successful merely because it owns the lease. Bootstrap waits for an active snapshot or for the lease to become available, with a bounded 15-minute wait.
- When no active snapshot exists, generic seed synchronization failures are retried at most three times with bounded delays. Payload validation, lease-loss and publication-guard failures are not blindly retried. Before a seed retry, bootstrap rechecks that the source remains enabled and no other executor has published an active snapshot.

### Initialization UI and authorization

- Added anonymous `GET /catalog/initialization-status`, exposing only one of `ready`, `initializing`, `failed`, or `unavailable`; it does not expose run diagnostics or source errors.
- The Blazor Admin application polls this endpoint every five seconds and presents a MudBlazor blocking overlay until an active snapshot exists. Web startup and API readiness remain independent of catalog bootstrap.
- The External Catalog page now gives authenticated non-Admin users an explicit access-denied presentation; server-side Admin authorization remains authoritative.
- Configured-master identity creation is serialized with a transaction-scoped PostgreSQL advisory lock keyed by normalized master email. Existing ambiguous email ownership fails closed. External identities remain keyed by `(provider, subject)`; matching email does not link identities.

### Playground and regression coverage

- PR #29 includes a multi-turn browser Playground. The full conversation history is forwarded on each request; streaming, multimodal content arrays and tool calls remain outside the MVP.
- Added deterministic tests for public initialization status, queue lease behavior and ambiguous master-email ownership, plus PostgreSQL integration tests for pending-queue probing, failed/cancelled snapshot completion, interrupted-run recovery and concurrent configured-master identity registration.

**Validation:** exact-code-HEAD Build [#47379378474](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47379378474) passed 382 tests, research scripts, production Compose validation, API image build and Admin Web image build. Documentation Governance [#47379366254](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47379366254) passed on the same code SHA. No production migration, GHCR publication, deployment, real OAuth validation or credential-dependent provider validation was performed.
