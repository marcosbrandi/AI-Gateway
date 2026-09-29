# AI Gateway — Project Status

**Last updated:** 2026-09-29  
**Branch:** `foundation/architecture`

## Purpose

This file is the authoritative working status of the AI Gateway implementation. Update it whenever a material implementation, architecture, validation, or research status changes.

## Current baseline

The project already has the core foundation for dynamic provider/model discovery, classification, eligibility, AUTO routing, free-first policy, provider execution, OpenAI Chat Completions, and OpenAI Responses execution.

The next architectural milestone is model-level endpoint compatibility, especially for Command Code.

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
- [x] GitHub Actions CI configured
- [x] GitHub Pages site published

### Provider model
- [x] Provider identity and policy
- [x] Provider endpoints: models, Chat Completions, Responses
- [x] Provider capabilities/economic hints
- [x] Enabled/disabled policy
- [x] AUTO candidate policy
- [x] Paid fallback policy
- [x] Dynamic model discovery
- [x] DiscoveredModel identity/classification/state
- [ ] Persist model-level supported execution endpoints

### Economics
- [x] Free / Cheap / Paid classification
- [x] Recurring / OneTime / Promotional / Trial / None allowance classification
- [x] Free-first routing
- [x] Explicit paid fallback policy
- [ ] Full quota and usage accounting

### Routing
- [x] AUTO routing
- [x] Capability eligibility
- [x] Credential eligibility
- [x] Provider health eligibility
- [x] Quota eligibility contract
- [x] Execution protocol eligibility
- [x] Provider exclusion support
- [x] Free-first selection
- [x] Paid fallback selection
- [x] Health tracking foundation
- [ ] End-to-end runtime fallback validation

### Execution
- [x] OpenAI-compatible Chat Completions executor
- [x] OpenAI Responses executor
- [x] Model rewriting to selected actual model
- [x] Response/header/status forwarding
- [x] Internal Chat Completions routing endpoint
- [x] Internal Responses routing endpoint
- [ ] Public `/v1/chat/completions`
- [ ] Public `/v1/responses`
- [ ] Public `/v1/models`

### OpenCode Zen
- [x] Provider seed
- [x] Dynamic model discovery
- [x] Provider-specific free/coding classification
- [x] Big Pickle classification
- [x] AUTO policy configured
- [ ] Runtime discovery validation
- [ ] Real request validation
- [ ] Health/fallback validation

### Command Code
- [x] Provider seed
- [x] Official API research
- [x] Dynamic discovery configured
- [x] Chat Completions support
- [x] Responses support
- [x] Generic Responses routing implementation
- [x] Generic Responses tests
- [ ] Preserve model-level `supported_endpoints`
- [ ] Enforce model-level endpoint compatibility
- [ ] Runtime discovery validation
- [ ] Real Responses execution validation
- [ ] Health/retry/quota validation
- [ ] Enable in AUTO only after validation

### Antseed
- [x] Official research
- [x] Provider seed
- [x] Offer discovery abstraction
- [x] Antseed offer discovery adapter
- [x] Peer/service identity capture
- [x] Reputation capture
- [x] Token pricing capture
- [x] Free-offer semantics documented
- [ ] Live buyer-proxy validation
- [ ] Full peer/model routing integration
- [ ] Quota/metering integration
- [ ] Enable in AUTO only after validation

### FreeLLM research
- [x] Source registry
- [x] Source schema
- [x] Initial scan
- [x] Baseline snapshot
- [x] PowerShell scanner
- [x] Weekly GitHub Actions scan
- [x] Discovery-only policy
- [ ] Semantic candidate diff
- [ ] Normalized candidate history
- [ ] Review-friendly added/removed/changed/expiring classifications

### Other researched/pending providers
- [x] Gonka API seed/research
- [x] AutoClaw seed/research
- [x] MiniMax seed/research
- [x] Wally retained as disabled
- [ ] Runtime validation for pending providers
- [ ] No pending provider enters AUTO without validation

### Persistence and operations
- [ ] PostgreSQL persistence
- [ ] EF Core persistence model
- [ ] Provider/model catalog persistence
- [ ] Usage tracking
- [ ] Quota tracking
- [ ] Rate-limit tracking
- [ ] Provider/model retirement and recovery persistence
- [ ] OpenTelemetry
- [ ] Operational metrics
- [ ] Distributed tracing

### Security and platform
- [ ] Stable Gateway API keys
- [ ] Credential management/secrets integration
- [ ] Public API authentication/authorization
- [ ] Admin authorization
- [ ] Aspire orchestration
- [ ] Backend deployment/hosting

### Admin UI
- [ ] Blazor Admin application
- [ ] MudBlazor UI
- [ ] Provider management
- [ ] Model catalog
- [ ] Health dashboard
- [ ] Quota dashboard
- [ ] Routing diagnostics

## Active issues

- #1 — Validate OpenCode Zen runtime integration
- #2 — Rescan FreeLLM for new free coding APIs
- #3 — Research Antseed distributed provider adapter
- #4 — Implement semantic FreeLLM candidate diff

## Immediate next steps

1. Confirm CI for the latest Responses/Command Code changes.
2. Add model-level execution endpoint metadata.
3. Implement Command Code-specific discovery parsing for `supported_endpoints`.
4. Enforce model-level protocol compatibility during routing.
5. Runtime-validate Command Code and OpenCode Zen.
6. Continue Antseed runtime validation separately.
7. Build the public OpenAI-compatible `/v1` surface.
8. Add persistence, quota/usage tracking, and operational observability.

## Project rules

- Do not enable a provider in AUTO solely because it advertises free access.
- Treat promotional credits/offers separately from recurring free quota.
- Verify provider contracts against official sources before changing provider policy.
- Preserve provider-specific semantics when a generic OpenAI-compatible abstraction is insufficient.
- Do not convert Responses requests into Chat Completions merely for implementation convenience.
- Do not mark runtime validation complete without an actual runtime test.
- Do not mark CI green without a successful workflow for the current code state.
