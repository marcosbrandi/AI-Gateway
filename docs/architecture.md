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


## Multi-user product architecture — approved target, not yet implemented

This section records approved architectural decisions. It must not be read as a description of the current code, which still has an Admin-oriented identity model and globally scoped provider credentials.

### Product and identity

- The product is free and publicly accessible for now. Ordinary users may register. No subscriptions, billing, per-user quotas, or per-user entitlements are part of the current product direction.
- Configure the master administrator through `AdminUser:Email`. Public registration always creates an ordinary active user. The master remains an administrator and cannot be demoted or deactivated through the UI; the master may promote ordinary users using `IsAdmin`.
- Resolve effective Admin status from the configured master email or the persisted `IsAdmin` flag, using normalized case-insensitive email comparison and a verified email claim.
- Link external identities using stable `(provider, subject)` values. Never link accounts solely because their email strings match.
- New internal UUID identifiers use UUIDv7 where appropriate (`Guid.CreateVersion7()`, PostgreSQL `uuid`). Do not migrate existing identifiers solely to change UUID version; do not replace existing provider slugs/external IDs or monotonic fencing counters with UUIDs.

### Gateway API key ownership

Every Gateway API key belongs to one user. Existing keys are assigned to the master in a migration while preserving their IDs, hashes, prefixes, status and timestamps. A validated Gateway API key establishes the inference caller's user context; it does not confer Admin privileges or authenticate the Admin browser session.

### Provider governance and credentials

- Provider registration and homologation are Admin-only.
- Ordinary users can add credentials only for existing homologated providers.
- Provider credentials are owned by users. Permit one active credential per `(UserId, ProviderId)`; replacing it rotates the secret for that same owner/provider pair.
- Inventory existing persisted global credentials and verify provenance before migrating them to the master user. Do not assume the database contains only expected rows.
- Homologation state is separate from operational enablement and AUTO candidacy. The target review states are `NotReviewed`, `Approved`, and `Rejected`; seeded providers begin `NotReviewed`. Approval does not automatically enable a provider.
- Credential registration grants that user model visibility immediately, without a prior validation gate. Credential readiness, provider health, quota and execution success remain separate states.

### User-scoped inference pipeline

The authenticated user context must flow end-to-end:

`Gateway API key validation → model catalog filtering → candidate generation → credential resolution → routing → execution → audit/usage records`.

The same user-scoped availability policy must be used by `/v1/models`, Playground and AUTO. A model is visible to an ordinary user only when it is offered by a homologated and enabled provider for which that user has registered their own provider credential. Operational readiness is evaluated separately. Never resolve or expose another user's credentials or model access.

Provider-wide infrastructure health must remain distinct from account-specific authentication failures, rate limits and quotas. Scope quota observations to the provider account/credential where appropriate; they are not user quotas. Per-user usage may be retained for audit and diagnostics, but it must not become a quota or access block.

### User-facing applications

- `/playground` is available to ordinary users and Admins and uses the same public Gateway inference pipeline, model policy and user-owned API-key context. It must not call upstream providers or internal AUTO services directly. Admin status does not imply paid usage or special inference entitlements.
- `/developer` is the user-facing portal for managing owned AI-Gateway API keys and client setup guides. Show a newly created key's full secret once and store only a secure hash.
- `/admin` remains the administrative application. Admin status is derived from the configured master identity or the simple `IsAdmin` flag; do not introduce complex RBAC without a separate decision.

These are approved target decisions. Implementations, migrations, tests and public documentation of completed behavior must follow only after the corresponding work is actually delivered and validated.


## User-scoped provider availability and Dashboard — approved target

The public reference catalog and each user's operational configuration are separate domains.

- The published `models.dev` snapshot remains a global, read-only source for the public provider/model inventory. It does not imply that a provider is configured, enabled, authenticated or executable for any user.
- Provider definitions and homologation remain global Admin-managed metadata. A user's operational enablement is stored separately for the pair `(UserId, ProviderId)`; do not use the global `Provider.Enabled` property as a user's preference.
- Upstream provider credentials are owned by the same user and stored encrypted. A credential for one user must never be used to execute another user's request.
- An operational provider is eligible only when it is homologated, enabled by the requesting user, and has that user's active configured credential. Model visibility and execution use this exact rule.
- The Playground (Admin browser session) and external OpenAI-compatible clients (Gateway API key) must invoke the same user-scoped eligibility and routing pipeline. There must not be a privileged Playground-only route or a second eligibility implementation.
- A Gateway API key resolves to its owner. That owner context must flow through `/v1/models`, Chat Completions, Responses, candidate generation, credential resolution, routing and usage/audit records. Supplying a hidden model ID directly must not bypass the eligible-model filter.
- Admin privilege is orthogonal to inference access. Admin users receive no automatic access to another user's credentials or models.

### Dashboard contract

The home Dashboard is user-scoped except for the public catalog totals:

1. **Public providers available** — provider count in the active published `models.dev` snapshot.
2. **Public models available** — unique model identities in that same snapshot, including independent models.
3. **User operational providers** — providers enabled by the current user and with that user's credential configured.
4. **User operational models** — discovered models offered by those operational providers.
5. **Providers with invalid API keys** — only this user's credentials whose status is explicitly Invalid after a definitive upstream authentication rejection.

Every indicator opens a detail popup whose records and total use the same query and snapshot as its displayed count. Catalog details remain global; operational and invalid-credential details are always filtered by the signed-in user. Missing, Unknown or unverified credentials are not counted as Invalid. Saving a key resets its validation state to Unknown; a successful save is not a real upstream validation.

No billing, per-user quotas, or commercial entitlements are introduced by these counters. Real provider-key validation remains a separate validation phase; CI and a configured key do not establish validity.
