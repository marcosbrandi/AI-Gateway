# Models.dev ingestion — M0/M1 validation checkpoint

**Date:** 2026-10-14  
**Branch:** `integration/free-hosting-architecture`  
**HEAD:** `8d230b35cdbc6502bc71a5254805278fdd147b3d` (`docs: make models.dev ingestion plan execution-ready`)  
**Scope:** Read-only baseline/domain audit and bounded source-capture attempts. No importer, schema, migration, CI workflow, deployment, or provider-policy changes.

## M0 — baseline revalidation

- GitHub reports the branch at the HEAD above.
- [PR #13](https://github.com/marcosbrandi/AI-Gateway/pull/13) is open/unmerged, from `integration/free-hosting-architecture` to `foundation/architecture`.
- Exact-HEAD [Build #933 (PR)](https://github.com/marcosbrandi/AI-Gateway/actions/runs/38291821944) and [Build #932 (push)](https://github.com/marcosbrandi/AI-Gateway/actions/runs/38291810649) succeeded. They include restore/build/tests, research-script validation, Compose validation and API/Admin image builds. This is deterministic CI evidence, not live provider/runtime/deployment evidence.
- `docs/project-status.md` links to the standalone authoritative plan at `docs/plans/models-dev-catalog-ingestion.md`.
- The GitHub repository API cannot report the local worktree status; no claim is made about local uncommitted changes.

**M0 result:** remote baseline revalidated; local `git status`/HEAD check remains required immediately before implementation.

## M1 — current domain/data-flow audit

Files inspected include `Provider.cs`, `DiscoveredModel.cs`, `ProviderOffer.cs`, `AiGatewayDbContext.cs`, `ModelIdentityResolver.cs`, model/offer/catalog synchronizers, PostgreSQL model/offer catalogs, provider seed/bootstrap/registry classes, `RoutingEligibilityService.cs`, `ManagementApiEndpoints.cs`, `Catalog.razor`, and initial/provider-credential migrations.

### Existing persisted concepts

| Concept | Current shape | Ownership boundary |
|---|---|---|
| Provider | `providers`; PK `Provider.Id`. Includes endpoint/base URL, credential reference, discovery configuration, enablement and initial policy. | Operational/admin-owned configuration. Catalog import must not configure or enable providers. |
| Discovered model | `discovered_models`; composite PK (`ProviderId`, `ModelId`). Includes vendor/canonical IDs, discovery state, capabilities, pricing/allowance classification and execution-protocol metadata. | Provider-scoped discovery state, not a provider-independent canonical model entity. |
| Offer | `provider_offers`; GUID PK, provider/model, optional peer/network IDs, economics and availability. Index on provider/model is not a full logical uniqueness constraint. | Runtime offer/economics state. Source prices must not overwrite it. Nullable peer/network identity needs review before any constraint/migration. |
| Quota and health | `quota_observations`, `provider_health`. | Runtime evidence; not controlled by catalog membership. |
| Credentials/API keys/admins | `provider_credentials`, `gateway_api_keys`, `admin_users`. Provider credential has a provider FK/cascade. | Security state; never import from source. |

No separate canonical-model entity, catalog-source registry, source snapshot/provenance/run-history entity was found in the inspected DbContext. This observation does not authorize creating entities.

### Observed data flows

1. `JsonProviderSeedLoader` maps `providers.json` into provider configuration. `ProviderBootstrapHostedService` inserts missing providers but does not update existing rows from seed values. `ProviderRegistryHostedService` loads persisted providers into the registry cache.
2. `ModelCatalogSynchronizer` calls discovery for enabled/discovery-enabled providers. Failed/skipped results do not reconcile that provider; successful/empty results can mark missing discovered models unavailable. It applies `ModelIdentityResolver` and classification.
3. `ModelIdentityResolver` uses `VendorHint`, otherwise splits hosted-gateway model IDs on slash/colon, otherwise defaults canonical ID to the provider model ID. This is a provider-discovery heuristic, not a proven models.dev cross-provider join key.
4. `OfferCatalogSynchronizer` invokes provider-specific offer adapters; failed results skip reconciliation for that provider, while successful/empty results can mark missing offers unavailable. Its synchronization gate is process-local; cross-replica uniqueness is not established.
5. `PostgresModelCatalog` and `PostgresOfferCatalog` read persisted Available rows. `RoutingEligibilityService` combines model/provider, credential, health, quota, offers and routing policy. Catalog membership alone must not imply executable/free/AUTO-eligible.
6. `ManagementApiEndpoints` currently exposes provider/model/offer management and model/offer discovery synchronization; `Catalog.razor` describes manual provider synchronization. No models.dev source status/history/refresh surface was found in inspected files.
7. The exact migration/readiness/hosted-service startup ordering is not fully closed by this partial inspection and must be checked before choosing a single deployment bootstrap point.

### Provisional ownership worksheet

| Source concept | Candidate target | Rule/status |
|---|---|---|
| Provider ID/name | `Provider.Id/Name` | Not approved as direct upsert; never overwrite operational/manual configuration. |
| Provider-specific model ID | Potentially provider-scoped discovery identity | Must not be presented as live availability or written into discovery state without a separate decision. |
| Provider-independent model metadata | No direct canonical entity found | Unresolved; M2/M3 evidence required before entity/mapping decision. |
| Vendor/canonical ID | `DiscoveredModel.VendorId/CanonicalModelId` | Current resolver is heuristic; never join by display name. |
| Capabilities/context/modalities | Existing discovery/classification fields | Semantics and precedence are unresolved; unknown/null must remain explicit. |
| Pricing/free/promo/economics | `ProviderOffer` and internal policy | Excluded from import; missing price is unknown, never zero/free. |
| Endpoint/auth/env/enablement/AUTO policy | Provider/credential/routing state | Excluded from import. |
| Source provenance/history | No entity found | Requires generalized source/run design, gated by M3/M4. |

### Findings register

- **Confirmed boundary:** provider-specific discovery and external reference-catalog metadata are different concepts; ingestion must not mark models Available.
- **Confirmed identity limitation:** current canonical ID fallback can equal a provider-specific model ID; it is not safe evidence for joining models.dev records.
- **Confirmed behavior to isolate:** existing model/offer synchronizers may mark provider-discovered records unavailable when a successful result omits them. External source ingestion must not reuse them as its reconciliation implementation.
- **Schema observation / risk not yet reproduced:** offer logical identity includes nullable peer/network dimensions in code; current index is non-unique. Inspect actual data/null semantics before proposing a constraint.
- **Architecture gap:** source registry, snapshot provenance/history and source-refresh Admin flow were not found in inspected code.
- **Open audit item:** finish migration/index/constraint inventory, all relevant readers/writers, Admin/classification consumers and deployment/startup order.

**M1 result: partial.** The exit gate is not met until those open items are closed and every proposed source field has an owner and known consumers.

## M2 — bounded source-capture attempts

Required URLs:
- `https://models.dev/api.json?type=all`
- `https://models.dev/models.json?type=all`
- `https://models.dev/catalog.json?type=all`

Two attempts were made per URL using the available remote scraping channel, requesting original response bytes. Each result was clipped at about 39 KB and explicitly contained `[truncated by Context MCP]`. This is a tool/output limitation, **not evidence that the source itself is truncated or invalid**. Full-body parse, byte count and SHA-256 could not be established.

| Endpoint | Attempts | Result |
|---|---:|---|
| `api.json?type=all` | 2 | Incomplete tool output; not accepted as evidence. |
| `models.json?type=all` | 2 | Incomplete tool output; not accepted as evidence. |
| `catalog.json?type=all` | 2 | Incomplete tool output; not accepted as evidence. |

No fixture was made from clipped content and no endpoint/join strategy was selected. Retry M2 in a network-capable local/CI environment: save complete bodies to temporary files, validate status/content type/full JSON parse, record UTC retrieval time/final URL/byte count/SHA-256, then extract a versioned fixture and manifest. Continue independent M1 work rather than treating the tool limitation as a source failure.

## Gate status

- [x] Remote M0 baseline and exact-HEAD CI.
- [ ] Local worktree check for M0.
- [ ] M1 complete domain/data-flow/migration/startup audit.
- [ ] M2 complete real-payload captures and fixture contract.
- [ ] M3 identity/provenance/field-precedence decision (blocked on M1/M2).
- [ ] Importer/schema/workflow/deployment changes remain blocked pending gates and explicit authorization.

This note records evidence only. It does not claim ingestion is implemented or that catalog membership proves live availability, compatibility, price, free access or AUTO eligibility.


## M1 audit addendum — migration/startup and routing consumers

A follow-up pass inspected `Program.cs`, `InfrastructureRegistration.cs`, `DatabaseInitializationHostedService.cs`, the EF Core migration files/model snapshot, `RoutingEligibilityPolicy.cs`, `AutoRouter.cs`, `PublicApiEndpoints.cs`, `SeedModelClassifier.cs`, and the OpenAI-compatible discovery/metadata parsers.

- **Migration/startup ordering:** `Program.cs` registers `DatabaseInitializationHostedService` before API-key bootstrap, provider seed bootstrap, and provider-registry refresh. The database initializer calls EF Core `MigrateAsync`. Offer discovery and model-discovery hosted services are registered later through their registration methods. This is code-level ordering only; no real PostgreSQL startup/concurrency test was run.
- **Current migration/schema facts:** migrations currently cover the initial provider/discovered-model/offer/quota/health tables, gateway API keys, admin users, and provider credentials. The model snapshot confirms the discovered-model composite key and offer provider/model index. No explicit FK for discovered-model/offer rows was observed in the inspected model configuration; provider credential has an explicit cascade FK. No source-ingestion table or source-run history exists.
- **Classification flow:** `SeedModelClassifier` uses provider-level capability/pricing/allowance hints. Provider-specific metadata parsers can supply capabilities and execution-protocol support. These are discovery/classification inputs, not a verified mapping from models.dev.
- **Routing consumers:** `RoutingEligibilityPolicy` checks provider enabled state, credential, health, discovered-model availability, required capabilities, protocol support, quota/free requirements and offer economics. `AutoRouter` matches requested IDs against provider model ID or `CanonicalModelId`; therefore a guessed canonical mapping could affect user-visible explicit model selection as well as AUTO candidate identity.
- **Public surface:** public model/inference endpoints use the persisted model/routing pipeline. Management routes expose model discovery and model+offer synchronization, not an external reference-catalog ingestion operation.

These checks narrow the remaining M1 work to a complete field-level reference scan and explicit source-field ownership for any fields selected after M2. They do not prove PostgreSQL data cleanliness, concurrency safety, or production readiness. M1 remains partial.


## M2 enablement — capture helper added

Added `tools/research/capture-models-dev.ps1` at commit `e30e541d961f9a4657cd26337999acdb0042ece7`. The script saves each original response body outside the repository, records the requested/final URL, UTC timestamp, HTTP status, content type, byte count and SHA-256, parses the complete JSON document, requires a JSON content type and top-level object, and writes a JSON manifest. It does not infer relationships or select an endpoint.

Run from the repository root in PowerShell 7+:

```powershell
pwsh -NoProfile -File .\tools\research\capture-models-dev.ps1
```

The output path defaults to a timestamped directory under `$env:TEMP`; pass `-OutputDirectory` to choose another temporary location. Inspect `manifest.json` and the three payloads before extracting any fixture. This helper has **not** yet been executed against the live endpoints in this environment. Although PR CI run #948 passed the workflow's `Validate research scripts` step, that step parses only `scan-freellm.ps1`, `compare-freellm.ps1`, and `test-freellm-diff.ps1`; it does **not** parse or execute `capture-models-dev.ps1`. Therefore the new helper still lacks CI syntax validation and live endpoint validation. M2 remains open.


## M1 adjacent risk — duplicate identities in a single discovery result

The full synchronizer code review found an additional boundary worth preserving in the ingestion design:

- `ModelCatalogSynchronizer` checks newly discovered model IDs against rows that existed before processing the current response. It does not first deduplicate the response itself.
- `OfferCatalogSynchronizer` likewise checks new offers against the pre-existing rows, not against offers already queued for insertion in the same response.
- Therefore duplicate logical identities inside one otherwise-successful discovery result may reach persistence and cause duplicate-key failures for models or duplicate logical offers for offers. This has not been reproduced against a live provider, and no data corruption claim is made.

**Ingestion implication:** M2 must quantify source duplicates; M3/M5 must define deterministic duplicate handling before persistence. The new capture helper does not yet perform this analysis. This is recorded as an adjacent hardening risk, not changed in the existing provider-discovery synchronizers as part of the models.dev workstream.

### Follow-up — duplicate discovery identities hardened in Group 2

After this checkpoint, the separate Group 2 catalog hardening pass addressed the adjacent synchronizer risk without implementing models.dev ingestion:

- `ModelCatalogSynchronizer` rejects a provider's successful model snapshot if provider-scoped model IDs repeat case-insensitively. It skips reconciliation for that provider and preserves the persisted catalog.
- `OfferCatalogSynchronizer` rejects a provider's combined offer snapshot if the same logical identity appears more than once across its discovery adapters. It likewise skips reconciliation and preserves the persisted offers.
- Deterministic regression tests cover duplicate model IDs and duplicate offer identities across adapters, including the no-mutation/last-known-good behavior.
- Build #1056 passed 203/203 tests at commit `7bbf699581c7269ab35eb5c0f4bf6899a5f1ae0b` ([workflow run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/44094018425)).

This closes the duplicate-identity hardening item for the existing provider-discovery synchronizers. It does not complete M1/M2, choose a models.dev source endpoint, or authorize an importer.
