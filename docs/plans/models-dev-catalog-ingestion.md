# models.dev Catalog Ingestion Plan

**Status (reconciled 2026-11-30):** Architecture decisions and M0–M8 evidence/design work are recorded in §17. The isolated models.dev parser and deterministic validation foundation are implemented under the separate authorization recorded in §17.15. The importer workflow, persistence schema/migrations, online refresh, deployment/bootstrap and operational integration have not been implemented; those remain separate scope/authorization gates.
**Owner branch for current planning changes:** `integration/consolidated`
**Planning date:** 2026-10-12
**Authoritative plan:** this file. The general project plan should link here rather than duplicate this plan's details.
**Baseline rule:** all repository/codebase observations in this plan are provisional until revalidated immediately before implementation. The general architecture/consolidation work is actively changing the project, so do not treat the planning date, current branch snapshot, existing entity names, migrations, CI evidence, or assumptions in this document as the implementation baseline.

**Latest baseline/evidence:** the 2026-11-30 parser and deterministic validation implementation is recorded in §17.15, with the later documentation reconciliation in §17.16. The [2026-11-17 M0/M1 refresh checkpoint](validation/2026-11-17-models-dev-m0-m1-refresh.md) is historical and is superseded where §17 records newer verified evidence.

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

- **M0:** remote branch/HEAD and exact-HEAD CI evidence were revalidated on 2026-11-30. The active branch is `integration/consolidated`, exact remote HEAD `f5737e6fc9d3aa30df23b171b9979dd38adfe1e3`; Build #1377 passed on that exact SHA. The underlying code baseline `a5e30f0c5e2ba002f53cfdceb129bd450ee32cdd` was validated by Build #1166. PR #13 remains open and unmerged. Local checkout state is intentionally user-owned and is not part of M0.
- **M1:** the static domain/data-flow audit was revisited against the consolidated implementation baseline. It is not live PostgreSQL or runtime validation.
- **M2:** the complete original source capture and its provenance/hashes remain verified as recorded in §17.1.
- **Fixture gate:** delivered. The representative fixture and manifest are checked in under docs/plans/validation/fixtures/models-dev/catalog-v1/; executable deterministic tests are in src/AiGateway.Tests/ModelsDevCatalogFixtureTests.cs. They validate fixture structure, map-key/record-ID consistency, canonical-ID edge cases, the unreferenced independent model, provider model entries, and fixture/manifest integrity.
- **M3–M9:** design decisions and validation strategy have been analyzed and consolidated, but importer implementation, PostgreSQL integration tests, and execution of the future importer test matrix are not complete.
- **M10:** the handoff into the general project plan is aligned by this documentation update. The offline-seed/bootstrap decision is specified in §17.12 and referenced in §17.3.

The next technical gate is a just-in-time review of the exact remote implementation baseline before separately authorizing importer implementation. Repository work and validation use the remote GitHub branch as source of truth; local checkout synchronization is user-owned and is not a gate. Build #1157 does not validate code changes made after its exact HEAD.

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

### 17.13 M3 mapping-contract approval — 2026-11-30

The user approved the M3 mapping contract on 2026-11-30. The approved decision is recorded in [models-dev-mapping-contract-v1.md](models-dev-mapping-contract-v1.md).

The approval covers source-scoped identity, top-level field allowlists, ownership/precedence, canonical-reference handling, conflict policy, provenance requirements, and the deterministic test strategy. On 2026-11-30 the user subsequently gave separate explicit authorization to begin implementation. That authorization is being applied incrementally to the isolated parser/validation foundation described in §17.15; it does not by itself authorize persistence/schema/entities, migrations, API/Admin UI, CI/CD, deployment/bootstrap changes, recurring refresh, or operational provider/model/offer changes.

**Implementation prerequisite still open:** the contract does not yet enumerate every nested member name and exact JSON type for `modalities`, `limit`, `cost`, and `weights`. Those shapes must be documented from source evidence and covered by deterministic positive/negative fixtures before importer implementation is authorized. No nested schema may be guessed.

