# AI Gateway

AI Gateway is a .NET-hosted, OpenAI-compatible AI gateway that gives clients one stable API while dynamically discovering, classifying, routing, and failing over across upstream AI providers.

## Core principle

> **Stable API for the client; dynamic AI infrastructure behind it.**

A client should not need to know which upstream provider or model is serving a request.

## Current status

The repository has completed the **foundation + free-hosting architecture consolidation** on:

`integration/free-hosting-architecture`

The consolidation combines:

- `foundation/architecture`
- `deployment/free-hosting`

The source branches are now treated as frozen for this phase. PR #12 integrated the deployment branch into the consolidation branch.

The current work is intentionally separated from real/runtime validation. Static review, automated tests, production Compose validation, and production image builds are complete; real environment, provider, and production deployment validation remain for the final validation phases.

### Current validation state

| Area | Status |
|---|---|
| Architecture consolidation | ✅ Complete |
| Local Aspire topology | ✅ Implemented |
| Admin UI | ✅ Implemented |
| Provider/model discovery implementation | ✅ Implemented |
| Automated tests | ✅ Passing in consolidated CI |
| Production Compose structure | ✅ Validated |
| Production API/Admin images | ✅ Built in CI |
| Real local/UI execution | ⏸️ Pending |
| Real provider/model validation | ⏸️ Pending |
| GHCR publish | ⏸️ Pending |
| Contabo deployment | ⏸️ Pending |
| Production HTTPS/DNS/browser validation | ⏸️ Pending |
| Rollback/recovery validation | ⏸️ Pending |

The latest consolidated CI validation reached **Build #556** with build, tests, research-script validation, production Compose validation, and API/Admin production image builds passing.

## Architecture

### Local development

```text
                 .NET Aspire
                     |
          +----------+----------+
          |          |          |
        API        Admin     PostgreSQL
          |          |
          +---- HTTP-API -----+
```

Aspire is the local orchestration boundary. The Admin application is Blazor WebAssembly and communicates with the API.

### Production target

```text
                         Internet
                            |
                         HTTPS
                            |
                         Nginx
                    +-------+-------+
                    |               |
                 Web/WASM         /api
                    |               |
                    |              API
                    |               |
                    +---------------+
                                    |
                               PostgreSQL
```

Production uses Docker Compose and published container images. Aspire is not the production orchestrator.

Nginx serves the Admin WebAssembly application and proxies `/api` to the API. The API and PostgreSQL are kept behind the Docker network rather than being directly exposed as public host services.

## Gateway capabilities

- OpenAI-compatible Gateway API
- Stable Gateway API keys
- Logical model aliases such as `auto`
- Dynamic provider and model discovery
- Provider × Model availability catalog
- Free-first routing with explicit policy controls
- Health-aware routing and automatic fallback
- Quota and rate-limit awareness
- Automatic retirement and recovery
- Streaming/SSE
- Administrative UI built with Blazor and MudBlazor
- PostgreSQL persistence
- OpenTelemetry and operational diagnostics
- Configuration-driven OpenAI-compatible providers
- Provider-specific discovery and metadata adapters
- Model identity resolution independent of provider availability

## Provider and model discovery

The discovery pipeline is implemented as a distinct catalog workflow:

```text
Provider Seed
     |
     v
Provider Registry
     |
     v
Discovery
     |
     v
Models / Offers
     |
     v
Metadata Parsing
     |
     v
Model Identity
     |
     v
Provider × Model Offer
     |
     v
Persistence
     |
     v
Reconciliation
     |
     v
Classification
     |
     v
Routing / AUTO
     |
     v
Execution
```

Automated tests cover the discovery, parsing, identity, offer, policy, routing, and execution components.

**Important:** automated tests do not constitute real upstream-provider validation. Real provider credentials, upstream responses, catalog reconciliation, and representative execution are intentionally deferred to the Providers / Models validation phase.

## Technology direction

- .NET 10 / ASP.NET Core
- C#
- Minimal APIs
- Vertical Slices
- PostgreSQL + EF Core
- Blazor WebAssembly + MudBlazor
- .NET Aspire for local orchestration
- HttpClientFactory and resilience pipelines
- OpenTelemetry
- No JavaScript
- PowerShell-oriented development workflow
- Docker Compose for production deployment

## Repository structure

```text
src/
  AiGateway.Api
  AiGateway.Admin
  AiGateway.Application
  AiGateway.Domain
  AiGateway.Infrastructure
  AiGateway.AppHost
  AiGateway.Tests

docs/
  architecture.md
  provider-model.md
  model-availability.md
  quota-policy.md
  security.md
  deployment/
    execution-checklist.md

tools/
```

## Documentation

### Architecture and behavior

