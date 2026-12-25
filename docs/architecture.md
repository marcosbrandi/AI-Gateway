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

## Live UI update transport

The ecosystem-wide owner decision is recorded in [AI-Gateway global ADR-003 — SSE-only live updates](https://github.com/marcosbrandi/AI-Gateway/blob/master/docs/decisions/ADR-003-live-ui-updates-sse.md).

**SSE is the exclusive approved transport for server-to-browser live updates. HTTP remains authoritative for client commands and authoritative reads. SignalR is rejected and is not an approved fallback, adapter or rollback path.**

- The existing Playground's token-by-token response streaming already uses SSE; this remains the streaming contract for that feature.
- Future dashboard, account, catalog and operational-status notifications must use SSE when a concrete live-update requirement exists. Do not add a stream merely because the architecture permits it.
- Keep event payloads minimal and non-sensitive. The browser refetches authoritative state through the authenticated HTTP API.
- Authorize each stream independently, scope events to the validated user/account, bound subscriber queues, coalesce replaceable invalidations, emit heartbeats and configure proxies to flush responses.
- Prefer .NET streaming APIs in Blazor. Do not introduce custom JavaScript or SignalR packages, hubs, negotiation endpoints or backplanes.

This adoption is architectural documentation. It does not claim that every future live-update feature or production topology is implemented or validated.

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

## External reference catalog — implemented and integrated via PR #29

The models.dev ingestion workstream is implemented as a separate reference-data catalog. It is not the operational provider/model/offer catalog used for execution or routing.

- External source records are stored as source-scoped, immutable/versioned snapshots with provenance and run history. They do not create or update operational Provider, DiscoveredModel, ProviderOffer, credentials, health, quota, economics, protocol compatibility, free classification or AUTO eligibility.
- Manual provider registration and provider-specific model/offer discovery remain independent. A provider absent from models.dev remains manually registerable and discoverable through its own configured adapter.
- API startup and readiness do not wait for models.dev. The external catalog has independent availability/staleness state; a source outage or failed refresh preserves the last-known-good snapshot and does not make the API unready.
- A one-shot catalog bootstrap job runs after database migrations. It and Admin manual refresh invoke the same synchronization service and share PostgreSQL source lease/fencing and atomic publication.
- The reviewed offline models.dev snapshot and provenance manifest are packaged with the API release artifact. Bootstrap imports the seed only when no active snapshot exists; it never overwrites an existing active snapshot with the packaged seed.
- Freshness is based on the source snapshot's original capture/publication time, not its later import time.
- Durable Pending-run enqueue/claim, the hosted worker, authenticated Admin API and Admin UI are implemented. Failed staging/publication preserves the last-known-good active snapshot.

See [models.dev Catalog Ingestion Plan](plans/models-dev-catalog-ingestion.md) for the authoritative design history, validation evidence and acceptance criteria.



## Multi-user provider access, inference and Dashboard — integrated via PR #29

The implementation was consolidated into `integration/consolidated` through PR #29 and subsequent security, identity and registration work in PRs #30, #52 and #64. The historical PR #15 CI result below is retained only as source-workstream evidence; it is not validation evidence for the current consolidated HEAD. Current branch status and exact-HEAD CI are recorded in [project-status.md](project-status.md). Real OAuth/BFF cutover, credentialed upstream inference and production operations remain unvalidated and deferred.

### Product and identity

- The current direct Google/GitHub sign-in path identifies users by the normalized provider/subject pair. The configured master email is used only by that legacy direct-login bootstrap to assign the local Admin role; it is not an identity-linking key. New ordinary accounts start Pending under the approved registration policy; the configured bootstrap administrator is Approved immediately. The prepared Auth-Gateway provisioning path instead uses exact `(Issuer, Subject)` mapping and an explicit `BootstrapIssuer`/`BootstrapSubject` pair, but its OIDC/BFF callback is not connected.
- External identities are linked by stable (provider, subject) values and require a verified email claim.
- The Admin cookie is validated against persisted active-user and Admin state. State-changing cookie-authenticated browser requests also pass an Origin/Referer allowlist guard; Staging/Production cookies always use the Secure attribute.
- No billing, subscriptions, per-user quotas or entitlements are introduced.
- The Admin UI includes the user approval/rejection workflow; a general-purpose Admin promotion UI is not part of the current implementation.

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
- Credential state is Unknown, Valid or Invalid. Saving resets to Unknown. Observed 2xx/3xx responses mark Valid; observed HTTP 401 marks Invalid; HTTP 403 does not automatically mark Invalid. State updates are conditional on the credential version used for the request, preventing stale in-flight responses from changing a replacement key's state. No dedicated live validation is performed on save.

### Shared user-scoped eligibility

The same application-level IRoutingEligibilityService is used by the public data plane and browser Playground.

- Browser Playground derives UserId from the authenticated session.
- External API requests derive UserId from the validated Gateway API key.
- GET /v1/models and `/account/playground/models` collapse duplicate public model IDs consistently even when the same ID is discovered through multiple providers. Chat Completions, Responses, direct model IDs, AUTO routing, fallback and provider credential resolution all carry the user identity.
- Provider credential resolution requires UserId; there is no global credential fallback.
- Account-specific quota observations are keyed to the same UserId; provider-wide infrastructure health remains a separate shared signal.
- The browser Playground is available at `/playground`; it supports multi-turn Chat Completions with browser-side SSE streaming. Tool calls and multimodal content remain deferred.

### Dashboard and catalog

The home Dashboard (/) shows five metrics: public providers, public models, this user's operational providers, this user's operational models, and this user's Invalid provider keys. Every metric has a detail dialog backed by the corresponding scoped data.

The /providers and /models pages read the global active models.dev snapshot for authenticated users. Catalog synchronization/source administration remains Admin-only. The /catalog page manages the current user's provider enablement and upstream keys. /account/api-keys manages Gateway keys.

See [Multi-user Provider Access and Dashboard Plan](plans/multi-user-provider-access.md) for migration details, API contracts, work-package status, and acceptance criteria.

