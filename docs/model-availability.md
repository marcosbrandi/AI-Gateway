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
