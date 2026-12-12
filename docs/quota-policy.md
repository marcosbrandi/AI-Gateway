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

A quota observation captures:
- UserId (owner of the upstream credential)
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

Quota is runtime state. Provider documentation and seed data may describe expected limits, but observed state is not hard-coded as permanent truth.

## Runtime observation

The gateway preserves observations in PostgreSQL rather than overwriting a single quota row:

```text
User / Provider / Model
       ↓
Upstream response
       ↓
Quota header parser
       ↓
QuotaObservation
       ↓
PostgreSQL history
       ↓
Latest operational state
       ↓
Routing eligibility
```

The current implementation observes common HTTP rate-limit conventions:
- `x-ratelimit-limit-requests`
- `x-ratelimit-remaining-requests`
- `x-ratelimit-used-requests`
- `x-ratelimit-reset-requests`
- corresponding `*-tokens` headers
- `RateLimit-Limit`, `RateLimit-Remaining`, `RateLimit-Reset`
- `Retry-After` on HTTP 429 responses

The parser accepts reset values expressed as delta seconds, Unix timestamps, duration strings such as `30s` / `1m`, and HTTP date values. Malformed values are ignored rather than promoted to routing state.

A 429 with only `Retry-After` is recorded as a request quota observation with zero remaining capacity until the retry time. HTTP 429 is the standard status for rate limiting and `Retry-After` can indicate the required delay. citeturn3search0turn3search5

Header values are treated as observations, not guarantees of future availability. Rate-limit headers can describe a current window and can change between requests. citeturn2search0

## Confidence

```csharp
public enum QuotaConfidence
{
    Unknown,
    Documented,
    Discovered,
    Observed,
    Inferred
}
```

Runtime response headers are recorded with `Observed` confidence.

## Application contracts

The foundation exposes:
- `IQuotaTracker.GetAsync(...)`
- `IQuotaTracker.RecordAsync(...)`
- `IQuotaResponseObserver.ObserveAsync(...)`

`IQuotaTracker.GetAsync` returns the newest observation for each `Scope × Unit` while retaining the complete observation history in PostgreSQL.

## Internal diagnostics

`GET /internal/quota?providerId={providerId}&modelId={modelId}`

The endpoint returns the latest operational quota state for the authenticated Admin user's upstream account and selected provider/model.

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


## Account scope and multi-user policy — implemented

Quota observations must be scoped to the upstream account or credential that produced them when the provider exposes account-specific limits. A provider-wide infrastructure outage/health signal is separate from account-specific authentication failures, rate limits and quota exhaustion.

In the approved multi-user architecture, the Gateway does not impose per-user quotas, subscriptions, billing entitlements or usage-based blocking. Per-user usage records may be retained for audit and diagnostics only. A user's quota state must be derived from that user's own upstream credential/account; never use another user's quota observation or credential as a substitute.

Quota observations now carry the authenticated user ID that supplied the upstream credential. Routing eligibility and internal quota diagnostics query only that user's observations. UserId remains nullable solely for historical rows where no existing administrator account was available during migration; unowned historical observations are retained but never used for any user's routing decision.

The additive migration assigns legacy observations to the oldest existing Admin account when one exists, matching the ownership assigned to legacy global provider credentials. It does not invent an owner when no Admin exists. New observations require a non-empty user ID.

This is upstream-account quota scoping, not a Gateway-imposed per-user quota or billing system. Provider-wide infrastructure health remains a separate shared signal. HTTP 429 updates account-specific quota state and remains retryable for the current request; it must not mark shared provider health as failed.
