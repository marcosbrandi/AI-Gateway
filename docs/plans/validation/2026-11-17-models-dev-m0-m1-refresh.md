# Models.dev ingestion — M0/M1 refresh checkpoint

**Date:** 2026-11-17  
**Branch:** `integration/free-hosting-architecture`  
**HEAD:** `a015c579cb06e31338f3f2c139018b84018a567a`  
**Scope:** Remote baseline revalidation and current code/domain audit after the architecture consolidation review. Read-only with respect to models.dev ingestion: no importer, schema, migration, source registry, or deployment workflow was introduced.

This checkpoint supersedes the 2026-10-14 remote snapshot for current-branch observations. The earlier note remains useful for historical source-capture attempts and the initial domain audit.

## M0 — baseline revalidation

- GitHub reports the active consolidation branch at HEAD `a015c579cb06e31338f3f2c139018b84018a567a`.
- [PR #13](https://github.com/marcosbrandi/AI-Gateway/pull/13) remains **open and unmerged**, from `integration/free-hosting-architecture` to `foundation/architecture`; GitHub reports it mergeable.
- [Build #1062](https://github.com/marcosbrandi/AI-Gateway/actions/runs/44094760706) passed on this exact HEAD: restore, Release build, **203/203 tests**, research-script validation, production Compose validation, and API/Admin production image builds.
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

## Gate status

- [x] Remote M0 branch/PR/CI revalidated at exact HEAD.
- [ ] Local M0 worktree/branch/HEAD check.
- [x] M1 field-level reader/writer and migration/startup audit across entities, constraints, seed/bootstrap, discovery adapters, classification, offers/economics, Admin/API, public catalog, routing/AUTO and execution-protocol eligibility.
- [ ] M2 complete captures of all three real models.dev endpoints, with full JSON parse, byte count, retrieval metadata and SHA-256.
- [ ] M3 identity, provenance, field ownership and conflict policy.
- [ ] No models.dev importer/schema/deployment implementation before the plan's M0–M3 gates and explicit approval.

**Current result:** M0 is partial because local worktree state is unavailable; check local branch/HEAD and `git status` before implementation. M1 is complete as a code-level/domain/data-flow audit for the current remote HEAD. M2 is still open; the previous clipped remote responses are not valid fixtures, and the capture helper has not yet been run against complete payloads. No importer, schema, source registry, or deployment change is authorized by this checkpoint.