- [Architecture](docs/architecture.md)
- [Routing](docs/routing.md)
- [Provider and Model Discovery](docs/provider-model.md)
- [Model Availability](docs/model-availability.md)
- [Quota and Policy](docs/quota-policy.md)
- [Security](docs/security.md)

### Deployment and validation

- [Deployment Execution Checklist](docs/deployment/execution-checklist.md)
- [Project Status](docs/project-status.md)

The deployment checklist is the operational source of truth for the current consolidation and the remaining validation work.

## Next stages

Real validation is deliberately divided into three groups and executed in this order.

### 1. Local environment / UI

**Goal:** prove that the complete local Aspire topology works at runtime.

For this phase, external Google/GitHub authentication is intentionally **not a prerequisite**. Local validation uses a development-only Admin authentication bypass for the configured administrator email. External OAuth remains a future validation phase.

Checklist:

- [ ] Start the application through Aspire
- [ ] Verify PostgreSQL startup and persistent storage
- [ ] Verify database migrations
- [ ] Verify API startup and `/health`
- [ ] Load the Admin WebAssembly UI
- [ ] Verify browser → API communication and CORS
- [x] Use development Admin authentication bypass for the configured administrator email
- [ ] Verify Google/GitHub OAuth — deferred to a future phase
- [ ] Verify Admin cookie/session lifecycle
- [ ] Verify inactive-user and authorization behavior
- [ ] Verify Admin management operations
- [ ] Verify catalog synchronization from the UI
- [ ] Verify deep links and browser refresh
- [ ] Restart the local topology
- [ ] Verify database persistence after restart

**Exit criteria:** the complete local topology starts successfully, the UI works, an authorized administrator can perform protected management operations, catalog synchronization works, and PostgreSQL data survives restart.

A failure in this group blocks the next group.

### 2. Providers / models

**Goal:** prove the discovery and execution pipeline against real upstream providers.

Checklist:

- [ ] Configure real provider credentials
- [ ] Validate provider registry entries
- [ ] Validate provider-specific discovery
- [ ] Validate OpenAI-compatible `/models` discovery
- [ ] Validate provider-specific response adapters
- [ ] Validate metadata parsing against real responses
- [ ] Validate model identity resolution
- [ ] Validate Provider × Model offer persistence
- [ ] Validate reconciliation: add/update/reactivate/unavailable
- [ ] Validate pricing, capability, and allowance classification
- [ ] Validate routing and `auto`
- [ ] Validate representative real provider execution
- [ ] Validate streaming where supported
- [ ] Validate each intended execution protocol

**Exit criteria:** real providers and models are discovered correctly, persisted catalog state matches upstream reality, unavailable providers/models are not falsely advertised, and representative execution succeeds.

A failure in this group blocks production validation.

### 3. CI/CD production

**Goal:** prove the complete production delivery path.

Checklist:

- [ ] Validate the intended GitHub Actions production path
- [ ] Publish API/Admin images to GHCR
- [ ] Use immutable Git SHA image tags
- [ ] Authenticate deployment to GHCR
- [ ] Deploy to Contabo
- [ ] Configure DNS and HTTPS
- [ ] Validate Nginx Web/API routing
- [ ] Validate production startup and health
- [ ] Validate PostgreSQL persistence
- [ ] Validate production authentication and browser behavior
- [ ] Record deployed version
- [ ] Validate health-gated deployment behavior
- [ ] Validate restart/persistence behavior
- [ ] Validate rollback to the last known-good version
- [ ] Validate backup/restore and recovery hardening

**Exit criteria:** CI produces the intended artifacts, deployment is reproducible, the expected version is running on Contabo, HTTPS/browser/API routing works, rollback is demonstrated, and persistence/recovery are understood.

## Validation rules

Real validation is intentionally not mixed into the consolidation work.

- Static inspection is not runtime validation.
- Passing automated tests is not real provider validation.
- Passing CI is not proof that Contabo is correctly deployed.
- Provider credentials are not committed to the repository.
- Production secrets and API keys are introduced only during the appropriate validation stage.
- Each validation failure is retried at the smallest relevant layer before moving forward.
- The last known-good production version must remain available before deployment changes are applied.

## Branch strategy

Current working branch:

`integration/free-hosting-architecture`

Source branches for this consolidation:

- `foundation/architecture`
- `deployment/free-hosting`

The consolidation is reviewed through **PR #13** into `foundation/architecture`.

PR #13 is intentionally a **review gate**. It should not be merged automatically as part of the validation workflow.

The next implementation/validation work should continue from the consolidated branch unless the branch strategy is explicitly changed.

## Guiding principle

The project follows a staged approach:

```text
Foundation
    ↓
Architecture Consolidation
    ↓
Structural Review
    ↓
Automated CI Validation
    ↓
1. Local Environment / UI
    ↓
2. Providers / Models
    ↓
3. CI/CD Production
    ↓
Operational Hardening
```

Each stage must provide evidence before the next stage begins.
