# AI Gateway Architecture

## Purpose

The Gateway provides a stable OpenAI-compatible interface while keeping upstream AI infrastructure replaceable and dynamic.

## Logical layers

```text
Client
  |
  v
API / Authentication
  |
  v
Application
  |
  +--> Model Resolver
  +--> Router
  +--> Fallback Policy
  +--> Health / Quota
  |
  v
Infrastructure
  |
  +--> Provider Discovery
  +--> Provider Clients
  +--> Persistence
  +--> Secrets
  +--> Telemetry
```

## Solution direction

```text
src/
├── AiGateway.Api
├── AiGateway.Admin
├── AiGateway.Application
├── AiGateway.Domain
├── AiGateway.Infrastructure
├── AiGateway.AppHost
└── AiGateway.Tests
```

## Project responsibilities

### AiGateway.Api
Public data-plane API.

Initial endpoints:
- `GET /v1/models`
- `POST /v1/chat/completions`

Later:
- `POST /v1/responses`
- additional OpenAI-compatible endpoints as required

### AiGateway.Admin
Blazor WebAssembly administration client.

Initial areas:
- Dashboard
- Chat
- Providers
- Models
- Routing
- API Keys
- Usage
- Settings

The Admin Chat uses the same Gateway routing pipeline as external clients.

### AiGateway.Application
Use cases, contracts, routing abstractions, and application orchestration.

### AiGateway.Domain
Provider, model, routing, quota, health, API-key and policy domain concepts.

### AiGateway.Infrastructure
EF Core, PostgreSQL, HTTP provider clients, discovery, secret storage integration, telemetry and external infrastructure.

### AiGateway.AppHost
Aspire orchestration only. Business logic must not depend on Aspire.

### AiGateway.Tests
Unit, integration and routing-policy tests.

## Architectural rules

1. Routing decisions belong to the Gateway.
2. Providers are configuration-driven where they implement a supported protocol.
3. Model discovery is dynamic; manual model registration is not authoritative.
4. Model discovery does not imply operational usability.
5. The Model Availability Catalog and router consume the same authoritative candidate state.
6. Provider credentials are server-side secrets stored encrypted in PostgreSQL.
7. A single instance-level credential master key is used to encrypt/decrypt provider credentials. Provider API keys are never configured as per-provider environment variables.
8. The configuration key is `CredentialEncryption:MasterKey`. In Development, the value may come from .NET User Secrets or the `AI_GATEWAY_CREDENTIAL_MASTER_KEY` environment variable; the local AppHost supplies a development-only value. In Staging/Production, the application specifically requires the `AI_GATEWAY_CREDENTIAL_MASTER_KEY` environment variable. Supplying only `CredentialEncryption:MasterKey` in production configuration does not satisfy validation. The production value must come from a protected secret source and must never be committed.
9. The Admin UI is the supported path for adding/replacing/removing provider credentials; the API never returns the plaintext credential.
10. The Admin UI is a browser client and does not call upstream providers directly.
11. Streaming fallback should prefer pre-output failures to avoid duplicate side effects.
12. Program startup remains small; feature and infrastructure registration uses extension classes.

## Runtime startup sequence

The API startup sequence now establishes the persistence and discovery foundation in this order:

```text
PostgreSQL
    |
    v
Database initialization
    |
    v
Provider seed synchronization
    |
    v
PostgreSQL provider registry
    |
    v
Model discovery cycle
    |
    v
Persistent model catalog
```

The development and production foundation uses versioned EF Core migrations. The API applies pending migrations during startup through the database initialization hosted service; production rollout therefore requires the migration set to be compatible with the deployed application version.

Model discovery runs as a background cycle with a configurable interval and can also be triggered explicitly through the internal synchronization endpoint.

## External reference catalog — approved target, not yet implemented

The models.dev ingestion workstream introduces a separate reference-data catalog. It is not the operational provider/model/offer catalog used for execution or routing.

