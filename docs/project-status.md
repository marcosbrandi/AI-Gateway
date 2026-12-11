**Last updated:** 2026-12-11

The consolidated foundation is implemented on `integration/consolidated`. The multi-user provider access and external catalog work is implemented on **PR #15**, branch `feature/models-dev-catalog-persistence`; PR #15 remains open and Draft, not merged.

**Owning feature branch:** `feature/models-dev-catalog-persistence`  
**Validated implementation SHA:** `a089043c4eb02e619bc042094d4eaaf41a664641` (the subsequent commits on this branch update documentation only).  
**Exact selected-ref CI:** [Validation run #8](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48854366471) checked out this exact SHA and passed restore, build, 10,162-model gzip seed validation, the complete suite (**320 passed, 0 failed, 0 skipped**), research-script validation, production Compose validation, and API/Admin production image builds.  
**Playground request hardening:** `PlaygroundEndpoints.cs` now enforces `AI_GATEWAY_MAX_REQUEST_BYTES` (default 4 MiB) for declared and streamed bodies, returns 413 for oversized requests, returns 400 for malformed/non-object JSON, and returns 503 for invalid size-limit configuration. Six focused TestServer tests cover the boundary and ensure rejected requests do not execute the provider while the authenticated user ID is preserved.  
**Documentation Governance:** [run #121](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48854325626) was triggered for this SHA but ended in `startup_failure` before any job was created; this is not a passing documentation-contract check.  
**PR #15 target drift:** target `integration/consolidated` is currently `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`; the PR's recorded base/merge base is `9e2e799701a646e3f4759c0193a7ae08d179dd6f`. GitHub comparison reports the feature branch 210 commits ahead and 35 behind, `diverged`, and `mergeable=false`. Re-evaluate the merge-base and conflicts before declaring the PR ready for integration; do not merge, rebase or retarget implicitly.  
**Stacked dependency:** PR #16 (`fix/pr15-review-followups`) remains a child of PR #15. Its current head is `143fe31065e351ce076e06682a3ce0030f055b24`, while its recorded base SHA is `68ff254f29dfea5e96a3fe877494ed1a2e0946ca`; comparison against the current PR #15 head `a089043c4eb02e619bc042094d4eaaf41a664641` reports 64 commits ahead and 44 behind, with `mergeable=false`. Preserve the stack and do not rebase/retarget PR #16 without explicit authorization.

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

The pre-parser feature implementation passed its configured deterministic CI checks; the strict M3 parser correction at current head `7e0a6d1fd35d7370b8d886d67edf35f0702973cb` is awaiting exact-head CI. Upstream quota observations are also scoped to the credential owner in routing and internal quota diagnostics; historical unowned observations remain stored but are excluded from user routing. This confirms the code/build/test/configuration/image-build gates executed by that workflow; it does not prove real Google/GitHub OAuth, real upstream provider authentication, production PostgreSQL migration, production deployment, HTTPS, backup/restore or rollback.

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

## Strict models.dev parser-contract correction — 2026-11-30

**State:** Implemented on this PR #15 branch; exact selected-ref CI passed on `a089043c4eb02e619bc042094d4eaaf41a664641` in run #8.

The application parser was aligned with the approved M3 mapping contract:

- Provider documentation reference `doc` is retained as external provider metadata; `api`, `env`, and `npm` remain excluded.
- Provider-model `cost` is validated and retained only as external reference metadata; it does not feed operational offers/economics, free classification, quota or routing.
- `modalities`, `limit`, `weights`, cost tiers, and validation-only `reasoning_options` now follow the approved nested schema. Numeric limits preserve non-negative JSON numbers, including fractional values.
- Unknown nested members are omitted and reported by source path in bounded validation diagnostics.
- The application parser tests are renamed to avoid the class-name collision with the Infrastructure parser tests in `integration/consolidated`.

New deterministic positive and negative cases cover the nested contract, including malformed types, required members, modality enums, cost bounds/tier uniqueness, weight URL/metadata and reasoning-option rules.

**CI:** Exact selected-ref run #8 passed on `a089043c4eb02e619bc042094d4eaaf41a664641`: restore/build, full 10,162-model gzip seed test, 320 tests (0 failed, 0 skipped), research scripts, production Compose, API image and Admin Web image. Documentation Governance run #121 for the same SHA ended in `startup_failure` before creating a job; it remains unverified.

**Stack:** PR #16 remains a child of PR #15. Its branch has not been rebased or synchronized to these new commits.
\n\n## Browser Playground request hardening — 2026-12-11\n\nThe Playground chat-completions endpoint now enforces the configured request-body limit before provider execution, including streamed bodies without `Content-Length`. Oversized requests return HTTP 413; malformed or non-object JSON returns HTTP 400; an invalid/non-positive configured limit returns HTTP 503. The new `PlaygroundEndpointsTests` cover exact-limit acceptance, declared and streamed oversize rejection, malformed/non-object JSON and invalid configuration. Rejected requests are asserted not to call the execution service, and the authenticated user ID is asserted on accepted execution. This code is included in exact selected-ref CI run #8 on `a089043c4eb02e619bc042094d4eaaf41a664641`.