**Next gate:** revalidate the exact remote implementation baseline, complete the nested-shape specification, and obtain separate explicit user authorization for importer implementation. The current approval is a design decision only; no importer or persistence implementation has started.

### 17.14 Nested-shape specification and synthetic fixture — 2026-11-30

The nested source shapes for `modalities`, `limit`, `cost`, and `weights` are now specified in §4.4 of [models-dev-mapping-contract-v1.md](models-dev-mapping-contract-v1.md). The specification is grounded in the models.dev v1 schema source file `packages/core/src/schema.ts` at commit `b24ad09df7cea2ec83feb1ecbb414ed1b1b5bfdd` (2026-10-07), blob SHA `eb51ccc5747a3f90491c0475e0da316a53770e19`. Repository history queried through 2026-11-28 showed this as the latest revision of that schema file before the 2026-11-27 catalog capture.

Key shape distinctions recorded:

- `modalities`: strict object with required `input` and `output` arrays; v1 values are `text`, `audio`, `image`, `video`, and `pdf`.
- `limit`: `context` is required; `input` is optional; `output` is optional for independent models but required for provider-model entries. Values are non-negative JSON numbers; the source schema does not require integer values.
- `cost`: provider-model only; `input` and `output` are required non-negative numbers; optional numeric members are `reasoning`, `cache_read`, `cache_write`, `input_audio`, and `output_audio`; optional nested members are `context_over_200k` and `tiers`. Tier entries carry a required non-negative integer `tier.size`, optional `tier.type` restricted to `context`, and the same cost scalar members. Duplicate tier sizes are invalid.
- `weights`: independent-model only; optional array with required valid URL and optional non-empty `label`, `format`, and `quantization`.

A synthetic positive fixture has been added at `docs/plans/validation/fixtures/models-dev/catalog-v1/nested-shapes-v1.json`. It covers the nested optional members not all represented by the source-derived `catalog.json` fixture. It is explicitly synthetic and must never be described as a live models.dev record. Its values are test data only.

The official source schema has additional semantic refinements beyond primitive JSON types (including reasoning/cost consistency and unique cost-tier sizes); §4.4 and the future deterministic tests must preserve them. `reasoning_options` is a validation-only provider-model member: the adapter validates its discriminated variants and the source consistency rules, but does not persist it because it is outside the approved persistence allowlist. Unknown nested additive members follow the approved ignore-with-diagnostic policy and are never persisted. The adapter's approved mapping boundaries remain unchanged: cost stays reference metadata, weights belong only to independent models, and no operational offers or routing state are modified.

**Implementation validation scope:** deterministic parser tests must validate the source-derived positive fixture and this synthetic nested-shape fixture, plus synthetic negative mutations for wrong primitive types, missing required nested members, unsupported modality values, negative numbers, malformed URLs, duplicate tier sizes, and unknown nested members (ignored with a diagnostic, never persisted). The first parser implementation and this validation suite are recorded in §17.15.


### 17.15 Authorized parser and deterministic validation foundation — 2026-11-30

Following the user's separate explicit authorization, implementation began on `integration/consolidated` with a deliberately narrow first slice:

- Added `ModelsDevCatalogParser` under `AiGateway.Infrastructure/ExternalCatalog/ModelsDev`.
- The parser reads UTF-8 JSON, validates source map keys against record IDs, distinguishes provider records, provider-model entries and independent models, and resolves canonical IDs only by exact ordinal lookup in the same parsed snapshot.
- Provider `env`, `npm`, and `api` are not projected. Provider/model metadata is copied through explicit allowlists; unknown fields are diagnosed and excluded.
- Nested validation covers modalities, limits, independent-model weights, provider-model costs and tiers, and validation-only reasoning options. Source absence is preserved; reasoning options are not projected into persisted metadata.
- Duplicate JSON object members are rejected to avoid ambiguous source interpretation.
- Added deterministic tests for the captured source fixture, the synthetic nested-shape fixture, allowlist/diagnostic behavior, canonical reference states, invalid nested values, and duplicate JSON members.

