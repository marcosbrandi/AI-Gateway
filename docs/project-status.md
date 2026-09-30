# AI Gateway — Project Status

**Last updated:** 2026-09-30  
**Branch:** `foundation/architecture`

## Purpose

This file is the authoritative working status of the AI Gateway implementation. Update it whenever a material implementation, architecture, validation, or research status changes.

## Deep review baseline

A deep review of the prior project decisions, current `foundation/architecture` source tree, architecture/research documentation, tests, seed catalog and open issues was completed on 2026-09-29.

The review confirmed that the project is further along than the original foundation checklist suggested. PostgreSQL persistence, model catalog synchronization, quota observation, provider health persistence, Aspire scaffolding, and the MudBlazor Admin project already exist as foundation implementations.

The main missing architectural piece in the current routing model is **model-level execution endpoint compatibility**, especially Command Code's `supported_endpoints`.

## Current architecture

```
Client
  |
  v
Public Gateway API                         [pending]
  |
  +--> Authentication                      [pending]
  +--> Model / Capability Resolver         [foundation]
  +--> Eligibility / Routing               [implemented foundation]
  +--> Health / Quota / Policy             [implemented foundation]
  +--> Execution                           [implemented foundation]
  |
  v
Selected Provider + Model
  |
  v
Upstream API
```

The Gateway remains the routing authority. External gateways may be configured as upstream providers, but their own automatic routing must not become the Gateway's routing authority.

## Provider incorporation register

This table is the authoritative provider-level incorporation view. It intentionally separates **catalog classification**, **technical integration**, **AUTO policy**, and **runtime validation**. A provider being present in the seed catalog does not mean it is active or production-ready.

### Status legend

- **Foundation integrated** — provider is represented in the seed catalog and the generic gateway foundation can model/discover it, subject to the provider-specific notes below.
- **AUTO candidate** — initial policy permits AUTO candidacy, but this does not mean the provider is currently enabled or runtime-validated.
- **Explicit only** — represented for deliberate/manual use or future validation, but excluded from AUTO.
- **Special adapter** — provider/network needs semantics beyond the generic OpenAI-compatible provider model.
- **Research/pending** — candidate researched and seeded, but endpoint/credential/runtime contract is incomplete.
- **Runtime validation pending** — code integration exists, but real discovery/execution has not yet been verified.

