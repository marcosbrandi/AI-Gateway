# Models.dev ingestion — M0/M1 refresh checkpoint

**Date:** 2026-11-17  
**Branch:** `integration/free-hosting-architecture`  
**HEAD at this refresh:** `e5da0ab06f5fa9de1947640526f1d9642ee21dc9`  
**Scope:** Remote baseline revalidation and current code/domain audit after the architecture consolidation review. Read-only with respect to models.dev ingestion: no importer, schema, migration, source registry, or deployment workflow was introduced.

This checkpoint supersedes the 2026-10-14 remote snapshot for current-branch observations. The earlier note remains useful for historical source-capture attempts and the initial domain audit.

## M0 — baseline revalidation

- GitHub reports the active consolidation branch at HEAD `a015c579cb06e31338f3f2c139018b84018a567a`.
- [PR #13](https://github.com/marcosbrandi/AI-Gateway/pull/13) remains **open and unmerged**, from `integration/free-hosting-architecture` to `foundation/architecture`; GitHub reports it mergeable.
- [Build #1070](https://github.com/marcosbrandi/AI-Gateway/actions/runs/44095883891) passed on this exact HEAD: restore, Release build, **203/203 tests**, research-script validation, production Compose validation, and API/Admin production image builds.
- The nine original PR inline review threads are resolved. This is review-state evidence, not merge approval.
- The repository connector does not expose the user's local Git worktree. Local `git status`, current checked-out branch, and local HEAD therefore remain **unverified** and must be checked before any implementation or local script execution.

**M0 result: partial.** Remote baseline is current and CI is green; the mandatory local worktree check remains outstanding.

## M1 — refreshed domain and data-flow audit

### Persisted entities and constraints

| Entity | Current persistence identity and fields | Ingestion boundary |
|---|---|---|
| `Provider` | Table `providers`; primary key `Id`. Holds name, category/protocol, base URL, credential reference, endpoint paths, vendor hint, discovery mode, enabled/discovery flags, AUTO policy, and provider-level classification hints. | Operational provider configuration. External catalog presence must not create or overwrite endpoints, credentials, enablement, discovery settings, or AUTO policy. |
| `DiscoveredModel` | Table `discovered_models`; composite primary key (`ProviderId`, `ModelId`). Holds vendor/canonical IDs, discovery state, capabilities, pricing/allowance classification, execution-protocol metadata, and discovery timestamp. | Provider-scoped discovery record, not a provider-independent canonical model entity. The current schema does not configure a provider FK for this entity. |
| `ProviderOffer` | Table `provider_offers`; GUID primary key. Holds provider/model, nullable peer/network identity, pricing/economics, trust score, availability, and observation timestamps. Has a non-unique index on (`ProviderId`, `ModelId`). | Runtime offer/economics state. Source catalog prices remain excluded. The logical identity (provider/model/peer/network) has no database unique constraint and no configured provider FK. |
| `ProviderCredential` | Table `provider_credentials`; primary key/FK `ProviderId`, cascade to `Provider`. | Security state; never imported. |
| `QuotaObservation`, `ProviderHealth` | Runtime observations keyed/indexed by provider/model/scope/time as configured. | Runtime eligibility evidence, not source-catalog state. |
| `AdminUser`, `GatewayApiKey` | Separate security entities with unique external identity and key-hash constraints respectively. | Outside catalog ingestion. |

No provider-independent canonical-model entity, catalog-source registry, source snapshot/provenance entity, or source-refresh run-history entity was found in the current `AiGatewayDbContext`.

### Current data flows

1. **Provider seed/bootstrap:** `JsonProviderSeedLoader` maps the versioned JSON seed into the shared `ProviderDefinition`/domain shape. `ProviderBootstrapHostedService` inserts missing provider IDs only; it does not overwrite existing provider configuration. This preserves administrator-maintained operational settings.
2. **Provider registry:** `ProviderRegistryHostedService` loads persisted providers into the shared registry cache during startup. The registry is a startup-populated singleton shared by consumers.
3. **Model discovery:** `ModelCatalogSynchronizer` queries enabled providers with discovery enabled through `IProviderDiscovery`. Failed/skipped results do not reconcile that provider. Successful/empty results reconcile provider-scoped model IDs and may mark omitted records unavailable. The 2026-11-17 hardening rejects duplicate model IDs case-insensitively before touching persisted state.
4. **Offer discovery:** `OfferCatalogSynchronizer` combines the registered provider-specific offer adapters. A failed adapter result rejects the provider's combined snapshot; all-skipped results skip it. Successful/empty results reconcile logical offer identities. The 2026-11-17 hardening rejects duplicate logical identities across adapters before touching persisted state.
5. **Synchronization concurrency:** `CatalogSynchronizationGate` serializes synchronization inside one process. It is not a distributed lock; multiple API replicas can still race. The non-unique offer index does not enforce logical uniqueness across replicas.
6. **Identity:** `ModelIdentityResolver` uses an explicit provider `VendorHint` when present; otherwise hosted-gateway IDs are split on slash/colon; direct providers default vendor to provider ID. The canonical ID otherwise remains the provider model ID. This is a local heuristic, not evidence for a safe cross-provider models.dev join. The `DiscoveredModel` constructor also defaults canonical ID to the provider model ID.
7. **Classification:** discovery-provided model metadata takes precedence when present; otherwise `SeedModelClassifier` falls back to provider-level capability/pricing/allowance hints. Offer economics are persisted separately in `ProviderOffer`; an external reference catalog must not overwrite them.
8. **Read/routing path:** `PostgresModelCatalog` and `PostgresOfferCatalog` expose persisted Available records. `RoutingEligibilityService` combines model/provider, credential, health, quota and offer state. `AutoRouter` resolves explicit IDs against provider model ID or canonical ID and applies provider AUTO policy and offer/model economics. An imported catalog record alone must not imply live availability, credentials, protocol compatibility, free access, or AUTO eligibility.
9. **Admin/API surface:** the current Admin Catalog page exposes provider credentials and manual model/offer synchronization. Management API endpoints expose provider/model/offer operations and synchronization. No models.dev source registration, source status/history, or source-refresh workflow is present.
10. **Startup ordering:** API startup registers database migration initialization before API-key/provider bootstrap and provider-registry loading; model/offer discovery services are separate hosted services. This is code-order inspection only, not a multi-replica PostgreSQL startup test.

### Confirmed ownership and unresolved mapping

- Provider records are operational configuration, not a safe target for blind source upsert.
- Provider-specific model IDs belong to a provider-scoped namespace. They cannot be silently promoted to canonical IDs.
- The current schema has no independent canonical-model record; model-only source metadata therefore has no approved direct target yet.
- Model capability/context/protocol metadata requires a source-field semantic and precedence decision before mapping.
- Offer prices, free/promo classification, quota, health, credentials, and AUTO eligibility remain AI-Gateway-owned/runtime-owned.
- Source provenance, snapshots, import history, and source registration require a generalized design; no existing persistence surface was found.
- Duplicate identities within one discovery snapshot are now rejected safely. Cross-replica synchronization/offer uniqueness remains unresolved.
- `RoutingEligibilityService` reads only persisted Available models/offers and joins offers by provider/model. `RoutingEligibilityPolicy` checks provider enabled state, credentials, health, model availability, capabilities, execution protocol, free-only requirement and quota. `AutoRouter` matches explicit requests against provider model ID or canonical ID and ranks candidates using allowance, pricing and offer price. Public `GET /v1/models` emits provider model IDs and vendor IDs; it does not expose source-catalog metadata.
- The Admin surface and management endpoints expose manual provider registration, credential management, model/offer reads and synchronization; there is no external catalog source management surface.
- Provider discovery uses the generic OpenAI-compatible adapter plus provider-specific modes/adapters and metadata parsers. Offer discovery is separately composed from provider-specific `IOfferDiscovery` implementations. The two pipelines remain separate.
- Model discovery runs periodically (default 15 minutes). Automatic offer discovery is disabled by default and remains manually initiated through the Admin synchronization action. The shared synchronization gate is an in-process semaphore, not a distributed lock.

## M2 — remote capture attempt (2026-11-17)

### Transport capture

- Submitted one asynchronous Context.dev batch for the three exact source URLs with `formats.bytes=true`, `maxAgeMs=0`, and a 90-second per-page timeout.
- Batch ID: `batch_ae3eeecc52e52039cd59c87652cacaa4`.
- Submission request ID: `1d5dacaf-6358-44e4-9e0d-c4a02a627590`.
- Completion request ID: `d233a482-9e62-4d94-88d8-0341daeb87ed`.
- Captured at `2026-11-17T13:54:11Z`; completed at `2026-11-17T13:54:15Z`.
- Result: **3 succeeded, 0 failed, 0 pending**. The batch produced a compressed NDJSON artifact of **2,692,975 bytes**.
- The service-side artifact is temporary and its download URL expires at `2026-11-18T13:54:16Z`.

### Why M2 remains open

The batch service confirmed that all three HTTP responses were captured. However, the connector's inline result transport truncates large `bytes.data.base64` fields (the returned model payload excerpt was cut at approximately 80 KB of base64), and the temporary GCS artifact could not be materialized into the analysis runtime. Therefore I have **not** claimed a full local JSON parse, original byte counts, or SHA-256 values for the three individual response bodies. The schema-extraction previews also explicitly returned `isTruncated=true`; their partial counts/IDs are not accepted as fixtures or authoritative totals.

Do not use those inline excerpts as source fixtures. The authoritative way to close M2 remains running the repository's capture script in the local worktree:

```powershell
pwsh -File .\tools\research\capture-models-dev.ps1 -OutputDirectory .\artifacts\models-dev-m2
```

That script downloads each full body directly, records final URL, UTC retrieval time, HTTP status, content type, byte count and SHA-256, saves each JSON file, and validates complete JSON parsing/top-level shape. The user must provide the generated `manifest.json` and the three JSON files (or otherwise make them available in the project) for the cross-endpoint identity/coverage analysis. Do not ask for credentials; none are required.

### Official source semantics confirmed separately

The current [models.dev repository README](https://github.com/anomalyco/models.dev/blob/dev/README.md) distinguishes:
- `api.json`: provider-oriented API response;
- `models.json`: provider-agnostic model metadata;
- `catalog.json`: intended to return provider endpoints and model-only metadata together;
- generated provider entries that use `base_model` expose the canonical lab/model ID as `canonical_model_id` in `api.json` and `catalog.json`.

This documentation informs what to inspect, but does not replace the real M2 payload fixture or prove current field coverage. The live endpoint previews were truncated, so no endpoint-selection decision is made here.

## Gate status

- [x] Remote M0 branch/PR/CI revalidated at exact HEAD.
- [ ] Local M0 worktree/branch/HEAD check.
- [x] M1 field-level reader/writer and migration/startup audit across entities, constraints, seed/bootstrap, discovery adapters, classification, offers/economics, Admin/API, public catalog, routing/AUTO and execution-protocol eligibility.
- [x] M2 remote transport capture: all three endpoints returned successfully in batch `batch_ae3eeecc52e52039cd59c87652cacaa4` (3/3; 2,692,975-byte compressed NDJSON artifact).
- [ ] M2 local materialization and integrity validation: full individual response bodies, byte counts, SHA-256, and full JSON parse. The connector's inline output was truncated; no truncated excerpt is accepted as a fixture.
- [ ] M3 identity, provenance, field ownership and conflict policy.
- [ ] No models.dev importer/schema/deployment implementation before the plan's M0–M3 gates and explicit approval.

**Current result:** M0 is partial because local worktree state is unavailable; check local branch/HEAD and `git status` before implementation. M1 is complete as a code-level/domain/data-flow audit for the current remote HEAD. M2 transport capture is complete (3/3), but M2 validation remains open: the full artifact could not be materialized in this runtime, the inline previews were truncated, and the local capture helper has not yet produced verified per-endpoint byte counts, SHA-256 hashes, full parses, or fixtures. No importer, schema, source registry, or deployment change is authorized by this checkpoint.
