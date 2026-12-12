# Routing

## Stable client contract

Clients select a Gateway model such as:

```text
auto
auto/free
auto/free-coding
auto/free-reasoning
auto/free-fast
```

The logical alias is resolved internally.

## Routing pipeline

```text
Request
  -> resolve model / alias
  -> discover candidate state
  -> capability filter
  -> economic / free policy
  -> privacy / commercial policy
  -> health filter
  -> quota / headroom
  -> priority / latency
  -> selected candidate
  -> execute
  -> retryable pre-output failure?
       -> next candidate
  -> response
```

## Route decision

The routing layer should expose enough information for diagnostics:

```csharp
public sealed record RouteDecision(
    string RequestedModel,
    string Provider,
    string ActualModel,
    string? RoutingProfile,
    bool FallbackUsed);
```

For `auto`, the requested model remains `auto`; the selected provider and actual model are operational details.

## Fallback

Candidate changes may be triggered by:
- provider outage
- HTTP 429
- timeout
- connection failure
- retryable 5xx
- exhausted quota
- model retirement
- capability mismatch

Fallback should normally happen before output begins.

## Ownership of routing

The Gateway is the routing authority.

An external gateway can be configured as an upstream provider, but the Gateway should not send `auto` to another router and thereby create two competing routing decisions.

## Free-first

Free-first is a policy, not a hard-coded provider list.

A candidate must satisfy the applicable quota, privacy, commercial-use, capability and health policies before it is eligible for `auto`.

## Provider health and retirement

Health is runtime state owned by the Gateway and evaluated independently from provider configuration, model discovery, quota and policy.

Provider health progresses through:

Healthy → Degraded → Unhealthy → Retired → recovery probe → Healthy

Retryable health failures include HTTP 408, 429 and 5xx responses, plus connection/request timeout exceptions. Ordinary 4xx responses such as 400, 401, 403 and 404 are not treated as provider health failures.

The initial policy is:

- retirement threshold: 3 consecutive retryable failures
- retirement cooldown: 15 minutes
- recovery probe timeout: 5 seconds
- successful probes required: 1
- automatic retirement recovery: enabled

A retired provider is excluded from normal routing until the cooldown permits a recovery probe. Health state is persisted in PostgreSQL so provider eligibility survives process restarts.

Health does not replace quota. A 429 can contribute to health degradation while the quota subsystem separately records the observed rate-limit state. The future routing eligibility stage must evaluate both independently.


## Routing eligibility foundation

The Gateway now has an explicit eligibility stage between model discovery/runtime state and the future AUTO router.

Candidate evaluation currently considers, independently:

1. provider enabled state;
2. credential readiness;
3. provider health eligibility;
4. model discovery availability;
5. required capabilities;
6. free-only policy;
7. observed quota exhaustion.

The evaluation statuses are:

```text
Eligible
MissingCredential
QuotaExhausted
Unhealthy
Retired
CapabilityMismatch
PolicyBlocked
ProviderDisabled
```

The eligibility service does not select a winner. It produces the authoritative candidate state that the future AUTO router can rank and execute.

Diagnostic endpoint:

```text
GET /internal/routing/eligibility
```

Optional query parameters:

- `requiredCapabilities`
- `freeOnly=true|false`

This endpoint is internal diagnostic infrastructure and is not yet the public OpenAI-compatible Gateway API.

## AUTO Router foundation

The first AUTO selection implementation is now present as an application service.

The router:

1. evaluates runtime eligibility;
2. keeps only providers marked `autoCandidate=true`;
3. prefers discovered models classified as `Free`;
4. within the selected economic pool, prefers recurring allowances over one-time, trial and promotional allowances;
5. uses stable provider/model identifiers as deterministic tie-breakers;
6. permits paid fallback only when the provider explicitly has `allowPaidFallback=true`.

The router produces a `RouteDecision` containing the requested logical model, selected provider, actual model and routing profile.

This is intentionally only the **selection** stage. Provider execution, streaming-aware fallback and latency/performance scoring remain separate integration boundaries.

A provider can therefore be enabled for explicit use without becoming an AUTO candidate. Conversely, `autoCandidate=true` is only a policy declaration; runtime eligibility, credentials, health, model discovery and quota still have to pass before selection.

## Provider execution foundation

Provider execution is now separated from route selection through `IProviderExecutor`.

Execution responsibilities:

- resolve the selected provider from the registry;
- resolve its credential from the configured credential store;
- compose the provider endpoint without losing a `/v1` or other base-path prefix;
- send OpenAI-compatible chat-completions requests with `ResponseHeadersRead`;
- preserve the provider response stream instead of buffering it;
- record successful responses and retryable HTTP failures in provider health.

The current internal execution endpoint is:

`POST /internal/routing/execute`

It accepts an OpenAI-compatible JSON body with an `auto...` model, resolves the route, replaces the logical model with the selected provider model, and proxies the response.

This endpoint is deliberately internal. Authentication, public API compatibility, explicit-model routing, retry/fallback orchestration, quota observation and production request limits remain separate work items.


## Multi-user routing context — approved target, not yet implemented

The current routing foundation resolves provider credentials from a global store. The approved target requires the authenticated Gateway API key owner to be part of every routing decision and execution context.

The user context must flow through:

`API key validation → user-scoped model visibility → candidate generation → credential resolution → eligibility/ranking → execution → audit/usage`.

A candidate for an ordinary user may use only a homologated and enabled provider for which that user owns a provider credential. Do not fall back to the master administrator's credential or another user's credential. Credential registration grants model visibility immediately, while credential readiness and successful execution remain separate eligibility/diagnostic states.

Use the same user-scoped availability policy for `/v1/models`, Playground and AUTO. Admin privileges do not bypass model availability, grant paid entitlements or change the owner of an inference request authenticated by a Gateway API key.

Provider infrastructure health is distinct from account-specific authentication, rate-limit and quota state. Shared provider health can inform candidate evaluation, but account-specific quota observations must be scoped to the relevant provider account/credential. User usage records are for audit/diagnostics, not per-user quota enforcement.
