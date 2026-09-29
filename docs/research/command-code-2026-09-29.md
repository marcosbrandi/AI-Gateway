# Command Code Provider Research — 2026-09-29

## Status

Seeded as a disabled hosted-gateway provider. Runtime discovery and execution verification are pending.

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
5. Add runtime execution tests.
6. Add OpenAI Responses execution support to AI Gateway so Responses-capable models can be routed without converting the request to Chat Completions.
7. Verify health, retry and quota behavior.

## Important architectural note

The current AI Gateway executor uses the provider's Chat Completions path for execution. The new Command Code Responses API is therefore represented in seed data but is not yet used by the runtime.

Responses support should be implemented as a first-class execution protocol rather than provider-specific branching. The existing `responsesPath` field is the correct foundation for this.

## Source policy

Official Command Code documentation is the authority for endpoint and access behavior. Social posts may be used to discover changes, but provider seed data should only change after official verification.
