# Quota and Policy

## Principle

> **Free is not a boolean.**

Free capacity is dynamic, provider-specific and policy-dependent.

The Gateway must distinguish economic classification from operational policy.

## Quota dimensions

```csharp
public enum QuotaUnit
{
    Requests,
    Tokens,
    ComputeUnits,
    Credits,
    ContextLimit,
    Custom
}
```

## Quota state

A quota observation should capture:
- Provider
- Model
- Scope
- Unit
- Limit
- Remaining
- Used
- ResetAt
- Window
- ObservedAt
- Confidence
- Source

## Policy dimensions

Candidate eligibility may depend on:
- allowance type
- requests/minute
- tokens/minute
- daily/monthly limits
- context limits
- quota scope
- reset time
- region
- commercial-use restrictions
- production restrictions
- data retention/training policy
- promotional expiration
- model lifecycle

## AUTO policy direction

```text
AUTO
  1. Free hosted candidates satisfying policy
  2. Free / owned local candidates
  3. Explicitly permitted paid candidates
  4. Controlled failure
```

The exact ordering is configurable.

A free-only policy must never silently become a paid request.

## Operational rule

Provider limits must not be hard-coded as permanent truth. The Gateway should prefer provider documentation, discovery metadata and observed response headers where available.

## Runtime quota observations

Quota is modeled as an observation rather than a permanent provider property.

```text
Provider / Model
       ↓
Quota source
       ↓
QuotaObservation
       ↓
PostgreSQL
       ↓
Latest operational state
       ↓
Routing eligibility
```

Each observation records its source, timestamp and confidence. This allows the Gateway to distinguish documented limits from observed response-header data and other runtime signals.

The foundation exposes:

- `IQuotaTracker.GetAsync(...)`
- `IQuotaTracker.RecordAsync(...)`

The persisted table is `quota_observations`.

The tracker intentionally stores observations instead of overwriting a single quota record. This preserves the basis for later reconciliation, expiration and confidence handling.
