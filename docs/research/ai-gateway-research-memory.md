# AI Gateway Research — Conversation Memory

**Purpose:** Persistent reference for the ongoing investigation into a single AI gateway for VS Code, emphasizing free/cheap models, multi-provider aggregation, automatic routing/fallback, and preferably zero local infrastructure.

**Status:** Research in progress. No final gateway selected. No new gateway installed. Do not modify the VS Code extension code unless explicitly requested.

**Last consolidated:** 2026-09-26

## 1. Goal

The user wants **all useful free AI models in one place**, ideally behind **one stable API endpoint and one API key** consumed by the existing VS Code extension.

Desired characteristics:
- one endpoint and preferably one API key;
- OpenAI-compatible API;
- large, dynamically updated model catalog;
- free models first;
- cheap models as fallback;
- automatic routing and fallback;
- provider/model discovery rather than manual configuration;
- preferably fully hosted;
- if local infrastructure becomes necessary: Docker on Windows;
- no Linux;
- avoid JavaScript changes;
- no more VS Code extension source modifications unless explicitly requested.

The investigation started with local Docker gateways and shifted toward hosted gateways, especially OpenCode.

## 2. Existing VS Code / OpenCode Setup

Extension:
- `santiagoromanchillon.plus-providers-copilot-chat` v3.6.1
- previously inspected path: `C:\Users\marcos.torres\.vscode\extensions\santiagoromanchillon.plus-providers-copilot-chat-3.6.1\out\extension.js`

Existing local OpenCode:
- `http://127.0.0.1:30793`
- health previously verified: `healthy=True`, version `1.18.22`
- models previously exposed: `nemotron-3-ultra-free`, `muse-spark-1.3-contributor-free`, `muse-spark-1.2-contributor-free`, `nemotron-3.5-lightning-free`, `mimo-v2.5-free`, `big-pickle`, `ling-3.0-flash-fin-free`.

The extension was configured with `OpenCode Local`, URL `http://127.0.0.1`, port `30793`, blank username/password. End-to-end operation was verified through model discovery, SSE, session creation, prompt 200, streaming deltas and final response. A model test returned `Big Pickle (OpenCode Local)`.

**Important:** This local OpenCode setup remains untouched and is separate from the new gateway investigation.

## 3. Architecture Shift

Initial idea:
`VS Code → local Docker gateway → providers`

Preferred idea now:
`VS Code → hosted gateway → providers`

If possible, nothing should run locally:
- no Docker;
- no localhost gateway;
- no Windows service;
- no gateway maintenance;
- no extension source changes.

## 4. OpenCode

OpenCode is the main architecture currently being exhausted before selecting another gateway.

Important distinctions:
- **OpenCode application/Web:** coding agent/application.
- **OpenCode Console/Inference:** hosted inference/gateway layer.
- **OpenCode Zen:** curated hosted model gateway/catalog.
- **OpenCode BYOK:** hosted connections to external providers.

### OpenCode Inference
Documented catalog:
`https://opencode.ai/inference/v1/models`

It exposes hosted inference and supports OpenAI-style APIs plus other formats depending on model/provider. Free and paid inference are distinguished.

Critical unresolved question:
**Does hosted OpenCode automatically route/fail over between independent providers/free tiers, or mainly expose selected models/provider connections?**

Current evidence does not establish OpenCode as a full free-tier router comparable to Birouter/OmniRoute.

### OpenCode BYOK
A provider connection can produce a hosted URL such as:
`https://opencode.ai/inference/custom/<connection_id>`

The provider credential can remain on the OpenCode side, while the client uses the OpenCode/Console credential.

However, BYOK appears connection-oriented:
`Provider A → connection A → URL A`
`Provider B → connection B → URL B`

No official evidence has yet been established for automatic cross-connection failover such as:
`A → 429 → B → success`
or:
`free → free → cheap`.

Therefore BYOK is not yet considered equivalent to a free-first routing engine.

### OpenCode Zen
Relevant endpoint:
`https://opencode.ai/zen/v1`

OpenAI-compatible chat endpoint:
`https://opencode.ai/zen/v1/chat/completions`

Catalog:
`https://opencode.ai/zen/v1/models`

A current research snapshot returned approximately 82 models; this is dynamic.

Free models encountered included:
- `big-pickle`
- `jev-1.13-free`
- `deepseek-v4-flash-free`
- `muse-spark-1.3-contributor-free`
- `muse-spark-1.2-contributor-free`
- `mimo-v2.6-flash-free`
- `space-bunny-free`
- `mimo-v2.5-free`
- `ling-3.0-flash-fin-free`
- `nemotron-3-ultra-free`
- `nemotron-3.5-lightning-free`

Zen also contains paid GPT, Claude, Gemini, Grok, DeepSeek, GLM, MiniMax, Kimi and Qwen families.

**Important:** Zen is a curated OpenCode model pool, not proven to be a generic BYOK aggregator.

### OpenCode provider ecosystem
Documentation indicates 75+ providers and support for OpenRouter, Cloudflare AI Gateway, Ollama, LM Studio, vLLM and custom OpenAI-compatible providers/custom base URLs.

Key distinction:
**Provider aggregation is not automatically free-tier routing.**

## 5. Candidate Map

### Birouter
`https://github.com/IQ-Kat/birouter`

Self-hosted OpenAI-compatible router with one endpoint, automatic fallback, smart routing, quota/cost awareness, multiple routing strategies, multi-account/OAuth, dashboard/analytics, local providers and free-tier providers.

Claims encountered: ~237 providers, 90+ free-tier, 11 free-forever, ~1.6B free tokens/month. These are dynamic claims.

Strong candidate if hosted OpenCode lacks routing. Related/evolved from OmniRoute, so there is substantial overlap.

### OmniRoute
Self-hosted OpenAI-compatible gateway/router; Docker/Windows; dashboard; retries/fallback; quota tracking; OAuth; combinations/routing strategies; free-tier pools; `auto` aliases such as `auto/best-free`.

Claims varied by version/source around 270–290+ providers and 90+ free providers. Default endpoint encountered: `http://localhost:20128/v1`.

Strong local fallback candidate, but not preferred while hosted solutions remain viable.

### FreeLLMAPI
Self-hosted free-first OpenAI-compatible router with failover, cooldown/rate-limit handling, custom OpenAI-compatible endpoints, local encrypted credentials and Docker/Compose.

Counts varied between project versions/sources; exact figures must be reverified before use. Endpoint previously encountered: `http://localhost:3001/v1`.

Simple free-first candidate.

### Bifrost
Self-hosted Docker multi-provider OpenAI-compatible gateway with Web UI, persistence, provider configuration, routing/fallback and wildcard models. Previously considered endpoint: `http://127.0.0.1:8080/v1`.

Generic gateway/execution layer; does not itself solve free model supply.

### OpenRouter
Already used by the user in VS Code. Hosted, OpenAI-compatible, large catalog, provider routing/fallback and `openrouter/free`.

Major hosted upstream/provider source; potentially complementary rather than the entire solution.

### Experiential Labs
Hosted gateway/catalog and self-hosting option. Snapshot encountered ~1,078 models, provider waterfall/fallback per model, OpenAI Chat Completions/Responses, streaming, public catalog API, free hosted plan and BYOK/custom models.

Important: 1,078 models does not mean 1,078 free models.

### CodeCraft API
OpenAI-compatible upstream. Snapshot around 31–33 models. Supports chat, streaming, tools, vision, reasoning, JSON, web search and embeddings. Free plan encountered plus paid tiers.

Treat as a possible upstream even if paid.

### Token Harbor
Hosted unified AI gateway, OpenAI-compatible, multiple providers, free routes and failover/orchestration. Candidate upstream/gateway.

### Kira AI
Hosted OpenAI-compatible provider/gateway with own and third-party models and free models. Snapshot around 61 models, dynamic.

### OrcaRouter
Hosted multi-provider OpenAI-compatible router with routing/fallback, adaptive routing, BYOK and `orcarouter/free`.

### APInex
Hosted multi-provider gateway. Snapshot around 12 models. OpenAI-compatible with some free and low-cost models. Small complementary upstream, not a large catalog solution.

### Cheaper Inference
Hosted low-cost marketplace/gateway. OpenAI/Anthropic-compatible, supply marketplace, price-aware routing, fallback and price controls. Primarily cheap rather than free.

### TokenForge
Hosted low-cost/credit gateway, Anthropic-compatible, multiple model families; snapshot around 26 verified text-chat routes. Paid/credit upstream.

### Phoenix Grove API
Hosted low-cost/paid OpenAI-compatible API with streaming, tools, JSON, image input and model discovery. Paid/cheap upstream.

### Pollinations
Free hosted API for text/image/audio/video. Text OpenAI-compatible endpoint encountered:
`https://text.pollinations.ai/openai`
Model discovery:
`https://text.pollinations.ai/models`
Free complementary source.

### FreeLLM.sh
Free model discovery/catalog. Snapshot around 131 models / 12 providers. Useful for research, not a complete execution gateway.

### Freebuff
Standalone free model service with daily free quota. Investigated Terms prohibit custom clients/scripts/wrappers/integrations/direct access to underlying endpoints. **Do not use it as an upstream or bypass its restrictions.**

### Magnitude
Local inference engine with Windows, NVIDIA/AMD/CPU, Apache 2.0/open source and offline operation. Local complement, not hosted aggregation.

### Verboo
Hosted intelligent coding router. OpenAI-compatible; dynamic routing; virtual router such as `jev-router`; chooses among a relatively small model set based on compatibility/suitability/cost. Not a large free-provider aggregator.

### Runtime / Bad Theory Labs
Recent social-media lead. Claims included ~344 models, free DeepSeek V4 Pro/V4 Flash and others, `btl-2` automatic routing among model families/providers, ~10M free tokens/month and one OpenAI-compatible endpoint/API key.

**Not yet fully verified against official Runtime documentation.** High-priority candidate because it may combine one endpoint + automatic routing + meaningful free capacity.

### Runtime / Bad Theory Labs — verified 2026-09-24
Official Runtime documentation now confirms the core gateway behavior: one OpenAI-compatible endpoint (`https://api.rntm.sh/v1`), one API key, model catalog, capability-aware routing, cost/health/latency-aware route selection, and automatic pre-output fallback when a selected route fails before output begins. Runtime-managed model pages also document multiple provider routes for some models.

Important correction to earlier social-media claims: the current official Runtime site does **not** establish a permanent free API tier or the previously claimed ~10M free tokens/month. The current quickstart says new workspaces receive $5 of free credit, while the official starter-credit offer states that activation requires connecting card billing, the starter balance applies to DeepSeek routes only, expires after 7 days, and has low request/output caps. Runtime's normal hosted model usage is pay-as-you-go; BYOK charges a 20% Runtime fee on provider cost.

**Research status:** Runtime is now verified as a strong hosted multi-provider router/fallback layer, but **not yet verified as a sustainable free-first upstream**. It remains relevant as a cheap/fallback router and possible final architecture if the free-capacity requirement can be satisfied by connected providers/BYOK.

### Qoder / Qwen3.8-Flash
User provided a promotion post. Official Qoder documentation investigated confirms a September 2026 promotion giving `Qwen3.8-Flash` access without Credits during the promotion.

Technical model characteristics confirmed:
- ~125B total parameters;
- ~6B active/token;
- 1M context;
- multimodal/image;
- tool/function calling;
- structured output;
- coding capability.

The free promotion is through Qoder products/services. **Public OpenAI-compatible upstream access for our gateway has not yet been confirmed.** Important because the promotion ends September 30, 2026.

## 6. Exclusions / Constraints

- Existing local OpenCode: keep untouched.
- Freebuff: do not integrate because of investigated Terms.
- Local Docker gateway: not preferred unless hosted options fail.
- No further VS Code extension source changes unless explicitly requested.

## 7. Core Decision Question

The project has narrowed to:

> Can a hosted gateway, preferably OpenCode or Runtime, provide one endpoint/key plus enough free/cheap capacity and automatic routing/fallback?

Two capabilities must be distinguished.

**Gateway/aggregation:**
`VS Code → one HTTPS endpoint → many models/providers`

**Free-first routing:**
`Request → free A → 429/quota → free B → free C → cheap fallback`

OpenCode appears capable of much of the first. The second is not yet proven across independent BYOK connections.

## 8. Preferred Architecture

If OpenCode alone is sufficient:

`VS Code → OpenCode hosted gateway/Zen/Inference → free + paid models`

No Docker, localhost gateway, Windows service or extension changes.

If routing is missing:

`VS Code → hosted/dedicated router → OpenRouter + CodeCraft + Experiential + Token Harbor + Kira + OrcaRouter + Pollinations + Runtime/BTL + other compatible providers`

Possible dedicated routing engines already identified:
1. Birouter
2. OmniRoute
3. FreeLLMAPI

Previous provisional ordering of these was **not a final decision**.

## 9. Evaluation Criteria

For every future candidate evaluate:
1. hosted/local;
2. one endpoint;
3. one API key;
4. OpenAI compatibility;
5. model discovery;
6. useful model count, not raw catalog size;
7. genuinely free models;
8. free quota/capacity;
9. cheap fallback;
10. automatic routing;
11. automatic fallback;
12. rate-limit/quota awareness;
13. multi-provider;
14. BYOK;
15. provider aggregation;
16. automatic catalog updates;
17. tools/function calling;
18. vision/multimodal;
19. coding suitability;
20. context window;
21. privacy/data-use terms;
22. proxy/aggregation Terms;
23. Windows support;
24. Docker support if needed;
25. API stability;
26. overlap/duplication with other candidates;
27. whether free capacity is actually usable by third-party clients.

**Important:** raw provider/model count is not enough. Usable free capacity and routing behavior matter more.

## 10. Next Research Priorities

1. Verify OpenCode hosted routing:
   - current `/inference/v1/models`;
   - free model list;
   - model/provider relationships;
   - whether one API key exposes multiple models;
   - whether BYOK can aggregate multiple providers into one endpoint;
   - cross-provider fallback;
   - free-first/cheap-first routing;
   - quota/rate handling;
   - billing/free-tier behavior;
   - privacy terms.

2. Verify Runtime/BTL against official documentation.

3. Verify whether Qoder/Qwen3.8-Flash can legitimately be consumed through a public API/upstream before the promotion expires.

4. Only then revisit Birouter/OmniRoute/FreeLLMAPI.

## 11. Working Hypothesis

The strongest current hypothesis is:

> A hosted gateway is preferable to any local Docker gateway, and OpenCode should be exhaustively verified before introducing another service.

Ideal end state:

`VS Code → ONE API KEY → ONE HOSTED ENDPOINT → free models + free-tier providers + cheap models + automatic fallback/routing`

The project should stop at the simplest architecture that genuinely satisfies the requirements.

## 12. Continuation Rule

Whenever the user supplies another URL, provider, model, gateway or social post:
1. research it;
2. add/classify it;
3. verify free/API/aggregation/routing claims using primary sources where possible;
4. mark uncertain/social-only claims clearly;
5. do not select a final solution unless the user says research is complete or explicitly asks for a decision.

When the research is declared complete, use this file as the baseline for the final comparison and architecture recommendation.


## 13. Research Update — 2026-09-24

### OpenCode hosted routing — verified further
Official OpenCode documentation now confirms that Console Inference is a hosted inference service with OpenAI Chat Completions, Responses, Anthropic and Gemini-compatible endpoints. Free chat models can be called without a service-account token; paid models require one. The live model inventory is exposed through `/inference/v1/models`. cite source omitted from memory file: official OpenCode Inference API documentation.

OpenCode BYOK is explicitly **connection-oriented**: each connected provider receives its own gateway URL under `/inference/custom/<connection_id>`, and requests are limited to models enabled on that connection. The official BYOK documentation does not describe cross-connection automatic fallback, free-first routing, or quota-aware failover between independent provider connections. This strengthens the conclusion that OpenCode BYOK is provider aggregation, not yet a proven free-first routing engine.

OpenCode Zen is explicitly described as a curated list of tested/verified models and an AI gateway. Its current official model page lists multiple free models alongside paid models, but it does not document a user-configurable cross-provider free-first routing policy.

**Research status:** OpenCode is now substantially verified as a hosted multi-model gateway, but **not proven to satisfy the project's automatic free → free → cheap fallback requirement by itself**.

