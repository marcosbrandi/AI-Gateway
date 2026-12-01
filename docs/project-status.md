# AI Gateway — Project Status

**Last updated:** 2026-11-30

This project-status document belongs to the follow-up branch `fix/pr15-review-followups` and **PR #16**, which remains open and Draft. PR #16 is stacked on PR #15; its base branch is `feature/models-dev-catalog-persistence`. PR #15 remains open and Draft; neither PR is merged.

**Owning branch:** `fix/pr15-review-followups`  
**Last exact code-validation SHA:** `c90f88942b1010339174283f77c1ae211380758d`  
**Exact-head CI before this documentation reconciliation:** [Build #1375](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46461783692) passed build, tests, research scripts, production Compose and both production image builds. This documentation-only update changes the branch HEAD; rerun CI before claiming the new HEAD is green.  
**Documentation guard:** PR #15's base branch now contains the Documentation Governance workflow and validator for PRs targeting this branch. The PR #16 head must pass that workflow; verify its exact run before reporting documentation validation complete.  
**Stacked base drift:** PR #16 records base snapshot `68ff254f29dfea5e96a3fe877494ed1a2e0946ca`, while the live PR #15 base branch has advanced beyond that recorded snapshot during memory reconciliation. Re-fetch the live base ref before any action. Re-evaluate the merge base; do not rebase, retarget or merge implicitly.

### PR #16 follow-up implementation

This branch includes the PR #15 feature baseline plus these follow-up changes:

- A batched quota-read contract and PostgreSQL query for multiple model IDs, retaining user isolation and latest-per-model/scope/unit semantics.
- Routing eligibility resolves provider enablement, user-owned credential and health once per provider, then evaluates model-specific quota state.
- Regression tests cover per-model latest quota selection, cross-user isolation and batched routing reads.
- User-owned provider-credential migration downgrade now performs a preflight guard before destructive DDL and refuses to collapse account-owned credentials or per-user enablement into the legacy global schema when data cannot be represented safely.
- The downgrade guard now also rejects a globally enabled provider when the legacy master Admin has no per-user configuration row. This handles providers created after the migration: their missing user setting is effectively disabled, while the old global schema would restore the enabled state. A regression assertion covers the SQL guard before destructive DDL.
- Migration-ID compatibility preserves legacy eight-digit migration IDs while supporting the standard fourteen-digit format.
- Public execution endpoints reject non-object JSON roots with a controlled bad-request response.
- API Docker image package installation uses HTTPS Ubuntu repositories.

The detailed design and migration boundaries remain in [Multi-user Provider Access and Dashboard](plans/multi-user-provider-access.md). The exact code SHA above passed deterministic CI before this follow-up. The current branch includes a new migration-guard regression fix and must receive a fresh exact-head Build run before it can be reported green. Real OAuth, upstream credentials, production migration/deployment and rollback remain deferred. No production migration, merge or deployment has been performed.

### Multi-user provider access, external API and Dashboard

The current feature work implements the multi-user model described in [Multi-user Provider Access and Dashboard](plans/multi-user-provider-access.md):

- Each user owns independent upstream provider credentials and per-provider Enabled settings.
- Upstream quota observations are scoped to the user/credential that produced them; provider-wide health remains a separate shared signal.
- Each user may create Gateway API keys for VS Code and other external clients. A Gateway key identifies its owner; it is not an upstream provider key and does not grant Admin access.
- Playground and external inference share the same user-scoped eligibility rules: globally enabled provider, enabled by that user, and that user's own configured credential.
- `/v1/models`, Chat Completions and Responses derive the user from the validated Gateway API key; Playground derives the user from the browser session.
- Dashboard public provider/model totals are based on the active models.dev snapshot; operational totals and invalid-key details are scoped to the signed-in user. Each of the five indicators has a detail popup.
- Provider credential validity is observed during normal upstream execution; saving a key sets its status to Unknown and does not trigger a live validation request.
- Cookie-authenticated state-changing browser requests are restricted to the API origin or configured Admin origins; production/staging cookies always use the Secure attribute.
- Public `/v1/models` and browser Playground model lists deduplicate by the same public model ID when multiple providers expose it.

**Validation boundary:** the current CI is deterministic automated validation. Real Google/GitHub OAuth, real upstream credential checks, production migration, deployment and rollback remain deferred. No production migration, merge or deployment has been performed.

### Environment and authentication policy

| Environment | Admin authentication | Credential encryption |
|---|---|---|
| Development | Development-only bypass is permitted; keep the fixed test identity isolated from external identity flows. | Local fallback or .NET User Secrets. |
| Staging / Production | Real external authentication; development bypass must remain unavailable. | Required `AI_GATEWAY_CREDENTIAL_MASTER_KEY` environment variable from a protected secret source. No Development fallback. |

.NET User Secrets are a local Development configuration mechanism, not a production secret store. Deployments must inject the same required values through a protected secret source. The master key must remain stable while encrypted provider credentials exist; rotating it requires an explicit re-encryption/migration procedure.

Development bypass is not evidence that Google/GitHub OAuth, real-user lifecycle, or production session behavior has been validated. Likewise, CI success does not prove those external flows.

## FreeLLM research

- [x] Source registry
- [x] Source schema
- [x] Initial scan
- [x] Baseline snapshot
- [x] PowerShell scanner
- [x] Weekly GitHub Actions scan
- [x] Discovery-only policy
- [x] Semantic signal capture
- [x] Semantic candidate diff
- [x] Normalized candidate history
- [x] Review-friendly added/removed/changed/new-API/new-coding/expiring classifications
- [x] Automatic research issue updates based on semantic deltas


## Completed workstreams — catalog ingestion and multi-user access

The models.dev catalog ingestion lifecycle and multi-user provider access/Dashboard are implemented on PR #15. The catalog remains global reference data; operational provider credentials, enablement, model eligibility and Gateway API keys are user-scoped.

- The models.dev ingestion workstream includes the committed offline seed, parser, source-scoped persistence, durable synchronization queue, PostgreSQL leases/fencing, atomic publication, one-shot bootstrap packaging, Admin API and Admin UI. The authoritative design and implementation history remain in [models.dev Catalog Ingestion Plan](plans/models-dev-catalog-ingestion.md).
- The multi-user workstream includes user-owned Gateway API keys and upstream credentials, per-user provider enablement, shared Playground/external inference eligibility, account management and five Dashboard metrics with detail dialogs. See [Multi-user Provider Access and Dashboard](plans/multi-user-provider-access.md).
- Implementation CI #1336 passed on `9b91357c540f9947e06711d3e911082b1b9b49ea`: 303 tests, research scripts, production Compose validation and both production image builds.

## Current project status

The feature branch has passed its configured deterministic CI checks. Upstream quota observations are also scoped to the credential owner in routing and internal quota diagnostics; historical unowned observations remain stored but are excluded from user routing. This confirms the code/build/test/configuration/image-build gates executed by that workflow; it does not prove real Google/GitHub OAuth, real upstream provider authentication, production PostgreSQL migration, production deployment, HTTPS, backup/restore or rollback.

No production migration, merge or deployment has been performed. PR #15 remains open and Draft. The real-provider, external OAuth and production operations validation activities remain deferred.

Credential-dependent runtime validation remains consolidated under GitHub issue #8. Antseed buyer-proxy runtime validation remains separate because it can be performed locally without a provider API key when the buyer environment is available.

## Immediate next steps

1. Complete a final independent code review of PR #15, focusing on cross-user isolation, migration safety, auth boundaries and the equivalence of Playground and external inference eligibility.
2. Keep real Google/GitHub OAuth and upstream provider credential validation deferred to their dedicated validation phase.
3. Keep production migration, GHCR publication, Contabo deployment, production HTTPS/browser checks, backup/restore and rollback validation deferred until explicitly authorized.
4. Keep credential-dependent runtime validation consolidated under GitHub issue #8.
5. Keep FreeLLM discovery as a research sensor; verify promising candidates against official provider sources before changing seed or AUTO policy.
6. Before any PostgreSQL 18.7 rollout, perform the deferred volume inventory, backup, persistence/restart and backup-restore checks listed in the deployment execution checklist.

The README and deployment checklist remain the operational references for phase order and detailed validation criteria. The branch also preserves [Cloud Platform Evaluations](research/cloud-platform-evaluations-2026-10-14.md); historical prices and limits must be revalidated before provisioning or purchase. Do not infer runtime or upstream-provider success from CI alone.



## Consolidated foundation and branch history

The active feature branch is based on the consolidated foundation in `integration/consolidated`. Earlier source branches and PR #13 remain historical repository context; they are not the active implementation target for PR #15.

The multi-user architecture described in [Architecture](architecture.md) and [Security](security.md) is implemented in the current feature branch. Admin-only provider homologation and an Admin user-promotion UI are not included. There is no billing, subscription, per-user quota or entitlement layer.

## Project rules

- Preserve provider-specific semantics when a generic OpenAI-compatible abstraction is insufficient.
- Keep research separate from runtime provider policy.
- Verify provider contracts against official sources before changing provider policy.
- Treat seed metadata as hints; runtime state determines operational eligibility.
- Keep provider economics separate from model capabilities.
- Keep model identity separate from provider offers.
- Treat execution protocol support as model-level metadata when the upstream catalog exposes it.
- Prefer deterministic, explainable routing decisions.
- Keep selection, execution, health, quota and persistence as separate responsibilities.
- Do not enable a provider in AUTO solely because it advertises free access.
- Treat promotional credits/offers separately from recurring free quota.
- Do not mark runtime validation complete without an actual runtime test.
- Do not mark CI green without a successful workflow for the current code state.


## Active workstream — multi-user provider access and Dashboard

**Status:** Implemented in PR #15; implementation CI #1336 passed. See [Multi-user Provider Access and Dashboard Plan](plans/multi-user-provider-access.md) for the authoritative scope, sequence, migration safety and acceptance criteria.

The implementation includes user-owned Gateway API keys, encrypted upstream credentials owned by `(UserId, ProviderId)`, per-user provider enablement, shared Playground/external inference eligibility, user-scoped quota observations, Dashboard metrics/details and account management. Credential validation outcomes are conditional on the credential version used by the request, so an old in-flight response cannot mark a newly rotated key Valid or Invalid. No global or cross-user credential/quota fallback exists. HTTP 429 remains request-retryable but does not change shared provider health; provider-wide infrastructure failures remain a separate signal.

Legacy Gateway keys, provider credentials and quota observations are assigned to the oldest existing Admin where their former instance-wide ownership can be preserved. Historical quota observations remain unowned if no Admin exists and are excluded from routing. New quota observations require an authenticated user ID.

The configured CI passed 303 automated tests, research scripts, production Compose validation and both production image builds. Real Google/GitHub OAuth browser validation, real upstream credential/inference validation, production migrations, deployment, HTTPS, backup/restore and rollback remain deferred. Do not apply production migrations, merge PR #15 or deploy without explicit authorization.