| Provider | Economic classification | Integration status | AUTO | Current incorporation status |
|---|---|---|---|---|
| Google AI Studio | Free-capable | Foundation integrated | Candidate | Runtime eligibility/limits pending |
| Groq | Free-capable | Foundation integrated | Candidate | Runtime validation pending |
| NVIDIA NIM | Free-capable | Foundation integrated | Candidate | Runtime validation pending |
| Cerebras | Free-capable | Foundation integrated | Candidate | Runtime validation pending |
| Mistral | Free-capable | Foundation integrated | Candidate | Runtime validation pending |
| OpenRouter | Free-capable / upstream gateway | Foundation integrated | Candidate | Explicit model selection; runtime validation pending |
| Cloudflare Workers AI | Free-capable | Foundation integrated | Candidate | Account-specific configuration + runtime validation pending |
| Infron | Free-capable / upstream gateway | Foundation integrated | Candidate | Runtime catalog/economics validation pending |
| Clean APIs | Recurring-free claim | Foundation integrated | Candidate | Current terms/catalog must be revalidated at runtime |
| Pollinations | Free | Foundation integrated | Candidate | Runtime availability/policy validation pending |
| OpenCode Zen | Promotional-free | Provider-specific classifier implemented | Candidate + enabled | **Runtime discovery/request validation pending** |
| Cohere | Trial-or-paid | Foundation integrated | No | Explicit use; AUTO excluded |
| Runware | Promotional-credit | Seed + discovery mode reserved | No | Dedicated discovery adapter still pending |
| APMIX | One-time-free allowance | Seed only | Candidate policy, disabled | Base URL/discovery contract pending |
| Experiential Labs | Free-or-paid | Research seed | Paid fallback | Endpoint/contract pending |
| CodeCraft API | Free-or-paid | Research seed | Paid fallback | Endpoint/contract pending |
| Token Harbor | Free-or-paid | Research seed | Paid fallback | Endpoint/contract pending |
| Kira AI | Free-or-paid | Research seed | Paid fallback | Endpoint/contract pending |
| OrcaRouter | Free-or-paid | Endpoint integrated | Paid fallback | **Runtime discovery/offer validation pending** |
| APInex | Free-or-paid | Research seed | Paid fallback | Endpoint/contract pending |
| Cheaper Inference | Paid-or-cheap | Research seed | Paid fallback | Endpoint/contract pending |
| TokenForge | Paid-or-credit | Research seed | Paid fallback | Endpoint/contract pending |
| Phoenix Grove API | Paid-or-cheap | Research seed | Paid fallback | Endpoint/contract pending |
| Runtime / Bad Theory Labs | Paid/promotional | Foundation integrated | Paid fallback | Runtime validation pending |
| Yingsuan | Free-or-paid | Research seed | Paid fallback | Endpoint/contract pending |
| Vercel AI Gateway | Paid/promotional-free | Foundation integrated | No | Runtime discovery/offer validation pending |
| Ollama Cloud | Starter-credit | Foundation integrated | No | Runtime discovery/credit validation pending |
| AgentRouter | Free-or-paid | Foundation integrated | No | Official free-credit status insufficient; runtime pending |
| RunAnywhere Wally | Promotional-credit | Foundation integrated | No | Deliberately disabled; runtime validation only when requested |
| Gonka API | Starter-credit | Foundation integrated | No | Runtime validation intentionally pending |
| Command Code | Paid/plan-credit | Model-level endpoint metadata integrated | No | **Runtime discovery/execution validation pending** |
| Antseed | Peer-promotional-free | Special adapter implemented | No | **Offer discovery implemented; live buyer-proxy validation pending** |
| AutoClaw | Promotional-credit | Research seed | No | API/model/quota contract pending |
| Nous Portal | Free-capable / hosted gateway | Seed + generic discovery configured | No | **OAuth credential, runtime discovery/request and offer validation pending** |
| Top Tools AI | Paid/promotional-free | Research seed | No | **Runtime endpoint, catalog, offer economics and request validation pending** |

### Provider incorporation rules

1. **Seeded** does not mean **enabled**.
2. **Enabled** does not mean **AUTO eligible**.
3. **AUTO candidate** does not mean **runtime validated**.
4. Promotional/starter/one-time credits are tracked separately from recurring free capacity.
5. A provider cannot be promoted to production AUTO solely from research or a free-access claim.
6. Providers with provider-specific semantics must use an adapter rather than being forced into the generic provider model.
7. The table must be updated whenever a provider changes technical integration state, economic classification, AUTO policy, or runtime validation state.
## Status checklist

### Foundation
- [x] .NET 10 / C#
- [x] ASP.NET Core Minimal APIs
- [x] Vertical Slice direction
- [x] Domain / Application / Infrastructure / API separation
- [x] Automated tests project
- [x] Windows/PowerShell development workflow
- [x] No JavaScript application dependency
- [x] Configuration-driven provider seed
- [x] Extension-based infrastructure registration
- [x] GitHub Actions CI configured
- [x] GitHub Pages site published
- [x] Aspire AppHost scaffold
- [x] PostgreSQL resource wired through Aspire

### Provider model
- [x] Provider identity and policy
- [x] Provider endpoints: models, Chat Completions, Responses
- [x] Provider capabilities/economic hints
- [x] Enabled/disabled policy
- [x] AUTO candidate policy
- [x] Paid fallback policy
- [x] Dynamic model discovery
- [x] DiscoveredModel identity/classification/state
- [x] Provider registry persisted in PostgreSQL
- [x] Persist model-level supported execution endpoints
- [ ] Persist richer provider-offer metadata/capabilities where required

