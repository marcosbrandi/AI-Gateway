# AI-Gateway — Consolidated Implementation Status

**Last updated:** 2026-12-25  
**Owning branch:** `integration/consolidated`  
**Last implementation-validated PR head:** `74126ff26f350bbacb84ecf530f2585a73921419`  
**Latest integration commit:** `52903abd26eff215ec2aa013ce574083cece7b15` (PR #117 security fix; YamlDotNet 18.1.2 pin). PR #85 post-merge Build and Documentation Governance passed on `1daa93df214351ea7c6801d243378305e754b22e`; PR #86 post-merge Documentation Governance and Build run [50137473868](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50137473868) both passed on squash commit `59c01b335e0e8e2a6fe43c67a0772c3f8c9ecf3d`; the Build included the Docker-backed Aspire AppHost smoke test.

> This is the authoritative current snapshot. Older dated sections below are retained as implementation history; statements about branch heads, open PRs, pending decisions or work-package state are historical wherever they conflict with this section.

## Ecosystem SSE-only architecture adoption — documentation branch

- Owner decision: SSE is the exclusive approved transport for server-to-browser live updates across the active Rockpedia ecosystem; HTTP remains authoritative for commands and reads. SignalR is rejected.
- The project-specific adoption is documented in [AI-Gateway ADR-003](https://github.com/marcosbrandi/AI-Gateway/pull/115) and the [architecture guide](architecture.md#live-ui-update-transport).
- The existing Playground already uses SSE for token-by-token response streaming. This decision also governs future one-way dashboard and operational notifications, but does not require adding endpoints without a concrete product need.
- Documentation-only branch work; no runtime code or dependencies changed. The implementation branch now includes the YamlDotNet security fix at `52903abd26eff215ec2aa013ce574083cece7b15`; this documentation branch is proposed and unmerged. No production validation is implied.

## Implemented baseline

- **Models.dev catalog:** full ingestion lifecycle with 10,162-model integrity-checked offline seed, source snapshots, synchronization queue, PostgreSQL lease/fencing, atomic publication, Admin status/history/enqueue API and UI. Failed refresh preserves the last-known-good snapshot.
- **Multi-user accounts:** per-user upstream provider credentials and enablement; per-user Gateway API keys (32 random bytes generated, SHA-256 hash stored); user-scoped quota observations and eligibility; account Dashboard.
- **Inference and Playground:** OpenAI-compatible external API; browser Playground with multi-turn conversation history and token-by-token SSE streaming. Both use the same user-scoped eligibility policy. Tool calls and multimodal content remain outside the current MVP.
- **Security:** SSRF/endpoint guard and redirect protections; configurable rate limits and account creation bounds; Development bypass and AppHost fail-closed protections; cookie-origin protections and production Secure cookies.
- **Registration and approval (PR #64):** open registration with administrator approval. New local accounts start Pending and cannot use gateway, credentials, Gateway API keys, Dashboard or Playground until Approved. Rejected accounts remain blocked but can later be approved. Existing accounts were grandfathered Approved by additive migration; configured master/bootstrap administrator and Development bypass are immediately Approved.
- **Limits:** authentication 20/min; account 120/min; gateway and Playground 60/min; expensive operations 30/min; at most 20 active Gateway API keys and 100 provider credentials per user.
- **Provider endpoint policy:** Antseed-only local endpoint allowlist in Development; no local-endpoint exception outside Development.
- **Identity provisioning (PR #30):** exact `(Issuer, Subject)` identity mapping to a local AdminUser, explicit account linking (no email-only linking), verified-email provisioning policy, trusted issuer/claim isolation and concurrency-safe identity resolution are implemented. The Auth-Gateway OIDC/BFF callback and browser session lifecycle are not connected; current Google/GitHub login remains in place.
- **DEV topology:** individual-mode Aspire AppHost runs API, Admin and PostgreSQL using Docker-backed resources. Integrated AppHost/shared PostgreSQL across the three projects, persistence across container replacement and containerized migration workflows remain deferred.

## Current branch, PRs and CI

- Owning branch: `integration/consolidated`; latest integration commit `59c01b335e0e8e2a6fe43c67a0772c3f8c9ecf3d` (PR #86 documentation-only squash merge). PR #85's exact head `74126ff26f350bbacb84ecf530f2585a73921419` passed required `build` and `documentation-contract`; both post-merge push checks passed on `1daa93df214351ea7c6801d243378305e754b22e`. PR #86's exact head `0520ef7d9228ffbaa3d07524a86ff430220f37cd` also passed both required checks; its post-merge Documentation Governance and Build both passed on the exact squash commit `59c01b335e0e8e2a6fe43c67a0772c3f8c9ecf3d` (Build run [50137473868](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50137473868), including the Docker-backed Aspire AppHost smoke test).
- PRs #29, #30, #52 and #64 are merged into this branch.
- PR #72 is merged at `61f52e6c0c9991b60bc497ab3096e4f76509e665`; `.github/workflows/build.yml` includes `README.md`, `AGENTS.md` and `docs/**` in both pull-request and push path filters.
- PR #67 and PR #70 are merged. PR #77 reconciled the branch README, project status, architecture, Auth-Gateway plan and documentation-contract validator; its exact PR head `bf70b916f35f65aa002f27743385712540d29642` passed both required checks. The PR #77 merge commit is `d9954244c990f0e22ff661b76b477ff44e316628`.
- PR #79 corrected the implementation-validated SHA references and Auth-Gateway plan; merged as documentation-only commit `ba18374886a92743c6c58e03572118a29007dd37`.
- PR #80 merged at `1f78dadb917cabe8eff897ec95d71cbc1cc6fcd4` (exact PR head `405bbee3b9b7c821f64749308a9e123656e4c168`). Build, `documentation-contract` and `validate` passed on the exact merge commit. It converts the scanner to a reusable `workflow_call` worker; no scheduled dispatcher was added to `master`. The owner deferred FreeLLM discovery/automation, so the worker remains dormant.
- `docs/architecture.md` was reconciled with the consolidated implementation: PR #15 is historical source-workstream evidence, the identity/registration behavior reflects PRs #30/#64, and Playground SSE streaming is documented accurately.
- Exact post-merge checks on the PR #77 merge commit: [Build](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50066982910/job/154352190241) and [documentation-contract](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50066982927/job/154352189796) both completed successfully on exact SHA `d9954244c990f0e22ff661b76b477ff44e316628`.
- PR #48 remains open as an optional Draft GitHub Actions MCP controller, head `cc7f3d4dc8075955148ad8c302b5a96ac9b99fc3`, target `integration/consolidated`, recorded base `ab3a55e019b727b59159267cefe3ef7cecbeff5b`. It remains stale/diverged and untouched, unsynchronized, unactivated and unmerged.



## Documentation contract compatibility

The documentation-contract validator was aligned with the current repository governance: it now recognizes `master` as the canonical global-memory branch and accepts the current `Owning branch` status label. This fixes stale validation assumptions without removing required README/AGENTS/status checks or the implementation-change documentation requirement.

## Validation boundaries / deferred work

Not yet validated or not performed:
- Real Auth-Gateway OIDC/BFF callback, browser topology, session creation/renewal/revocation and login cutover.
- Credentialed upstream provider validation and real inference.
- Integrated DEV AppHost/shared PostgreSQL across AI-Gateway/Auth-Gateway/RockPedia; persistence across container replacement and containerized migration workflows.
- Production database migration, GHCR publication, HML/PRD hosting/deployment, HTTPS/DNS, backup/restore and rollback.
- Full operational validation of the updated Pages and publish-images workflows. The FreeLLM worker is integrated as a reusable `workflow_call`, but no dispatcher/schedule exists on `master`; no recurring scan is operational. The owner deferred this optional research source to a future phase.

## Next safe work

1. Continue provider-independent implementation and deterministic tests; PR #86 post-merge Build and Documentation Governance are complete.
2. Continue provider-independent implementation and deterministic tests; defer credentialed provider validation and real inference to their designated phase.
3. For Auth-Gateway integration, consume only the compiled and approved BFF consumer contract; keep the existing login until browser/session end-to-end validation passes.
4. Refresh this status when implementation, scope, exact-head CI or deferred boundaries materially change; propagate cross-branch facts through a separate governance PR to `master`.
5. Keep the FreeLLM worker dormant. Do not add a dispatcher, schedule, or invoke scans unless the owner explicitly resumes this future research source.

---

# AI Gateway — Auth-Gateway Integration Status

**Last updated:** 2026-12-16


## Documentation-only Build validation — 2026-12-16

The required `build` status check was not being created for documentation-only pull requests because `.github/workflows/build.yml` filtered out `README.md`, `AGENTS.md` and `docs/**`. The workflow path filters now include those paths for both pull requests and pushes, so the required Build check executes for documentation-only changes as well. This is a CI validation-policy correction; it does not change application runtime behavior.

## Product decisions: registration approval, limits, allowlist — 2026-12-13

The owner decided the open product questions on 2026-12-13:

1. **Registration is open with approval.** A new local account (external
   Google/GitHub login today, Auth-Gateway provisioning next) starts
   `Pending` and cannot use the gateway, provider credentials, Gateway
   API keys, dashboard or Playground until an administrator approves it
   (`GET /internal/users`, `POST /internal/users/{id}/approve|reject`,
   Admin UI `/users`). A `Rejected` account stays blocked and can be
   approved later. The configured master / bootstrap administrator and
   the Development bypass are approved immediately, and accounts that
   existed before this change are grandfathered as `Approved` by the
   additive migration `20261213_AddAccountApprovalStatus` (column
   default `Approved`). A pending account may still sign in and read its
   own status via `/admin/auth/me` (`approvalStatus`).
2. **Rate and creation limits are kept** at the values introduced by the
   security-audit fixes: auth 20/min, account 120/min, gateway and
   Playground 60/min, expensive 30/min; at most 20 active Gateway API
   keys and 100 provider credentials per user. They remain configurable
   under `AiGateway:RateLimiting` / `AiGateway:AccountLimits`.
3. **Local-provider allowlist stays Antseed-only, Development-only.**
   Outside Development there is no local-endpoint exception to the
   provider endpoint guard.
4. **A verified email is required** to provision a local account
   (`RequireVerifiedEmail` defaults to `true`).
5. **One local account per central identity.** The unique
   `(Issuer, Subject)` and unique `AdminUserId` indexes on
   `admin_user_identities` already enforce the one-to-one mapping; this
   decision keeps it that way.

## Pages workflow trigger after default-branch rename — 2026-12-13

The repository default branch was renamed from `main` to `master` on
2026-12-13. PR #62 (`chore/pages-trigger-master`) updates the remaining
residue on `integration/consolidated`: `.github/workflows/pages.yml` now
triggers on push to `master` instead of `main`, keeping the
`foundation/**` trigger unchanged. No other workflow or product behavior
changes.

## Dependabot flow and documentation contract — 2026-12-13

PR #56 (documentation-contract exemption for `dependabot/*` branches) was
merged into `integration/consolidated` on 2026-12-13 (merge commit
`c7e00542`). Dependabot could not rebase or recreate PR #43/#44: the
all-branches ruleset blocks the force-push and branch deletion those
operations need, and updating the branches through the GitHub App is
refused because the merge touches workflow files. The 18 NuGet updates
from PR #43 are therefore applied by a regular branch on top of the
current `integration/consolidated` (with `Aspire.Hosting.Docker` aligned
to 17.0.1 alongside the other Aspire packages), and PR #43 is closed as
superseded once that branch merges. PR #44 (GitHub Actions majors) stays
open for the owner's decision; its rebase is blocked by the same ruleset.

On 2026-12-13 the owner chose to apply the GitHub Actions majors through
a regular branch instead of weakening the ruleset. PR #59
(`chore/actions-dependabot-44-updates`) therefore applies the same 9
SHA-pinned updates proposed by Dependabot PR #44 on top of the current
`integration/consolidated`: `actions/checkout` 5.1.0 -> 7.0.1,
`actions/setup-dotnet` 5.4.0 -> 6.1.0, `actions/cache` 4.2.4 -> 6.1.0,
`actions/upload-artifact` 4.6.2 -> 7.0.2, `actions/configure-pages`
5.0.0 -> 6.0.0, `actions/upload-pages-artifact` 4.0.0 -> 5.0.0,
`actions/deploy-pages` 4.0.5 -> 5.0.1, `docker/login-action` 3.7.0 ->
4.8.0, and `docker/build-push-action` 6.19.2 -> 7.4.0. PR #59 replaces
#44 because the all-branches ruleset blocks Dependabot from rebasing or
recreating its own branch; #44 itself was not modified. Residual risk:
the pull-request checks exercise the build/documentation workflows, but
they do not exercise the Pages deployment, `publish-images`, or
`freellm-scan` workflows, so green checks on PR #59 do not prove those
major updates in those workflows. Merging PR #59 remains a separate
owner decision.


PR #30 was merged into `integration/consolidated` on 2026-12-12 (merge
commit `3f16196a`); the PR #30 draft/open wording below is historical.
Dependabot version updates target `integration/consolidated` (see
`.github/dependabot.yml` on `main`). Their generated branches never update
`docs/project-status.md`, so `Validate-DocumentationSync.ps1` now exempts
`dependabot/*` head branches from the project-status-in-diff requirement
(all other contract checks still apply); the task that merges a dependency
update records it here and in global governance under the materiality sync
rule. Dependabot security updates target the default branch (`main`) by
GitHub behavior, but the product manifests live only on
`integration/consolidated`, so security fixes for product dependencies are
applied as update PRs to `integration/consolidated` after alert triage,
not merged into `main`.

This status belongs to `feature/auth-gateway-integration` (PR #30). It carries the catalog/multi-user/Playground baseline merged via PR #29, the PR #52 security fixes, and AI-Gateway's consumer-side identity mapping and provisioning preparation. PR #30 targets `integration/consolidated`, remains open and Draft, and has not been merged.

**Active work branch:** `feature/auth-gateway-integration` (PR #30, open, Draft)  
**PR #30 base:** `integration/consolidated` at `7f602e20` (retargeted from the merged PR #29 branch and synchronized by explicit two-parent merge; first parent `c0114b7f`, second parent `7f602e20`; only `README.md` and this file conflicted).  
**PR #29:** merged into `integration/consolidated` on 2026-12-12 (merge commit `ad9b3cd2`).  
**PR #52:** security-audit high findings merged into `integration/consolidated` (merge commit `7f602e20`); post-merge `build` + `documentation-contract` green on that exact SHA.  
**PR #15 / #16:** both remain open and Draft with their source branch relationship unchanged.

### Security audit high findings — fix branch (2026-12-12)

- Branch `fix/security-audit-high-findings` from `integration/consolidated`
  at `ad9b3cd27eff938f615dbb2d1d5699333ad7cb0a` (PR #29 merge commit).
  Merged into `integration/consolidated` via PR #52 (merge commit `7f602e20`) after pre-merge review fixed the Playground rate-limit partition.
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
  timeout/header policy, global provider health, TLS/compose hardening and similar items) remain for later phases; repository settings and security files were applied separately on 2026-12-12 (rulesets with required PR/checks, secret scanning + push protection, Dependabot, private vulnerability reporting, CodeQL, `SECURITY.md` via PR #53).
- Pending owner decisions: whether registration stays open, the numeric
  rate/creation limits, and the local-provider allowlist contents. Defaults
  above are conservative proposals, not recorded owner decisions.
- Exact-head CI evidence is recorded in the PR; do not treat this section
  as validation of any specific SHA.


## PR #30 pre-merge review fixes — 2026-12-12 (evening)

The read-only pre-merge review of PR #30 (synchronized head `c78cd881`,
required checks green on that exact head) approved the identity-mapping base
with three punctual fixes, applied on this branch before merge:
(1) provisioning and identity linking are idempotent under concurrency —
a unique-index insert race re-resolves the winner instead of failing, with
relational PostgreSQL concurrency tests; (2) duplicated `iss`/`sub` claims
fail closed and the local user claim is accepted only as a single value from
an authenticated identity; (3) `docs/plans/auth-gateway-integration.md` was
reconciled with the current Auth-Gateway state (foundation merged to
`master`, Gate B closed with CI #236, items 1–10 principles decided,
compiled consumer sample under construction, BFF contract still Proposed on
undecided points). Pending owner product decisions remain proposals, not
recorded decisions: `AllowSelfRegistration` default, verified-email
requirement, and definitive one-to-one cardinality. Merging this base does
not connect the OIDC/BFF callback, authorize login cutover, or authorize
production migration/deployment.

## Auth-Gateway contract refinement — 2026-12-12

The Proposed contract explicitly preserves the original consumer session after successful linking. (Historical branch head `52070e2`; the foundation has since merged to Auth-Gateway `master`.)  

## Auth-Gateway state update — 2026-12-12

Auth-Gateway's architecture foundation was merged to its `master` (PR #1), Gate B (real Chromium Blazor/BFF) closed with CI #236 green, the OIDC core ADR-003 was accepted without fixing upstream providers, and OpenIddict was selected as the issuer library. Registration/access, client registration, token/session and dynamic-provider decisions continued to be registered on `master` during 2026-12-12. The BFF public contract remains **Proposed** on the points not yet decided, including the two capabilities this branch requires (local provisioning hook before session creation and one-time account linking preserving the original session): documented, not approved, and no compiled consumer sample exists yet. PR #30 therefore still does not replace the current Google/GitHub login path or implement the OIDC/BFF callback.

## Shared Auth-Gateway dependency — 2026-12-12

The consumer plan's two required BFF lifecycle capabilities are explicitly included in the Proposed Auth-Gateway public contract (foundation merged to Auth-Gateway `master` via PR #1; contract still Proposed on undecided points):
- Consumer-owned identity resolution/provisioning after OIDC validation and before BFF ticket persistence/session-cookie issuance.
- Explicit one-time account-linking challenge/callback support bound to the existing local user and exact local session.

This remains a proposal, not an approved or implemented package API. Exact method/interface signatures require a compiled consumer sample and security review. AI-Gateway's local user, activation, roles and account-linking policy remain consumer-owned.

Gate B closed on 2026-12-12 (CI #236), but that validates the POC, not a published BFF package contract. PR #30 does not replace the current Google/GitHub login path or implement the BFF callback integration yet.

### Synchronization and validation boundary

The 2026-12-12 synchronization retargeted PR #30 to `integration/consolidated` (`7f602e20`) and merged that head into this branch, resolving only documentation conflicts. It is not a merge of PR #30; the PR remains Draft. Exact-head validation of the synchronized head is recorded in the PR; earlier runs validate only their own SHAs.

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

**Current status — deferred (owner decision, 2026-12-17):** `models.dev` remains the primary and authoritative model/provider catalog. FreeLLM.sh is an optional complementary research source for a future phase. PR #80 merged the reusable worker at `1f78dadb917cabe8eff897ec95d71cbc1cc6fcd4`, but no scheduled dispatcher exists on `master`; recurring discovery is not operational. Do not schedule or invoke the worker unless the owner explicitly resumes this scope.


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

1. Review PR #30 against `integration/consolidated`; merge remains an owner decision. Exact-head `build` + `documentation-contract` evidence is recorded in the PR.
2. Keep real Google/GitHub OAuth and upstream provider credential validation deferred to their dedicated validation phase (issue #8).
3. Keep production migration, GHCR publication, deployment, HTTPS, backup/restore and rollback deferred until explicitly authorized.
4. Verify persistent PostgreSQL data across container replacement; do not claim this from the configured named volume alone.
5. Keep integrated shared-PostgreSQL/AppHost composition pending until the cross-repository ownership decision is made.
6. Keep FreeLLM discovery as a research sensor; verify promising candidates against official provider sources before changing seed or AUTO policy.
7. Owner decisions pending: whether registration stays open, numeric rate/creation limits, and the local-provider allowlist. Current defaults are proposals.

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

**Status:** PR #29 merged into `integration/consolidated` on 2026-12-12 (`ad9b3cd2`), followed by PR #52 security fixes (`7f602e20`). Historical checkpoint evidence below applies only to its own SHAs.

- Multi-turn Playground preserves and forwards the full conversation history through the account-scoped execution pipeline. The initial non-streaming MVP was subsequently extended with browser SSE streaming in the PR #29 follow-up below. Multimodal content arrays and tool calls remain deferred.
- Legacy Gateway API keys left ownerless when the ownership migration ran without an Admin are now assigned only to the configured master: on the master's first verified external sign-in, or by the startup bootstrapper when the master already exists. Assignment is one-way (ownerless to master only); already-owned keys are never transferred. Existing key IDs, hashes, prefixes, names, active/revoked state and timestamps are preserved. Regression tests cover later master registration, ordinary-user isolation and bootstrap recovery.
- Failed and cancelled synchronization runs now terminate associated staged snapshots; interrupted-run recovery closes abandoned staged snapshots only after the source lease is no longer live.
- The queue worker probes for enabled Pending work before acquiring a source lease, avoiding empty-queue contention with deployment bootstrap.
- Bootstrap imports the packaged offline seed only when no active snapshot exists, then attempts an online refresh. Existing active snapshots are never replaced by the packaged seed; failed online refresh preserves the last-known-good snapshot. Generic seed synchronization failures receive at most three bounded attempts, and retries stop if another executor publishes an active snapshot.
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

## Operational persisted offers — PR #85

- **PR:** [#85 — account-scoped operational provider offers](https://github.com/marcosbrandi/AI-Gateway/pull/85), merged into `integration/consolidated` by squash as `1daa93df214351ea7c6801d243378305e754b22e`.
- **Exact-head validation:** PR head `74126ff26f350bbacb84ecf530f2585a73921419` passed required `build` and `documentation-contract` checks. Build included .NET restore/build/tests, research-script validation, production Compose validation, API and Admin production image builds, Aspire AppHost build and Docker-backed AppHost smoke test. These checks ran on the exact PR head; post-merge push checks for the squash commit are tracked separately.
- **Implementation status:** merged and CI-validated on the exact PR head.
- Adds an authenticated read-only `GET /account/offers` query over persisted PostgreSQL provider offers, discovered models, providers, provider health, and only the signed-in user's provider settings and credential status.
- Adds the Blazor/MudBlazor Operational offers page with search and pricing/account-setup filters.
- The page is deliberately distinct from the public `models.dev` reference catalog and does not invoke catalog synchronization, provider discovery, or upstream requests.
- Credential material and other users' account state are never returned.
- “Setup ready” is a configuration/last-known-state indicator, not a guarantee of runtime eligibility; routing may still reject candidates due to quota, protocol, capability, or changing health.
- Unknown prices remain unknown and are not treated as free.
- No real provider credentials or inference are required for this feature. FreeLLM remains deferred.

## Dependency security patch — PR #117

**Last updated:** 2026-12-25  
**Change branch:** `security/fix-yamldotnet-ghsa-r5w3-c3gf-w53h-2026-12-25`  
**Status:** Merged into `integration/consolidated` at `52903abd26eff215ec2aa013ce574083cece7b15`; exact PR head `ae8b05bfc8c486093527ab10baae1a5dda55033b`.

- Centrally pins the transitive `YamlDotNet` dependency to patched version `18.1.2` because the consolidated dependency graph restored affected version `18.1.0` through `Aspire.Hosting.AppHost`.
- The GitHub Advisory `GHSA-r5w3-c3gf-w53h` identifies versions before `18.1.2` as affected by uncontrolled recursion in YAML node hashing, with potential unauthenticated denial of service when crafted YAML is processed.
- The existing `CentralPackageTransitivePinningEnabled` setting applies the pin without introducing a direct runtime package reference.
- Build run [#51858842538](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51858842538) passed on exact PR head `5894b4ec392f39448dbc375d895ff3687e49bf63`, including restore, Release build, automated tests, research-script validation, production Compose validation, API/Admin production image builds, Aspire AppHost build and Docker-backed AppHost smoke test.
- Build run [#51859464623](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51859464623) passed on the exact PR head, including restore, Release build, automated tests, research-script validation, production Compose validation, API/Admin production image builds, Aspire AppHost build and Docker-backed AppHost smoke test. Documentation Governance run [#51859469962](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51859469962) also passed on the exact PR head.
- PR #117 was squash-merged on 2026-12-25. No deployment, production migration, credentialed provider call or runtime service behavior change is part of this security patch.