**Validation evidence:** Build #1398 succeeded on exact branch HEAD `766595751a6186d9c3a0cf0ad5aa73aa7dc5d2b9` (2026-11-30). Earlier intermediate runs #1395–#1397 failed during test/analyzer refinement; the subsequent #1398 run is green. This is CI evidence only; no live models.dev fetch, provider credential validation, database migration, persistence publication, API/UI, bootstrap, deployment or production validation was performed.

**Current boundary:** this first slice is a deterministic parser/validation foundation, not the importer workflow. Persistence entities/schema, staging and atomic snapshot publication, provenance persistence, last-known-good activation, concurrency/lease handling, online fetching, manual Admin refresh, bootstrap and deployment wiring remain separate implementation slices and must follow the approved plan. No operational provider/model/offer data is changed by this parser.

### 17.16 Documentation reconciliation — 2026-11-30

This section resolves stale status wording in earlier planning checkpoints without deleting their historical context.

- Sections 17.13 and 17.14 are retained as dated decision/specification records. Any earlier statement in those sections that parser implementation or its deterministic validation suite had not started is superseded by §17.15.
- The parser and deterministic validation foundation were implemented on `integration/consolidated` in commit `766595751a6186d9c3a0cf0ad5aa73aa7dc5d2b9`. Build #1398 passed for that exact commit: [workflow run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46509833878).
- The live branch HEAD at this reconciliation is `9e54b17deac7881487ec5600f5d0f60de4690d27`. Later documentation commits followed the parser commit; no exact-HEAD CI run was verified. Build #1398 must not be represented as validation of the later HEAD.
- The implemented slice is only parsing and deterministic validation. It does not implement the importer, persistence entities/schema, migrations, leases/publication, online source fetch, Admin API/UI, bootstrap, scheduling, deployment or operational provider/model/offer changes.
- The separate explicit authorization required for importer/persistence work remains outstanding. The parser authorization in §17.15 must not be generalized to those later slices.
- The branch's `docs/project-status.md` and README were reconciled to this status. Future changes must follow the repository-wide [Documentation Sync Contract](https://github.com/marcosbrandi/AI-Gateway/blob/main/docs/governance/DOCUMENTATION-SYNC.md).

This reconciliation supersedes stale summaries; it does not rewrite the historical decisions or expand the authorized implementation scope.

### 17.17 M6 manual-provider registration and discovery proof — 2026-11-30

The separate M6 work on branch `integration/models-dev-catalog-m6` (PR #14) adds deterministic adapter-level coverage that manual operational provider registration does not depend on membership in the external models.dev reference catalog.

- Test: `ManualProviderDiscoveryIsolationTests.Provider_absent_from_external_catalog_can_be_manually_registered_and_discovered`.
- The test confirms `manual-only-provider` is absent from the checked-in source fixture, maps a manual `ProviderDefinition`, registers it in `InMemoryProviderRegistry`, and invokes the normal `OpenAiCompatibleProviderDiscovery` adapter with fake HTTP and credentials.
- It verifies the discovered model retains the manually registered provider ID and checks the expected models endpoint and bearer credential.
- The existing `ProviderCreateEndpointTests.PostProvider_persists_provider_and_refreshes_registry` separately covers Admin endpoint persistence and registry refresh.

**Scope boundary:** this is deterministic adapter-level evidence only. It does not call a live provider, implement catalog ingestion, or prove that a future external-catalog importer cannot create or enable operational providers. Importer isolation remains a separate test requirement. PR #14 remains open and Draft; the test is not part of `integration/consolidated` until integrated.

**Validation state:** the branch contains the test and documentation. No exact-head CI run was verified for PR #14 head `6babc96a35642e3af907adb4af18087b8c0cd8ac`; the original code commit `062f460dc55a07f20213d6ae1ac2c204529ee8d4` also has no workflow run found. Earlier consolidated CI does not validate this branch.
