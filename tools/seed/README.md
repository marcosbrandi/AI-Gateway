# Provider Seed

`providers.json` is the bootstrap provider catalog (`catalogVersion` 2026-09-30,
`schemaVersion` 1). The API loads it at startup through `JsonProviderSeedLoader` and
synchronizes it into the PostgreSQL provider registry.

## Rules

- It contains provider configuration metadata, never API keys.
- It is **not** the runtime model catalog.
- It does not manually register models.
- Runtime discovery is authoritative for models, capabilities, pricing, quota, health and routing eligibility.
- Providers are disabled by default in the seed (`initialPolicy.enabled = false`) and become operational only after configuration and credential setup.
- A provider may be a direct model host or an upstream gateway such as OpenRouter or Infron.
- The AI Gateway remains the routing authority. Do not delegate the Gateway `auto` decision to an upstream `auto` alias.
- Research-derived free classifications are hints only and must be revalidated at runtime.

## File shape

The file is validated by `providers.schema.json`. Each entry carries:

| Field | Notes |
|---|---|
| `id` | Lowercase slug (`^[a-z0-9][a-z0-9-]*$`) — the same rule the create-provider API enforces |
| `name`, `category`, `protocol` | Identity and wire protocol (categories: `hosted`, `hosted-gateway`, `community-broker`, `hosted-agent`) |
| `baseUrl`, `modelsPath`, `chatCompletionsPath`, `responsesPath` | Endpoint layout |
| `auth` | Credential type, whether a credential is required, and the credential name |
| `discovery` | Whether discovery is enabled, dynamic-model flag, and discovery mode |
| `initialPolicy` | `enabled`, `autoCandidate`, `economicClass`, `allowPaidFallback` |
| `capabilities` | Advertised capabilities (for example `chat`, `streaming`, `vision`, `reasoning`, `tools`) |
| `source`, `notes` | Provenance and free-form notes |

The seed and the `POST /internal/providers` API share one vocabulary: both map through
`ProviderDefinition`/`ProviderDefinitionMapper`, so a provider added at runtime uses the
same shape as one loaded from this file.

## Providers (36)

### hosted (10)

- MiniMax (`minimax`)
- Google AI Studio (`google-ai-studio`)
- Groq (`groq`)
- NVIDIA NIM (`nvidia-nim`)
- Cerebras (`cerebras`)
- Mistral (`mistral`)
- Cloudflare Workers AI (`cloudflare-workers-ai`)
- Cohere (`cohere`)
- Pollinations (`pollinations`)
- Ollama Cloud (`ollama-cloud`)

### hosted-gateway (24)

- OpenRouter (`openrouter`)
- Infron (`infron`)
- Clean APIs (`cleanapis`)
- APMIX (`apmix`)
- Runware (`runware`)
- Experiential Labs (`experiential-labs`)
- CodeCraft API (`codecraft`)
- Token Harbor (`token-harbor`)
- Kira AI (`kira-ai`)
- OrcaRouter (`orcarouter`)
- APInex (`apninex`)
- Cheaper Inference (`cheaper-inference`)
- TokenForge (`tokenforge`)
- Phoenix Grove API (`phoenix-grove`)
- Runtime / Bad Theory Labs (`runtime`)
- Yingsuan (`yingsuan`)
- Vercel AI Gateway (`vercel-ai-gateway`)
- AgentRouter (`agentrouter`)
- RunAnywhere Wally (`runanywhere-wally`)
- OpenCode Zen (`opencode-zen`)
- Nous Portal (`nous-portal`)
- Command Code (`command-code`)
- Antseed (`antseed`)
- Top Tools AI (`top-tools-ai`)

### community-broker (1)

- Gonka API (`gonka-api`)

### hosted-agent (1)

- AutoClaw (`autoclaw`)

Provider-specific endpoints and compatibility details are documented per entry in
`providers.json` with their source URL.

## Adding a provider

For a standard OpenAI-compatible provider, add configuration without introducing
provider-specific application code:

1. Register provider metadata (add an entry here, or call `POST /internal/providers`).
2. Configure the provider credential through the Admin UI.
3. Configure any required provider-specific settings.
4. Run connection/discovery.
5. Let the runtime catalog classify discovered models.
6. Only then can an offer become eligible for AUTO.
