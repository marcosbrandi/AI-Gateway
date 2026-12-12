# FreeLLM Discovery Scan

**Source:** https://freellm.sh/  
**Finder:** https://freellm.sh/finder  
**Scan date:** 2026-09-28  
**Purpose:** discover free/promotional LLM APIs that may be useful to AI Gateway, with emphasis on coding models and OpenAI-compatible access.

## Scope

The FreeLLM catalog is treated as a **discovery source**, not as the final authority.

## Semantic scan design

The scheduled scanner stores normalized candidate snapshots in \`tools/research/freellm-latest.json\`. Each candidate has a stable provider/model identity plus semantic signals for API accessibility, coding capability, time-limited/promotional status, and explicit ISO expiration dates when visible.

The semantic diff compares those normalized fields rather than raw page ordering or the whole-page hash. It produces Added, Removed, Changed, Newly API-accessible, Newly coding-capable, and Expiring/time-limited classifications.

The access/coding/time-limit fields are **catalog heuristics** derived from visible FreeLLM text. They are discovery signals only and must be verified against the provider's official source.

## Current catalog snapshot

The indexed FreeLLM page used for the initial baseline reported **153 models across 18 providers**. FreeLLM mixes limited free tiers, signup credits and promotional access in its definition of "free".

## Review workflow

FreeLLM
   |
   v
Normalized discovery snapshot
   |
   v
Semantic candidate diff
   |
   +--> added / removed / changed
   +--> newly API-accessible
   +--> newly coding-capable
   +--> expiring/time-limited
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

**FreeLLM discovers -> official source verifies -> AI Gateway decides eligibility.**

No automatic provider enablement occurs as a consequence of the scan alone.

## Findings

The initial scan remains documented in the repository's dated research notes. Dots3-Note Preview was useful as an example of a time-sensitive free offer, while OpenRouter/Cohere North Mini Code was a concrete coding/API candidate.

## Next scan

Recommended cadence: **weekly**. The first scan after this implementation establishes a normalized baseline if the previous snapshot does not contain candidates. Subsequent scans produce semantic deltas and open a research issue only when meaningful candidate changes are detected.
