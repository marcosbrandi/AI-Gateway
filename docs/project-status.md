# AI Gateway — Auth-Gateway Integration Status

**Last updated:** 2026-12-12

This status belongs to `feature/auth-gateway-integration` (PR #30). It carries the reconciled catalog/multi-user/Playground baseline from PR #29 and adds AI-Gateway's consumer-side identity mapping and provisioning preparation. PR #29 and PR #30 remain open and Draft; neither original PR has been merged.

**Active work branch:** `feature/auth-gateway-integration`  
**PR #30 current head:** `8005ba8fd51b904d4d76cb9caf5c0642bc3ccdc0`.  
**PR #30 latest documentation head:** `8005ba8fd51b904d4d76cb9caf5c0642bc3ccdc0`. Documentation Governance #228 passed on this exact SHA; Build #1685 is in progress on this exact SHA. Earlier Build #1683 / Governance #226 apply only to `05171ae53d779410ccdfa050faf047d731ba1e6c`.  
**PR #30 pre-sync exact-head validation:** [Build #1564](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48313333332) passed 412 tests (0 failed, 0 skipped), 0 warnings / 0 errors, research scripts, FreeLLM semantic diff, production Compose validation and both production image builds. This evidence applies only to the pre-sync SHA above.  
**PR #29 base:** `integration/consolidated` at `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`.  
**PR #29 latest head:** `a21ffa00dca70438e3994393df220b1250fb369f` (test + README + project-status closeout).  
**PR #29 last fully validated checkpoint:** `cdc23e6d6cb402cf2078d71aab853cb491c3b224`; [Build #1536](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47648807201) passed 384 tests (0 failed, 0 skipped), 0 warnings / 0 errors, research scripts, FreeLLM semantic diff, production Compose and API/Admin production image builds; [Documentation Governance #102](https://github.com/marcosbrandi/AI-Gateway/actions/runs/47648807302) passed on the same SHA.  
**PR #29 test follow-up:** `902ceea4a26264f19bd895875a282d9fbdbc02aa` adds explicit assertions that rejected Playground requests do not invoke provider execution. The assertions cover malformed/invalid JSON and unsupported streaming (400), oversized requests with and without Content-Length (413), and invalid body-limit configuration (503). Exact-head Build #1590 (`48859560822`) and Documentation Governance #136 (`48859562460`) were created for PR #29 head `a21ffa00dca70438e3994393df220b1250fb369f`, but both ended in `startup_failure` before creating any job. No tests or documentation checks executed; no combined status is present. The older green runs do not validate the follow-up.  
**Completed stack-sync merge:** [commit `506e9666e6f3f6f865eeb8543b3c620039e4c403`](https://github.com/marcosbrandi/AI-Gateway/commit/506e9666e6f3f6f865eeb8543b3c620039e4c403). First parent: PR #30 pre-sync HEAD `fc1444fbb77a33dd7c5867d4b9a30c6350fb9fd6`. Second parent: sync branch HEAD `1242078e41c1920e2bddfc4ebd9bd84fdbdfa1a0`, based on PR #29 head `a21ffa00dca70438e3994393df220b1250fb369f`. The merge tree retains PR #30's Auth-Gateway identity changes and test claim, adds the PR #29 Playground provider-nonexecution assertions and existing-master legacy-key recovery regression test, and reconciles README/project-status.  
**PR #15 / #16:** both remain open and Draft with their source branch relationship unchanged.

## Auth-Gateway contract refinement — 2026-12-12

**Latest Auth-Gateway contract branch:** `foundation/identity-architecture` head `52070e2672c61428b4d0ba8e877461ef99179e53`; PR #1 remains open/Draft. The Proposed contract now explicitly preserves the original consumer session after successful linking.  

## Auth-Gateway browser gate update — 2026-12-12

Auth-Gateway POC code commit `f934fe252198211d2f6a0844500e930f8fcc5336` isolates the browser-test BFF from the primary issuer's injected 50-second refresh delay by using the no-delay issuer replica for server-to-server backchannel calls. The public browser redirect remains on the primary. CI #234 failed before any job steps started; no build/tests/browser validation ran. The latest POC branch memory/status head is `83206081c24fdb86a305521855d4d2b4b1638547`; Gate B remains open and the fix is unvalidated. Auth-Gateway's revised public contract remains Proposed on architecture branch head `93a2aa3211c68e656fedeea4d1aa5af2c388a77c`.

This AI-Gateway documentation follow-up advances PR #30 to `d056170245f74ae4a6d64c014cb6f29387f858b4`. No exact-head Build or Documentation Governance run was found for this docs-only head; Build #1683 / Governance #226 apply only to the preceding code/documentation head `05171ae53d779410ccdfa050faf047d731ba1e6c`.

## Shared Auth-Gateway dependency — 2026-12-12

The consumer plan's two required BFF lifecycle capabilities are now explicitly included in the Proposed Auth-Gateway public contract on `foundation/identity-architecture` (PR #1), latest contract branch head `c4252d9ca9869c54b750af2cdfb9ba45b0626a78`:
- Consumer-owned identity resolution/provisioning after OIDC validation and before BFF ticket persistence/session-cookie issuance.
- Explicit one-time account-linking challenge/callback support bound to the existing local user and exact local session.

This remains a proposal, not an approved or implemented package API. Exact method/interface signatures require a compiled consumer sample and security review. AI-Gateway's local user, activation, roles and account-linking policy remain consumer-owned.

The Auth-Gateway .NET 11 POC is at code commit `f3c0fc9860ea2f965d189ea1a1a81042eb6797c6`; CI [#233](https://github.com/marcosbrandi/Auth-Gateway/actions/runs/48303164794) passed build and 26 protocol/security tests but failed the Chromium browser refresh scenario. Gate B remains open. Therefore PR #30 does not replace the current Google/GitHub login path or implement the BFF callback integration yet.

### Synchronization and validation boundary

The completed synchronization is a branch-to-branch merge only. It is not a merge of PR #29 or PR #30 into `integration/consolidated`; neither original PR was retargeted or marked ready. Build #1564 validates only PR #30 pre-sync SHA `fc1444fbb77a33dd7c5867d4b9a30c6350fb9fd6`. Build #1594 (`48860710631`) for PR #30 head `87a14d1fe2713534f13185c8aa09f2464313f79b` and Build #1597 for pre-documentation head `6ff6ba3bd084e5e7652fdef9a3a8df32b52e24e9` both ended in `startup_failure` before creating any job. No tests executed and no combined status is present. The current documentation closeout head requires a fresh exact-head Build and Documentation Governance validation; the earlier Build #1564 applies only to pre-sync SHA `fc1444fbb77a33dd7c5867d4b9a30c6350fb9fd6`. The PR #29 new test/documentation commits also remain without exact-SHA CI evidence in this session.

No production migration, GHCR publication or production deployment was performed. Real Auth-Gateway OAuth/BFF session lifecycle, browser topology, real upstream provider validation, HTTPS, backup/restore and rollback remain deferred.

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

**Current compliance gap:** the AppHost currently starts PostgreSQL as a container but uses AddDotnetProject for API and Admin, so both application processes run on the host. This does not yet meet the Docker-only application runtime requirement. Existing API and Admin Dockerfiles are candidate build definitions; AppHost container integration, Development configuration, Nginx/API routing and container-based build/test/migration workflows remain to be implemented and validated.

The integrated DEV workflow must eventually share one PostgreSQL container with Auth-Gateway and Rockpedia, using separate databases and login roles. Integrated AppHost ownership remains a cross-repository decision. HML and PRD hosting decisions are deferred.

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

1. The independent review of PR #29's corrective implementation is complete. A regression test for the existing configured Admin / ownerless legacy-key path has been added; await exact-head CI validation before closing this review item. Keep PR #29 Draft unless a separate decision authorizes changing its status.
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


## Reconciliation validation and database baseline

The combined code tree passed on exact SHA `9df7060ff1a7c0cec4d6ed2599b7384918334a9c`. Build #1452 reported 337 passed, 0 failed and 0 skipped tests. Restore, build (0 warnings / 0 errors), PowerShell research-script validation, production Compose validation, API image build and Admin Web image build all succeeded. The test service ran PostgreSQL 18.7, aligned with the production Compose database version.

## M3 mapping contract reconciliation

The approved [Models.dev mapping contract v1](plans/models-dev-mapping-contract-v1.md) and its synthetic nested-shape fixture are preserved from the consolidated baseline. The Application-layer `ModelsDevCatalogParser` is the single implementation used by ingestion. The earlier Infrastructure-layer parser prototype and its duplicate test class were removed; the Application parser test suite now consumes the retained synthetic fixture. This avoids two competing parsers while preserving positive nested-shape coverage. Reference cost remains external metadata only and cannot change operational offers, internal economics, free/paid classification, quotas or routing.


## PR #29 — Playground and corrective hardening

**Status:** PR #29 remains open and Draft. Parent checkpoint `b567a801b6e15c2b0bc926d2cd157fe49d786b88` passed [Build #1544](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48306264705) and [Documentation Governance #104](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48306264618). Regression test added at `b8061ed6da05a5483ee73a997580417d78d5da1d`, docs checkpoint `b231a4c438ef02361bba00cad0835753e12e3d9b`; both await exact-head validation. Latest PR #29 branch head is included in PR #30 by the current stack-sync merge.

- Multi-turn Playground preserves and forwards the full conversation history through the account-scoped execution pipeline. Streaming, multimodal content arrays and tool calls remain outside the MVP.
- Legacy Gateway API keys left ownerless when the ownership migration ran without an Admin are assigned only to the configured master. Assignment is one-way; already-owned keys are never transferred. Existing key IDs, hashes, prefixes, names, active/revoked state and timestamps are preserved.
- Failed and cancelled synchronization runs terminate associated staged snapshots; interrupted-run recovery closes abandoned staged snapshots only after the source lease is no longer live.
- The queue worker checks for enabled Pending work before acquiring a source lease, avoiding empty-queue contention with deployment bootstrap.
- Bootstrap imports the packaged offline seed only when no active snapshot exists, then attempts online refresh. Existing active snapshots are never replaced by the packaged seed; failed online refresh preserves the last-known-good snapshot.
- Configured-master identity registration uses a transaction-scoped PostgreSQL advisory lock keyed by normalized master email. Ambiguous existing email ownership fails closed; external identities are not linked by email.
- The Admin frontend starts independently and polls until an active snapshot is available; API readiness and Web startup are not coupled to bootstrap completion.
- The External Catalog page presents an explicit access-denied state for authenticated non-Admin users; server-side authorization remains authoritative.


## Auth-Gateway consumer integration

### Scope

Prepare AI-Gateway to consume Auth-Gateway as its central identity provider. Keep this work separate from PR #29's catalog and Playground reconciliation.

### Implemented on this branch

- Added admin_user_identities, mapping a central identity's exact (Issuer, Subject) pair to one local AdminUser.Id.
- Enforced uniqueness for both (Issuer, Subject) and AdminUserId; a central identity cannot resolve to multiple local users and a local user cannot silently acquire a second central identity.
- Added IAdminUserIdentityStore with exact lookup and an explicit verified-link operation. Linking requires the caller to have already authenticated the local account and verified control of the central identity.
- Registered the identity store in the API.
- Introduced the consumer-local ai_gateway_user_id claim. Account-scoped endpoints resolve the local GUID from this claim instead of treating OIDC sub as a GUID.
- Added a compatibility path for existing AI-Gateway cookies only. It upgrades the old local NameIdentifier into the explicit local-user claim; the fallback is restricted to the legacy AiGateway.Admin authentication scheme.
- Added AdminUserClaimsTransformation to resolve validated central (iss, sub) into the local GUID and project local IsAdmin; central role claims and supplied local-user claims are stripped before local resolution.
- Hardened claim transformation so issuer and subject must be present on the same, unique authenticated ClaimsIdentity. Split issuer/subject claims and multiple issuer-bearing authenticated identities fail closed; local ID and role claims are removed from all identities before mapping.
- Added IAdminUserProvisioningService and AdminUserProvisioningService for first sign-in, verified-email policy, local self-registration, exact issuer/subject administrator bootstrap and explicit-link-required handling when an existing local email is encountered.
- Added typed AdminUserIdentityLinkRequiredException so the future BFF flow can route existing users into explicit account linking rather than returning a generic error.
- Added tests for exact issuer/subject resolution, uniqueness, no email-based linking, local claim resolution, legacy-cookie compatibility, central/local role separation, and cross-identity claim-combination rejection.
- Added the additive EF Core migrations for central identity mapping and nullable legacy identity fields, with a downgrade guard; updated the model snapshot.
- Made legacy ExternalProvider / ExternalSubject optional so a future central-identity-created local user does not need a fabricated legacy provider identity.

### Intentionally unchanged

- Google/GitHub authentication still operates as the current temporary login path. It has not yet been replaced by Auth-Gateway.
- Existing AdminUser.Id GUIDs and their Gateway API key, provider credential, quota and configuration relationships are preserved.
- Existing ExternalProvider / ExternalSubject values remain untouched. They are not converted into Auth-Gateway identities because the central sub cannot be inferred safely from an email or upstream provider subject.
- Local IsAdmin, activation and authorization remain owned by AI-Gateway.
- Public Gateway API-key authentication, upstream provider credentials, model routing and quotas are unchanged.
- No database migration was applied to a local or production database.

### Pending

1. Connect the Auth-Gateway BFF OIDC callback/session to the implemented provisioning service and exact (iss, sub) claim transformation.
2. Implement the explicit existing-account linking journey using the typed link-required result and verified-link store operation; never link by email.
3. Integrate the reusable AuthGateway.Bff and optional AuthGateway.Bff.EntityFrameworkCore packages.
4. Bind AuthGateway:Authority, AuthGateway:ClientId and AuthGateway:Providers from the consumer-safe JSON generated by the Auth-Gateway provider setup wizard.
5. Align Blazor, BFF, API and Nginx so browser traffic uses the intended same-origin BFF boundary.
6. Isolate AI-Gateway BFF session persistence from both the Auth-Gateway issuer database and AI-Gateway business data; persist Data Protection keys safely.
7. Validate OIDC audience/scope and the API resource-server trust boundary.
8. Remove the legacy Google/GitHub login only after end-to-end integration validation.

### Validation

**Historical exact-head validation:** PR #30 parent SHA `ea4b434e93e50b1e8a0aeff85f81091a43951bad` passed [Build #1545](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48306723169) (412 tests, 0 failed, 0 skipped; 0 warnings / 0 errors; FreeLLM semantic diff passed). Build #1550 passed on stack-sync checkpoint `d824f44db4dd31f8674b864878b4760592f2a2b3` (412 tests, 0 failed, 0 skipped; 0 warnings / 0 errors; FreeLLM semantic diff and both production images passed). The later docs/merge-only stack-sync head `b5d38091658bc4e79d00a3481c302bd566d1edc0` includes PR #29's validation closeout; Build #1555 is in progress. No Documentation Governance result is claimed for these PR #30 SHAs. Earlier Build #1542 on `00239fe` and Build #1526 on `01ccec60` are historical. CI does not validate real Auth-Gateway OIDC login, session persistence, token lifecycle, browser flow or production database migration; those remain unvalidated.

Earlier Builds #1516, #1524 and #1525 are historical validation on earlier implementation SHAs and are superseded by the exact-head Build #1526 evidence above.

- Real Auth-Gateway login, session persistence, token lifecycle, browser validation and database migration execution remain pending.
- The BFF callback must call the local provisioning service only after OIDC protocol validation and before issuing a consumer session; the exact package extension hook remains pending until AuthGateway.Bff exposes its supported public contract.
- Claims transformation requires issuer and subject to come from the same unique authenticated identity; it never composes identity claims across separate ClaimsIdentity instances.
- Explicit account linking is specified as a one-time server-side transaction bound to the already authenticated local user/session; no public endpoint accepts raw issuer/subject values.
- PR #30 remains open and Draft; the latest stack-sync merge preserves both histories and incorporates PR #29's new regression-test/docs checkpoint; no production migration, publication or deployment has been performed.

Detailed decisions and acceptance criteria: [Auth-Gateway Integration Plan](plans/auth-gateway-integration.md).

## Exact-head validation closeout — 2026-12-09

The current stack-sync head `d824f44db4dd31f8674b864878b4760592f2a2b3` passed [Build #1550](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308303892):

- Restore and build succeeded with 0 warnings / 0 errors.
- 412 automated tests passed, with 0 failed and 0 skipped.
- Research-script validation, production Compose validation and FreeLLM semantic diff tests passed.
- Both the API production image and Admin web production image built successfully.

This is exact-SHA Build evidence for the stack-sync head, which contains PR #29's regression-test checkpoint. No Documentation Governance result is claimed for this SHA. Later documentation commits require their own exact-head checks.

PR #30 remains open and Draft, stacked on PR #29. No PR merge, production migration, GHCR publication or deployment was performed.

## PR #29 inherited exact-head validation — 2026-12-09

PR #29's checkpoint `b231a4c438ef02361bba00cad0835753e12e3d9b` passed both [Build #1549](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308195036) and [Documentation Governance #108](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308194947). Build #1549 reported 385 passed tests, 0 failed, 0 skipped, 0 warnings and 0 errors; research scripts, production Compose, FreeLLM semantic diff and both production image builds passed. This evidence applies to that exact PR #29 checkpoint, not to subsequent documentation commits or this PR #30 branch head.

## Final exact-head validation — 2026-12-09

The current PR #30 stack-sync head `ea8f4ecaeb601d8d2b447c05eadd44dc5a093984` passed [Build #1559](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311943892).

- Build succeeded with 0 warnings and 0 errors.
- 412 tests passed; 0 failed and 0 skipped.
- FreeLLM semantic diff tests passed.
- Research-script validation, production Compose validation, API production image and Admin web production image all passed.

The earlier PR #30 checkpoint `d824f44db4dd31f8674b864878b4760592f2a2b3` also passed Build #1550. No Documentation Governance result is claimed for PR #30.

PR #30 remains open and Draft, stacked on PR #29. No PR merge, production migration, GHCR publication or deployment was performed.


## CI/CD integration state — 2026-12-12

Stage 2 security PR #37 has been integrated into `integration/consolidated` at `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad`. The exact PR #37 head `c237d60ad17110913df119a79b58f75b79f8812a` passed Build #1614, Documentation Governance #157 and FreeLLM Semantic Diff Validation #17 before merge.

Stage 3 efficiency PR #39 is now retargeted directly to `integration/consolidated`. A merge commit `1272563a6b2d47192930326dfa5a3fcfac469591` records the new base as an ancestor without changing the Stage 3 tree. Comparison against the new base is ahead-only (24 commits ahead, zero behind), and the PR diff contains only the 11 Stage 3 workflow/documentation files.

The retargeted PR #39 exact head passed:
- Build #1628 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634642)).
- Documentation Governance #170 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634625)).
- FreeLLM Semantic Diff Validation #31 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634626)).

PR #39 remains open and unmerged pending final documentation closeout validation. No GHCR publication, deployment, migration or production-secret operation was performed.