- External source records are stored as source-scoped, immutable/versioned snapshots with provenance and run history. They do not create or update operational Provider, DiscoveredModel, ProviderOffer, credentials, health, quota, economics, protocol compatibility, free classification or AUTO eligibility.
- Manual provider registration and provider-specific model/offer discovery remain independent. A provider absent from models.dev remains manually registerable and discoverable through its own configured adapter.
- API startup and readiness do not wait for models.dev. The external catalog has independent availability/staleness state; a source outage or failed refresh preserves the last-known-good snapshot and does not make the API unready.
- A separate one-shot catalog bootstrap job runs after database migrations. It and Admin manual refresh invoke the same application-level synchronization service and share PostgreSQL source lease/fencing and atomic publication. Bootstrap is not an API hosted service and must not execute once per API replica.
- A reviewed offline models.dev snapshot is intended to be packaged with the deployment artifact. If PostgreSQL has no active snapshot for the source, bootstrap validates and imports the packaged seed, preserving its original source-capture timestamp, then attempts an online refresh. A valid online snapshot may replace it through the normal publication transaction.
- If an active snapshot already exists, bootstrap never imports the packaged seed over it. It attempts online refresh only; any failed, unavailable, malformed, partial or suspicious response preserves the active last-known-good snapshot.
- Freshness is based on the source snapshot's original capture/publication time, not its later import time. An old offline seed may therefore be immediately Stale while remaining available. Initial staleness threshold is seven days, configurable per source.
- The reviewed offline snapshot and provenance manifest are committed under `data/external-catalog/models-dev/2026-11-27/`. The temporary capture workflow has been removed. The artifact is not yet packaged into the API/deployment image and is not consumed by any bootstrap job.
- Docker/image packaging, the bootstrap executable, PostgreSQL service-container tests, deployment job and Admin/API integration remain planned work, not current implementation. Their delivery requires the models.dev plan's gates and explicit implementation authorization.

See [models.dev Catalog Ingestion Plan](plans/models-dev-catalog-ingestion.md), particularly §§17.2–17.12, for the authoritative domain, validation, retention, offline-seed and bootstrap contract.


## Multi-user provider access, inference and Dashboard — implementation in progress in PR #15

The implementation is being delivered in feature/models-dev-catalog-persistence, PR #15 (open Draft, not merged). The following behaviors are present in code; exact-HEAD CI and remaining automated regression validation are still pending.

### Product and identity

- Public external sign-in creates an ordinary active user. The configured master email receives Admin privileges; ordinary users do not.
- External identities are linked by stable (provider, subject) values and require a verified email claim.
- The Admin cookie is validated against persisted active-user and Admin state.
- No billing, subscriptions, per-user quotas or entitlements are introduced.
- An Admin user-management/promotion UI is not part of the current implementation.

### Gateway API keys

- Every newly created Gateway API key is owned by the current user.
- Validation returns the key owner identity, not merely a boolean. Unowned, revoked and inactive-user keys fail closed.
- The full key is shown only once; only a hash is stored.
- Legacy keys are backfilled to the oldest existing Admin account while preserving their IDs and hashes.
- Gateway API keys identify inference callers; they do not grant Admin privileges or authenticate the browser session.

### Provider configuration and credentials

- Provider.Enabled remains a global Admin-controlled availability gate.
- User enablement is stored independently in user_provider_configurations by (UserId, ProviderId).
- Upstream credentials are encrypted and unique by (UserId, ProviderId).
- The configured/missing filter and enabled toggles in /catalog use the current user's records.
- Existing global credentials and global enabled flags are migrated to the oldest existing Admin account; encrypted credential bytes are preserved.
- Credential state is Unknown, Valid or Invalid. Saving resets to Unknown. Observed 2xx/3xx responses mark Valid; observed HTTP 401 marks Invalid; HTTP 403 does not automatically mark Invalid. No dedicated live validation is performed on save.

### Shared user-scoped eligibility

The same application-level IRoutingEligibilityService is used by the public data plane and browser Playground.

- Browser Playground derives UserId from the authenticated session.
- External API requests derive UserId from the validated Gateway API key.
- GET /v1/models, Chat Completions, Responses, Playground model listing, direct model IDs, AUTO routing, fallback and provider credential resolution all carry the user identity.
- Provider credential resolution requires UserId; there is no global credential fallback.
- The browser Playground is available at /playground; it currently supports non-streaming Chat Completions. Streaming remains available through the external API path.

### Dashboard and catalog

The home Dashboard (/) shows five metrics: public providers, public models, this user's operational providers, this user's operational models, and this user's Invalid provider keys. Every metric has a detail dialog backed by the corresponding scoped data.

The /providers and /models pages read the global active models.dev snapshot for authenticated users. Catalog synchronization/source administration remains Admin-only. The /catalog page manages the current user's provider enablement and upstream keys. /account/api-keys manages Gateway keys.

See [Multi-user Provider Access and Dashboard Plan](plans/multi-user-provider-access.md) for migration details, API contracts, work-package status, and acceptance criteria.