### Economics
- [x] Free / Cheap / Paid classification
- [x] Recurring / OneTime / Promotional / Trial / None allowance classification
- [x] Free-first routing
- [x] Explicit paid fallback policy
- [x] Quota domain model
- [x] Quota observation persistence
- [x] Common HTTP rate-limit header observation
- [ ] Provider-specific quota/balance adapters
- [ ] Token/request usage accounting across executions
- [ ] Full quota headroom policy and reset handling

### Routing
- [x] AUTO routing
- [x] Capability eligibility
- [x] Credential eligibility
- [x] Provider health eligibility
- [x] Quota eligibility contract
- [x] Execution protocol eligibility at provider level
- [x] Provider exclusion support
- [x] Free-first selection
- [x] Paid fallback selection
- [x] Health tracking foundation
- [x] Deterministic selection tie-breakers
- [x] Model-level execution protocol eligibility
- [ ] Latency/performance-aware ranking
- [ ] Privacy/commercial policy engine beyond current contract
- [ ] End-to-end runtime fallback validation

### Health
- [x] Provider health domain state
- [x] PostgreSQL health persistence
- [x] Retryable HTTP failure detection
- [x] Retryable exception detection
- [x] Consecutive failure threshold
- [x] Retirement cooldown
- [x] Recovery eligibility/probe foundation
- [x] Health response observation
- [ ] Full runtime failover/recovery validation
- [ ] Operational health dashboard

### Execution
- [x] OpenAI-compatible Chat Completions executor
- [x] OpenAI Responses executor
- [x] Model rewriting to selected actual model
- [x] Base-path-safe provider endpoint construction
- [x] ResponseHeadersRead / streaming-oriented proxying
- [x] Response/header/status forwarding
- [x] Internal Chat Completions routing endpoint
- [x] Internal Responses routing endpoint
- [x] Public `/v1/chat/completions`
- [x] Public `/v1/responses`
- [x] Public `/v1/models`
- [x] Public API authentication contract tests
- [x] Explicit-model public routing
- [ ] Production request limits/body limits
- [x] Retry/fallback orchestration around pre-output failures
- [ ] Runtime validation of retry/fallback across real providers

### Model catalog and discovery
- [x] Dynamic `/models` discovery for standard OpenAI-compatible providers
- [x] Provider-specific discovery mode abstraction
- [x] Runware discovery mode reserved
- [x] Model identity resolution: Provider / Vendor / Canonical Model
- [x] PostgreSQL discovered-model catalog
- [x] Discovery reconciliation
- [x] Missing upstream models marked Unavailable rather than deleted
- [x] Background discovery synchronization (opt-in)
- [x] Explicit internal model/offer synchronization endpoints
- [x] Unified catalog synchronization contract and manual Admin trigger
- [x] Model-level capability metadata parsing
- [x] Model-level execution endpoint metadata
- [x] ProviderOffer identity and PostgreSQL persistence
- [x] Offer discovery/reconciliation contract
- [ ] Offer-aware routing and richer offer economics/capabilities
- [ ] Public model availability API

### OpenCode Zen
- [x] Provider seed
- [x] Dynamic model discovery
- [x] Provider-specific free/coding classification
- [x] Big Pickle classification
- [x] AUTO policy configured
- [x] Parser tests
- [ ] Runtime discovery validation
- [ ] Real request validation
- [ ] Health/fallback validation
- [ ] Broader Zen protocols (Responses/Anthropic/Gemini/SystemOne) — intentionally not part of current validation scope

### Command Code
- [x] Provider seed
- [x] Official API research
- [x] Dynamic discovery configured
- [x] Chat Completions support
- [x] Responses support
- [x] Generic Responses routing implementation
- [x] Generic Responses tests
- [x] Preserve model-level `supported_endpoints`
- [x] Enforce model-level endpoint compatibility
- [x] Provider-specific discovery parser/adapter
- [ ] Runtime discovery validation
- [ ] Real Responses execution validation
- [ ] Health/retry/quota validation
- [ ] Enable in AUTO only after validation

