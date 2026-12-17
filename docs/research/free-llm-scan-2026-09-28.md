# FreeLLM Discovery Scan

**Source:** https://freellm.sh/  
**Finder:** https://freellm.sh/finder  
**Scan date:** 2026-09-28  
**Purpose:** historical research record for a possible future complementary source of free/promotional LLM API candidates; this is not part of the active catalog flow.

## Scope

**Deferred by owner on 2026-12-17.** `models.dev` remains AI-Gateway's primary and authoritative model/provider catalog source. FreeLLM.sh is an optional complementary research source for a future phase only. PR #80 integrated a reusable `workflow_call` worker, but no default-branch dispatcher or schedule was added; the worker is dormant. Do not schedule or invoke it unless the owner explicitly resumes this work.

The FreeLLM catalog is treated as a **discovery source**, not as the final authority.

## Semantic scan design

The repository file `tools/research/freellm-latest.json` is the bootstrap baseline only. After the first meaningful scan, the authoritative normalized baseline is stored in a machine-managed, compressed JSON comment on research issue #2. The reusable worker reads that state before each scan and updates it only when the semantic diff changes. Each candidate has a stable provider/model identity plus semantic signals for API accessibility, coding capability, time-limited/promotional status, and explicit ISO expiration dates when visible.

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
Semantic diff against issue #2 baseline
   |
   +--> added / removed / changed
   +--> newly API-accessible
   +--> newly coding-capable
   +--> expiring/time-limited
   |
   +--> scan/diff artifacts
   |
   v
Meaningful semantic change?
   |
   +--> no: retain baseline, no issue notification
   |
   +--> yes: update machine baseline comment and add a human-readable issue #2 comment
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

**No scan is currently scheduled.** The weekly cadence and default-branch dispatcher are deferred. The reusable worker exists only as future preparation; it must not be invoked until the owner explicitly resumes this complementary research source.
