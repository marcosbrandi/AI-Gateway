# Provider and Model Discovery

## Provider model

Providers are configuration-driven.

A standard OpenAI-compatible provider should be registerable without code deployment.

Provider configuration includes:
- Name
- Base URL
- Protocol
- Authentication type
- Provider credential reference
- Models endpoint
- Chat endpoint
- Responses endpoint
- Discovery enabled
- Provider enabled

Protocol-specific adapters are reserved for providers that do not implement a supported common protocol.

## Discovery flow

```text
Provider configuration
        |
        v
Provider discovery endpoint
        |
        v
Discovered model catalog
        |
        v
Capability / pricing / policy classification
        |
        v
Health / quota state
        |
        v
Routing candidates
```

## Model-level discovery metadata

For OpenAI-compatible `/models` responses, the Gateway treats model-level capability metadata as authoritative when present. Supported capability signals include `reasoning`, `coding`, `vision`, `tools`/`tool_calling`, `streaming`, JSON/structured output, and embeddings. Vision is also derived from `architecture.input_modalities` when it contains `image`.

If no model-level metadata is exposed, the provider classifier remains the fallback. Published pricing fields are deliberately not converted into `Paid` economics during discovery; pricing and allowance remain separate provider/account routing signals.

This distinction keeps the catalog faithful to the upstream model metadata without confusing a model's published price with the access economics of a particular provider account.

## Core rule

> **Known providers are bootstrap data; models are discovered dynamically.**

A provider may disappear, add models, or retire models without requiring a deployment.

## Interfaces

The application is expected to expose abstractions equivalent to:

```csharp
public interface IProviderDiscovery;
public interface IProviderClient;
public interface IModelCatalog;
public interface IModelRouter;
public interface IFallbackPolicy;
public interface IHealthTracker;
public interface IQuotaTracker;
public interface ISecretStore;
```

Exact contracts will be defined during implementation.

## Runtime persistence

Provider discovery produces the current upstream model set. The Gateway reconciles that set against PostgreSQL rather than treating discovery as a transient response.

- New models are inserted as available.
- Existing models returned by discovery are refreshed and remain available.
- Existing models no longer returned by the provider are marked unavailable instead of being silently deleted.
- The persisted catalog becomes the read model consumed by the Admin UI and, later, the routing engine.

This preserves model lifecycle information while keeping the upstream `/models` endpoint authoritative for current discovery.

## Provider, vendor and model identity

The Gateway distinguishes three concepts:

```text
Provider
  = upstream API endpoint + credentials + protocol + operational state

Vendor
  = underlying model owner/family namespace

Model
  = canonical model identity independent of the provider offer
```

A persisted discovered record is therefore a **Model × Provider offer**. Its `ModelId` is the upstream/provider model identifier, while `VendorId` and `CanonicalModelId` describe the underlying model identity.

Examples:

```text
Google AI Studio
  provider: google-ai-studio
  vendor:   google
  model:    gemini-3.1-pro

Runware
  provider: runware
  vendor:   google
  model:    gemini@3.1-pro
  upstream model id: google:gemini@3.1-pro
```

This allows the same underlying model to appear through multiple provider offers without treating the offers as the same operational route.

## Runware

Runware is classified as a **HostedGateway** upstream.

The OpenAI-compatible inference surface is documented at:

`https://api.runware.ai/v1/chat/completions`

Runware uses AIR model identifiers such as `google:gemini@3.1-pro` and supports OpenAI-compatible streaming.

The current Runware documentation does **not** establish `GET /v1/models` as its model discovery mechanism. Its native Model Search API uses `taskType: modelSearch`.

Therefore Runware is seeded with discovery disabled until a dedicated discovery adapter is implemented and verified. This is intentional: **a provider being OpenAI-compatible for inference does not imply that its discovery protocol is OpenAI-compatible.**


## Provider governance and user credential ownership — approved target

The current provider registry and credential store are globally scoped. The following is the approved multi-user target and is **not yet implemented**.

- Provider registration, metadata changes and homologation are Admin-only.
- Homologation is a review decision separate from `Enabled`, `DiscoveryEnabled` and `AutoCandidate`. Use the target states `NotReviewed`, `Approved` and `Rejected`; seeded providers begin `NotReviewed`. Approval alone must not enable runtime use.
- Ordinary users may register their own upstream API credential only for an existing homologated provider. They cannot create providers, alter provider metadata or approve a provider.
- Store one active credential per `(UserId, ProviderId)`. Replacing a credential rotates the secret for that owner/provider pair.
- Existing global credential rows are to be assigned to the master user only after inventorying persisted rows and checking provenance.
- A user's provider credential grants that user immediate visibility of the provider's discovered models. Do not require a successful credential validation before making the models visible; instead expose readiness/validation as a separate operational state.
- The provider/model catalog exposed to a user must be filtered using that user's own credentials. Provider discovery metadata may be shared, but credentials, account readiness and account-specific quota state must not cross user boundaries.

Provider seed data is a global operational registry, not a declaration that every provider is homologated or available to every user. Models.dev and other external metadata catalogs are research/metadata inputs, not operational provider credentials or proof of provider approval.
