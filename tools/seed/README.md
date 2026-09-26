# Provider Seed

`providers.json` is the bootstrap provider catalog.

## Rules

- It contains provider configuration metadata, never API keys.
- It is **not** the runtime model catalog.
- It does not manually register models.
- Runtime discovery is authoritative for models, capabilities, pricing, quota, health and routing eligibility.
- Providers are disabled by default in the seed and become operational only after configuration and credential setup.
- A provider may be a direct model host or an upstream gateway such as OpenRouter or Infron.
- The AI Gateway remains the routing authority. Do not delegate the Gateway `auto` decision to an upstream `auto` alias.
- Research-derived free classifications are hints only and must be revalidated at runtime.

## Initial providers

- Google AI Studio
- Groq
- NVIDIA NIM
- Cerebras
- Mistral
- OpenRouter
- Cloudflare Workers AI
- Cohere
- Infron
- Clean APIs
- APMIX

Provider-specific endpoints and compatibility details are documented in `providers.json` with their source URL.

## Adding a provider

For a standard OpenAI-compatible provider, add configuration without introducing provider-specific application code.

1. Register provider metadata.
2. Configure the provider credential through Admin.
3. Configure required provider-specific settings.
4. Run connection/discovery.
5. Let the runtime catalog classify discovered models.
6. Only then can an offer become eligible for AUTO.
