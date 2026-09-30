# Nous Portal — Provider Research

**Date:** 2026-09-30  
**Status:** Registered in seed catalog; runtime validation pending.

## Operational evidence

- Official Portal: https://portal.nousresearch.com/
- Official Hermes integration: https://github.com/NousResearch/hermes-agent/blob/main/website/docs/integrations/nous-portal.md
- Official inference base URL: `https://inference-api.nousresearch.com/v1`
- Hermes config uses `provider: nous` and the OpenAI-compatible inference base URL.
- Hermes authenticates Nous Portal through OAuth and obtains short-lived runtime credentials/JWTs; the Gateway does not yet implement this OAuth/token-refresh flow.
- The Portal exposes a dynamic model catalog. The Free plan is described as models-only; individual model availability and routing can change.
- Hermes documents that Portal requests may route models through different backends. The Gateway must therefore treat Nous Portal as a hosted gateway, not as the vendor of every catalog model.

## Economic policy

Do not hard-code the current list of free models into the Gateway seed.

The correct model is:

```
Nous Portal
  -> discovered model
      -> discovered/runtime offer
          -> current pricing / allowance / availability
```

A model being shown at $0 in the Portal catalog is an offer/catalog fact, not a permanent provider-wide free quota. Runtime discovery and offer reconciliation must remain authoritative.

## Current seed decision

The provider is registered as:

- `id: nous-portal`
- hosted gateway
- OpenAI-compatible
- `https://inference-api.nousresearch.com/v1`
- dynamic `/models` discovery
- Chat Completions + Responses paths configured
- disabled from AUTO
- no paid fallback
- credential placeholder: `NOUS_PORTAL_ACCESS_TOKEN`

The credential placeholder is intentionally not a claim that the current Gateway can perform Nous OAuth. It is only a boundary for a runtime access token once OAuth support exists.

## Validation plan

1. Implement/choose a credential abstraction capable of OAuth refresh-token storage and short-lived JWT acquisition.
2. Authenticate against Nous Portal using the documented OAuth flow.
3. Call `GET /v1/models` with the runtime bearer credential.
4. Verify the response shape and model identifiers.
5. Determine whether the catalog exposes enough pricing/allowance metadata for offer discovery.
6. If pricing is not exposed, add a Nous-specific offer discovery adapter rather than guessing economics from model names.
7. Execute Chat Completions with one discovered model.
8. Execute Responses only for models that advertise/support it.
9. Observe rate-limit/usage/health signals.
10. Keep AUTO disabled until the above succeeds.

## Design constraint

The user-reported list of nine free models is research evidence only. Individual model names such as Solar Pro 4, Laguna S 2.1, and LongCat 2.5 Preview must not be hard-coded as permanently free models.

