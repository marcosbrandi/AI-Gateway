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
8. In development the master key is supplied through `AI_GATEWAY_CREDENTIAL_MASTER_KEY`; production may supply the same setting through `CredentialEncryption:MasterKey` in the deployment configuration. The master key must not be committed with a real value.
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
