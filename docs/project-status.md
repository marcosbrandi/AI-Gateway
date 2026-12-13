




# AI Gateway — Consolidated Integration Status

**Last updated:** 2026-12-12

This status belongs to the reconciliation candidate `integration/models-dev-catalog-reconciliation`. It combines the consolidated architecture baseline with the PR #15 + PR #16 implementation tree. PR #29 remains open and Draft; it has not been merged into `integration/consolidated`.

**Active work branch:** `integration/models-dev-catalog-reconciliation`  
**PR #29 base:** `integration/consolidated` at `ab3a55e019b727b59159267cefe3ef7cecbeff5b`  
**Current PR #29 head:** always verify from live PR #29 metadata; this document records state, not a substitute for the remote ref.  
**Reconciliation commit:** `9df7060ff1a7c0cec4d6ed2599b7384918334a9c` (first parent: consolidated baseline; second parent: PR #15 + PR #16 reconciliation tree).  
**PR #15:** open, Draft; head `7b77e0e294069ae3758b5de8a11707dbe745b023`, base `9e2e799701a646e3f4759c0193a7ae08d179dd6f`.  
**PR #16:** open, Draft; head `143fe31065e351ce076e06682a3ce0030f055b24`, base `68ff254f29dfea5e96a3fe877494ed1a2e0946ca`. Both source PRs and their original branch relationship remain unchanged.

### Security audit high findings — fix branch (2026-12-12)

- Branch `fix/security-audit-high-findings` from `integration/consolidated`
  at `ad9b3cd27eff938f615dbb2d1d5699333ad7cb0a` (PR #29 merge commit).
  Draft PR to `integration/consolidated`; merge remains an owner decision.
- Scope is only the three high findings of the 2026-12-12 security audit:
  (1) SSRF/credential leak via provider `baseUrl` and redirects —
  `ProviderEndpointGuard` requires HTTPS or an explicitly allowlisted local
  host (`AiGateway:ProviderEndpoints:AllowedLocalHosts`, Antseed
  `127.0.0.1:8377` in Development via AppHost), blocks
  loopback/private/link-local/reserved targets at validation and connect
  time, disables automatic redirects on provider/discovery/catalog
  clients, and rejects endpoint-path traversal; (2) open registration with
  zero rate limiting — registration policy is unchanged (owner decision
  pending), fixed-window rate limits (auth/account/expensive/gateway) and
  per-account creation bounds (20 active API keys, 100 provider
  credentials, configurable) were added (Playground chat partitions by
  authenticated user, not by the Authorization header it ignores, and
  `/v1/*` by remote IP plus key hash, per the pre-merge review), catalog
  name lookups are scoped to
  the returned page and quota history scans are bounded; (3) development
  bypass/AppHost defaults not failing closed — dev-login now requires the
  explicit `AiGateway:DevelopmentAuth:Enabled` opt-in in addition to
  Development, the AppHost refuses known development defaults outside
  Development, production master-key validation rejects the known fallback
  and short keys, and `appsettings.Development.json` (no personal email) is
  excluded from publish output. The AppHost smoke test sets the opt-in
  explicitly and must stay green.
- Medium/low audit findings (master-key KDF/rotation, executor
  timeout/header policy, global provider health, TLS/compose hardening,
  `SECURITY.md`, repository settings) are deliberately out of scope here.
- Pending owner decisions: whether registration stays open, the numeric
  rate/creation limits, and the local-provider allowlist contents. Defaults
  above are conservative proposals, not recorded owner decisions.
- Exact-head CI evidence is recorded in the PR; do not treat this section
  as validation of any specific SHA.

### Exact-SHA validation

- PR #29 code-fix head `756e851243128045bba77b32498ea66575d6254c` passed selected-ref validation [run #48993204677](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48993204677). Restore, Release build, full test suite, committed 10,162-provider-model gzip seed, research scripts, production Compose, API image and Admin web image all succeeded.
- The subsequent documentation snapshot head `4ac2eb86e688b94a409a8396c3ba9c13cad54960` also passed exact requested-ref validation [run #48993652549](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48993652549), including the full suite and both production-image builds.
- The exact-head code change replaces Playground response buffering with direct copying from the upstream stream to `HttpResponse.Body`. The associated content-type assertion is in `PlaygroundEndpointsTests`. The independent review thread for the unbounded response buffering finding was resolved after this fix.
- Push-triggered Build runs #48993187546, #48993191060 and #48993641860, and Documentation Governance runs #48993188550, #48993191969 and #48993642911, ended in `startup_failure` with zero jobs. These are workflow startup failures, not test failures. The selected-ref validations above are the successful full validation evidence; the ordinary push workflow startup issue remains separately visible.
- Earlier exact-SHA evidence remains historical: Build #1536 and Documentation Governance #102 passed on `cdc23e6d6cb402cf2078d71aab853cb491c3b224`; Build #1549 and Documentation Governance #108 passed on `b231a4c438ef02361bba00cad0835753e12e3d9b`; Build #1558 and Documentation Governance #115 passed on `48767c9b5de1d29ace522f74e3e935e1191cf8d5`. Do not substitute those earlier SHAs for the current head.

### PR #29 current base and PR #30 stacked state

- PR #29 is open and Draft: `integration/models-dev-catalog-reconciliation` → `integration/consolidated`. Live head at this status refresh: `b4bc9328e5bf2ed33d86f5df0a2ca6401a413f77`; live base: `ab3a55e019b727b59159267cefe3ef7cecbeff5b`.
- The exact live comparison is ahead-only: 347 commits ahead, 0 behind. GitHub reports `mergeable=true`, `mergeable_state=unstable`. This is not approval to merge; no merge, rebase or retarget was performed.
- PR #30 remains open and Draft: `feature/auth-gateway-integration` → `integration/models-dev-catalog-reconciliation`. Its current head is `c0114b7f4d9ca9f7c2e187c8692e9294aaf9bafb`, while its recorded base SHA `30fc3b43f8bdc36dbcf87cdd9c6e02a7b6ece84a` is older than the live PR #29 head. Preserve the stack and defer synchronization; no PR #30 changes were made.
- PR #15 and PR #16 remain open and Draft with their original source branch relationships unchanged.

### Production and external-validation boundary

No production migration, GHCR publication or deployment was performed. Real Google/GitHub OAuth browser validation, real upstream provider credential/inference validation, HTTPS, backup/restore and rollback remain deferred. CI success does not establish those external behaviors.

### Independent review — legacy Gateway API-key ownership recovery

The corrective implementation at code SHA `f6e1ffc7c6d0396b3959dd2d38d9c979584513ff` was independently reviewed. No blocking issue was identified in the reviewed scope: ownerless legacy keys are assigned only to the configured master administrator; ordinary users cannot claim them; existing ownership and key metadata are preserved; external identity resolution remains based on exact provider/subject and ambiguous email ownership fails closed. The additional regression test was added at code checkpoint `b8061ed6da05a5483ee73a997580417d78d5da1d`: an already-existing configured Admin signs in while ownerless legacy keys remain, and the test verifies identity reuse, one-way key assignment, preservation of key data/revocation state, and no duplicate Admin record. The regression test was validated by Build #1549 on exact checkpoint `b231a4c438ef02361bba00cad0835753e12e3d9b`.

### PR #16 follow-up implementation

This branch includes the PR #15 feature baseline plus these follow-up changes:

- A batched quota-read contract and PostgreSQL query for multiple model IDs, retaining user isolation and latest-per-model/scope/unit semantics.
- Routing eligibility resolves provider enablement, user-owned credential and health once per provider, then evaluates model-specific quota state.
- Regression tests cover per-model latest quota selection, cross-user isolation and batched routing reads.
- User-owned provider-credential migration downgrade now performs a preflight guard before destructive DDL and refuses to collapse account-owned credentials or per-user enablement into the legacy global schema when data cannot be represented safely.
- Both `UserScopedQuotaObservations.Down` and `UserOwnedProviderCredentials.Down` now reject a globally enabled provider when the legacy master Admin has no per-user configuration row. This handles providers created after the ownership migration: their missing user setting is effectively disabled, while the old global schema would restore the enabled state. The newest migration performs this check in its preflight before any destructive DDL, preventing the earlier migration guard from failing after a partial rollback. A regression assertion verifies the new guard clauses.
- Migration-ID compatibility preserves legacy eight-digit migration IDs while supporting the standard fourteen-digit format.
- Public execution endpoints reject non-object JSON roots with a controlled bad-request response.
- API Docker image package installation uses HTTPS Ubuntu repositories.

The detailed design and migration boundaries remain in [Multi-user Provider Access and Dashboard](plans/multi-user-provider-access.md). PR #16's exact source HEAD passed Build #1442. The combined code SHA `abee87f245b9e561d8179f9c881ee5c1d62f2d33` passed [selected-ref validation #46990997388](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46990997388) and [Build #46990982562](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46990982562), including all 336 tests and both production image builds. Real OAuth, upstream credentials, production migration/deployment and rollback remain deferred. No production migration, merge or deployment has been performed.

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

### DEV environment policy — Aspire + Docker

The accepted cross-project DEV baseline requires .NET Aspire for orchestration and Docker for application/infrastructure execution. See [Development Environment](development-environment.md).

**Individual-mode code/configuration is now implemented on this branch:** API and Admin are Dockerfile-backed Aspire container resources; PostgreSQL remains a persistent Aspire-managed container. The API maps host port 5100 to container port 8080 and is health-probed at `/health/ready`. Admin maps host port 5200 to Nginx port 80, waits for API readiness, and uses same-origin `/api/` routing. Nginx also forwards root-level `/admin/auth/` callback paths. Development configuration and User Secrets are forwarded without committing OAuth secrets or exposing secret parameters in the Aspire dashboard.

**Runtime validation remains pending:** actual AppHost startup, Docker resource inventory/DNS, health-aware ordering, Nginx-to-API requests, Development bypass/browser sign-in, OAuth callback behavior, and database persistence across container replacement have not yet been exercised through the AppHost. The exact-head CI build compiles the AppHost and builds both images, but does not prove the running topology.

The integrated DEV workflow must eventually share one PostgreSQL container with Auth-Gateway and Rockpedia, using separate databases and login roles. Integrated AppHost ownership remains a cross-repository decision. Containerized test/migration workflows remain pending. HML and PRD hosting decisions are deferred.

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

The models.dev catalog ingestion lifecycle and multi-user provider access/Dashboard are implemented in the reconciled integration candidate. PR #29 additionally implements the multi-turn Playground and corrective lifecycle/bootstrap/authentication safeguards. The catalog remains global reference data; operational provider credentials, enablement, model eligibility and Gateway API keys are user-scoped.

- The models.dev ingestion workstream includes the committed offline seed, parser, source-scoped persistence, durable synchronization queue, PostgreSQL leases/fencing, atomic publication, one-shot bootstrap packaging, Admin API and Admin UI. The authoritative design and implementation history remain in [models.dev Catalog Ingestion Plan](plans/models-dev-catalog-ingestion.md).
- The multi-user workstream includes user-owned Gateway API keys and upstream credentials, per-user provider enablement, shared Playground/external inference eligibility, account management and five Dashboard metrics with detail dialogs. See [Multi-user Provider Access and Dashboard](plans/multi-user-provider-access.md).
- PR #29 adds the authenticated multi-turn Playground, full conversation-history forwarding, explicit non-streaming MVP validation, a public non-sensitive catalog-initialization status endpoint and a MudBlazor blocking overlay. Its corrective commit also hardens bootstrap, snapshot terminal states and configured-master concurrency.
- Implementation CI #1336 passed on `9b91357c540f9947e06711d3e911082b1b9b49ea`: 303 tests, research scripts, production Compose validation and both production image builds.

## Current project status

The source branches each have successful deterministic CI evidence for their respective exact SHAs. The combined integration code tree at `abee87f245b9e561d8179f9c881ee5c1d62f2d33` is also validated by exact-SHA selected-ref run #46990997388 and Build #46990982562: all 336 tests, the 10,162-model gzip seed, research scripts, Compose and both images passed. Upstream quota observations are scoped to the credential owner in routing and internal quota diagnostics; historical unowned observations remain stored but are excluded from user routing. Deterministic CI does not prove real Google/GitHub OAuth, real upstream provider authentication, production PostgreSQL migration, production deployment, HTTPS, backup/restore or rollback.

No production migration, merge or deployment has been performed. PR #15 remains open and Draft. The real-provider, external OAuth and production operations validation activities remain deferred.

Credential-dependent runtime validation remains consolidated under GitHub issue #8. Antseed buyer-proxy runtime validation remains separate because it can be performed locally without a provider API key when the buyer environment is available.

## Strict models.dev parser-contract correction inherited from PR #15 — 2026-11-30

**State:** Implemented on PR #15; exact selected-ref validation passed for `1c9864a8555d97b2a3554209488b93a0e1a94b25` in [run #46628659671](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46628659671).

The application parser was aligned with the approved M3 mapping contract:

- Provider documentation reference `doc` is retained as external provider metadata; `api`, `env`, and `npm` remain excluded.
- Provider-model `cost` is validated and retained only as external reference metadata; it does not feed operational offers/economics, free classification, quota or routing.
- `modalities`, `limit`, `weights`, cost tiers, and validation-only `reasoning_options` now follow the approved nested schema. Numeric limits preserve non-negative JSON numbers, including fractional values.
- Unknown nested members are omitted and reported by source path in bounded validation diagnostics.
- The application parser tests are renamed to avoid the class-name collision with the Infrastructure parser tests in `integration/consolidated`.

New deterministic positive and negative cases cover the nested contract, including malformed types, required members, modality enums, cost bounds/tier uniqueness, weight URL/metadata and reasoning-option rules.

**CI:** The PR #15 selected-ref validation [run #46628659671](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46628659671) passed on exact SHA `1c9864a8555d97b2a3554209488b93a0e1a94b25`, including the full 10,162-model gzip seed, complete test suite, research scripts, production Compose and both production image builds.

**Stack:** PR #16 remains a child of PR #15. Its branch has not been rebased or synchronized to these new commits.


## Resolved review finding — migration downgrade preflight

**Status:** Fixed in `6df9a654`, with test assertion corrected in `7ceb3eaa` and final validated code at `abee87f245b9e561d8179f9c881ee5c1d62f2d33`.

`UserScopedQuotaObservations.Down` now performs the same enabled-provider/missing-master-user-setting preflight as `UserOwnedProviderCredentials.Down`. It rejects a globally enabled provider when the legacy master Admin is absent or has no `user_provider_configurations` row for that provider. This check runs inside the newest migration's preflight SQL before the foreign key, index or `UserId` column are dropped, so the subsequent migration guard cannot be the first place this condition is detected. `DatabaseMigrationTests.User_scoped_quota_downgrade_checks_data_safety_before_destructive_ddl` asserts the enabled-provider predicate, the missing-row condition, the matching user/provider keys, the exception message and that the guard precedes destructive DDL.

**Validation:** exact checkout `abee87f245b9e561d8179f9c881ee5c1d62f2d33`; [selected-ref run #46990997388](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46990997388) passed all 336 tests, the 10,162-model gzip seed, research scripts, production Compose and both production images. [Build #46990982562](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46990982562) also passed on the same SHA. No production downgrade or migration was executed.

## Immediate next steps

1. Add a Docker-backed AppHost smoke test that verifies container inventory, internal service DNS, API readiness, Admin same-origin routing and the Development bypass.
2. Verify persistent PostgreSQL data across container replacement; do not claim this from the configured named volume alone.
3. Provide reproducible containerized restore/build/test/EF migration workflows and useful logs/debugging.
4. Keep integrated shared-PostgreSQL/AppHost composition pending until the cross-repository ownership decision is made; do not create competing shared database containers.
5. Keep real Google/GitHub OAuth and upstream provider credential validation deferred to their dedicated validation phase.
6. Keep production migration, GHCR publication, Contabo deployment, HTTPS, backup/restore and rollback deferred until explicitly authorized.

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


## Reconciliation validation and database baseline

The combined code tree passed on exact SHA `9df7060ff1a7c0cec4d6ed2599b7384918334a9c`. Build #1452 reported 337 passed, 0 failed and 0 skipped tests. Restore, build (0 warnings / 0 errors), PowerShell research-script validation, production Compose validation, API image build and Admin Web image build all succeeded. The test service ran PostgreSQL 18.7, aligned with the production Compose database version.

## M3 mapping contract reconciliation

The approved [Models.dev mapping contract v1](plans/models-dev-mapping-contract-v1.md) and its synthetic nested-shape fixture are preserved from the consolidated baseline. The Application-layer `ModelsDevCatalogParser` is the single implementation used by ingestion. The earlier Infrastructure-layer parser prototype and its duplicate test class were removed; the Application parser test suite now consumes the retained synthetic fixture. This avoids two competing parsers while preserving positive nested-shape coverage. Reference cost remains external metadata only and cannot change operational offers, internal economics, free/paid classification, quotas or routing.


## PR #29 — Playground and corrective hardening

**Status:** Implemented on `integration/models-dev-catalog-reconciliation`; PR #29 remains open and Draft. The legacy Gateway API-key ownership recovery was added at code SHA `f6e1ffc7c6d0396b3959dd2d38d9c979584513ff`. At the latest validation checkpoint, SHA `dba1e039dfefb4ccf19a7cf7b6ede2ec6e4e4fe9` passed [Build #1528](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47647845718): restore, build (**0 warnings / 0 errors**), **384 tests (0 failed, 0 skipped)**, research scripts, production Compose validation and both production image builds. [Documentation Governance #94](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47647845657) also passed on that exact SHA. The live branch ref may advance with subsequent documentation-only commits; use global `CURRENT-STATE.md` for the current SHA.

- Multi-turn Playground preserves and forwards the full conversation history through the account-scoped execution pipeline. The initial non-streaming MVP was subsequently extended with browser SSE streaming in the PR #29 follow-up below. Multimodal content arrays and tool calls remain deferred.
- Legacy Gateway API keys left ownerless when the ownership migration ran without an Admin are now assigned only to the configured master: on the master's first verified external sign-in, or by the startup bootstrapper when the master already exists. Assignment is one-way (ownerless to master only); already-owned keys are never transferred. Existing key IDs, hashes, prefixes, names, active/revoked state and timestamps are preserved. Regression tests cover later master registration, ordinary-user isolation and bootstrap recovery.
- Failed and cancelled synchronization runs now terminate associated staged snapshots; interrupted-run recovery closes abandoned staged snapshots only after the source lease is no longer live.
- The queue worker probes for enabled Pending work before acquiring a source lease, avoiding empty-queue contention with deployment bootstrap.
- Bootstrap imports the packaged offline seed only when no active snapshot exists, then attempts an online refresh. Existing active snapshots are never replaced by the packaged seed; failed online refresh preserves the last-known-good snapshot. Generic seed synchronization failures receive at most three bounded attempts, and retries stop if another executor publishes an active snapshot.
- Configured-master identity registration uses a transaction-scoped PostgreSQL advisory lock keyed by normalized master email. Ambiguous existing email ownership fails closed; external identities are not linked by email.
- Added a public status-only initialization endpoint and a MudBlazor blocking overlay. The Admin frontend starts independently and polls until an active snapshot is available; API readiness and Web startup are not coupled to bootstrap completion.
- The External Catalog page presents an explicit access-denied state for authenticated non-Admin users; server-side authorization remains authoritative.

**Validation:** [Build #1491](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47468404945) passed on exact PR head `06f4cddc5335187211632818256bb10e3deb93cd`: restore, build (**0 warnings / 0 errors**), **384 tests (0 failed, 0 skipped)**, research scripts, production Compose validation, API image build and Admin Web image build. [Documentation Governance #89](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47468404954) also passed on that exact head. These are CI/build validations only; no production migration, GHCR publication, deployment, real OAuth or credential-dependent provider validation was performed.

## Exact-head validation closeout — 2026-12-09

The regression-test checkpoint and the documentation checkpoint were validated on the exact branch head `b231a4c438ef02361bba00cad0835753e12e3d9b`:

- [Build #1549](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308195036) passed: restore and build succeeded with 0 warnings / 0 errors; 385 tests passed, 0 failed, 0 skipped; research scripts, production Compose validation, FreeLLM semantic diff tests, API production image and Admin web production image all passed.
- [Documentation Governance #108](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308194947) passed on the same exact SHA.
- The added regression test covers login by an already-existing configured master Admin while ownerless legacy Gateway API keys remain. It verifies identity reuse, assignment of only ownerless keys, preservation of key identity/metadata/revocation state and absence of a duplicate Admin.
- These checks validate the stated SHA only. Subsequent documentation commits require their own exact-head checks.

PR #29 remains open and Draft. No PR merge, production migration, GHCR publication or deployment was performed.

## Final exact-head validation — 2026-12-09

The current PR #29 head `48767c9b5de1d29ace522f74e3e935e1191cf8d5` passed [Build #1558](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311893406) and [Documentation Governance #115](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311893399).

- Build succeeded with 0 warnings and 0 errors.
- 385 tests passed; 0 failed and 0 skipped.
- FreeLLM semantic diff tests passed.
- Research-script validation, production Compose validation, API production image and Admin web production image all passed.

The earlier code checkpoint `b231a4c438ef02361bba00cad0835753e12e3d9b` also passed Build #1549 and Documentation Governance #108. The current HEAD now has its own successful Build #1558 and Governance #115 evidence.

PR #29 remains open and Draft. No PR merge, production migration, GHCR publication or deployment was performed.


## CI/CD integration state — 2026-12-12

Stage 2 security PR #37 has been integrated into `integration/consolidated` at `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad`. The exact PR #37 head `c237d60ad17110913df119a79b58f75b79f8812a` passed Build #1614, Documentation Governance #157 and FreeLLM Semantic Diff Validation #17 before merge.

Stage 3 efficiency PR #39 is now retargeted directly to `integration/consolidated`. A merge commit `1272563a6b2d47192930326dfa5a3fcfac469591` records the new base as an ancestor without changing the Stage 3 tree. Comparison against the new base is ahead-only (24 commits ahead, zero behind), and the PR diff contains only the 11 Stage 3 workflow/documentation files.

The retargeted PR #39 exact head passed:
- Build #1628 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634642)).
- Documentation Governance #170 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634625)).
- FreeLLM Semantic Diff Validation #31 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634626)).

PR #39 remains open and unmerged pending final documentation closeout validation. No GHCR publication, deployment, migration or production-secret operation was performed.


## Browser Playground SSE streaming — implementation checkpoint

**Implemented:** current PR #29 code checkpoint `24be64a617487ac5cb5b9cc3f9467f73057f4880`. The implementation was completed across API, Blazor client, and automated tests; the latest checkpoint adds explicit response flushes and empty-response cleanup.

- The authenticated `/account/playground/chat/completions` endpoint accepts `stream=true` while retaining strict boolean validation and the existing request-size/message validation.
- The endpoint preserves the current browser user's identity through the same AUTO execution and credential-eligibility pipeline, then reads the upstream response in bounded chunks, writes each chunk to `HttpResponse.Body` and flushes it so SSE events are not held in the server response buffer. It forwards relevant response headers, filters hop-by-hop/content-length headers, disables proxy buffering and does not materialize the full response.
- The Blazor Admin client requests `ResponseHeadersRead`, parses OpenAI-compatible SSE `data:` events, emits `choices[].delta.content` incrementally and propagates provider error events. The Playground updates the assistant bubble as tokens arrive; cancellation stops the in-flight browser request and retains any text already received.
- Existing non-streaming API behavior and the external public inference endpoints are unchanged. Multimodal message content and tool/function calls remain deferred.
- API tests verify `stream=true` forwarding, `text/event-stream` content type, response-body passthrough, user scoping and filtering of hop-by-hop headers. Three Admin-client tests cover streamed content deltas, multiline SSE data fields, request JSON, provider error events and rejection of non-SSE responses.
- The Blazor page removes an empty assistant bubble if the stream fails or is cancelled before any content arrives; partial content already received is retained.

**Validation:** exact head `24be64a617487ac5cb5b9cc3f9467f73057f4880` passed [Build #49009368701](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49009368701) and [Documentation Governance #49009368698](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49009368698). Build succeeded with 0 warnings / 0 errors; **388 tests passed, 0 failed, 0 skipped**; research scripts, production Compose, API image and Admin web image all passed. No credentialed real-provider call, production migration, publication or deployment was performed.


## Aspire + Docker — individual DEV container topology implementation

**Status:** Implemented in code/configuration on this branch; runtime verification pending.

- Replaced the API and Admin `AddDotnetProject` host-process resources with Dockerfile-backed Aspire container resources. Both use the repository root as build context and reuse the existing production Dockerfiles.
- Added the centrally pinned `Aspire.Hosting.Docker` 17.0.0 integration.
- API host port 5100 maps to container port 8080; Aspire probes `/health/ready`, injects the PostgreSQL database reference and preserves Development environment and Admin-origin settings.
- Admin host port 5200 maps to Nginx port 80 and waits for API readiness. Same-origin `/api/` requests are proxied to the API container; root-level `/admin/auth/` paths are also proxied for OAuth middleware callbacks.
- Development bypass is opt-in through the local AppHost container environment and is disabled in the static appsettings default. The Nginx startup script applies the opt-in only inside the local container. AppHost shares the API project's User Secrets ID and forwards configured OAuth client IDs/secrets to the API container only in Development; password/master-key values use secret parameters.
- PostgreSQL remains pinned to 18.7 with the existing persistent named volume.

**Not yet validated:** actual Docker container inventory/network DNS, Nginx-to-API routing, health-aware startup, browser sign-in, OAuth callback routing, database persistence across container replacement, and end-to-end startup on a developer machine. No local processes were started or stopped. Integrated shared-PostgreSQL/AppHost composition remains an open cross-repository decision. Containerized test/migration workflows remain pending.


## Aspire Docker individual-mode implementation — exact-head CI

The implementation checkpoint `b4bc9328e5bf2ed33d86f5df0a2ca6401a413f77` passed:

- [Build #49011659645](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49011659645): restore and Release build succeeded with 0 warnings / 0 errors; **388 tests passed, 0 failed, 0 skipped**; research-script validation, production Compose validation, API production image build and Admin web production image build all passed.
- [Documentation Governance #49011659655](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49011659655) passed on the same exact SHA.
- [FreeLLM Semantic Diff Validation #49011689659](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49011689659) is not recorded here; use the exact run inventory rather than assuming this check is part of the required implementation validation.

These checks validate compilation, automated tests, static repository checks and production image builds. They do **not** validate starting the Aspire AppHost or exercising Docker networking, Nginx proxying, browser authentication or persistence. The AppHost runtime smoke test remains the immediate next step.


## Docker-backed AppHost smoke-test automation — 2026-12-12

Added 'tools/dev/Invoke-AppHostSmokeTest.ps1' and wired it into the Build workflow after the Release build, automated tests and production image builds. The script starts the individual Aspire AppHost in Development, inspects only containers created by the test, verifies API/Admin/PostgreSQL inventory and port mappings, checks API/database readiness, exercises Admin root and same-origin Nginx-to-API routing, and confirms the Development-only bypass redirect. Cleanup removes only test-created containers and preserves the named PostgreSQL data volume.

**Validation state:** pending the Build and Documentation Governance workflows for the resulting branch HEAD. The test does not yet validate data persistence across container replacement, integrated shared-PostgreSQL mode, external OAuth callbacks or real provider credentials. Those remain separate acceptance/deferred items.


### AppHost smoke-test startup diagnosis — 2026-12-12

The first Docker-backed attempt reached the smoke-test launcher but the Aspire CLI tried to execute 'src/AiGateway.AppHost/bin/Debug/net11.0/AiGateway.AppHost', which was absent because the Build job had compiled only Release. This was an invocation/build-configuration mismatch, not a Docker or PostgreSQL failure. The CI workflow now builds the AppHost in Debug before invoking the documented Aspire CLI entry point; Release build, tests and production image builds remain unchanged. The corrected exact-head runtime result is pending.


### AppHost smoke-test headless launch — 2026-12-12

Exact head `7e9eaa96efeee6dbff6441c09814467e5e617ae4` failed Build runs [49013957104](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49013957104) and [49013951908](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49013951908) only in the Docker-backed AppHost smoke-test step: restore, Release build, tests, research scripts, Compose validation and both production image builds passed, and the smoke step ran for the full 600-second startup timeout without complete API/Admin/proxy readiness. The smoke launcher now passes `--no-launch-profile` so a headless CI runner does not bind the Aspire dashboard/resource service to the committed HTTPS launch profile (which requires a trusted developer certificate); it sets `ASPIRE_ENVIRONMENT=Development` explicitly and keeps unsecured transport for the local orchestration endpoints. The script also logs readiness progress every 30 seconds and, on failure, dumps container inventory/logs plus AppHost stdout/stderr, surfacing a bounded summary as a GitHub Actions error annotation. The smoke-test assertions are unchanged. Exact-head CI result for this change is pending.

Exact head `ae7f1f6511337fab495ebd0ef6dfc10b721d1bf4` still failed the smoke step in Build runs [49022533686](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49022533686) and [49022528809](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49022528809) (Documentation Governance passed): the API container was up and repeatedly returned HTTP 200 on `/health/ready` with database checks passing, so the remaining blocker is Admin startup or the Nginx same-origin proxy to the API, not API/PostgreSQL readiness. The smoke script now probes API, Admin and proxy independently and records each status/body in the failure annotation, and the default startup timeout is 300 seconds (API readiness was observed well within that window). Assertions remain unchanged; exact-head result pending.

Root cause found at exact head `a3493436a05006236193addff88b8a696e4b20a0` (Build [49025130191](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49025130191)): API and Admin both returned HTTP 200 and the Nginx proxy also returned HTTP 200, but with the API root route-catalog body instead of readiness — with a variable in `proxy_pass`, Nginx does not perform location-prefix substitution and the URI part replaced the whole request path, so `/api/health/ready` reached the API as `/` (and `/admin/auth/...` would lose its suffix the same way). `deploy/web/nginx.conf` now strips the `/api/` prefix with an explicit `rewrite ... break` and proxies without a URI part in both locations, preserving runtime DNS resolution. The same diagnostics showed Aspire/DCP publishes container ports on ephemeral host ports and proxies the fixed 5100/5200 endpoint ports, so the smoke test now asserts the 8080/tcp and 80/tcp target ports are published (fixed-port reachability is already proven by the readiness probes) instead of expecting 5100/5200 host bindings in `docker inspect`. Exact-head CI result pending.

Exact head `3e9f222f61bbfc0e085ff2b6d85280b497b531ff` (Build [49026059246](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49026059246)) proved the Nginx fix: API, Admin and same-origin proxy readiness all returned HTTP 200 with `database=ok`, and the Development bypass returned HTTP 302 through Nginx. The smoke test then failed only its PostgreSQL inventory assertion because `docker inspect` reports the image as `docker.io/library/postgres:18.7`, which the `postgres:18.7*` wildcard did not match; the pattern now allows the registry prefix. Exact-head CI result pending.

**Smoke test green:** exact head `61c26e4522d3891c3bc5681ab02896123979ca0a` passed Build [49026663398](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49026663398) and [49026670529](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49026670529) (restore, Release build, tests, research scripts, Compose validation, both production images, Debug AppHost build and the Docker-backed AppHost smoke test: API/Admin/PostgreSQL containers, readiness with database ok, same-origin Nginx proxy and Development bypass 302) and Documentation Governance [49026663196](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49026663196)/[49026670555](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49026670555) on the same SHA. This validates the individual Aspire+Docker DEV topology runtime in CI; persistence across container replacement, integrated shared-PostgreSQL mode, external OAuth callbacks and real provider credentials remain separate/deferred. Merge of PR #29 and synchronization of stacked PR #30 remain owner decisions.