### Runtime / Bad Theory Labs — official verification
The official Bad Theory Labs Runtime site now confirms the core gateway architecture: one OpenAI-compatible API, multi-vendor routing, capability/health/cost/latency-aware route selection, and automatic fallback when a route fails before output begins. It also exposes `/v1/chat/completions`, `/v1/responses`, `/v1/models`, `/v1/providers`, pricing and usage endpoints.

The official site currently documents hosted pay-as-you-go usage and a BYOK mode with a 20% Runtime fee on provider cost. It explicitly states that Runtime can choose among connected providers and perform pre-output fallback.

However, the earlier social-media claims of **10M free tokens/month, 340+ models, and a free `btl-2` router** were **not confirmed by the current official Runtime site**. The current public site instead presents Runtime as a paid usage / BYOK gateway and currently highlights a much smaller public catalog in its rendered page. Therefore those free-tier claims remain unverified and must not be treated as established capacity.

**Research status:** Runtime is now verified as a genuine hosted routing/fallback gateway. Its suitability for the project's *free-first* objective remains unresolved because the claimed free allocation and large free catalog are not confirmed by current official documentation.

### Runtime / Bad Theory Labs — verified 2026-09-24
Official Runtime documentation now confirms the core gateway behavior: one OpenAI-compatible endpoint (`https://api.rntm.sh/v1`), one API key, model catalog, capability-aware routing, cost/health/latency-aware route selection, and automatic pre-output fallback when a selected route fails before output begins. Runtime-managed model pages also document multiple provider routes for some models.

Important correction to earlier social-media claims: the current official Runtime site does **not** establish a permanent free API tier or the previously claimed ~10M free tokens/month. The current quickstart says new workspaces receive $5 of free credit, while the official starter-credit offer states that activation requires connecting card billing, the starter balance applies to DeepSeek routes only, expires after 7 days, and has low request/output caps. Runtime's normal hosted model usage is pay-as-you-go; BYOK charges a 20% Runtime fee on provider cost.

**Research status:** Runtime is now verified as a strong hosted multi-provider router/fallback layer, but **not yet verified as a sustainable free-first upstream**. It remains relevant as a cheap/fallback router and possible final architecture if the free-capacity requirement can be satisfied by connected providers/BYOK.

### Qoder / Qwen3.8-Flash — API verification
Official Qoder documentation confirms a limited-time free promotion for Qwen3.8-Flash from **September 18, 2026 10:00 through September 30, 2026 23:59:59 (UTC+8)** for individual Qoder International users, including free users. Calls to Qwen3.8-Flash consume no Qoder Credits during the promotion.

Official Qoder documentation also confirms that Qoder supports BYOK/custom models, including OpenAI-compatible custom Base URLs, but this is the reverse direction: Qoder consumes external provider APIs. It does **not** establish that Qoder exposes its own promotional Qwen3.8-Flash allocation as a public OpenAI-compatible upstream endpoint for third-party clients.

Alibaba Cloud separately documents `qwen3.8-flash` as an OpenAI- and Anthropic-compatible API model, but that is a provider API and is not evidence that the **Qoder promotional free allocation** can be consumed through that API.

**Research status:** Qwen3.8-Flash is a confirmed temporary free model inside Qoder, but **not currently verified as a legitimate free upstream for our gateway architecture**.

### Updated interpretation
The research has now separated the candidates more clearly:

- **OpenCode:** hosted multi-model access and BYOK; free models confirmed; cross-provider free-first fallback not proven.
- **Runtime:** hosted multi-provider routing and automatic pre-output fallback confirmed; free-tier claims currently unverified.
- **Qoder:** temporary free Qwen3.8-Flash confirmed inside Qoder; public third-party access to that free allocation not confirmed.

This makes Runtime particularly important for the routing architecture, while OpenCode remains important as a hosted model source/catalog. No final architecture is selected yet.

## 14. Next Research Priorities

1. Determine whether Runtime has a current documented free tier or promotional credits that are actually usable through its public OpenAI-compatible API.
2. Inspect Runtime's live `/v1/models` and `/v1/providers` catalog if accessible, focusing on free/zero-cost routes and whether `btl-2` is still a public model/router identifier.
3. Verify Runtime terms/privacy and whether third-party aggregation/proxy use is permitted for VS Code.
4. Continue checking Qoder only for a legitimate public endpoint that exposes the promotional Qwen3.8-Flash capacity.
5. After hosted candidates are characterized, revisit Birouter/OmniRoute/FreeLLMAPI only if a dedicated free-first routing layer is still necessary.

## 13. Runtime + OpenRouter Verification Update — 2026-09-24

### Runtime
Official Runtime documentation confirms a hosted OpenAI-compatible gateway at `https://api.rntm.sh/v1`, one API key, live model catalog, capability/health/cost/latency routing, and automatic pre-output fallback. Runtime-managed routes can be free; official model pages currently show examples such as `nemotron-3-ultra-550b-a55b` and `north-mini-code` with $0 upstream and Free customer pricing. Some models can have multiple Runtime-managed routes, including free and paid route variants.

Important limitation: Runtime's normal hosted service is pay-as-you-go. The current official quickstart advertises $5 free credit for evaluation, while the current starter-offer page describes billing-gated DeepSeek-only starter credits. Therefore Runtime is not yet established as a permanently free-first gateway. However, the existence of free Runtime-managed routes makes it more interesting than previously classified.

### OpenRouter
Official OpenRouter documentation confirms `openrouter/free` as a hosted free-model router. It selects among currently available free models and filters for requested capabilities such as image understanding, tool calling, and structured outputs. The current pricing page lists 25+ free models and 4 free providers on the Free plan, with a 50 requests/day limit.

OpenRouter also documents model fallback: a caller can provide an ordered list of model IDs and OpenRouter automatically tries the next model when the first is unavailable/rate-limited or otherwise fails. BYOK supports prioritized and fallback provider keys and can fall through to shared OpenRouter capacity.

### Architectural significance
OpenRouter now has independently verified free routing/fallback and Runtime has independently verified hosted routing/fallback plus some $0 routes. The next question is whether Runtime can consume OpenRouter as a provider/upstream or whether the simpler architecture is to use OpenRouter itself as the hosted free-first endpoint and reserve Runtime as the cheap/paid fallback layer.

Current architecture candidates to test:

A) `VS Code -> OpenRouter -> free model router -> paid/fallback models`
B) `VS Code -> Runtime -> Runtime free routes + OpenRouter/custom BYOK routes`
C) `VS Code -> OpenRouter -> free pool -> Runtime as paid/cheap fallback` (only if OpenRouter can legally/technically route to Runtime as a provider; not yet verified)

No final architecture selected.

## 13. Research update — 2026-09-24: Runtime vs OpenRouter

### Runtime — current official evidence
Official Runtime docs confirm:
- Hosted OpenAI-compatible gateway at `https://api.rntm.sh/v1`.
- Marketplace routing scores eligible routes using health, latency, TTFT, cost, and cache affinity.
- Non-streaming requests can retry remaining eligible routes after a selected route fails.
- Streaming fallback only occurs before the first token.
- BYOK supports connected provider API keys, encrypted storage, workspace-scoped use, and a 20% Runtime fee on provider cost.
- Funding modes are `platform_credits` (Runtime hosted routes) and `connected_provider` (user provider keys).

Important unresolved point: official Runtime BYOK documentation describes direct provider keys such as OpenAI/Anthropic, but does not document arbitrary OpenRouter-as-upstream/custom-gateway URLs. Therefore Runtime + OpenRouter as an upstream is NOT confirmed.

### OpenRouter — current official evidence
Official OpenRouter docs confirm:
- Hosted OpenAI-compatible API.
- `openrouter/free` is a free router that selects among currently available free models and filters by required capabilities.
- Current `openrouter/free` catalog snapshot shows 27 free-variant models.
- OpenRouter provider failover is automatic by default for a selected model when a provider fails/rate-limits.
- Model-level fallback is available via a `models` array, allowing fallback across different models.
- BYOK supports multiple provider keys, priority/fallback ordering, filters, and fallback to shared OpenRouter capacity.
- Current free plan shows 25+ free models, 4 free providers, API access, and 50 requests/day.

### Architectural conclusion from this research step
OpenRouter currently provides the clearest hosted implementation of the required `free -> free -> fallback` behavior without another gateway.
Runtime provides stronger general-purpose route scoring and hosted BYOK, but its ability to consume arbitrary OpenRouter/custom gateway endpoints as upstreams is not documented and therefore remains unverified.

Do not make a final architecture selection yet. Next research should verify whether OpenRouter can natively combine free routing with cheap fallback in a way usable by the existing VS Code extension without extension changes, and whether any hosted gateway supports arbitrary OpenAI-compatible upstream URLs with automatic cross-provider routing.

## 14. Research update — 2026-09-24: OpenRouter preset resolves the client-routing problem

Official OpenRouter documentation/blog confirms that presets are available through the OpenAI-compatible API. A preset can store the model and an ordered fallback list, and clients can invoke it using `@preset/<slug>` in the standard `model` field. The preset can therefore encapsulate routing/fallback without requiring the client to send a `models` array on every request.

Official fallback behavior:
- `models` can contain an ordered list of model IDs; OpenRouter tries the next model when the previous one errors, including rate limits and downtime.
- Presets can hold an ordered fallback configuration and are usable through the OpenAI-compatible API.
- OpenRouter's free router `openrouter/free` can be used as a model in the routing chain.

Potential target configuration:
`primary = openrouter/free`
`fallback = one or more cheap models`

This is architecturally significant because the existing VS Code extension appears to send a conventional single `model` field. A preset could move the multi-model routing policy into OpenRouter, avoiding another gateway and avoiding extension source changes.

Important unresolved integration detail:
- OpenRouter's documented `/api/v1/models` endpoint returns catalog models. Current official documentation does not establish that user-created `@preset/<slug>` entries are returned by `/models`.
- Therefore the remaining practical question is whether the existing VS Code extension can be configured to use a known `@preset/<slug>` model identifier manually, or otherwise expose the preset without modifying extension source.
- Do not assume preset discovery works through automatic model discovery until tested.

Current strongest hosted hypothesis:
`VS Code -> OpenRouter -> @preset/free-first -> openrouter/free -> cheap fallback`

This is not yet the final selection. It is the simplest architecture currently matching the requirements on paper.

## 15. Research update — 2026-09-25: open-source inference-stack repositories

