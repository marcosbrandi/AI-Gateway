# models.dev Catalog Ingestion Plan

**Status:** Standalone workstream plan established; detailed implementation gates remain pending.
**Owner branch for current planning changes:** `integration/free-hosting-architecture`
**Planning date:** 2026-10-12
**Authoritative plan:** this file. The general project plan should link here rather than duplicate this plan's details.
**Baseline rule:** all repository/codebase observations in this plan are provisional until revalidated immediately before implementation. The general architecture/consolidation work is actively changing the project, so do not treat the planning date, current branch snapshot, existing entity names, migrations, CI evidence, or assumptions in this document as the implementation baseline.

## 1. Purpose and intended outcome

Integrate `models.dev` as the initial external reference source for AI-Gateway's provider/model catalog. The catalog must load during deployment after the database schema and migrations are ready, and administrators must be able to request a refresh through the Admin UI. Both paths must use the same application-level ingestion and reconciliation service.

This is a catalog-ingestion workstream, not a replacement for provider-specific discovery and not proof that any provider/model is executable, available, compatible, or free.

## 2. Scope and non-goals

### In scope

- Configure `models.dev` as the initial catalog source.
- Evaluate `https://models.dev/catalog.json?type=all` as the initial input because it combines provider-specific implementation data with provider-agnostic model metadata.
- Verify the actual payload using a checked-in, versioned fixture and a deterministic schema/contract test before relying on field names or relationships.
- Load/reconcile the catalog during deployment after schema/migrations are ready.
- Provide Admin source status/history and an on-demand refresh action using the same ingestion service.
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

## 3. Source contract and data ownership

The official `models.dev` repository documents these endpoints:

- `/api.json`: provider records and provider-specific model implementations.
- `/models.json`: provider-agnostic model metadata.
- `/catalog.json`: combined provider and model metadata.
- `?type=all`: requests the complete model-type catalog.
- Generated API/catalog records may include `canonical_model_id` when a provider model refers to canonical lab/model metadata through `base_model`.

Reference: [official models.dev repository and API/schema documentation](https://github.com/anomalyco/models.dev).

These documentation statements are design inputs, not a substitute for fixture verification. Before implementation, capture a representative versioned fixture and validate its shape, size, required/optional fields, type coverage, relationship joins, canonical identity fields, and handling of unknown/null/missing fields. If the combined catalog is unsuitable, evaluate `api.json?type=all` plus `models.json?type=all` with an explicit, tested join.

### Ownership boundaries

| Data / decision | Authority |
|---|---|
| External provider/model reference metadata and source identifiers | Catalog source, subject to validation and provenance |
| Internal canonical model identity and conflict resolution | AI-Gateway reconciliation policy |
| Provider configuration, endpoint, credentials, enablement and discovery settings | AI-Gateway / administrator |
| Provider-specific discovery results and current upstream exposure | Configured provider's discovery adapter |
| Provider offer, pricing/economics, free/promo/plan classification and cost policy | AI-Gateway |
| Protocol compatibility, health, quota and runtime eligibility | AI-Gateway execution/eligibility pipeline |
| AUTO policy and routing/fallback rules | AI-Gateway |

Do not create a second offer table or duplicate synchronizer merely to support this source. The domain audit must show where current responsibilities belong before schema changes are proposed.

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
| M2 | Source fixture and schema contract | Versioned fixture and deterministic contract test for `catalog.json?type=all`, type coverage, canonical identity, required/optional fields and joins; record fallback decision if needed |
| M3 | Domain and field-ownership decision | Document source registry/mapping, canonical identity, conflict handling, provenance and field precedence based on M1/M2 |
| M4 | Bootstrap/refresh orchestration | One reusable application service; define deployment stage, Admin action, concurrency, transaction, first-bootstrap failure and last-known-good behavior |
| M5 | Reconciliation and migration | Dry-run existing-data mapping; preserve provider-scoped IDs, offers and economics; report collisions/unmapped rows; document recovery/rollback |
| M6 | Manual registration/provider discovery | Deterministic proof that a provider absent from the catalog can be manually registered and discovered |
| M7 | Offer/economics/AUTO integration | Reuse existing offer/eligibility pipeline; catalog-only records are not classified as free or executable |
| M8 | Admin/API and observability | Source list/status/history/refresh with stable result/error contract; distinct provider-discovery action |
| M9 | Deterministic automated validation | Tests for import, reconciliation, migrations, failures, manual registration, conflicts, Admin/API and routing regressions; build and CI green |
| M10 | General-plan handoff | General plan links to this file in the appropriate phase; no duplicated detailed plan |
| M11 | Consolidated real-world validation | Later phase for real credentials, live provider calls/quota/availability, GHCR/production startup and other external checks as applicable |

## 7. Deterministic test matrix (before real-world validation)

At minimum, test:

- First import; repeated no-op import; added, changed and unchanged records; provider/model mappings.
- Full `type=all` fixture handling, nullable and unknown fields, missing required fields, malformed/truncated responses and unexpected schema changes.
- Missing/conflicting/ambiguous canonical identity and duplicate source records describing the same entity.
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

- [ ] M0–M2 artifacts reviewed, including actual source fixture/schema contract and domain audit.
- [ ] Source field ownership, canonical identity/conflict policy, economics boundary, manual-registration independence and failure behavior are explicit.
- [ ] Deployment bootstrap and Admin refresh use the same ingestion/reconciliation service and run only after schema/migrations are ready.
- [ ] Provider-specific discovery remains a separate workflow.
- [ ] Import is idempotent, observable, safe to retry, and preserves last-known-good data on failed/partial snapshots.
- [ ] Existing offers, economics, routing, quota, health, fallback and streaming behavior pass regression tests.
- [ ] Build, automated tests, research-script checks and applicable deterministic CI gates are green.
- [ ] General project planning links to this file rather than copying its detailed contents.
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

Deployment workflow edits are separate from this plan and require a topology audit, a separately reviewed change, and explicit approval. This plan does not authorize runtime, schema, or workflow changes by itself.

## 10. Current readiness statement

The plan itself is maintained as a standalone artifact and defines the intended behavior, work packages, tests, and acceptance gates. It is **not a frozen specification of the current codebase**. The general project plan and architecture branch may change before this workstream starts. M0 is therefore a mandatory just-in-time gate: the implementer must inspect the latest general-plan state and actual code at the exact implementation baseline, record the evidence, and update this plan if necessary. The actual versioned source fixture/contract test and current repository/domain audit also remain pre-implementation gates. Passing architecture CI is evidence only for the checks in that CI run; it is not evidence that catalog ingestion has been implemented or exercised.
