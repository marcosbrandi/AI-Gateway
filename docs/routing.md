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
