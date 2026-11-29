# AI Gateway — Project Status

**Last updated:** 2026-11-29

The consolidated foundation is implemented on `integration/consolidated`. The active multi-user and catalog work is delivered on **PR #15**, branch `feature/models-dev-catalog-persistence`; PR #15 remains open and Draft, not merged.

**Active feature branch:** `feature/models-dev-catalog-persistence`  
**Current code HEAD:** `d8dc9fa6becb9f3f3311e8ca63cf4d84c40c4c41`  
**Exact-HEAD CI:** [Build #1314](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46312583606) — completed successfully. Restore, build, all tests, research-script validation, production Compose validation, API production image and Admin Web production image all passed.  
**Previous CI failure:** Build #1313 exposed three outdated tests; the migration-order expectation and user-scoped provider enablement tests were corrected before the current successful run.

### Multi-user provider access, external API and Dashboard

The current feature work implements the multi-user model described in [Multi-user Provider Access and Dashboard](plans/multi-user-provider-access.md):

- Each user owns independent upstream provider credentials and per-provider Enabled settings.
- Upstream quota observations are scoped to the user/credential that produced them; provider-wide health remains a separate shared signal.
- Each user may create Gateway API keys for VS Code and other external clients. A Gateway key identifies its owner; it is not an upstream provider key and does not grant Admin access.
- Playground and external inference share the same user-scoped eligibility rules: globally enabled provider, enabled by that user, and that user's own configured credential.
- `/v1/models`, Chat Completions and Responses derive the user from the validated Gateway API key; Playground derives the user from the browser session.
- Dashboard public provider/model totals are based on the active models.dev snapshot; operational totals and invalid-key details are scoped to the signed-in user. Each of the five indicators has a detail popup.
- Provider credential validity is observed during normal upstream execution; saving a key sets its status to Unknown and does not trigger a live validation request.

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
- Exact-HEAD CI #1314 passed on `d8dc9fa6becb9f3f3311e8ca63cf4d84c40c4c41`, including all automated tests, research scripts, production Compose validation and both production image builds.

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

**Status:** Approved target; implementation not yet validated. See [Multi-user Provider Access and Dashboard Plan](plans/multi-user-provider-access.md) for the authoritative scope, sequence, migration safety, and acceptance criteria.

The current PR #15 baseline still stores provider enablement and upstream credentials globally, and Gateway API-key validation currently returns only a boolean. Those are not sufficient for multi-user isolation. The next implementation must introduce user-owned Gateway API keys, user-scoped provider enablement and credentials, and a shared eligibility policy used by both Playground and external clients such as VS Code.

The Dashboard must distinguish the global public models.dev provider/model inventory from the current user's operational provider/model inventory and invalid provider credentials. Every indicator must have a detail popup backed by the same scoped query as its count. A configured key is Unknown until a real upstream authentication check establishes its status; real provider validation remains deferred.

Do not report this workstream as implemented until the schema migration, request identity propagation, user-scoped credential resolution, shared Playground/API policy, Dashboard details, automated isolation tests and exact-HEAD CI are complete. Do not apply production migrations, merge PR #15 or deploy without explicit authorization.