User supplied a list titled “10 GitHub Repos for Building Your Own AI Inference Stack.” The list contains SIE twice (#1 and #10), so it represents nine distinct repositories, not ten.

### Classification for this project

These repositories are primarily **inference engines / model-serving infrastructure**, not hosted multi-provider gateways. They are therefore a different layer from OpenRouter, Runtime, OpenCode, APMix, CodeCraft, Birouter, OmniRoute, and FreeLLMAPI.

- **SIE — Superlinked Inference Engine:** open-source self-hosted inference server and production cluster. Official repo currently describes one OpenAI-compatible API, 100+ model/task coverage, on-demand loading/LRU eviction, and Kubernetes/Helm deployment. It includes agent-loop, structured-output, OCR/document, retrieval, translation, vision, and transcription workloads. Current quickstart emphasizes macOS/Linux and Linux GPU Docker images; this does not match the project's hosted-first requirement and is not a free-provider aggregator. Official repo: `https://github.com/superlinked/sie`.
- **vLLM:** high-throughput model serving. It exposes an OpenAI-compatible server but is fundamentally a model-serving engine for models you host; it does not itself aggregate third-party free API providers.
- **SGLang:** high-performance LLM/multimodal serving engine. Same architectural role as vLLM: useful when self-hosting inference, not a hosted free-tier aggregator.
- **llama.cpp:** local/edge inference engine, especially useful for GGUF/CPU/Apple/edge scenarios. It is not a provider aggregator.
- **Ollama:** simplified local model runtime/model manager. It can provide a local API but does not solve the project's multi-provider free-tier routing problem.
- **LocalAI:** broader self-hosted AI engine with OpenAI-compatible APIs and many backends; current official repository lists 60+ backends including llama.cpp, vLLM, SGLang, transformers, Whisper, MLX and others. Strong local abstraction layer, but still self-hosted and not a free external-provider pool.
- **NVIDIA Triton Inference Server:** production model-serving platform across multiple frameworks. Useful infrastructure, but not a multi-provider free API gateway.
- **BentoML:** framework/platform for packaging and deploying inference services. Useful for building a custom serving layer, but does not provide a ready-made external free-provider pool.
- **KServe:** Kubernetes-native inference serving platform. Production orchestration layer, not a hosted multi-provider free-model router.

### Relevance to the current architecture

For the user's desired architecture, these projects should be kept as a **self-hosting/inference-engine reference layer**, not promoted to primary gateway candidates.

The most interesting one for later local fallback is **LocalAI**, because it can unify many local backends behind OpenAI-compatible APIs. SIE is also notable if the project expands beyond chat into OCR, embeddings, reranking, structured extraction, transcription, and vision in one self-hosted cluster.

However, none of these nine distinct projects, based on the supplied list and current repository evidence, resolves the key requirement:

`VS Code -> ONE HOSTED ENDPOINT -> many external free providers -> automatic free-first fallback -> cheap fallback`

They solve primarily:

`Your infrastructure -> models you host -> one inference API`

This distinction should be preserved in future comparisons.

### Current project status

No final gateway selected. No extension changes requested. Hosted architecture remains preferred.

## 14. Research Update — 2026-09-25 — Command Code

### Command Code — current free models
Official Command Code sources currently list three relevant free chat models:
- `stealth/space-bunny-alpha` — Space Bunny Alpha, 1M context, $0 input/output/cache while the preview deal lasts.
- `inclusionai/ling-3.0-flash-sante:free` — Ling 3.0 Flash Sante, 262K context, free.
- `poolside/laguna-s-2.1-free` — Laguna S 2.1, 256K context, free.
The live Command Code model catalog currently shows 82 models total, 8 deals and 4 free entries; the model registry/docs provide the exact IDs above.

Space Bunny Alpha's official model page says it is available on Go and above and is free while the stealth preview lasts. Therefore the social claim "available to all subscribers, on every plan" should be interpreted cautiously; current official evidence confirms Go-and-above access, not an unrestricted free-account entitlement. The three named models are nevertheless confirmed as current free models in Command Code's hosted catalog.

### Command Code as a potential upstream
Command Code also has a Provider API:
- hosted OpenAI-compatible endpoint: `https://api.commandcode.ai/provider/v1`
- `/chat/completions`, `/responses`, `/models` and Anthropic `/messages` endpoints
- live model discovery via `/provider/v1/models`
- one Command Code API key

However, the official Provider API documentation states that API access is available on every plan except Go (GOAT, Pro, Max, Team, Provider). The Provider plan is pay-as-you-go; coding plans meter API usage against their plan credits. Therefore Command Code's free model availability in the CLI does **not automatically mean those free allocations are available to an external API client on every subscription tier**. This distinction must be preserved.

Command Code BYOK is the reverse direction: it lets Command Code consume external OpenAI/Anthropic-compatible providers. It supports 150+ providers and live model discovery, but it is not evidence that Command Code provides cross-provider free-first routing for external clients.

### Classification
- Hosted: ✅
- OpenAI-compatible API: ✅
- Live model discovery: ✅
- Current free models: ✅ 3 relevant chat models confirmed
- Large catalog: ✅ 82 models currently listed
- One API endpoint: ✅
- One API key: ✅
- Multi-provider/catalog aggregation: ✅
- Automatic free→free fallback: ❌ not documented/proven
- Automatic free→cheap fallback: ❌ not documented/proven
- Free CLI entitlement = free external API entitlement: ❌ not established

**Research status:** Command Code is a confirmed hosted model source/free-model pool and potentially a useful upstream. It is not yet a confirmed free-first routing layer. API entitlement and the exact availability of the three free models through the Provider API need to be tested/documented before counting their free capacity toward the final architecture.

## 15. Research Update — 2026-09-25 — New hosted providers and free-first routers

### APMix
User supplied `https://apmix.ai/event` and later the APMix site was reviewed. APMix is a hosted OpenAI-compatible multi-provider gateway with a model catalog, one API key/endpoint, free models, and promotional token pools. Current research identified a 5B-token promotional pool for `gpt-6-luna-free` plus a separate free account allowance. APMix documents upstream error states and retry-related behavior, but cross-provider free→free or free→cheap automatic routing has not been sufficiently proven. Treat APMix as a **hosted free/cheap upstream/gateway candidate**, not yet as a confirmed free-first router.

### Command Code
User supplied `https://commandcode.ai/`. Current catalog research identified free models including Space Bunny Alpha, Ling 3.0 Flash Sante, and Laguna S 2.1. Command Code has a hosted Provider API that is OpenAI-compatible and exposes model discovery, but API availability is plan-dependent. The free model availability shown for Command Code should not automatically be interpreted as unrestricted third-party free API capacity. Cross-provider automatic free-first fallback is not documented as a core feature. Classification: **hosted model/provider source; routing not proven**.

### CodeCraft API
User supplied `https://codecraftapi.com/`. Official pricing/docs confirm a hosted OpenAI-compatible gateway with one endpoint/API key, dynamic model discovery, streaming, tools, vision and reasoning. Current official pricing documents 1M free tokens/month, no card required, all listed models available on the Free plan, and very low-cost paid tiers after the free allocation. However, automatic cross-provider free→free or free→cheap fallback is not documented sufficiently to classify CodeCraft as a router. Classification: **strong hosted free/cheap upstream**. Important Terms restriction: creating multiple accounts to obtain extra free allowances or circumvent rate/token limits is prohibited; do not use multi-account quota workarounds.

### Yingsuan
User supplied `https://yingsuan.top/`. Current site research identifies Yingsuan as a hosted OpenAI-compatible gateway with one API key, multi-provider failover, provider-level circuit breaking, and OpenRouter integration. The site advertises access to a larger downstream model pool and free/trial offerings. The exact permanent-free model count has shown an inconsistency between site sections, so free capacity needs verification before relying on it. Classification: **important hosted router candidate**. Still unresolved: exact international API behavior, `/v1/models` catalog behavior, and compatibility with the existing VS Code OpenCode-specific extension frontend.

### Nace.AI
User supplied `https://www.nace.ai/`. Research shows Nace Cloud is primarily a specialized Small Language Model platform: hosted/self-hosted deployment, OpenAI-compatible APIs, dedicated inference and enterprise SLM/metamodel workloads. It is not primarily a multi-provider/free-tier aggregation router, and no meaningful free-first capacity was established. Classification: **specialized inference provider/platform, not a primary gateway candidate**.

### Free provider pool — current verification priority
User supplied a list of free options: OpenRouter, NVIDIA NIM, GitHub Models, Together AI, Cloudflare Workers AI, Groq, Cerebras, Mistral, Cohere, and Google AI Studio. These should be treated as **individual upstream providers**, not as one gateway. Their free quotas and availability are dynamic and must be verified from current official documentation before being counted in capacity estimates. In particular, social/list claims about GitHub Models, Together, Cerebras and other providers must not be assumed current without primary-source verification.

### FreeLLMAPI — major new candidate
Current GitHub research found two similarly named/related FreeLLMAPI repositories and they must not be conflated.

**Repository A:** `https://github.com/tashfeenahmed/freellmapi`
- Current README claims 34 free LLM providers, 635 free provider endpoints, 474 model families and roughly 7.4B tokens/month across the aggregate free tiers.
- One OpenAI-compatible `/v1` endpoint.
- Automatic routing and fallback on rate limits/errors/timeouts.
- Per-key usage tracking and encrypted provider keys.
- Dynamic signed model catalog; free installations receive a monthly snapshot, premium gets the live feed.
- Supports Windows installer and Docker/local deployment.
- Supports OpenCode and other OpenAI-compatible clients.
- Current documented limitations include no frontier paid-model class, variable latency, no SLA, and degradation as higher-quality free quotas are exhausted.

**Repository B:** `https://github.com/alankolett/freellmapi`
- Current README claims 16 free providers and approximately 1.7B tokens/month.
- Providers listed include Google, Groq, Cerebras, NVIDIA, Mistral, OpenRouter, GitHub Models, Cohere, Cloudflare, HuggingFace, Z.ai, Ollama Cloud, Kilo, Pollinations, LLM7, OVH AI Endpoints and OpenCode Zen.
- OpenAI-compatible `/v1/chat/completions`, `/v1/models`, and `/v1/responses` shim.
- Streaming and tool calling.
- Automatic failover after 429/5xx/timeouts, up to 20 attempts.
- `model: auto` routing.
- Custom OpenAI-compatible endpoints are supported.
- Windows desktop build exists, but README says Windows build is not yet tested.
- Free catalog snapshot is monthly; live catalog is a paid feature.
- Single-user/self-hosted design; not intended to be exposed publicly.

Because these repositories have overlapping names and materially different current provider counts, **repository identity must always be recorded with the URL before comparing claims**.

### TheGP/ai-gateway — major new candidate
Repository: `https://github.com/TheGP/ai-gateway`

Current README describes an OpenAI-compatible gateway specifically for free-tier providers: Google, Groq, Mistral, Cerebras and NVIDIA. It provides:
- automatic rate-limit management;
- account-level cooldowns and round-robin selection;
- tier-based fallback;
- explicit fallback model chains;
- provider forcing;
- `/v1/models`;
- dashboard;
- optional proxy isolation;
- optional OpenRouter free-model integration;
- a paid-last-resort pattern using a very high tier number.

This is one of the clearest matches to the desired routing behavior:
`free provider A → free provider B → free provider C → optional paid last resort`.

However, it is self-hosted and requires the user's own provider API keys/configuration. It therefore solves the **routing layer**, not the hosted-infrastructure requirement. It is a strong local/Docker fallback candidate if hosted options cannot satisfy the complete requirement.

### Architectural significance of 2026-09-25 findings
The research now has stronger evidence for three distinct architectures:

1. **Hosted aggregator/router:** Yingsuan / Runtime / potentially other hosted routers.
2. **Self-hosted free-tier router:** FreeLLMAPI or TheGP/ai-gateway, aggregating many free provider accounts behind one local endpoint.
3. **Hosted upstream pool:** CodeCraft, APMix, Command Code, OpenCode/Zen and individual free providers, potentially fed into a separate router.

The most promising technical pattern remains:
`VS Code → ONE OpenAI-compatible endpoint → free providers → automatic fallback → optional cheap/paid last resort`.

The unresolved frontend constraint remains critical: the existing `santiagoromanchillon.plus-providers-copilot-chat` OpenCode provider is not a generic arbitrary OpenAI-compatible frontend. It discovers OpenCode providers and contains a hardcoded model allowlist. Therefore a gateway can be technically ideal and still be unusable without extension changes unless it can present the expected OpenCode-compatible surface/models.

### Next research steps — prioritized
1. **Verify hosted router compatibility with the existing extension without source changes.** Focus on Yingsuan and any other hosted router that can expose an OpenCode-compatible surface or the exact model IDs expected by the extension.
2. **Verify FreeLLMAPI repository identity and current implementation.** Compare the two repositories, especially routing, provider adapters, Windows support, model catalog, license, terms, and maintenance activity.
3. **Verify TheGP/ai-gateway on Windows/Docker.** Determine whether it can be run cleanly on Windows, whether Docker is sufficient, and whether its provider quotas remain legitimate under each provider's terms.
4. **Verify current official free quotas** for Google AI Studio, Groq, Mistral, Cerebras, NVIDIA, Cloudflare, Cohere, OpenRouter and other promising providers before estimating aggregate capacity.
5. **Test whether a hosted router can expose the exact OpenCode model identifiers required by the existing extension.** This is now the key architectural compatibility test.
6. **Only after these checks, compare hosted vs local architecture and decide whether the zero-local-infrastructure requirement must be relaxed.**

### Current decision status
No final gateway selected. No extension source changes authorized. Hosted remains preferred. Docker on Windows remains the fallback if no hosted solution can satisfy both free-first routing and the existing extension compatibility constraint.
## 16. Research Update — 2026-09-25 — Extension compatibility is now the decisive constraint

### Existing VS Code extension: additional source verification
Library copies of the installed extension source were re-inspected. The extension has separate provider implementations for **LM Studio**, **Ollama**, and **OpenCode Server**; it does not expose one generic arbitrary OpenAI-compatible provider configuration that can simply point to any hosted `/v1` gateway.

The LM Studio provider specifically discovers models from `GET <baseUrl>/api/v1/models` and then sends inference to `<baseUrl>/v1/chat/completions`. The Ollama provider specifically discovers models from `GET <baseUrl>/api/tags`. This means a normal hosted gateway exposing only `/v1/models` + `/v1/chat/completions` cannot be connected through the LM Studio/Ollama provider without a compatibility shim.

The OpenCode Server provider uses the OpenCode server API and therefore remains the only existing extension path that naturally speaks to an OpenCode server. The extension's OpenCode Server implementation also has its own model discovery/allowlist behavior already documented earlier.

**Architectural consequence:** A hosted OpenAI-compatible router such as Yingsuan, CodeCraft, APMix, Runtime or FreeLLMAPI cannot be assumed to plug directly into the existing extension simply because it exposes `/v1/chat/completions`. The required frontend protocol must also match one of the extension's existing provider implementations.

### FreeLLMAPI — current verification
The current `tashfeenahmed/freellmapi` repository is now strongly verified as a technically close match to the desired routing behavior: one OpenAI-compatible `/v1` endpoint, 34 free providers, 635 free provider endpoints, `model: auto`, smart routing, quota tracking, cooldowns and automatic fallback on 429/5xx/timeouts. It also has explicit OpenCode setup instructions. cite source: current GitHub repository and API documentation.

However, the official FreeLLMAPI pricing page clarifies that the service itself is **self-hosted**. The optional $19/year Premium is a live **catalog feed**, not hosted inference. The router and provider keys remain on the user's machine. Therefore `freellmapi.co` is not a hosted inference endpoint that eliminates local infrastructure. The free router itself is free forever; Premium only removes the approximately 30-day catalog delay.

This makes FreeLLMAPI a **strong local/Docker candidate**, not a hosted solution. Its explicit OpenCode recipe does not by itself solve the existing extension's OpenCode Server-specific discovery behavior.

### TheGP/ai-gateway — current verification
The current repository is strongly aligned with the desired free-first routing policy: Google, Groq, Mistral, Cerebras and NVIDIA free tiers, proactive rate-limit checks, round-robin account selection, cooldowns, tier fallback, explicit fallback model lists, and an optional paid last-resort model assigned a very high tier. It is OpenAI-compatible at `/v1`.

The project is self-hosted and therefore belongs in the local/Docker branch. It is a routing engine rather than a hosted provider.

### Yingsuan — current verification
The current official site confirms a hosted OpenAI-compatible API, one key, 23+ models, three-provider failover, provider-level alerts/circuit breaking, and OpenRouter integration. Its current free offer includes a time-limited promotion and a documented permanent-free model set in the API documentation. The free model count should still be treated cautiously because different site sections have shown inconsistent counts.

Yingsuan is therefore one of the strongest **hosted router candidates**, but its API remains a generic OpenAI-compatible surface rather than an OpenCode Server API. This means direct use by the existing extension is still unproven and currently unlikely without an intermediate compatibility layer.

### New architecture hypothesis
The research now points to a likely protocol-adapter issue rather than a simple gateway-selection issue:

`VS Code extension → [LM Studio API OR Ollama API OR OpenCode Server API] → gateway/router → free providers`

The gateway layer alone can be excellent and still fail the project if the extension cannot speak its API.

A potentially viable hosted architecture would require either:
1. a hosted service that already exposes an **OpenCode Server-compatible API**; or
2. a hosted compatibility layer that translates the extension's expected OpenCode Server protocol into a generic OpenAI-compatible router; or
3. relaxing the zero-local-infrastructure preference and retaining the existing local OpenCode server as the adapter/router frontend.

No final choice has been made.

### Next research steps — revised priority
1. Search specifically for a **hosted OpenCode Server-compatible endpoint/service** that can sit in front of Yingsuan, CodeCraft, APMix, Runtime, OpenRouter or FreeLLMAPI.
2. Verify whether the existing OpenCode Server can be configured so its internal `opencode` provider exposes the exact seven model IDs expected by the extension while routing those IDs to an external OpenAI-compatible provider.
3. Verify whether Yingsuan, APMix, CodeCraft or Runtime offers an OpenCode-native server protocol, not merely OpenAI compatibility.
4. If no hosted adapter exists, evaluate the minimal local architecture using the already-working OpenCode server as the protocol adapter and a hosted free-first router as its upstream.
5. Compare FreeLLMAPI vs TheGP/ai-gateway only after the hosted-adapter question is resolved.

**Current decision status:** Hosted remains preferred; no extension source changes; local OpenCode remains available as a proven adapter; no final gateway selected.

## 17. Research Update — 2026-09-25 — OpenCode custom-provider path investigated

Official current OpenCode documentation confirms that OpenCode can use arbitrary OpenAI-compatible endpoints through a custom provider, with a configurable `baseURL`, API key, explicit model IDs, and the `@opencode/ai/providers/openai-compatible` runtime. It also supports overriding the base URL of existing providers. cite source: official OpenCode Providers documentation.

This is useful for the **OpenCode application itself**, but it does not remove the existing VS Code extension constraint: the extension is talking to an OpenCode Server and filters/discovers models according to its own implementation. A custom provider configured inside OpenCode therefore cannot automatically make arbitrary model IDs visible to the extension's hardcoded OpenCode model list.

OpenCode's current docs also confirm that custom provider IDs are arbitrary strings and model references are `provider_id/model_id`. This means OpenCode can technically front a generic gateway such as FreeLLMAPI, Yingsuan, CodeCraft or another OpenAI-compatible router, but the existing extension would still need either a compatible OpenCode Server surface/model mapping or a protocol adapter.

### Important new finding: FreeLLMAPI has explicit OpenCode integration, but it is still local-first
The current FreeLLMAPI repository provides an `opencode.json` configuration using an OpenAI-compatible provider and `freellmapi/auto`, with the local endpoint `http://127.0.0.1:3001/v1`. The project also documents `setup-opencode`. This confirms that FreeLLMAPI works as an **upstream provider inside OpenCode**, but it does not prove compatibility with our separate VS Code extension's OpenCode Server provider. cite source: FreeLLMAPI repository and OpenCode config.

FreeLLMAPI's current live catalog has grown to 48 providers and 818 listed models, while the repository's routing implementation still describes the core architecture as self-hosted. The live counts are dynamic and should not be treated as permanent capacity. cite source: current FreeLLMAPI site.

### Architectural consequence
The most promising local fallback architecture is now clearer:

`VS Code extension → existing local OpenCode Server → custom OpenAI-compatible provider → FreeLLMAPI/Yingsuan/Runtime/etc.`

This uses the already-proven OpenCode Server protocol at the frontend and moves routing/free-tier aggregation behind OpenCode. However, the decisive technical test remains whether the existing extension can be made to see one of its seven allowed model IDs while OpenCode routes that model to a custom provider. This must be tested without modifying the extension source.

### Next immediate research/test
1. Inspect OpenCode provider merging/override behavior for the built-in `opencode` provider and determine whether a custom model can be exposed under one of the seven extension-allowed IDs while its underlying `modelID` points to an external provider model.
2. If possible, create a non-destructive local test configuration using the existing OpenCode server and one external OpenAI-compatible router.
3. Verify whether the extension discovers the aliased model and whether a real prompt reaches the external router.
4. Keep the current working OpenCode configuration intact; use a separate test configuration/profile if supported.
5. Only if this works, the project may have a practical path to use any OpenAI-compatible free-first router without changing the extension.

**Current decision status:** No final architecture selected. Hosted remains preferred, but the local OpenCode-as-protocol-adapter path is now the highest-value technical feasibility test.


## 2026-09-25 — Breakthrough: OpenCode supports model aliases via `modelID`

Official OpenCode documentation now provides the exact mechanism we were looking for.

A custom provider's `models` map uses one key as the OpenCode-visible `model_id`, while the optional `modelID` property changes the model/deployment ID actually sent to the upstream provider. The documentation explicitly states: the map key is the model ID used by OpenCode; `modelID` changes the ID sent to the provider. cite OpenCode Providers/Models documentation.

Example pattern:

```json
{
  "provider": {
    "gateway": {
      "npm": "@ai-sdk/openai-compatible",
      "options": {
        "baseURL": "https://gateway.example/v1"
      },
      "models": {
        "big-pickle": {
          "name": "Gateway Auto",
          "modelID": "auto"
        }
      }
    }
  }
}
```

This establishes that OpenCode can expose a friendly/local model ID while sending a different upstream model ID.

### Critical remaining constraint

The existing VS Code extension does not accept an arbitrary OpenCode provider/model pair. Its OpenCode path currently requires the provider ID `opencode` and hardcodes seven model IDs:

- `nemotron-3-ultra-free`
- `muse-spark-1.3-contributor-free`
- `muse-spark-1.2-contributor-free`
- `nemotron-3.5-lightning-free`
- `mimo-v2.5-free`
- `big-pickle`
- `ling-3.0-flash-fin-free`

Therefore, the strongest compatibility test is to override the **existing `opencode` provider's model entry** (rather than creating a new provider ID) so that, for example:

`opencode/big-pickle`
→ OpenCode-visible ID: `big-pickle`
→ upstream `modelID`: `auto`
→ upstream baseURL: FreeLLMAPI/Yingsuan/etc.

OpenCode's current documentation also confirms that existing provider models can be overridden through the provider's `models` map, and that `modelID` controls the ID sent upstream. cite OpenCode Providers v2 documentation.

### Non-destructive testing mechanism

OpenCode supports the `OPENCODE_CONFIG` environment variable, allowing a completely separate configuration file. It also supports `OPENCODE_CONFIG_CONTENT` for runtime inline configuration. This means the experiment can be isolated from the user's known-good OpenCode installation/configuration. cite OpenCode Configuration/CLI documentation.

Recommended experiment sequence:

1. Keep the current OpenCode server/config untouched.
2. Create a separate test configuration.
3. Override only `provider.opencode.models.big-pickle`.
4. Point its base URL at a test OpenAI-compatible gateway.
5. Set `modelID` to that gateway's routing model, initially `auto`.
6. Start a separate OpenCode server instance using `OPENCODE_CONFIG`.
7. Query `/provider` / `/models` and verify that `opencode/big-pickle` remains available.
8. Send one direct OpenCode request and confirm the upstream gateway receives `model=auto`.
9. Point the existing VS Code extension's OpenCode Server entry at this test server and verify model discovery.
10. Send a prompt and confirm the full chain:
   `VS Code extension → OpenCode Server → gateway/auto router → free provider`.

### FreeLLMAPI compatibility

FreeLLMAPI currently documents a dedicated OpenCode integration using:

`freellmapi/auto`

and an OpenAI-compatible `/v1` endpoint. Its current API documentation also confirms `auto`, `auto:fast`, `auto:smart`, `auto:reliable`, `auto:balanced`, and named routing profiles. cite FreeLLMAPI OpenCode config/API documentation.

This makes FreeLLMAPI the first gateway for which we can define a concrete end-to-end compatibility experiment without changing the VS Code extension.

### Important limitation discovered

FreeLLMAPI's own OpenCode integration is not evidence that it can replace the extension's OpenCode Server protocol directly. A separate GitHub issue documents that users have encountered OpenCode recognition problems when treating FreeLLMAPI as a normal OpenCode provider. The supported configuration is nevertheless clearly documented today. cite FreeLLMAPI issue #531.

### Current architecture status

The research has moved from:

`Can an arbitrary OpenAI-compatible gateway work with the existing extension?`

to:

`Can the existing OpenCode provider/model entry be overridden so the extension's hardcoded model ID becomes an alias for an external gateway's auto-router?`

The official documentation now confirms that the **OpenCode side of this mechanism is technically supported**.

What remains unverified is the behavior of the specific OpenCode Server version `1.18.22` already used by the extension, especially whether overriding the built-in `opencode` provider's `big-pickle` model survives provider catalog construction and is exposed through the server's `getProviders()` response exactly as the extension expects.

### Decision status

No final architecture selected.

**Highest-value next test:** isolated OpenCode 1.18.22 server + `opencode/big-pickle` alias + FreeLLMAPI `auto`, followed by the existing VS Code extension against that isolated server.

This is now a concrete, testable path toward:

`ONE extension configuration → ONE OpenCode-compatible endpoint → free-first multi-provider routing`

without modifying the extension source.

## 2026-09-25 — OpenCode alias feasibility: confirmed, but version-schema risk identified

Fresh official OpenCode documentation confirms the alias mechanism: the model key is the selectable OpenCode model ID, while `modelID` is the upstream ID sent to the provider. OpenCode also supports custom OpenAI-compatible providers with a configurable base URL. This validates the core alias concept. (Official OpenCode Providers/Models documentation.)

However, the user's proven OpenCode Server is version 1.18.22, while current OpenCode documentation describes a newer V2 provider configuration surface. Current V2 examples use `providers`, `package`, `settings.baseURL`, and model `api.id`, while legacy/current docs also show the older `provider` + `npm` + `options` shape. Therefore the exact configuration syntax cannot be assumed to be identical on 1.18.22.

This changes the immediate test strategy: do not alter the working OpenCode configuration. First inspect the 1.18.22 schema/behavior locally, then create an isolated configuration using the syntax that 1.18.22 actually accepts.

### Important architectural refinement

The alias should preferably remain under the extension-visible provider ID `opencode`, because the extension's implementation requires provider ID `opencode` and a hardcoded model ID such as `big-pickle`. Creating a separate provider ID such as `freellmapi` would prove OpenCode custom-provider functionality but would not prove compatibility with the extension.

Target behavior remains:

`extension → opencode/big-pickle → external OpenAI-compatible endpoint with upstream modelID=auto`

### FreeLLMAPI verification

Current FreeLLMAPI documentation still confirms:
- local OpenAI-compatible endpoint `/v1`;
- `model: auto` plus routing profiles such as `auto:fast`, `auto:smart`, `auto:reliable`, and `auto:balanced`;
- automatic fallback/routing;
- explicit OpenCode setup.

Its current repository remains local-first/self-hosted, so it is a routing candidate rather than a hosted endpoint. (Current FreeLLMAPI repository/API documentation.)

### Next test — exact PowerShell procedure

1. Keep `http://127.0.0.1:30793` and the current OpenCode configuration untouched.
2. Identify the actual 1.18.22 config file and schema accepted by that installation.
3. Create a separate test config containing only the `opencode` provider/model override for `big-pickle`.
4. Set the external base URL to a disposable OpenAI-compatible router and set the upstream model ID to `auto`.
5. Start a second OpenCode server on a different port.
6. Query its provider/model endpoint and verify that `opencode/big-pickle` is exposed.
7. Send a direct prompt and verify the external gateway receives `model=auto`.
8. Only after that succeeds, temporarily point the existing VS Code extension to the second server and verify discovery and inference.
9. Restore the original extension endpoint after the test.

### Current conclusion

The OpenCode alias mechanism is now **documented and technically plausible**. It is not yet end-to-end proven with OpenCode Server 1.18.22 plus the existing extension. The remaining risk is version-specific provider-merging/configuration behavior, not the generic OpenAI compatibility concept.

No final architecture selected. No extension source changes authorized.


## 2026-09-25 — OpenCode V2 baseline validated against extension protocol

The investigation now uses **OpenCode V2 as the architectural baseline**, rather than treating OpenCode 1.18.22 as the target version.

Official V2 documentation confirms:
- V2 has an intentional breaking change in the server API/client contracts.
- The provider endpoint remains `GET /provider`, returning `{ all, default, connected }`.
- V2 configuration uses `providers`, with provider `package`, `settings`, `headers`, `body`, and `models`.
- A model's map key is the OpenCode-visible model ID; `modelID` is the model/deployment ID sent upstream.
- A custom OpenAI-compatible provider can use `@opencode/ai/providers/openai-compatible` and `settings.baseURL`.
- Existing provider models can be overridden through the provider's `models` map.

This is important for the AI Gateway design because the existing extension's discovery code calls the HTTP `/provider` endpoint directly and expects the `all`, `connected`, and `models` structure. The current V2 server documentation still exposes that endpoint and response shape, so **provider discovery may remain compatible even though the overall V2 server/client contract is breaking**.

However, the extension's request bridge is not using the new V2 generated client. Its inspected implementation is a hand-written HTTP client that:
- calls `GET /provider`;
- uses legacy-style session paths such as `/session` and `/session/status`;
- constructs its OpenCode inference URL as `<server>/v1/chat/completions`;
- sends the selected model ID through that endpoint.

Therefore, the remaining V2 compatibility question is no longer primarily model discovery. It is whether the extension's existing `/v1/chat/completions` bridge and session/event workflow remain supported by the V2 server used as the adapter.

### New priority test

Do NOT modify the existing extension.

Use a clean OpenCode V2 server/configuration and test these layers separately:

1. `GET /provider` — verify the extension's expected provider shape.
2. Custom V2 provider/model alias:
   `opencode/big-pickle` (visible ID) → `modelID: auto` (upstream ID).
3. V2 provider points to an OpenAI-compatible gateway.
4. Verify direct model invocation through OpenCode.
5. Verify the exact legacy bridge endpoint expected by the extension.
6. Only then test the unchanged extension against the V2 server.

### Architectural implication

The V2 model-alias mechanism remains a strong path for hiding an external router behind one of the extension's hardcoded model IDs. But the alias must be attached to the provider ID the extension accepts (`opencode`), or another compatibility mechanism must reproduce that provider identity. A newly named provider such as `gateway/big-pickle` is not sufficient for the current extension because its OpenCode implementation filters for provider ID `opencode`.

No final gateway selected.

## 17. Research Update — 2026-09-25 — OpenCode V2 provider override investigation

### Result: the key V2 mechanism is confirmed
Official OpenCode V2 provider documentation explicitly states that configuration can **override an existing provider** rather than requiring a new provider ID. It also states that `settings.baseURL` can route an existing provider through a proxy or compatible endpoint while its existing package, models and connection continue to apply. Provider configuration is merged, with `settings` and `body` deep-merged and later configuration taking precedence. The same documentation states that the `models` map can add or override catalog model IDs. cite official OpenCode V2 Providers documentation

This is materially important for the existing VS Code extension because the extension requires the provider ID `opencode`. A custom provider named `gateway` would not satisfy that constraint. V2's provider-override mechanism means the existing `opencode` provider can, in principle, remain the visible provider while its endpoint is redirected.

### OpenCode model identity
Current OpenCode documentation confirms that the full model reference is `provider_id/model_id`; for OpenCode Zen examples the provider ID is `opencode`. Current source/issues also confirm real runtime requests using `providerID=opencode` and `modelID=big-pickle`. cite official OpenCode Models documentation

The V2 provider documentation also distinguishes the **catalog/model key** from the upstream `modelID`: the configured model key is what OpenCode uses for the model reference, while `modelID` is the identifier sent to the upstream provider. Therefore the desired pattern remains technically plausible:

`opencode/big-pickle` → upstream `modelID: auto`

### OpenAI-compatible upstream support
OpenCode V2 officially supports a native OpenAI-compatible provider package and allows an existing provider's `baseURL` to be redirected to a compatible endpoint. This means a gateway exposing OpenAI-compatible `/v1` APIs can potentially sit behind the existing `opencode` provider without changing the VS Code extension. cite official OpenCode V2 Providers documentation

### Important limitation / what is NOT yet proven
The documentation proves the primitives independently, but it does **not yet explicitly document the exact combination**:

`existing provider ID opencode` + `custom baseURL` + `custom/overridden model big-pickle` + `modelID auto`.

Therefore this is now a **high-confidence technical hypothesis**, not yet a verified end-to-end architecture.

There is also a current compatibility consideration: the extension was built around the OpenCode Server API, while OpenCode V2 has both legacy server endpoints and newer `/api/...` endpoints. The V2 server documentation still exposes provider discovery, but the exact response shape required by extension v3.6.1 must be tested against the selected V2 build before replacing the current local OpenCode 1.18.22 instance.

### Safety of testing
The user's current OpenCode 1.18.22 instance at `127.0.0.1:30793` must remain untouched. Any V2 experiment should use a separate configuration/profile and, preferably, a separate port/process. No VS Code extension source changes are required for this experiment.

### Current architecture hypothesis
If the exact V2 configuration works, the target architecture becomes:

`VS Code → existing extension → OpenCode V2 (provider ID opencode) → big-pickle alias → modelID auto → hosted free-first gateway/router`

This would solve the protocol mismatch at the OpenCode layer while preserving the extension's existing `opencode` provider and hardcoded visible model ID.

### Research status
- **Confirmed:** OpenCode V2 can override an existing provider and redirect its `baseURL`.
- **Confirmed:** provider model keys can be added/overridden and are distinct from upstream `modelID`.
- **Confirmed:** `opencode` is the provider ID used for OpenCode Zen models such as `big-pickle`.
- **Confirmed:** OpenAI-compatible upstream endpoints are supported.
- **Not yet confirmed:** exact `opencode/big-pickle` → `modelID:auto` configuration against an arbitrary gateway, plus full compatibility with extension v3.6.1.
- **Decision:** do not select the gateway yet. The next step is a controlled, non-destructive OpenCode V2 configuration test.


## 17. Research Update — 2026-09-25 — OpenCode V2 provider override is confirmed

Official OpenCode V2 documentation resolves the key architectural question more strongly than before:

- The `providers` object is keyed by provider ID.
- Configuration overlays are applied by precedence; `settings` and `body` are deep-merged.
- `settings.baseURL` can override an existing provider and send that provider through a compatible proxy/endpoint while its existing package, models and connection continue to apply.
- Models can be added or overridden under an existing provider.
- The model-map key is the OpenCode-visible model ID, while `modelID` is the upstream API model identifier.

Therefore the existing provider ID `opencode` can remain visible to the extension while its endpoint is redirected to a compatible gateway, and an existing visible model such as `big-pickle` can conceptually be overridden so its upstream `modelID` is different.

The V2 provider schema explicitly lists `opencode` as a built-in provider ID, and current OpenCode issue/log evidence shows `providerID=opencode`, `modelID=big-pickle`, using the bundled OpenAI-compatible provider.

### Important remaining constraint

The V2 documentation proves endpoint override and model aliasing, but it does not by itself prove that an arbitrary gateway's dynamic selector string `auto` is accepted as a valid upstream model. The gateway must support `model=auto`, and its OpenAI-compatible request/response semantics must be compatible with the OpenCode provider package.

### Architectural status

The compatibility barrier is now considered **solvable in principle without modifying the VS Code extension**:

`VS Code extension → OpenCode V2 (provider opencode) → visible alias big-pickle → upstream modelID auto → hosted OpenAI-compatible router`


## 39. Architecture Update — 2026-09-26 — Provider Health and Retirement Foundation

The Gateway now has a first implementation foundation for provider health and retirement, aligned with the routing architecture described above.

### Health states

Provider health is represented independently from provider discovery and quota:

```text
Healthy
Degraded
Unhealthy
Retired
```

The health state is persistent and belongs to the provider runtime state rather than the bootstrap seed.

### Failure policy

Retryable provider failures currently include:

- HTTP 408
- HTTP 429
- HTTP 5xx
- `HttpRequestException`
- `TaskCanceledException`

The current policy records consecutive retryable failures. The second consecutive retryable failure moves a provider to `Unhealthy`; three consecutive retryable failures retire the provider.

Non-retryable ordinary 4xx responses do not count as provider-health failures.

### Retirement and recovery

The current foundation defines a retirement cooldown of 15 minutes and recovery-probe options:

- automatic recovery enabled
- probe timeout: 5 seconds
- successful probes required: 1

The health model and policy are implemented independently from the future Gateway execution pipeline. Actual HTTP exception observation and active recovery probing still need to be wired into the final provider execution path.

### Architectural sequence

Provider health is now part of the runtime routing state:

```text
Provider / Model identity
        ↓
Quota / Rate Limits
        ↓
Health / Retirement
        ↓
Routing Eligibility
        ↓
AUTO Router
        ↓
Gateway execution
```

### Implementation

The current foundation includes:

- `ProviderHealth` domain state
- `IProviderHealthTracker`
- `ProviderHealthPolicy`
- PostgreSQL-backed health persistence
- response observation contract and implementation
- internal provider-health endpoint
- unit tests for health state transitions and policy behavior

The health foundation is intentionally not yet the final AUTO-router implementation. Routing eligibility remains the next integration boundary.


## 40. Architecture Update — 2026-09-26 — Routing Eligibility Foundation

The Gateway now has an explicit runtime routing-eligibility stage between model discovery/runtime state and the future AUTO router.

### Candidate evaluation

Eligibility is evaluated independently across:

- provider enabled state;
- provider credential readiness;
- provider health eligibility;
- model discovery availability;
- required capabilities;
- free-only policy;
- observed quota exhaustion.

The resulting statuses are:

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

The eligibility layer intentionally does **not** select a winner. It produces the candidate state consumed by the future AUTO routing stage.

### Runtime sequence

The architecture is now:

```text
Provider / Model identity
        ↓
Quota / Rate Limits
        ↓
Health / Retirement
        ↓
Routing Eligibility
        ↓
AUTO Router
        ↓
Gateway execution
```

### Diagnostic surface

An internal diagnostic endpoint is available at:

```text
GET /internal/routing/eligibility
```

It accepts optional capability and free-only requirements and exposes candidate eligibility without exposing provider credentials.

### Implementation boundary

The next routing step is the AUTO router itself: resolve a requested alias/profile, rank eligible candidates using policy and runtime state, produce a `RouteDecision`, execute the selected provider/model, and apply retryable pre-output fallback.

The public OpenAI-compatible Gateway endpoints are still not implemented at this stage.


## 41. Research Update — 2026-09-27 — Clean APIs free tier revalidation

A current review of the official Clean APIs site confirms that the previously seeded Clean APIs provider remains relevant to the Gateway architecture.

### Current documented offer

Clean APIs currently documents:

- 5M tokens/month on the Free plan;
- no card required for the Free plan;
- access to all 33 models on the Free plan;
- 60 requests/minute on the Free plan;
- 100,000 tokens/minute on the Free plan;
- OpenAI-compatible API;
- streaming, tool calling and vision on the platform;
- `GET /v1/models` for model discovery;
- paid plans beginning at $3.50/month for 50M tokens.

The official pricing page states that the monthly allowance covers both prompt and completion tokens and resets monthly. cite official Clean APIs pricing page

### Model catalog observations

The current official catalog includes models presented as:

- `kimi-k3`;
- `gemini-3.1-pro`;
- `gpt-5.6-luna`;
- multiple Claude Opus variants;
- additional reasoning, coding, vision and tool-capable models.

The social/post wording "Claude Opus" and "GPT-5.6" should therefore not be treated as exact model IDs. Runtime discovery remains authoritative for the actual catalog identifiers.

### Free classification

Clean APIs fits the Gateway's `recurring-free` economic category: the free allowance renews monthly, while usage beyond the allowance is billed against account balance if available. An empty balance returns HTTP 402 rather than silently creating a charge.

This means the provider can remain an `auto` candidate for a free policy, but quota must remain first-class runtime state. The 5M monthly allowance is shared across the account rather than an independent unlimited free allocation per model.

### Privacy and upstream dependency

Clean APIs' current privacy policy says it does not store prompt/response content in its database and does not use prompts or outputs to train models. However, prompts are transmitted to the upstream provider serving the selected model, and that provider's own retention policy applies. Clean APIs also records usage metadata such as model, token counts, latency, HTTP status and API-key identity.

Therefore the Gateway should classify Clean APIs as an intermediary/hosted-gateway provider and should not treat its own no-prompt-storage statement as equivalent to zero upstream data retention.

### Architectural impact

The existing seed entry is directionally correct:

- category: `hosted-gateway`;
- protocol: `openai-compatible`;
- dynamic model discovery enabled;
- `recurring-free` economic class;
- `autoCandidate: true`;
- paid fallback disabled.

No provider-specific adapter is currently required for model discovery because the official documentation exposes an OpenAI-compatible `/v1/models` endpoint. The runtime catalog should still be authoritative over the seed snapshot.

### Important routing implication

Clean APIs is not itself evidence of cross-provider automatic fallback for a given request. Its terms describe the service as an intermediary that routes requests to third-party model providers, while model availability and behavior depend on the upstream provider. Our Gateway should therefore continue to treat Clean APIs as one provider candidate rather than assume that Clean APIs' internal routing eliminates the need for our own health/quota/fallback logic.

### Sources

Official Clean APIs pricing: https://www.cleanapis.com/pricing
Official Clean APIs models: https://www.cleanapis.com/models
Official Clean APIs privacy policy: https://www.cleanapis.com/privacy
Official Clean APIs terms: https://www.cleanapis.com/terms

## 42. Bootstrap Provider Catalog Reconciliation — 2026-09-27

The bootstrap catalog was expanded to preserve the provider/upstream inventory already identified in this research history.

The seed now contains 24 entries:
- 12 previously established seed providers;
- 12 additional researched upstream/gateway candidates.

The additional candidates are:
- Experiential Labs
- CodeCraft API
- Token Harbor
- Kira AI
- OrcaRouter
- APInex
- Cheaper Inference
- TokenForge
- Phoenix Grove API
- Pollinations
- Runtime / Bad Theory Labs
- Yingsuan

### Seed policy

Research inventory and runtime eligibility remain separate.

For candidates whose current API base URL, discovery contract, terms, or free capacity are not sufficiently verified:
- the provider is seeded disabled;
- discovery remains disabled;
- no endpoint is invented;
- autoCandidate is false;
- runtime credentials remain optional configuration rather than seed secrets.

Pollinations and Runtime have documented endpoints in the research record, but remain disabled for AUTO pending current policy/runtime verification.

This makes tools/seed/providers.json a complete bootstrap inventory of the providers/upstreams already identified by this project, while preserving the rule that seed data does not imply runtime eligibility.

Model IDs are still intentionally not hard-coded as the authoritative catalog. Dynamic discovery remains responsible for the runtime model inventory, and model-specific capabilities/economics must override provider-level defaults when the upstream exposes them.

## 43. Research Update — 2026-09-27 — New free/low-cost API candidate revalidation

A current revalidation of the recently circulated "new free AI API" candidates changed the inventory in several important ways.

### GitHub Models — excluded

GitHub Models must **not** be added to the provider catalog. Official GitHub documentation now states that GitHub Models was fully retired on July 30, 2026, including its playground, model catalog and inference API. It was a separate service from GitHub Copilot.

Decision:
- do not seed GitHub Models;
- do not treat GitHub Copilot as a replacement provider without a separate research pass;
- preserve the distinction between GitHub Models and Copilot.

### Vercel AI Gateway — added as a disabled hosted-gateway candidate

Vercel documents an OpenAI-compatible API at:

`https://ai-gateway.vercel.sh/v1`

The compatibility surface supports Chat Completions and Responses, and the documented model namespace uses creator/model identifiers.

The current Vercel catalog also exposes `GET /v1/models`. Therefore the Gateway can use the standard OpenAI-compatible discovery path rather than inventing a provider-specific adapter.

A particularly relevant current offer is:

`stealth/pixel-canary`

Vercel currently documents Pixel Canary as free for a limited time. Its model page also states that prompts and outputs may be retained for training by the provider, and ZDR is not available.

Routing implication:
- Vercel AI Gateway is a provider/hosted gateway;
- Pixel Canary is a model/offer behind that provider;
- the free economics belong to the specific model/offer, not to the provider as a whole;
- the seed therefore remains disabled and `autoCandidate=false`;
- model-level economics must eventually be represented independently from provider-level economics.

This is a concrete example of the Provider × Vendor × Model separation required by the Gateway architecture.

### Ollama Cloud — added as a disabled starter-credit candidate

Official Ollama documentation confirms that cloud models are accessible through an OpenAI-compatible API with:

`https://ollama.com/v1`

The current Ollama Free plan is $0 and includes starter usage credits and access to starter models. Additional models can be unlocked with usage credits. The plan also has a one-request concurrency limit.

Therefore Ollama Cloud is **not** classified as recurring-unlimited free capacity. It is seeded as a starter-credit provider and remains disabled until the runtime quota/economics model can represent the allowance accurately.

The current provider seed uses:
- OpenAI-compatible protocol;
- `GET /models` discovery;
- bearer credential reference;
- `starter-credit` economic class;
- `autoCandidate=false`.

### AgentRouter — added as a disabled research candidate

Current official AgentRouter documentation verifies:
- OpenAI-compatible base URL: `https://co.agentrouter.org/v1`;
- `/v1/models` as the model-listing surface;
- model availability depends on the API key's resource pool;
- the service is a multi-provider routing platform with load balancing and failover.

The current official terms describe plan/prepaid-credit billing and do not sufficiently verify the promotional "$100/$200 free credits" claims circulating in community posts.

Therefore:
- AgentRouter is seeded with its verified endpoint;
- discovery is enabled;
- `autoCandidate=false`;
- no free economics are assumed;
- promotional-credit claims remain a research item rather than a routing policy fact.

### Other candidates from the circulated list

**Together AI:** not classified as free. Current official support documentation states that new accounts require a minimum $5 credit purchase and that Together does not currently offer a free trial.

**ZenMux:** not classified as a free API. Its current Free Builder plan does not include API access; API access starts on a paid plan.

**Cerebras:** retained as an existing provider but its free/credit economics require current runtime verification before being treated as recurring-free. The existing seed remains disabled.

**Cohere:** retained as an existing provider. Current official documentation supports free trial keys with usage limits, so the existing `trial-or-paid` classification remains appropriate and AUTO remains disabled.

**NVIDIA NIM:** retained as an existing provider. NVIDIA continues to publish model-specific Free Endpoint availability; this must be evaluated per discovered model rather than treating the whole provider as free.

### Inventory result

The bootstrap catalog now contains **27 providers**. The three additions from this research pass are:

1. Vercel AI Gateway
2. Ollama Cloud
3. AgentRouter

All three remain disabled and are not AUTO candidates.

GitHub Models was deliberately not added because the service has been retired.

### Architectural conclusion

This research reinforces a central routing rule:

> **"Free" is an attribute of a provider/model/account offer at a point in time, not a permanent property of a provider name.**

The model catalog therefore needs to preserve provider-level and model-level economics independently, while runtime quota and health state determine actual eligibility.

No new provider was enabled as a result of this research. The next implementation boundary remains the AUTO Router.


## 44. Research Update — 2026-09-27 — RunAnywhere Wally / MiMo-V2.6-Pro

A current revalidation of the circulated claim about free MiMo-V2.6-Pro at 320 tok/s confirms the underlying Wally offer, while narrowing what the Gateway should record as fact.

### RunAnywhere / Wally

RunAnywhere's current public material describes Wally as a hosted OpenAI-compatible API for open models. Its Terms of Service describe Wally specifically as a hosted OpenAI-compatible chat-completions API with a fixed catalog; the service is currently a preview and its model catalog and pricing can change. cite RunAnywhere Terms of Service

The current Wally endpoint is publicly referenced as:

`https://inference.runanywhere.ai/v1`

Wally uses prepaid credits. RunAnywhere's current Terms state that every new account receives a **$5 welcome grant on first sign-in**. The grant is explicitly promotional credit, not a recurring free allowance. Requests consume the account balance at the current model price and fail when the balance is exhausted. cite RunAnywhere Terms of Service

RunAnywhere also states that production Wally uses zero data retention for prompt and completion bodies, while retaining separate usage/billing records. cite RunAnywhere Privacy Policy

### MiMo-V2.6-Pro

Xiaomi's current official MiMo documentation identifies the model as:

`mimo-v2.6-pro`

The official API is OpenAI-compatible and supports the model through Chat Completions. Xiaomi documents a 1M-token context window, 128K maximum output, streaming, tool calling, structured output and multimodal understanding. cite Xiaomi MiMo model documentation

Xiaomi also states that the model weights and technical materials are fully open-sourced and gives the lower-case model identifiers for API use. cite Xiaomi MiMo release documentation

### 320 tok/s claim

The **320 tok/s** figure is now verified as a RunAnywhere claim rather than an inferred model characteristic. RunAnywhere's public announcement says MiMo-V2.6-Pro is live on Wally and reports 320 tok/s on Wally, compared with 134 tok/s for the Xiaomi endpoint listed by Artificial Analysis at the time of the post. cite RunAnywhere MiMo-V2.6-Pro announcement

The Gateway must therefore store 320 tok/s as time-sensitive provider/model performance telemetry or a promotional claim, not as an immutable property of MiMo-V2.6-Pro.

### Economic classification

Wally should be classified as **promotional-credit**, not recurring-free.

The relevant distinction is:

- Provider: RunAnywhere Wally
- Vendor: Xiaomi
- Model: `mimo-v2.6-pro`
- Allowance: $5 promotional welcome grant for a new account
- Recurring free: No
- OpenAI-compatible: Yes
- Current model offer: Yes
- Public performance claim: 320 tok/s
- AUTO candidate in current seed: No

The model may be valuable to the Gateway's research inventory, but its promotional credit should not make it an unrestricted free AUTO candidate.

### Seed decision

A new disabled provider entry was added:

`runanywhere-wally`

It uses the verified Wally OpenAI-compatible endpoint, enables standard model discovery, references a server-side credential named `RUNANYWHERE_API_KEY`, and remains disabled with `autoCandidate=false`.

The provider catalog therefore now contains **28 providers**.

### Routing implication

Wally is particularly useful as a concrete example of the project's Provider × Vendor × Model separation:

`RunAnywhere Wally × Xiaomi × mimo-v2.6-pro`

The same model may simultaneously exist through Xiaomi's direct API and other gateways. Each route has its own economics, quota, latency and privacy characteristics. The Gateway should discover and score the route actually being used rather than treating the model name alone as the provider.

### Sources

RunAnywhere Terms of Service: https://www.runanywhere.ai/legal/terms
RunAnywhere Privacy Policy: https://www.runanywhere.ai/legal/privacy
RunAnywhere Wally: https://www.runanywhere.ai/
Xiaomi MiMo-V2.6-Pro: https://mimo.mi.com/models/en-US/mimo-v2.6-pro
Xiaomi MiMo V2.6 release: https://mimo.mi.com/docs/en-US/news/latest/v2-6
RunAnywhere MiMo-V2.6-Pro announcement: https://www.linkedin.com/posts/runanywhere_mimo-v26-pro-is-live-on-wally-the-day-after-activity-7508331869499879424-DiNj


## 45. Deferred Architecture Plan — Canonical Model Catalog and Provider Offers — refined 2026-10-12

### Status and intent

**Status: deferred plan only. No implementation code, database schema, provider configuration, or runtime behavior is changed by this entry.**

The user decided that AI-Gateway should own a canonical internal catalog of models and map each model to the providers that offer it. `models.dev` is the initial configured catalog source. It is loaded automatically during deployment and can be refreshed on demand from Admin. It is not the runtime source of truth for actual provider availability and must not be queried on normal catalog reads or by an unrequested recurring background scheduler. Future catalog sources must be supported through the source-registry/adapter design.

Dynamic discovery from configured providers remains authoritative for which provider-specific model IDs are currently exposed. Costs/economic classification are owned by AI-Gateway and must not be imported from `models.dev`.

### Repository baseline observed during plan refinement

The following components already exist on `integration/free-hosting-architecture`; this is a source inspection, not a claim that live provider/deployment validation was performed:

- `AiGateway.Domain.Models.DiscoveredModel` persists a provider-scoped record with `ProviderId`, `ModelId`, `VendorId`, `CanonicalModelId`, capabilities, economics/classification hints, discovery state, and execution protocol metadata. Its EF key is currently (`ProviderId`, `ModelId`) in `discovered_models`.
- `ModelIdentityResolver` resolves `VendorId`/`CanonicalModelId` using `VendorHint` and, for hosted gateways, heuristics that split slash/colon-delimited model IDs. These heuristics can be useful hints but are not strong enough to guarantee cross-provider model equivalence.
- `IModelCatalog` currently returns available `DiscoveredModel` records, so the current read contract is offer/provider-scoped rather than a separate canonical-model aggregate.
- `ModelCatalogSynchronizer` already reconciles provider discovery with PostgreSQL, reactivates discovered models, and marks absent models unavailable after a valid discovery result. Failed/skipped discovery does not trigger absence reconciliation.
- `AiGateway.Domain.Providers.ProviderOffer` and `provider_offers` already exist for provider/model/optional peer/network offers and economics. It has a generated GUID ID and provider/model indexes; its exact relationship to `DiscoveredModel` and the AUTO route path must be audited before altering either type.
- `tools/seed/providers.json` and `ProviderBootstrapper` already provide a provider bootstrap path. The bootstrapper inserts missing providers but does not update existing provider records.
- `docs/provider-model.md` and `docs/model-availability.md` already define the separation between provider, vendor/model identity, discovered provider offers, and operational availability.

These existing concepts mean the plan must **not** blindly add a second offer entity or a second synchronization pipeline. In particular, `DiscoveredModel` is already a provider-scoped discovery record and `ProviderOffer` is an existing economics/runtime concept; their final responsibilities and relationship must be made explicit before schema work.

### Target conceptual model

The intended conceptual distinction is:

- **Canonical Model**: one internal identity for the underlying model, independent of the serving provider. It may hold stable descriptive metadata and model-level defaults/capabilities.
- **Provider**: a configured integration/endpoint, protocol and credential reference.
- **DiscoveredModel / Provider-model association (working responsibility)**: a provider-scoped record preserving the exact external model ID and observed availability/metadata. Whether to rename it or add a separate association entity is an explicit design decision, not predetermined.
- **ProviderOffer**: retain its current meaning until the audit establishes whether it is a separate economic/peer/network offer, how it joins the provider-model association, and whether a direct FK or composite key is appropriate.
- **Economics and operational state**: internal cost rules, account quota, credentials/readiness, health/cooldown, privacy/commercial policy, and routing eligibility remain separate from canonical identity and bootstrap metadata.

The same canonical model can have several provider-scoped model IDs and offers. The manufacturer/vendor, canonical model identity, provider identity, provider-specific model ID, and economic offer must not be conflated.

### Source-of-truth and safety rules

1. `models.dev` is the initial configured source for provider/model inventory and relationships. Load it during deployment and allow explicit Admin refresh; do not make ordinary runtime reads depend on it or introduce an unrequested recurring scheduler.
2. The existing curated provider seed remains responsible for integration-specific settings such as endpoint, protocol, discovery mode, credential reference, enablement and AUTO policy. Never overwrite these settings from `models.dev`.
3. A provider found in `models.dev` is inventory, not proof that AI-Gateway supports its protocol, has credentials, can discover its models, or is allowed to route to it. Newly imported providers must not be enabled or made AUTO candidates automatically.
4. Provider discovery remains authoritative for the exact model IDs currently exposed by configured providers.
5. Do not import costs/prices or infer free status from `models.dev`. All economics and classification policies remain AI-Gateway-owned.
6. Bootstrap data is not live availability. A seeded provider/model relationship must not become executable/AUTO-eligible until the configured provider and concrete offer pass the existing readiness, discovery, capability, economics, quota, health and policy checks.
7. A missing/failed/partial source response must never be interpreted as an empty authoritative inventory or trigger deletions.
8. Discovery failure or a skipped provider must preserve last-known catalog records. Only a valid successful/empty discovery result for that provider can drive that provider's absence reconciliation under the existing lifecycle policy.
9. Never merge models solely by display name, fuzzy similarity, shared family, or a guessed slash/colon parsing rule.
10. Preserve provenance and distinguish imported/seeded, discovered, explicitly mapped, ambiguous/unresolved and currently verified information where that can be done without duplicating existing lifecycle fields.
11. Do not persist provider API secrets in seed files or model metadata. Store only credential references in provider configuration.

### Deferred implementation plan

#### Phase 0 — Baseline and dependency audit

- Verify current branch, HEAD, PR/base relationship and working tree before any future implementation.
- Inspect `DiscoveredModel`, `ProviderOffer`, `Provider`, `AiGatewayDbContext`, EF migrations/model snapshot, `ModelIdentityResolver`, `ModelCatalogSynchronizer`, `OfferCatalogSynchronizer`, catalog synchronization gate, routing eligibility/AUTO consumers, Admin catalog contracts, provider seed loader/bootstrapper and associated tests.
- Trace how `DiscoveredModel` and `ProviderOffer` are actually consumed and joined. Determine whether economics are copied into both or updated independently, and identify uniqueness/integrity guarantees.
- Compare existing provider seeds with the current `models.dev` provider IDs and the current catalog. Do not assume IDs or counts match.
- Deliver an audit/mapping table and list of gaps before deciding schema changes.

**Exit criterion:** a written current-state diagram, entity responsibility table, existing data constraints, and a no-duplicate-domain recommendation are reviewed before coding begins.

#### Phase 1 — Domain decision and identity contract

- Decide whether to introduce a canonical `Model` entity and link provider-scoped discovery records to it, or whether the current structures can satisfy the requirements without a new entity. The expected direction is a canonical `Model` entity because the user wants one model record mapped to multiple providers, but final schema is gated on Phase 0.
- Keep provider-specific external model IDs immutable as observed identifiers; do not replace them with canonical IDs in request execution.
- Define a stable canonical identity contract. Prefer a curated/explicit crosswalk or trustworthy source-provided canonical identity when available. Keep `VendorId` as descriptive namespace/ownership information, not by itself proof of equivalence.
- Review `ModelIdentityResolver` heuristics. Do not use automatic slash/colon parsing to merge canonical entities without confidence/explicit mapping. Existing values may be retained as candidate mappings, but ambiguous rows must remain separate/unresolved pending review.
- Define metadata ownership: canonical model defaults versus provider-specific overrides (capabilities, context/input/output limits, execution protocol support, availability).
- Define uniqueness and indexes, expected relationships and delete behavior. Avoid cascade deletion of canonical models merely because one provider stops serving them.
- Decide how existing `ProviderOffer` relates to a discovered provider/model association. Do not rename or repurpose it until all consumers are understood.

**Exit criterion:** an approved entity/relationship diagram, identity rules, mapping confidence policy and migration/backfill design.

#### Phase 2 — `models.dev` bootstrap contract

**Source-contract findings from the public `models.dev` documentation reviewed on 2026-10-12:**

- `/api.json` contains provider records with provider-specific model implementations; `/models.json` contains provider-agnostic model metadata; `/catalog.json` combines provider and model-only metadata.
- The source documents `canonical_model_id` on provider models that inherit from a `base_model`. This is useful explicit mapping evidence and preferable to guessing from display names, but still needs provenance and conflict handling.
- Specialized model types may be omitted by default; the API documents `?type=all` for a complete catalog. The bootstrap contract must consciously decide whether to include all types or a documented subset, rather than silently accepting the default-filtered response.
- Provider-specific payloads can include pricing/cost, endpoint/API, authentication environment-variable names, limits, and capability overrides. These fields must not be blindly mapped into AI-Gateway's provider configuration or economics.
- References: https://github.com/anomalyco/models.dev (API documentation and source schema); https://models.dev/catalog.json; https://models.dev/api.json?type=all; https://models.dev/models.json?type=all.

Implementation contract:

- Prefer evaluating `catalog.json?type=all` as the bootstrap input because it combines provider-specific implementations with provider-agnostic metadata; confirm payload size, schema shape and the exact relationship fields against a checked-in fixture before committing to it. If the combined payload proves redundant or too costly to maintain, use `api.json?type=all` plus `models.json?type=all` with an explicit join contract instead.
- Use an **allowlist of fields** to import. Never import source cost/pricing fields, API endpoints, auth environment variable names, enablement, credentials, discovery settings or AUTO policy. A denylist alone is too fragile when the upstream schema evolves.
- Import provider/model inventory and source relationships, preserving source provider IDs and exact source model IDs. Maintain an explicit crosswalk from source provider IDs to AI-Gateway provider IDs; unmatched providers remain inventory-only and must not be silently created as configured integrations.
- Treat `canonical_model_id` as high-value source evidence. Store the source value and provenance, but route it through the canonical identity/conflict policy. Conflicting canonical IDs, missing values or inconsistent source relationships must become unresolved mapping cases, not automatic merges.
- Keep the distinction between a provider-agnostic model record and a provider's concrete implementation. Provider overrides in the source must not be promoted to universal canonical facts without an explicit precedence rule.
- Inspect the actual payload for duplicate model identities, aliases, model type coverage, nullable/optional fields, source update/version signals and any schema/version marker. Do not assume that a filename or endpoint name alone guarantees a stable schema.
- Validate the full snapshot/schema before applying changes; importer should be deterministic, idempotent, cancellable, and produce a reviewable summary including added/updated/unchanged/unmapped/conflicting records.
- Preserve provenance (source endpoint, source provider/model identifiers, import timestamp, snapshot hash and any upstream version/update marker available) as needed for traceability.
- Ensure a malformed response, timeout, unexpected schema, partial download or source outage aborts the import without removing or overwriting existing data. Require an explicit successful complete-snapshot validation before treating absent source records as candidates for retirement.
- Imported provider inventory must not mutate manually configured base URLs, protocol, discovery mode, credentials, enabled state, economic policy or AUTO candidate state.

**Exit criterion:** a versioned fixture/schema contract, explicit import-field allowlist, repeatable import diff, source-to-internal ID crosswalk, failure-safe behavior and a documented decision on model-type coverage.

#### Phase 3 — Existing catalog backfill and migration

- Prepare a dry-run report mapping current `discovered_models` records to proposed canonical models.
- Backfill only records with sufficiently trustworthy identity. Use explicit known mappings first; treat resolver-derived mappings as candidates until validated.
- Preserve all provider-specific records, external IDs, state, capabilities, protocol metadata, and economics/offer records during migration.
- Do not collapse two records into one provider-scoped row; canonical identity and provider-model association are different grains.
- Resolve collisions and ambiguous mappings in a report rather than silently choosing a winner.
- Make migration/replay behavior safe and provide a rollback/recovery strategy appropriate to the EF migration and deployment process.
- Validate row counts, uniqueness, foreign keys, unmapped records and route-candidate parity before switching consumers.

**Exit criterion:** deterministic dry-run/backfill, no unexplained data loss, and verified preservation of the existing catalog and route associations.

#### Phase 4 — Discovery and reconciliation integration

- Evolve the existing discovery/reconciliation pipeline; do not create a second synchronizer just for canonical models.
- For each provider discovery response, reconcile by provider-scoped exact external model ID, then attach or create the canonical model using the explicit identity policy.
- Create a new canonical model when it is genuinely new; if its identity is ambiguous, preserve the discovered provider record and mark the canonical mapping unresolved rather than merging by name.
- Update observed metadata and provider-specific overrides without overwriting internal economics, credentials, quota, health, or curated configuration.
- Keep discovery protocol independent from inference protocol; provider-specific discovery adapters remain supported.
- Preserve current behavior that failed/skipped discovery cannot mark all provider models unavailable.
- Use a deliberate absence/retirement policy; a model missing from one valid discovery result becomes unavailable for that provider association, not deleted globally from the canonical model catalog.
- Ensure a model reappearing at the same provider-specific ID reactivates the existing association and preserves canonical identity.

**Exit criterion:** existing catalog synchronization contract remains stable while canonical model/provider association is correct across new, missing, changed and reappearing models.

#### Phase 5 — Internal economics, eligibility and AUTO integration

- Keep cost/economic mapping internal and independently editable/maintainable.
- Associate economics with the correct grain: provider account/provider-model offer and, where needed, peer/network route. Do not assign a single universal cost to a canonical model if providers charge differently.
- Represent unknown economics explicitly; zero or missing numeric values must not automatically mean free.
- Keep recurring-free, promotional/starter credit, plan-included, paid and unknown distinctions consistent with current domain enums/policies; account quota is runtime state, not static model metadata.
- Continue evaluating concrete provider-specific offers for credential readiness, observed availability, execution protocol/capabilities, commercial/privacy policy, quota and health/retirement.
- Canonical model identity may help grouping and selection, but must not by itself make a route eligible.
- Do not introduce surprise paid fallback or weaken the existing pre-output fallback/streaming rules.

**Exit criterion:** eligibility diagnostics and AUTO use the same offer-level state; canonical grouping does not change route safety or economic policy.

#### Phase 6 — Admin/read model integration

- Define whether the Admin catalog groups canonical models and nests provider offers, while preserving an offer-level diagnostic view.
- Show which providers offer a model, each provider's external model ID, discovery state, capabilities/overrides, economic policy, quota/health and AUTO eligibility.
- Explain why a canonical model may exist in the catalog but have zero currently eligible offers.
- Keep API contracts and Admin UI in sync; avoid duplicating catalog logic in UI code.
- Avoid introducing client-side JavaScript changes as part of this task.

**Exit criterion:** a canonical model is displayed once with its provider offers, and operators can still diagnose each concrete route independently.

#### Phase 7 — Tests, rollout and acceptance

- Unit tests for canonical identity, explicit cross-provider mapping, ambiguous/unmapped identities, provider-specific external IDs, uniqueness and metadata override precedence.
- Bootstrap tests for idempotency, source ID mapping, duplicates, missing fields, schema changes, partial/malformed snapshots, source outage and no unintended removal.
- Migration/backfill tests for legacy rows, collisions, ambiguous mappings, data preservation and repeatability.
- Discovery tests for new/current/missing/reappearing models, failed/skipped providers, provider-specific IDs, capability changes and explicit empty catalogs.
- Economics tests proving that no `models.dev` prices are imported, unknown is not treated as free, and seed/discovery cannot overwrite internal policy.
- Integration tests from catalog → offer eligibility → AUTO selection and pre-output fallback, including existing streaming behavior.
- Run focused tests first, then the required full CI/build/architecture validation. Real credential-dependent live-provider checks remain in the separately deferred validation phase.
- Prefer staged rollout: migration/backfill dry-run → compare old/new catalog outputs → shadow/read-only parity → switch catalog consumers → remove obsolete paths only after parity is demonstrated.

### Execution backlog and dependency gates — planning refinement 2026-10-12

This backlog makes the phases schedulable and reviewable without authorizing implementation. Each work package must produce its listed artifact and pass its gate before dependent work begins. Work packages are ordered by dependency, not estimated duration.

| ID | Work package | Depends on | Required output | Acceptance gate |
|---|---|---|---|---|
| W0 | Reconfirm repository baseline | None | Branch/HEAD/PR snapshot; changed-file inventory; working-tree and CI status available from the authorized environment | Correct branch and PR relationship are confirmed; no unrelated changes are overwritten |
| W1 | Trace current catalog and routing data flow | W0 | Entity responsibility matrix; relationship/consumer diagram; inventory of migrations, keys, indexes, synchronizers, API contracts and AUTO consumers | Every current read/write path for `DiscoveredModel` and `ProviderOffer` is identified; unknown consumers are recorded as blockers |
| W2 | Build source schema and identity crosswalk | W0 | Checked-in representative `models.dev` fixtures; source field allowlist proposal; provider-ID crosswalk; canonical mapping/conflict report | Field ownership and canonical identity evidence are explicit; ambiguous or unmatched mappings are not silently resolved |
| W3 | Approve target domain contract | W1, W2 | Proposed ER diagram; canonical identity rules; ownership/precedence matrix; uniqueness/index decisions; lifecycle and delete policy | Explicit decision on whether to add a canonical `Model` entity and how it relates to existing `DiscoveredModel` and `ProviderOffer`; no duplicate responsibilities |
| W4 | Specify bootstrap importer | W2, W3 | Import input contract; deterministic transformation rules; dry-run output format; idempotency and failure semantics; audit/provenance fields | Import scope excludes prices and integration secrets/configuration; partial or invalid snapshots cannot mutate persisted inventory |
| W5 | Specify migration/backfill | W3 | Dry-run mapping design; collision/unmapped report; row-count and referential-integrity checks; recovery/rollback procedure | No provider-specific rows or offers are collapsed; all destructive/ambiguous changes are identified before migration |
| W6 | Specify discovery and economics integration | W3, W5 | Discovery reconciliation state diagram; economics ownership matrix; offer-level eligibility inputs/reasons; absence/retirement rules | Failure/skip, valid empty discovery, missing model and reappearing model are distinct cases; canonical identity alone never enables routing |
| W7 | Specify Admin and API transition | W3, W6 | API/read-model compatibility plan; grouped canonical-model and per-offer diagnostic contract; consumer migration inventory | Operators can see provider-specific IDs and why each offer is or is not eligible; old consumers have a parity/switch plan |
| W8 | Define implementation and rollout test matrix | W4, W5, W6, W7 | Test matrix mapped to risks and acceptance criteria; staged rollout/rollback checklist; deferred live-validation checklist | Every critical safety rule has a test; rollout has observable parity checks and a clear stop/rollback condition |

#### Decision gates

1. **Gate A — Repository facts:** do not choose a schema until W1 has traced real consumers, writes, keys, migrations and joins.
2. **Gate B — Identity evidence:** do not auto-link records until W2/W3 define acceptable evidence and conflict handling. Source `canonical_model_id` is evidence, not permission to ignore contradictory mappings.
3. **Gate C — Import safety:** do not persist bootstrap changes until W4 defines complete-snapshot validation, allowlisted fields, dry-run review and no-delete behavior for source failures.
4. **Gate D — Data preservation:** do not switch catalog consumers until W5 demonstrates preserved provider records/offers and explains every unmapped row or collision.
5. **Gate E — Routing parity:** do not change AUTO selection until W6/W7 show offer-level eligibility parity, including economics, quota, health, protocol/capabilities and existing fallback/streaming constraints.
6. **Gate F — Rollout readiness:** do not remove legacy paths until W8 verifies the new read model against the current behavior and the rollback path is documented.

#### Cross-cutting deliverables

- **Field ownership matrix:** for each imported/source, canonical, provider-specific, economic and runtime field, identify its owner, update source, precedence and whether it may affect routing.
- **Identity decision table:** specify outcomes for exact explicit mapping, source canonical ID, curated override, missing mapping, conflicting mapping, and heuristic-only similarity. Heuristic-only similarity must not auto-merge.
- **Provider mapping status:** distinguish at least `Mapped`, `Unmapped`, `Ambiguous` and `Conflict`; keep these as proposed import/mapping states until the domain audit decides whether existing types can represent them without duplication.
- **Import report:** include source/snapshot identity, records read, added/updated/unchanged, provider IDs not crosswalked, model mappings unresolved/conflicting, validation failures and whether persistence occurred.
- **Operational eligibility explanation:** return stable reason codes for unavailable credentials/configuration, undiscovered/unavailable model, unsupported execution capability, disallowed economics, exhausted/unknown quota where policy requires blocking, unhealthy/cooling-down provider, and explicit policy exclusion. Reuse existing domain conventions where available instead of inventing duplicate enums.
- **Out-of-scope validation:** live credentials, quota measurement against real accounts, provider endpoint calls requiring API keys, and production deployment remain deferred. Do not report these as passed based on fixtures or unit tests.

#### Planning completion criterion

The plan is ready to move from documentation into implementation only when W0–W3 have produced reviewable artifacts and Gate A/B decisions are explicit. Implementation still requires a separate explicit user instruction; until then, these work packages remain planning tasks and no code/schema/runtime changes are authorized.

### Success criteria

- One canonical internal model can map to multiple providers without duplicating the canonical identity.
- Each provider offer retains its exact upstream model ID and independent availability/economics.
- Existing `DiscoveredModel`, `ProviderOffer` and provider seed responsibilities are clarified, not duplicated.
- `models.dev` is the initial configured catalog source, refreshed during deployment and on demand; normal runtime reads remain independent of the external source.
- Dynamic discovery remains authoritative for provider-specific model availability.
- Costs are not imported from `models.dev` and cannot be overwritten by bootstrap/discovery.
- Seeded inventory alone never makes an offer eligible for AUTO.
- Failed/partial imports or discovery do not cause accidental removals.
- Existing provider health, quota, fallback, streaming and deployment behavior is preserved.
- All migrations/tests/CI pass; no secrets, unrelated branch changes, or VS Code extension modifications are introduced.

### Retry and failure policy

- If the source endpoint/schema is unavailable or invalid: abort the import transaction, preserve current catalog state, record the failure, and retry later.
- If canonical identity is ambiguous: do not merge; preserve provider-scoped records and produce a mapping-review item.
- If migration/backfill reports collisions or unexpected count changes: stop before switching consumers; inspect the mapping and correct the plan/data, then rerun dry-run.
- If provider discovery fails or is skipped: preserve last-known records and do not reconcile absence for that provider.
- If a valid discovery omits a model: mark that provider association unavailable under the existing policy; do not delete the canonical model or other providers' offers.
- If tests/CI fail: inspect full failure context, fix the root cause, rerun focused tests and then the required validation set. Never bypass failing checks or report unexecuted checks as passed.

### Execution guardrails

This is a future plan, not permission to begin implementation. On a future explicit request to execute, start with Phase 0 on the explicitly authorized working branch and verify current branch/PR state before changing anything. The last verified state during this refinement was `integration/free-hosting-architecture` at commit `a14cc33f44c260e6599fce67f67bc0d7390e4df0`, with PR #13 open against `foundation/architecture`; this status is a snapshot, not a promise that it remains current. Do not assume `main`, merge/rebase, alter extension source, run real credential-dependent provider checks, or change unrelated deployment behavior without explicit authorization.

### Catalog sources registry and extensible ingestion — planning refinement 2026-10-12

The catalog architecture must not hard-code `models.dev` as its only possible source. Future sources may provide provider inventory, model metadata, provider/model relationships, or other catalog information. Treat catalog sources as configurable domain records and source-specific ingestion adapters, subject to the repository/domain audit before selecting exact entities or schemas.

Requirements:

- Introduce the concept of a **Catalog Source** registry in the design. Each source record should identify the source, its kind/adapter, configuration needed to retrieve its data, enabled/disabled state, last attempt and last successful load, execution status, and source-specific provenance. Store secrets separately and reference them securely if a future source requires credentials.
- `models.dev` is the initial configured source, not a permanent architectural singleton. The same orchestration and reconciliation pipeline must support additional catalog sources without duplicating importer/synchronizer logic.
- Keep source-specific retrieval and parsing behind a reusable adapter/contract; normalize into an internal ingestion representation before applying domain reconciliation. Do not let source-specific schemas leak through all catalog consumers.
- A source may contribute provider inventory, model metadata, provider-specific model implementations/IDs, or explicit identity mappings. Define supported contribution types and field ownership/precedence before enabling each source.
- Track provenance per imported/mapped fact as needed (source identity, source record IDs, load/snapshot identifier and timestamp). Where multiple sources disagree, apply explicit field-level precedence or mark a conflict for review; do not let the last source to run blindly overwrite everything.
- Refresh one source independently on demand from the Admin UI, and keep the deploy bootstrap policy explicit. The initial deploy should load the required baseline source(s); subsequent sources must be addable without requiring a code change to the orchestration flow, although a new adapter may require implementation.
- Each source refresh must be idempotent, observable, protected against concurrent runs for the same source, and failure-safe. Invalid, incomplete, or unavailable source data must not trigger deletion or destructive reconciliation.
- Preserve manual provider/model entries as a first-class input path. Source ingestion must not silently claim ownership of manually maintained fields or erase records merely because they are absent from one source.
- Distinguish the **catalog source registry** from **provider integrations** and **provider discovery**. A catalog source supplies reference/inventory data; a provider integration is configured to execute requests; discovery observes what that integration currently exposes. These concepts may overlap in a particular implementation but are not interchangeable.
- The Admin experience should expose catalog sources and their load status/history, plus source-specific refresh where enabled. Provider/model manual registration and the existing per-provider model-discovery action remain separate workflows.
- Do not assume that every source is an API or that every source offers authoritative live availability or pricing. Model source capabilities and supported contribution types explicitly; never infer that a catalog entry is executable or free solely because it appears in a source.

Proposed conceptual flow:

`Catalog Source Registry → Source Adapter → Validated/Normalized Snapshot → Identity & Field-Ownership Reconciliation → Internal Catalog → Provider Offers / Operational Discovery / Eligibility`

Acceptance criteria for the future implementation plan:

1. `models.dev` is represented as a source configuration, not embedded as a special case across the domain.
2. A second source can be introduced by adding/configuring its adapter and field/identity mapping, without redesigning the core reconciliation orchestration.
3. Conflicting source facts are resolved by documented field ownership/precedence or surfaced for review.
4. Manual catalog entries and provider integration configuration survive refreshes.
5. Per-source status, last successful load, errors and change summary are visible and persisted.
6. Source outage, malformed payload, partial snapshot and repeated refresh tests prove no unintended deletion or overwrite.
7. Existing provider discovery, offer economics, AUTO eligibility and fallback semantics remain independent and unchanged unless separately approved.

This is a planning refinement only. It does not authorize implementation or pre-judge whether the repository needs a new entity; the existing domain, migrations and consumers must be audited first.

### Execution sequencing — catalog plan before consolidated real-world validation — 2026-10-12

The user wants the catalog/source-registry plan to be scheduled for implementation **on the current `integration/free-hosting-architecture` branch before the final phase of real-world validation**. This is a sequencing decision, not a request to start implementation immediately.

Required order:

1. Continue the current branch's planned architecture/consolidation work and verify the repository baseline before each execution session.
2. Complete the catalog/source-registry repository audit and design gates (existing entities, migrations, consumers, seed/bootstrap, discovery, offers, AUTO and Admin/API contracts).
3. Implement the approved catalog plan on `integration/free-hosting-architecture`: deploy-time bootstrap using the configured baseline source (`models.dev` initially), source-specific Admin refresh/status/history, reusable ingestion/reconciliation, manual provider/model registration, per-provider model discovery, and offer/economics/eligibility integration as justified by the audit.
4. Validate implementation without real provider credentials first: unit tests, checked-in fixtures, deterministic importer/reconciliation tests, migration/backfill dry-runs, failure/partial-snapshot tests, API/Admin tests, existing routing/fallback/streaming regression tests, build and CI. Do not claim external integration behavior is validated by these tests.
5. Consolidate **new real-world validations into one explicitly scheduled later phase**, after the catalog implementation and automated checks are complete. That phase may include real API-key/credential checks, actual provider endpoint and discovery calls, live quota/availability behavior, production deployment/startup, and other tests that require real accounts or external services. Keep these checks deferred until that phase and report each result distinctly.
6. If automated tests or CI fail before the real-world phase, investigate and correct root causes on the current branch, rerun focused tests and the full required validation set. Do not postpone deterministic failures to the real-world phase or use real credentials as a substitute for automated coverage.

Sequencing guardrails:

- Keep planning and subsequent implementation work on `integration/free-hosting-architecture` unless the user explicitly changes the target branch.
- Do not begin the implementation solely because this sequencing decision was recorded; wait for the user's explicit instruction to start the implementation work.
- Do not merge/rebase or change the PR base, do not alter unrelated deployment/extension behavior, and do not run real credential-dependent tests before the consolidated real-world phase without explicit authorization.
- Before implementation, refresh the actual branch/HEAD/PR/worktree state; historical SHAs in this memory are snapshots, not current-state guarantees.
- Preserve a checklist separating automated/local validation from deferred real-world validation, so the latter can be executed as one deliberate phase without losing test coverage.

Acceptance criterion for sequencing: the catalog plan is implemented and passes fixture-based, automated and CI validation on the current branch before the project enters the consolidated real-world validation phase; all tests requiring real credentials or external production access remain explicitly deferred to that later phase.

### Catalog plan finalization and workflow-integration gate — 2026-10-12

This section consolidates the plan into reviewable work packages and defines when it may be incorporated into the project's execution workflow. The current decision is to **finish and validate the plan first**. This section does not authorize implementation or changes to GitHub Actions/deployment workflows yet.

#### Architectural baseline to preserve

The current branch documentation already establishes important boundaries:
- `docs/provider-model.md`: provider integrations are configuration-driven; a standard OpenAI-compatible provider should be registerable without code deployment; provider discovery yields provider-scoped model records; provider, vendor/canonical model identity, and concrete provider offer are distinct.
- `docs/model-availability.md`: operational availability is the `Model × Provider offer` view; discovery is an explicit synchronization operation; persisted state is consumed by Admin/routing; discovered does not mean usable; economics, quota, credentials, health, capability and policy determine eligibility.
- Existing persistence includes `DiscoveredModel`/ `discovered_models`, and existing `ProviderOffer`, seed/bootstrap and discovery/reconciliation responsibilities must be audited before new entities or parallel synchronizers are proposed.

The new source registry must extend these principles rather than replace them. A catalog source is not a provider integration, and neither one is the same as a discovered provider/model offer. The exact entity/schema decision remains gated by repository audit.

#### Scope to include in the eventual implementation plan

1. **Extensible catalog-source registry**
   - Treat `models.dev` as the initial configured source, not a hard-coded singleton.
   - Support source identity/type, adapter/configuration reference, enabled state, contribution capabilities, last attempt, last successful load, status, provenance and execution history.
   - Keep credentials/secrets out of catalog metadata; reference a secret securely only if a future source requires authentication.
   - Use source adapters plus a common validated/normalized ingestion contract. Adding a source may require an adapter and mapping, but must not require rewriting the core reconciliation orchestration.

2. **Deploy-time bootstrap and refresh**
   - Define the bootstrap stage after schema/migrations are ready and before the deployment is considered initialized.
   - Use the same application-level import/reconciliation service for deployment bootstrap and Admin-triggered refresh; do not duplicate import logic in a workflow script.
   - Make it idempotent, observable, safe to retry, and protected from concurrent runs for the same source.
   - Decide explicitly whether first deployment fails, retries, or can proceed in a degraded state if the baseline source is unavailable; a refresh on an already initialized system must preserve the last known-good catalog when retrieval/validation fails.
   - Define source snapshot completeness/schema validation and transaction boundaries before applying updates. Absence in a failed, partial, malformed or untrusted snapshot must never cause mass retirement/deletion.
   - Do not call the external source independently from every API replica at startup. Use a deliberate single bootstrap/job/migration-stage mechanism appropriate to the actual deployment topology.

3. **Field ownership, identity and reconciliation**
   - Establish an explicit allowlist of fields each source may own; use field-level precedence when sources disagree.
   - Preserve exact source provider/model identifiers and provenance. Treat source canonical identity fields as evidence subject to the identity/conflict policy, not unconditional permission to merge.
   - Distinguish `Mapped`, `Unmapped`, `Ambiguous` and `Conflict` outcomes if the domain audit confirms these do not duplicate existing states.
   - New source records must not silently create fully configured provider integrations or set credentials, endpoints, protocol, enablement, discovery settings, economic policy or AUTO eligibility.
   - Preserve manually created provider/model records and fields not owned by the refreshed source. Do not delete a manual record because it is absent from one catalog source.
   - Make the import report deterministic and reviewable: read, added, updated, unchanged, skipped/unmapped, ambiguous/conflicting, source/snapshot identity, duration, outcome and whether persistence occurred.

4. **Manual provider/model workflow**
   - Keep manual provider registration a first-class path independent of catalog sources.
   - After registering a provider, allow an administrator to trigger the existing provider-specific model discovery workflow.
   - Reconcile the returned exact upstream model IDs into the existing provider-scoped discovery records and link canonical identity only according to the approved identity policy.
   - Do not require the provider to exist in `models.dev` or any other catalog source.
   - Keep the source refresh action separate from the existing provider/model discovery action. They answer different questions and must have distinct status/result messages.

5. **Offers, free classification and routing**
   - Reuse/audit the existing `ProviderOffer`, economics, classification and AUTO eligibility paths; do not create a second offer table/synchronizer without evidence that the current domain cannot support the required grain.
   - A model/catalog entry does not prove a provider offers it, that credentials work, that quota remains, or that it is free.
   - Model free access at the correct offer/account/source grain. Distinguish recurring-free, promotional/starter credit, plan-included, paid and unknown according to existing conventions. Unknown is not free; do not infer current free eligibility solely from `models.dev` metadata or a published model price.
   - Keep capabilities, exact execution ID, protocol compatibility, quota, health, policy and existing pre-output fallback/streaming semantics authoritative for execution eligibility.

6. **Admin/API and observability**
   - Provide a catalog-source list/detail view with enablement, source type/contribution scope, last attempt, last successful load, status, history and per-source refresh where allowed.
   - Show a clear summary and actionable errors after refresh; avoid implying success if validation failed before persistence.
   - Preserve separate views/actions for source refresh, manual provider/model maintenance and provider-specific discovery.
   - Explain why a canonical model can exist while having zero eligible offers.
   - Keep API contracts, Admin read models and routing diagnostics aligned; avoid duplicating domain logic in the UI and avoid introducing unrelated JavaScript work.

7. **Persistence, migration and compatibility**
   - Audit current entities, migrations, unique keys/indexes, foreign keys, deletion behavior, consumers and provider seed/bootstrap before selecting exact tables.
   - Produce a dry-run/backfill report for existing records and offers; preserve provider-scoped IDs, status, capability/protocol metadata and economics.
   - Report identity collisions and ambiguous rows rather than silently choosing a winner.
   - Define recovery/rollback and verify row counts, referential integrity, uniqueness and current routing-candidate parity before switching consumers.
   - Do not add a duplicate canonical model, source registry, offer entity or synchronizer until the audit demonstrates the need and the ownership contract is approved.

#### Work packages and decision gates

| Gate | Work package | Required deliverable | Exit condition |
|---|---|---|---|
| A | Repository and workflow baseline | Current branch/HEAD/PR, worktree, relevant migrations/entities/services/tests, existing CI and deployment workflow map | Facts verified on the current branch; no design based on stale assumptions |
| B | Existing domain/data-flow audit | Entity/relationship map and traced reads/writes for seed, discovery, `DiscoveredModel`, `ProviderOffer`, economics, AUTO and Admin | All current ownership and consumers are known or recorded as explicit blockers |
| C | Source and identity contract | Source capability matrix, allowlist, normalized ingestion contract, identity/crosswalk/conflict rules, provenance model | Multiple-source behavior and field-level precedence are explicit |
| D | Reconciliation and deployment semantics | Idempotency, transaction, concurrency, complete-snapshot validation, first-deploy outage policy, refresh failure/retry and retirement rules | No ambiguous destructive behavior; first-run and subsequent-run failure semantics are decided |
| E | Manual and operational workflows | Provider registration → provider-specific discovery → offer reconciliation; separate catalog-source refresh path | New/manual providers work independently of all catalog sources |
| F | Economics and routing contract | Ownership matrix for offer economics/free state and eligibility reason codes | No catalog import can accidentally make an offer free or AUTO-eligible |
| G | Admin/API contract | Screens/actions, status/history fields, request/result/error contracts and authorization boundaries | Operations are understandable, auditable and separate by purpose |
| H | Migration and compatibility | Dry-run/backfill plan, rollback/recovery, row-count and routing-parity checks | Existing provider offers and routing behavior can be preserved |
| I | Automated validation and CI | Risk-to-test matrix, fixtures, failure tests, integration/regression tests and required CI checks | Every critical invariant has a deterministic test; CI is green |
| J | Workflow incorporation review | Proposed edits to the project's execution checklist and, separately, deployment workflow if required | User reviews and approves the final plan; workflow changes are scoped and sequenced explicitly |
| K | Consolidated real-world validation | One checklist for real credentials, external provider calls, live discovery/quota/availability and production/deployment checks as applicable | Automated/local validation is already green; live checks are run and reported separately |

#### Required automated test matrix

Before the consolidated real-world phase, test at least:
- first successful import; repeated identical import; additions; changed metadata; unchanged fields; source records removed from a complete valid snapshot;
- timeout, HTTP/source failure, invalid JSON/schema, missing required fields, truncated/partial snapshot, explicit valid empty catalog, and recovery on the next run;
- multiple sources providing the same provider/model; conflicting field values; missing/ambiguous/conflicting identity; source precedence and provenance;
- manually registered provider/model survives every unrelated source refresh;
- a provider absent from all catalog sources can still be registered and discovered; provider-specific exact model IDs are preserved;
- source inventory does not automatically enable/configure a provider, imply credential readiness, mark an offer free, or make it eligible for AUTO;
- concurrent refresh requests, cancellation, retries, transaction rollback, audit history and accurate status/counters;
- migration/backfill collision and rollback paths, row counts, API/Admin compatibility, AUTO candidate parity and existing fallback/streaming regressions;
- startup/deploy bootstrap sequencing against the actual production topology, without requiring real provider keys for source-import fixture tests.

Tests requiring live provider credentials or production infrastructure are explicitly **not** considered passed by fixture-based tests.

#### Workflow incorporation rule

After Gates A–I are reviewed and accepted, prepare the concrete workflow changes for review. Distinguish two different targets:
- **Project execution workflow:** schedule this catalog plan after the current architecture/consolidation work and before the consolidated real-world validation phase.
- **Deployment workflow:** only if the repository audit confirms it is needed, add an explicit catalog bootstrap step after database schema/migrations and before declaring initialization complete. Reuse the application service, avoid duplicate import logic, and document behavior for first-deploy source outage and repeated deployment.

Do not modify either workflow until the plan is validated and the user explicitly approves incorporation. Incorporating the plan into the workflow is not the same as starting implementation. When implementation is later authorized, work on `integration/free-hosting-architecture`, re-confirm its current HEAD/PR/worktree, and keep unrelated changes out of scope.

#### Consolidated real-world validation boundary

Keep all deterministic code/test/CI validation in the implementation phase. Group only tests that genuinely require real credentials, live external provider endpoints, real quotas/availability, production secrets, GHCR publication or production startup into the later real-world validation phase. Each check must name prerequisites, expected result, evidence captured, cleanup/retry procedure and pass/fail status. Never report a live check as successful unless it was actually executed.

#### Plan completion criteria

The plan is considered ready for workflow incorporation only when:
- Gates A–H have explicit, reviewable decisions and no unresolved destructive/identity/field-ownership behavior;
- Gate I maps each critical requirement to automated tests and required CI checks;
- first-deploy outage behavior and multi-source conflict policy are explicit;
- manual provider/model registration is independent of catalog source membership;
- the boundary between catalog metadata, provider integration, discovered offer, free economics and AUTO eligibility is documented consistently with existing repository docs;
- workflow edits are proposed separately from code/schema implementation and explicitly approved by the user.

**Current state:** planning refinement only. The current branch and PR were rechecked on 2026-10-12: `integration/free-hosting-architecture`, PR #13 open against `foundation/architecture`, head `0dba6b8df7dd4b5e639c36ca3dab2b392f6c7bdc` at the time of this note. This is a snapshot, not a guarantee of current state. No implementation, schema, or deployment workflow changes are authorized by this plan entry.

### Finalized `models.dev` plan and general-planning handoff — 2026-10-12

This section is the consolidated plan for the `models.dev` work. It supersedes earlier wording in Section 45 that described the source as a one-time import only. It incorporates the later decisions about deploy-time loading, Admin refresh, future catalog sources, manual provider/model registration, and sequencing before consolidated real-world validation.

**Current state:** plan finalized for inclusion in general project planning; implementation and workflow edits are not yet authorized. Work remains on `integration/free-hosting-architecture`.

#### A. Confirmed source contract

The current official `models.dev` README documents:
- `/api.json`: provider records with provider-specific model implementations;
- `/models.json`: provider-agnostic model metadata;
- `/catalog.json`: combined provider and model metadata;
- `?type=all` on these endpoints to include the complete model-type catalog;
- `canonical_model_id` in generated `api.json` and `catalog.json` entries when provider models reference canonical lab/model metadata through `base_model`.

Official source reference: https://github.com/anomalyco/models.dev (README/API and schema documentation).

The implementation must check these claims against a checked-in representative fixture and schema/contract test. The current source documentation is evidence for the design, not a substitute for testing the actual payload during implementation.

**Initial input choice:** evaluate `https://models.dev/catalog.json?type=all` as the preferred first input because it combines provider-specific implementations with provider-agnostic metadata. Before implementation is approved, capture a representative versioned fixture and verify payload shape, size, required/optional fields, type coverage, canonical identity fields and provider/model relationships. If the combined payload is unsuitable, document the reason and use `api.json?type=all` plus `models.json?type=all` with an explicit, tested join contract. Do not silently switch endpoint contracts.

#### B. Required behavior

1. **Deployment bootstrap:** after database schema/migrations are ready, execute an explicit application-level catalog bootstrap/reconciliation step using the configured baseline source. Do not make every API replica independently download and import the source during startup.
2. **Admin refresh:** provide a source-specific refresh action using the same application service and reconciliation rules as deployment bootstrap. Display last attempt, last successful load, status, duration, change counts and actionable failure details.
3. **Extensible source registry:** represent `models.dev` as the initial configured catalog source, not a hard-coded singleton. Future sources use a source-specific adapter and field/identity mapping, feeding the same validated/normalized ingestion and reconciliation pipeline.
4. **Manual catalog maintenance:** administrators can register providers and models that do not appear in `models.dev` or any other catalog source. Such entries are first-class records and must survive unrelated source refreshes.
5. **Provider-specific discovery:** after a provider is registered/configured, the administrator can trigger the existing provider model-discovery operation independently. Discovery reconciles the exact model IDs exposed by that provider. It is a separate action from catalog-source refresh.
6. **Offers and free access:** provider/model catalog metadata, provider integration configuration, discovered provider/model records, economic offers and runtime eligibility remain separate concepts. The existing offer/economics path must be audited and reused rather than duplicated.
7. **Normal operation:** persisted catalog data is used for reads. Runtime requests, catalog reads and routing do not require a live `models.dev` request.

#### C. Field ownership and identity

- Use an explicit source-field allowlist and normalized ingestion contract. Keep source-specific schemas inside adapters.
- Import the provider/model inventory, stable source IDs, documented provider/model relationships, descriptive metadata and canonical identity evidence that the approved contract explicitly supports.
- Preserve source provider IDs and exact provider-specific model IDs. Maintain explicit source-to-internal mappings; unmatched provider records remain inventory-only, not automatically configured provider integrations.
- Use `canonical_model_id` as mapping evidence when present, but apply the AI-Gateway identity/conflict policy. Missing, contradictory or ambiguous identity must be reported, not guessed from names, families, slash/colon parsing or fuzzy similarity.
- Define source precedence per field. A source refresh updates only fields owned by that source and must not overwrite manually curated values without an approved precedence rule.
- Do **not** import `models.dev` prices/costs into AI-Gateway economic policy or infer free eligibility from source pricing. Any future use of source pricing as informational metadata requires a separate explicit decision and must not affect AUTO by itself.
- Never import source endpoint URLs, auth environment-variable names, secrets, credentials, provider protocol, enabled/discovery state or AUTO policy into operational provider configuration.
- Preserve provenance for source-derived facts: source ID, source record IDs, snapshot/load identifier, timestamp, and source version/hash when available.
- Keep provider-specific overrides separate from provider-agnostic model metadata.

#### D. Reconciliation and failure behavior

- Import is deterministic, idempotent, reviewable and safe to retry.
- Validate the full downloaded snapshot and its expected schema/relationships before persistence. Treat malformed, truncated, partial, unexpected or unavailable source responses as failed loads, not empty catalogs.
- Apply a validated snapshot transactionally where the persistence design permits; do not expose a half-applied catalog.
- Never delete a provider/model/manual record simply because it is absent from one source. Source-specific retirement requires a validated complete snapshot, explicit source ownership and a documented retirement policy. Provider discovery continues to govern the availability of a configured provider's concrete model IDs.
- Prevent overlapping refresh operations for the same source, while making cancellation and retry behavior explicit.
- First-ever bootstrap: retry transient source failures within a bounded policy; if no valid baseline can be loaded and no last-known-good catalog exists, fail the bootstrap step clearly rather than pretending initialization succeeded.
- Subsequent deployment or Admin refresh: if the source is unavailable or invalid, preserve the last-known-good catalog and report a failed/degraded refresh. Do not block ordinary runtime reads or destroy the catalog because an external source failed.
- Persist a run summary with outcome, started/completed timestamps, source/snapshot identity, records read, inserted, updated, unchanged, unmapped, ambiguous/conflicting, and whether changes were committed. Reuse existing status/audit conventions if the repository already provides them.

#### E. Administrative experience

The source registry view should show, per source:
- source name/type, enabled state and supported contribution types;
- last attempt, last successful load, current/last status and execution history;
- last change summary and actionable errors;
- a refresh action when the source supports manual refresh.

Keep distinct workflows/actions for:
- **Refresh catalog source** — import reference/inventory data from `models.dev` or another registered source;
- **Discover provider models** — query a configured provider's own discovery interface;
- **Manual provider/model maintenance** — create or edit records not supplied by external sources.

A catalog entry is not proof of live availability, working credentials, supported inference protocol, free access or AUTO eligibility. The Admin UI must preserve this distinction and expose existing offer-level eligibility reasons.

#### F. Required implementation work packages

| ID | Work package | Output / acceptance criterion |
|---|---|---|
| M0 | Baseline recheck | Verify current branch/HEAD/PR/worktree and relevant CI before work; no stale assumptions |
| M1 | Domain/data-flow audit | Trace current Provider, DiscoveredModel, ProviderOffer, migrations, keys, joins, seed/bootstrap, discovery, economics, AUTO and Admin consumers; document responsibilities before adding entities |
| M2 | Source fixture and schema contract | Check in representative source fixture; validate `catalog.json?type=all` shape, type coverage, canonical identity fields, required/optional fields and relationship joins |
| M3 | Domain and field-ownership decision | Approve canonical model/association design only after M1; define source registry needs, source mapping, identity conflicts, per-field precedence and provenance |
| M4 | Bootstrap/refresh orchestration contract | Define one reusable application service, deployment stage, Admin action, concurrency, transactions, first-bootstrap failure and last-known-good behavior |
| M5 | Reconciliation and migration | Dry-run existing data mapping; preserve provider-scoped IDs/offers/economics; report collisions/unmapped rows; document rollback/recovery |
| M6 | Manual/provider-discovery integration | Demonstrate that a manually added provider absent from `models.dev` can be configured and discovered without catalog-source membership |
| M7 | Offer/economics/AUTO integration | Reuse existing offer and eligibility behavior; no source-only record becomes free or executable; no paid surprise fallback |
| M8 | Admin/API and observability | Source list/status/history/refresh and distinct provider-discovery action; stable result/error contract |
| M9 | Deterministic automated validation | Import, reconciliation, migration, failure, manual-entry, conflict, Admin/API and routing regression tests; build and CI green |
| M10 | General workflow handoff | Add this plan to general project execution planning with dependencies and acceptance gates; only propose deployment-workflow edits after topology audit and explicit approval |
| M11 | Consolidated real-world validation | Later phase for real credentials, actual provider calls, live quota/availability, GHCR/production startup and other external checks as applicable |

#### G. Automated test matrix before real-world validation

The implementation phase must deterministically test:
- first import, repeat import with no changes, added/changed/unchanged records, and provider/model mappings;
- full `type=all` fixture handling, nullable fields, unknown fields, missing required fields, malformed/truncated response and unexpected schema;
- missing/conflicting/ambiguous canonical identity and multiple source records describing the same entity;
- source refresh does not overwrite manually managed provider configuration or manual catalog records;
- a provider not represented by `models.dev` can still be manually registered and provider-discovered;
- source prices do not overwrite internal economics, and catalog existence does not imply free status or AUTO eligibility;
- source failure during first bootstrap versus failure after a last-known-good snapshot exists;
- repeated/concurrent refresh, cancellation, transaction rollback, accurate counters/history and recovery on the next successful refresh;
- migration/backfill row counts, uniqueness, foreign keys, collision handling, recovery and existing offer/routing parity;
- deployment-stage ordering after migrations, without making ordinary runtime reads depend on the external catalog;
- existing discovery, quota, health, fallback and streaming regression tests.

These tests do not validate real provider credentials or live upstream behavior. Those remain explicitly deferred to M11.

#### H. General project planning and return to normal flow

The project execution order is:
1. Finish the current architecture/consolidation work on `integration/free-hosting-architecture`.
2. Execute M0–M9 as the catalog implementation workstream, after the plan is incorporated into the general project plan and implementation is explicitly authorized.
3. Keep deterministic build/tests/CI green and fix their failures before live validation.
4. Execute M11 as the consolidated real-world validation phase, together with other checks already deferred to that phase.
5. Return to the normal project backlog/flow after the catalog plan is incorporated and its scheduling is agreed.

**Workflow distinction:** adding the catalog workstream to the project execution plan is separate from changing GitHub Actions/deployment workflow files. Deployment workflow changes must be designed after M1 confirms the actual topology, reviewed as a separate change, and explicitly approved. No workflow file is changed by this planning entry.

#### I. Completion gates for this plan

This plan is ready to be incorporated into the general project planning when:
- the source contract and fixture strategy above are documented;
- deploy bootstrap, Admin refresh, manual registration and provider discovery are separate, consistent workflows;
- source field ownership, identity conflict policy, price/free boundary and failure behavior are explicit;
- the implementation work packages and automated test matrix are recorded;
- the boundary between implementation-time deterministic validation and the later real-world validation phase is explicit.

**Current status:** the planning contract is consolidated and ready for inclusion in general planning. Repository/domain audit and fixture verification remain implementation-phase gates, not reasons to guess at schema or code now. No code, database schema, runtime behavior, or GitHub Actions/deployment workflow has been changed by this plan.

