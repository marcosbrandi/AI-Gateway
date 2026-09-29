# Command Code Provider Research — 2026-09-29

## Status

Seeded as a disabled hosted-gateway provider. OpenAI Responses execution is now implemented as a first-class gateway execution protocol. Runtime discovery and live execution verification are still pending.

## Official API contract

Source: https://commandcode.ai/docs/provider

- Base URL: `https://api.commandcode.ai/provider/v1`
- Model discovery: `GET /models`
- OpenAI Chat Completions: `POST /chat/completions`
- OpenAI Responses: `POST /responses`
- Anthropic Messages: `POST /messages`
- Authentication: Bearer API key
- Model discovery is dynamic; the live model catalog exposes `supported_endpoints` per model.
- OpenAI and open models are available through Chat Completions and most also support Responses.
- Claude models are served through Messages, not Chat Completions or Responses.
- Streaming is supported.
- Provider API access is plan/credit based. It is not treated as a recurring free quota.

## Economics

The official provider page currently advertises several promotional/free model offers, including:

- `stealth/space-bunny-alpha`
- `stealth/pixel-canary`
- `laguna-s-2.1-free`
- `ling-3.0-flash-sante:free`

These are model/offer-level promotions and may be capacity- or time-limited. They must not be interpreted as a provider-wide free quota.

## AI Gateway implications

The provider is intentionally disabled from AUTO for now.

Before enabling it:

1. Configure a valid `COMMAND_CODE_API_KEY`.
2. Run dynamic model discovery against `/provider/v1/models`.
3. Preserve each model's `supported_endpoints` metadata.
4. Add provider/model economics classification for verified promotional-free offers.
5. Add runtime execution tests. — completed for the generic Responses executor and routing protocol.
6. Add OpenAI Responses execution support to AI Gateway so Responses-capable models can be routed without converting the request to Chat Completions. — completed.
7. Verify health, retry and quota behavior against a live provider.

## Important architectural note

The AI Gateway now carries an explicit execution protocol on provider execution requests. `OpenAiResponses` selects the provider's configured `responsesPath`, while routing eligibility rejects candidates whose provider does not expose a Responses endpoint. The request body is forwarded in its Responses shape; the gateway only rewrites the `model` field to the selected actual model.

The remaining limitation is model-level endpoint compatibility: Command Code exposes `supported_endpoints` per model. The current generic discovery contract does not yet persist that field, so Command Code remains disabled until its provider-specific discovery adapter can preserve and enforce model-level endpoint support.

## Source policy

Official Command Code documentation is the authority for endpoint and access behavior. Social posts may be used to discover changes, but provider seed data should only change after official verification.