### Nous Portal
- [x] Official Portal research
- [x] Official Hermes Agent integration research
- [x] Provider seed
- [x] OpenAI-compatible inference base URL configured
- [x] Dynamic `/models` discovery configured
- [x] Free-plan semantics documented as model/catalog level rather than provider-wide permanent free quota
- [ ] OAuth access-token acquisition/storage integration
- [ ] Runtime model discovery validation
- [ ] Runtime Chat Completions/Responses validation
- [ ] Offer discovery/reconciliation validation
- [ ] Enable in AUTO only after runtime validation
- **Deferred:** tracked in GitHub issue #5 — Validate Nous Portal runtime integration

### Antseed
- [x] Official research
- [x] Provider seed
- [x] Offer discovery abstraction
- [x] Antseed offer discovery adapter
- [x] Peer/service identity capture
- [x] Reputation capture
- [x] Token pricing capture
- [x] Free-offer semantics documented
- [x] ProviderOffer economics model
- [x] Parser tests
- [ ] Live buyer-proxy validation
- [ ] Full peer/model routing integration
- [ ] Quota/metering integration
- [ ] Public/local endpoint policy integration
- [ ] Enable in AUTO only after validation

### FreeLLM research
- [x] Source registry
- [x] Source schema
- [x] Initial scan
- [x] Baseline snapshot
- [x] PowerShell scanner
- [x] Weekly GitHub Actions scan
- [x] Discovery-only policy
- [x] Semantic signal capture
- [ ] Semantic candidate diff
- [ ] Normalized candidate history
- [ ] Review-friendly added/removed/changed/new-API/new-coding/expiring classifications
- [ ] Automatic research issue updates based on semantic deltas

### Other researched/pending providers
- [x] Gonka API seed/research
- [x] AutoClaw seed/research
- [x] Top Tools AI seed/research
- [x] MiniMax seed/research
- [x] Wally retained as disabled
- [ ] Runtime validation for pending providers
- [ ] No pending provider enters AUTO without validation

### Persistence
- [x] PostgreSQL / Npgsql foundation
- [x] EF Core DbContext
- [x] Provider persistence
- [x] Discovered model persistence
- [x] Provider health persistence
- [x] Quota observation persistence
- [x] Database bootstrap with `EnsureCreatedAsync`
- [x] Design-time DbContext factory
- [ ] Versioned EF Core migrations for production
- [ ] Persistence for Gateway API keys
- [ ] Persistence for usage/request records
- [ ] Persistence for richer offers and routing decisions

### Security and credentials
- [x] Provider credential abstraction
- [x] Environment-variable credential store
- [x] Server-side provider credential lookup
- [ ] Stable Gateway API keys
- [x] Temporary public API authentication via `AI_GATEWAY_API_KEY`
- [ ] Persistent public API authentication/authorization
- [ ] Admin authentication/authorization
- [ ] Production secret-management integration
- [ ] Credential rotation/audit model

### Admin UI
- [x] Blazor Admin project scaffold
- [x] MudBlazor dependency
- [x] Interactive Server foundation
- [ ] Dashboard
- [ ] Chat using the Gateway pipeline
- [ ] Provider management
- [ ] Model catalog
- [ ] Health dashboard
- [ ] Quota dashboard
- [ ] Routing diagnostics
- [ ] API key management
- [ ] Settings

### Observability
- [ ] OpenTelemetry
- [ ] Operational metrics
- [ ] Distributed tracing
- [ ] Structured routing decision diagnostics
- [ ] Request/latency/token usage telemetry
- [ ] Provider/model performance history

### Deployment/platform
- [x] Aspire AppHost foundation
- [x] PostgreSQL resource orchestration
- [x] API and Admin projects registered in AppHost
- [x] GitHub Pages documentation site
- [ ] Backend hosting/deployment
- [ ] Production database deployment
- [ ] Production secrets
- [ ] Production observability

## Provider policy and researched decisions

### Enabled/eligible policy
- A provider being discovered or seeded does not make it usable.
- `enabled`, `autoCandidate`, credentials, health, quota, model availability and policy are independent signals.
- A provider may be enabled for explicit use without being an AUTO candidate.
- A provider must not enter AUTO solely because it advertises free access.
- Promotional credits/offers are not treated as recurring free quota.

