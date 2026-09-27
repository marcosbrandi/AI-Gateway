# Model Availability

## Purpose

The Model Availability Catalog is the operational view of what the Gateway can actually use.

The primary display unit is:

> **Model × Provider offer**

Example:

```text
Llama 3.3 70B
  ├── Groq       -> FREE
  ├── OpenRouter -> FREE
  └── Provider X -> PAID
```

## Authoritative pipeline

```text
Provider Discovery
      |
Discovered Models
      |
Capabilities / Pricing
      |
Quota / Rate Limits
      |
Privacy / Commercial Policy
      |
API Key Readiness
      |
Health / Retirement
      |
Routing Eligibility
      |
Model Availability Catalog
      |
AUTO
```

## Important distinction

> **Model discovered != model usable.**

A discovered model may be unavailable because:
- the provider key is missing;
- the provider is unhealthy;
- quota is exhausted;
- the model is retired;
- capability requirements are not met;
- policy restrictions apply.

## Main catalog fields

- Model
- Provider
- Capabilities
- Pricing classification
- API-key status
- Health
- Quota / rate-limit state
- Retirement state
- AUTO eligibility
- Restrictions / policy

## AUTO relationship

The catalog and router use the same candidate eligibility state.

The catalog explains why an offer is usable or unusable; the router consumes that state.

## Persistent catalog lifecycle

The discovery result is persisted in PostgreSQL in the `discovered_models` table.

The synchronization flow is:

```text
Provider registry
      |
      v
Enabled providers
      |
      v
OpenAI-compatible /models discovery
      |
      v
Reconciliation
  |           |
  |           +--> models no longer returned -> Unavailable
  |
  +--------------> new/current models -> Available
      |
      v
PostgreSQL Model Catalog
      |
      v
IModelCatalog
      |
      v
AUTO / Admin UI
```

The catalog is therefore not rebuilt by querying every provider on each read. Discovery is an explicit synchronization operation, while catalog reads use the persisted state.

For the foundation implementation, an internal endpoint triggers synchronization:

`POST /internal/models/synchronize`

The synchronization result reports providers processed, models discovered, models added, models reactivated, and models marked unavailable.

## Classification stage

Discovery and classification are separate concerns.

```text
Provider /models
      ↓
Discovered model
      ↓
Model classifier
      ↓
Capabilities
Pricing class
Allowance type
      ↓
PostgreSQL catalog
```

The initial foundation classifier consumes provider seed metadata as **classification hints**. These hints are not treated as proof of current availability, quota, or pricing.

Runtime policy will progressively replace or enrich these hints with provider/model-specific observations.

This distinction is intentional:

> **Seed metadata describes what we currently know; runtime state determines what is currently usable.**


## Model-specific discovery metadata

OpenAI-compatible `/models` discovery may expose model-specific capability metadata.

The Gateway parses the model record independently from provider-level classification hints:

```text
/models
  |
  +--> capabilities
  |      reasoning / coding / vision / tools / streaming / JSON / embeddings
  |
  +--> architecture.input_modalities
         image -> Vision
```

When explicit model metadata is present, it is authoritative for that model's capabilities, including an explicit chat-only capability set.

When the upstream does not expose model metadata, the provider's classifier remains the fallback.

Published price fields do **not** by themselves classify a model as paid. Economics remain a separate routing concern because a published model price does not establish the access allowance available through a specific provider account.

Therefore:

> **Model capability metadata and provider access economics are separate signals.**

This prevents a model catalog response from turning a published price into a false `Paid` routing classification.

## Provider identity versus model identity

The catalog must not collapse a provider offer into the model itself.

```text
Canonical model
      |
      +-- Provider offer A
      |     provider = Google AI Studio
      |     upstream model id = gemini-3.1-pro
      |
      +-- Provider offer B
            provider = Runware
            upstream model id = google:gemini@3.1-pro
```

The routing engine will evaluate each offer independently for credentials, capability fit, pricing policy, quota, health and retirement.

Runware is currently represented as a paid/promotional-credit upstream and is **not** an automatic free candidate. Its promotional onboarding credit must not be classified as recurring free capacity.

## Discovery protocol rule

The provider protocol (`OpenAiCompatible`) describes the inference contract. Discovery has its own mode because an OpenAI-compatible inference API may expose a non-OpenAI catalog/discovery API.

Current modes include:

- `OpenAiModelsEndpoint`
- `RunwareModelSearch`

This prevents the Gateway from silently assuming `GET /models` where the upstream does not document it.
