# FreeLLM Discovery Scan

**Source:** https://freellm.sh/  
**Finder:** https://freellm.sh/finder  
**Scan date:** 2026-09-28  
**Purpose:** discover free/promotional LLM APIs that may be useful to AI Gateway, with emphasis on coding models and OpenAI-compatible access.

## Scope

The FreeLLM catalog is treated as a **discovery source**, not as the final authority.

A candidate is interesting for AI Gateway only when it can satisfy most of the following:

1. Programmatic LLM API.
2. Model usable for coding.
3. Current free or promotional allowance.
4. Provider/model is operational.
5. OpenAI-compatible protocol is preferred.
6. Quota/usage can eventually be observed or accounted for.
7. Provider terms permit the intended use.

## Current catalog snapshot

The indexed FreeLLM page currently reports **153 models across 18 providers** and provides filters for access type and model type, including Code. FreeLLM explicitly includes limited free tiers, signup credits and promotional access in its definition of "free".

## Findings

| Candidate | Model | Access | Coding relevance | AI Gateway status |
|---|---|---|---|---|
| OpenRouter | cohere/north-mini-code:free | Free, rate-limited | Explicit agentic coding model | **High-priority research candidate** |
| OpenRouter | dots-studio/dots-3-note-preview:free | Free, 50 req/day shared | Coding/agentic/multimodal | **Time-sensitive candidate; expires/changes 2026-09-30** |
| OpenRouter | Other current :free models | Free, shared limits | Several are tagged for programming | **Discover dynamically; do not hard-code catalog** |
| OpenCode Zen | big-pickle | Free limited-time | Coding-oriented OpenCode model | **Already registered; runtime validation pending** |
| OrcaRouter | deepseek/deepseek-v4-flash-free | $0/request, API key | Coding/reasoning candidate | **Research; verify official API contract** |
| Free.ai | deepseek-r1-7b / related | Shared free pool | General/reasoning; coding requires conservative classification | **Research; API contract already observed by FreeLLM** |
| Zenmux | Current free variants | $0/M on listed free offers | Depends on individual model | **Research; discover dynamically** |

## Verified findings

### 1. Cohere North Mini Code through OpenRouter

FreeLLM currently lists cohere/north-mini-code:free as operational and free, with a shared 50-request/day limit.

OpenRouter currently lists the model at $0 input/output pricing and documents it as an agentic coding model. OpenRouter exposes it through its OpenAI-compatible API using the model ID cohere/north-mini-code:free.

Cohere's official documentation independently describes North Mini Code as specifically trained for agentic coding and exposes Chat Completions support. Cohere also states that trial and production keys can use the model for free until rate limits are reached.

**Conclusion:** this is a genuine candidate for AI Gateway and should be investigated for provider configuration, quota tracking and runtime execution.

### 2. Dots3-Note Preview through OpenRouter

FreeLLM lists dots-studio/dots-3-note-preview:free as operational/free with the same shared 50-request/day OpenRouter allowance.

OpenRouter currently describes Dots3-Note Preview as a coding/reasoning/multimodal model. Its current model page also indicates that this free offer is going away on **2026-09-30**.

**Conclusion:** do not add it to the seed catalog as a durable provider/model rule. It is valuable as a test of the discovery/update mechanism because its economic state is expected to change immediately.

### 3. OpenCode Zen / Big Pickle

FreeLLM lists Big Pickle as free for a limited time but explicitly says it works in OpenCode rather than as a public anonymous API.

This agrees with the existing AI Gateway decision: OpenCode Zen is already seeded, but runtime validation remains a pending task.

**Conclusion:** no change to the existing OpenCode Zen integration until the pending runtime validation is performed.

### 4. OrcaRouter / DeepSeek V4 Flash Free

FreeLLM currently lists deepseek/deepseek-v4-flash-free through OrcaRouter as operational and $0/request with an API key.

**Conclusion:** keep OrcaRouter in research/pending state. It is a gateway, so AI Gateway should retain ownership of its own routing policy and should not blindly delegate AUTO routing to an upstream router.

### 5. Free.ai / DeepSeek R1

FreeLLM reports an operational shared free pool and documents an observed POST /v1/chat/ API path.

**Conclusion:** this is worth a separate provider-contract verification. It should not enter AUTO merely because the model is free.

## Important observations

### FreeLLM is a discovery sensor

FreeLLM is valuable because it continuously tracks:

- new free models;
- free-tier and promotional access;
- signup credits;
- daily/recurring limits;
- dead or changed offers;
- provider/model relationships.

However, its own catalog mixes several economic categories. AI Gateway must normalize those into its own economics model.

### Economics must remain model/provider specific

A provider can simultaneously expose:

- free models;
- promotional models;
- paid models;
- temporary free offers;
- models with different quotas.

Therefore the FreeLLM scan must never result in a blanket provider-level "free" classification.

### Expiring offers are especially useful

The Dots3-Note Preview entry demonstrates why this source should be rescanned. An offer can be operational today and disappear within days.

The future scanner should detect:

- added providers;
- added models;
- removed models;
- changed access type;
- changed quota;
- changed API requirements;
- expiring promotions;
- changes from free to paid.

## Recommended future workflow

FreeLLM
   |
   v
Discovery snapshot
   |
   +--> new candidate
   +--> changed economics
   +--> removed/expired offer
   |
   v
Official provider verification
   |
   v
AI Gateway research record
   |
   v
Seed update (only when appropriate)
   |
   v
Runtime discovery
   |
   v
Quota + health + policy
   |
   v
AUTO eligibility

The important separation is:

**FreeLLM discovers -> official source verifies -> AI Gateway decides eligibility.**

## Next scan

Recommended cadence: **weekly**.

The first future scan should specifically compare the FreeLLM catalog against this report and produce a delta:

- Added
- Removed
- Changed
- Expiring soon
- Newly API-accessible
- Newly coding-capable

No automatic provider enablement should occur as a consequence of the scan alone.