### External gateways
- OpenRouter, Infron, Clean APIs and similar services may be upstream providers.
- The AI Gateway remains the routing authority.
- Do not send Gateway `auto` to another provider's automatic router and create competing routing decisions.

### Discovery
- Manual model registration is not authoritative.
- Provider seed data is bootstrap/configuration data.
- Runtime discovery is authoritative for current upstream model availability.
- Inference compatibility and discovery compatibility are separate concerns.
- Runware therefore has a dedicated discovery mode rather than assuming `GET /models`.

### Antseed
- Antseed is a distributed network, not a conventional fixed upstream.
- Its `antseed` AI-VPN alias is not a catalog model and must not be inserted as one.
- FREE is an offer/peer-level network property, not permanent provider-wide quota.
- Future abstraction is closer to Provider -> Network -> Offers -> Peer -> Model/Service.

### OpenCode Zen
- Current validation scope is Chat Completions.
- Big Pickle is treated as a model, not as a generic AUTO router.
- Broader Zen protocols are deliberately deferred until explicitly requested.

### Command Code
- Command Code exposes `supported_endpoints` per model.
- Provider-level `responsesPath` is insufficient to prove a specific model supports Responses.
- Command Code remains disabled until model-level endpoint metadata is preserved and enforced and live runtime validation succeeds.

### Wally / Gonka / AutoClaw / MiniMax / Nous Portal
- These remain pending/disabled where runtime or economic validation is incomplete.
- Promotional balances and free-plan access are not automatically converted into permanent provider-wide free routing capacity.
- Gonka runtime testing is intentionally paused until explicitly requested.
- Nous Portal's Free plan is treated as a dynamic model catalog/offer surface; individual free models are not hard-coded into the seed.

## Explicitly rejected or avoided approaches

- [x] No JavaScript-dependent application architecture
- [x] No Linux-specific development workflow
- [x] No giant `Program.cs`; infrastructure registration uses extension classes
- [x] No static hard-coded model catalog as runtime authority
- [x] No provider-wide boolean `free` model
- [x] No automatic provider enablement from research sources
- [x] No upstream router taking ownership of Gateway AUTO decisions
- [x] No conversion of Responses requests into Chat Completions merely for convenience
- [x] No treating Antseed's `antseed` alias as a model
- [x] No treating promotional credits as recurring free quota
- [x] No production claim of runtime validation without a real request
- [x] No claim of CI green without a successful workflow for the current code state

## Active issues

- #1 — Validate OpenCode Zen runtime integration
- #2 — Rescan FreeLLM for new free coding APIs
- #3 — Research Antseed distributed provider adapter
- #4 — Implement semantic FreeLLM candidate diff
- #5 — Validate Nous Portal runtime integration
- #6 — Make routing offer-aware
- #7 — Validate Top Tools AI runtime integration

## Immediate next steps

1. Confirm CI for the current catalog/provider changes.
2. Runtime-validate Command Code discovery/Responses and OpenCode Zen Chat Completions.
3. Continue Antseed buyer-proxy/offer validation separately.
4. Complete pre-output retry/fallback orchestration and end-to-end runtime validation.
5. Complete richer ProviderOffer economics, quota and usage accounting.
6. Add production EF migrations, persistent Gateway API keys and observability.
7. Implement offer-aware routing under GitHub issue #6.
8. Revisit Nous Portal runtime integration under GitHub issue #5.
9. Validate Top Tools AI runtime integration under GitHub issue #7.

## Documentation follow-up

The architecture documents contain the detailed design and are intentionally more advanced than the public README. The root README and GitHub Pages landing page should be refreshed later so they no longer describe the project as merely an empty/foundation scaffold.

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
- Do not convert Responses requests into Chat Completions merely for implementation convenience.
- Do not mark runtime validation complete without an actual runtime test.
- Do not mark CI green without a successful workflow for the current code state.
