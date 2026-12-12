# AI-Gateway - Deployment Execution Checklist

Branch: integration/consolidated
Scope: review and stabilize the consolidated architecture branch. The source branches deployment/free-hosting and foundation/architecture remain frozen and are not modified by consolidation work.

## Operating rules
- Work only on integration/consolidated for consolidation work.
- Never merge, rebase, cherry-pick, reset, force-push, or modify another branch as part of this plan.
- Every step has a checkpoint and retry procedure.
- Do not claim execution success from static inspection when runtime evidence is required.
- Keep credentials and secrets out of source control and browser code.

## Phase A - Branch integrity
- [x] Verify active branch.
- [x] Verify branch HEAD.
- [x] Verify PR/base relationship.
- [x] Identify changes after the known clean deployment baseline.
- [x] Inspect current Admin, API, authentication and AppHost implementation.

Success: branch ownership and current state are unambiguous.
Retry: re-read branch metadata, ancestry and branch documentation; stop if ownership is ambiguous.

## Phase B - Finish Admin / Control Plane integration
### B1 - Blazor WebAssembly
- [x] Confirm Admin is pure Blazor WebAssembly.
- [x] Confirm no server-side interactive components remain.
- [x] Confirm API base URL is browser-safe.
- [x] Confirm no Gateway/provider secret is embedded in WASM.

Evidence: Admin uses Microsoft.NET.Sdk.BlazorWebAssembly and WebAssemblyHostBuilder; index.html is static; no InteractiveServer/AddInteractiveServerComponents references were found in the branch; the browser configuration contains only the API base URL.

Success: Admin remains a pure browser client and contains no Gateway/provider credential.
Retry: if server-side hosting or a secret is discovered, remove the dependency and repeat the B1 inspection.

### B2 - Authentication
- [x] **Local validation path:** Development authentication bypass is available for the configured administrator email; external OAuth validation is deferred.
- [x] Local development authentication bypass validated.
- [x] Admin session established with the development bypass.
- [x] Admin authorization validated on protected management operations.
- [x] Logout/session lifecycle validated.
- [x] Inactive-user behavior validated.
- [ ] **Deferred:** Validate external-session isolation from Admin cookie with Google/GitHub.
- [ ] **Deferred:** Validate external OAuth bootstrap policy with Google/GitHub.

Build validation:
- Build #491 passed restore, build, test, research-script validation, and deployment-container build.
- Build #492 passed after separating external OAuth callback paths.
- Build #493 passed the resulting pull-request validation.

Static review:
- External OAuth is configured for Google and GitHub.
- External OAuth uses a separate External cookie scheme.
- Admin authentication uses a separate AiGateway.Admin cookie scheme.
- OAuth provider callbacks use `/admin/auth/external-callback/{provider}` and redirect into `/admin/auth/callback/{provider}` for Admin-session establishment.
- Bootstrap requires AI_GATEWAY_ADMIN_EMAIL and an empty AdminUsers table for first-user creation.
- Existing inactive users are rejected.
- Management endpoints use the Admin authorization policy.
- Runtime/browser validation for external OAuth is intentionally deferred. Local validation uses the development bypass only.

Success: configured Admin authenticates through Google/GitHub, external and Admin sessions remain separated, inactive users are denied, and protected management endpoints require Admin authorization.
Retry: classify failures as OAuth configuration, external session, Admin cookie, bootstrap policy, authorization, or browser integration; fix only the failing layer and rerun the complete B2 gate.

### B3 - Admin/API
- [x] Browser-to-API CORS validated.
- [x] Browser credentials/cookies validated.
- [x] Authenticated Admin API calls validated.
- [x] Unauthenticated rejection validated.
- [x] Deep-link navigation and refresh validated.

Success for this phase: static/deterministic integration is correct and no Gateway/provider secret reaches the browser. Real browser validation is deferred.
Retry: for static/deterministic failures, fix only the affected layer and repeat B2/B3. Runtime failures belong to the later real-validation phase.

## Phase C - Local Aspire
### C1 - Static composition
- [x] API resource.
- [x] Admin WASM resource.
- [x] PostgreSQL resource.
- [x] Persistent PostgreSQL volume.
- [x] API to PostgreSQL reference.
- [x] Admin remains a browser-native resource; API URL is supplied by browser configuration rather than server environment injection.
- [x] API health check validated.
- [x] Aspire AppHost startup validated.
- [x] API starts successfully.
- [x] Admin starts successfully.
- [x] PostgreSQL starts successfully.
- [x] Migrations initialize successfully.
- [x] `/health` succeeds.
- [x] Gateway API authentication validated.
- [x] Admin authentication/authorization validated through development bypass.
- [x] Admin management calls succeed.
- [x] PostgreSQL persistence survives restart.
Success for this phase: Aspire composition is structurally correct and the Admin resource remains a pure WASM/browser application. Runtime startup validation is deferred.
Retry for static/deterministic failures: isolate the affected resource and correct it. Runtime startup failures belong to the later real-validation phase.

## Phase D - Production containerization
### D1 - Static topology
- [x] API production image.
- [x] Admin/WASM static web image.
- [x] Nginx configuration.
- [x] Docker Compose.
- [x] PostgreSQL persistent volume.
- [x] Local and production PostgreSQL image pinned to `18.7`; both use database name `ai-gateway`.
- [x] PostgreSQL 18 volume mount uses `/var/lib/postgresql` in Compose; AppHost applies the image tag before `WithDataVolume()`.
- [x] Separate proxy-facing and internal data Docker networks; PostgreSQL is isolated from the Nginx-facing network.
- [x] Forwarded headers trust only the configured Nginx proxy IP (`PROXY_IP`); proxy IP/subnet are configurable in `.env`.
- [x] `/api` reverse proxy.
- [x] SPA fallback.
- [x] Production environment template.
- [x] No production secrets committed.
- [x] CI is configured to build both production images and validate Compose configuration.

### D2 - Runtime validation — deferred
- [ ] **Deferred — runtime:** Verify PostgreSQL 18.7 starts with the existing local Aspire volume and data remains available after restart.
- [ ] **Deferred — runtime:** Before production rollout, confirm no out-of-band PostgreSQL 17 data volume exists; if one does, back up and perform a supported major-version migration rather than reusing it with PostgreSQL 18.
- [ ] **Deferred — runtime:** Build all production images locally.
- [ ] **Deferred — runtime:** Start Compose stack.
- [ ] **Deferred — runtime:** Validate Admin, API, PostgreSQL persistence, authentication, health and restart behavior.
- [ ] **Deferred — runtime:** Verify backup/restore and data persistence for the pinned PostgreSQL 18.7 image.
Success for this phase: production topology is structurally defined as Nginx + Admin WASM + API + PostgreSQL, with secrets supplied externally. Runtime validation is deferred.
Retry for static/deterministic failures: isolate the affected image or configuration and rebuild it. Runtime failures belong to the later real-validation phase.

## Phase E - Production-like validation — deferred
- [ ] **Deferred — runtime:** Browser routing.
- [ ] **Deferred — runtime:** Deep-link refresh.
- [ ] **Deferred — runtime:** Nginx `/api` routing.
- [ ] **Deferred — runtime:** API health.
- [ ] **Deferred — runtime:** PostgreSQL persistence.
- [ ] **Deferred — runtime:** Migrations.
- [ ] **Deferred — runtime:** Admin authentication.
- [ ] **Deferred — runtime:** Gateway API authentication.
- [ ] **Deferred — runtime:** Provider registry initialization.
- [ ] **Deferred — runtime:** Logs.
- [ ] **Deferred — runtime:** Container restart.
- [ ] **Deferred — runtime:** Data survives restart.
Success for the current phase: the production topology is statically defined and CI can build/configure it. Runtime validation is deferred.
Retry: static/deterministic failures are fixed in D/G; runtime failures belong to the later real-validation phase.

## Phase F - Contabo
- [ ] Provision selected VPS.
- [ ] Harden SSH.
- [ ] Configure firewall.
- [ ] Install Docker/Compose.
- [ ] Configure storage.
- [ ] Configure DNS.
- [ ] Configure HTTPS prerequisites.
- [ ] Configure GHCR authentication.
- [ ] Configure deployment identity.
Success: VPS can securely run the production Compose stack.
Retry: correct infrastructure only and repeat connectivity/security smoke tests.

## Phase G - CI
### G1 - CI implementation
- [x] Restore.
- [x] Build.
- [x] Test.
- [x] Research validation.
- [x] Production image build.
- [x] Compose configuration validation.
- [ ] Runtime smoke validation — deferred.

### G2 - CI run evidence
- [x] Successful CI run for the deployment branch HEAD (8d51cdd..., Build #541).
- [x] Historical Group 0 CI run for the then-current consolidated HEAD (Build #873, commit `909a16990cfabc736a4167b7882e59f605b52808`).
- [x] Latest successful full CI before the H5 documentation updates: **Build #1134**, commit `7bfa36b6ab9260009b61ceb95b049d02ea41593c` ([workflow run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/45685589496)). It passed restore, build, tests, research validation, Compose configuration validation, and API/Admin production image builds. The H5 documentation commits are not yet covered; run CI against their exact resulting HEAD before marking the documentation update validated.
- [x] Re-run CI after H5 documentation updates: **Build #1138**, exact HEAD `4cc43192293f29756ae7c13b1603d8080b5a4b0a` ([workflow run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/45687441887)); restore, build, tests, research validation, Compose validation, and both production image builds passed.
Success for G1/G2 deterministic CI: require a successful run for the current consolidated HEAD. Runtime smoke and external validation remain deferred.
Retry: fix the failing CI stage and rerun the complete workflow.

## Phase H - CD
- [ ] GHCR immutable SHA tags.
- [ ] GitHub deployment environment.
- [ ] Contabo deployment credentials.
- [ ] Compose deployment.
- [ ] Post-deployment health check.
- [ ] Deployment version recording.
Success: GitHub Actions deploys the current version without manual SSH deployment.
Retry: preserve the previous known-good version, diagnose, correct, and redeploy.

## Phase I - Rollback
- [ ] Record deployed SHA.
- [ ] Keep previous SHA/image.
- [ ] Health-gated deployment.
- [ ] Manual rollback procedure.
- [ ] Tested rollback.
Success: failed deployment can return to the previous known-good version.
Retry: repair rollback procedure without changing the known-good version.

## Phase J - Hardening
- [ ] HTTPS.
- [ ] Automated backups.
- [ ] Backup restore test.
- [ ] Log rotation.
- [ ] Resource limits.
- [ ] Disk monitoring.
- [ ] Uptime/health monitoring.
- [ ] Production documentation.
Success: production is maintainable without constant manual intervention.
Retry: correct the affected hardening item and rerun its validation.

## Deployment Exit Gate
The original deployment branch gate remains a historical source-branch gate. It is not reopened by consolidation. Runtime validation remains deferred by project decision.

## Consolidation — current branch

- [x] Preserve the predecessor integration baseline at `11dc072c15dc6f47ccf6ccec20438127af583e4d` (`integration/free-hosting-architecture`).
- [x] Create `integration/consolidated` from that exact predecessor HEAD.
- [x] Preserve `docs/research/cloud-platform-evaluations-2026-10-14.md` from `deployment/free-hosting` without changing its contents.
- [x] Verify the initial branch delta contained only the research document.
- [x] Review and update README, architecture, security, provider/model, availability, routing, quota, project status, documentation index and this checklist.
- [x] Record the current-vs-approved-target boundary for the multi-user product architecture.
- [x] Keep PR #13 open and unmerged; it still references the predecessor integration branch and is not the current branch's merge gate.
- [ ] Run CI against the exact current `integration/consolidated` HEAD.
- [ ] Review CI results and resolve any documentation or repository validation failures.

### Consolidation review boundary

The current consolidation gate is deterministic only. It does not include:
- runtime deployment;
- provider API-key validation;
- OAuth/browser validation;
- production Compose startup;
- Contabo access;
- GHCR publication;
- rollback execution.

Consolidation success: foundation and deployment coexist without contradictory registrations; Admin is WASM; Aspire is local-only; production is Nginx + Web/WASM + API + PostgreSQL; Admin auth and Gateway auth remain separate; no secrets reach browser code; deterministic CI passes.

Consolidation retry: never modify the two source branches; fix only the consolidation branch, record the failure, rerun the affected deterministic gate, then rerun the complete consolidation CI gate.


## Group 0 — Architecture & Codebase Hardening

Status: **implementation hardening completed through H4; H5 documentation reconciliation completed and validated**. H1 enforces request-body limits for known and unknown content lengths; H2 makes upstream HTTP response/stream ownership and fallback disposal explicit; H3 separates process liveness from database readiness while retaining `/health` as a readiness compatibility alias; H4 pins PostgreSQL 18.7 and aligns database naming and PostgreSQL 18 volume layout across Aspire and Compose. H5 reconciles the project status, architecture, README and deployment checklist with the implemented behavior and deferred validation boundaries. Build #1138 validated the exact H5 HEAD `4cc43192293f29756ae7c13b1603d8080b5a4b0a` with restore, build, tests, research validation, Compose validation, and both production image builds. This is repository-contained validation only; real provider credentials, external OAuth, GHCR publication, Contabo access, PostgreSQL runtime persistence, backup/restore, and production runtime validation remain separate.

### Group 0 checklist

- [x] Review architecture, implementation, tests, CI/CD, migrations, and deployment documentation against the staged plan.
- [x] Identify and record cross-boundary gaps before proceeding with further feature work.
- [x] Fix the provider credential endpoint test compilation gap.
- [x] Separate `/health/live` (process liveness) from `/health/ready` (database readiness); retain `/health` as a backward-compatible readiness alias.
- [x] Fix production Admin WASM API base URI handling.
- [x] Fix Docker API healthcheck dependency assumptions.
- [x] Validate EF Core migration discovery and startup migration behavior.
- [x] Fix OAuth callback handling behind the /api forwarded prefix.
- [x] Define and test Admin session revocation for inactive users.
- [x] Add deterministic Admin authentication endpoint/authorization contract tests.
- [x] Normalize external identity claims across OAuth providers.
  - External identity normalization is provider-agnostic.
  - Provider lookup/configuration uses a registry of descriptors rather than provider-specific switches in the authentication flow.
  - Adding a provider requires registering its authentication scheme and configuration descriptor; the normalization and persistence flow remains unchanged.
- [x] Define provider discovery failure versus valid empty-result semantics.
  - Discovery now returns explicit Success, Empty, Skipped, or Failed outcomes.
  - Valid empty discovery reconciles missing catalog entries as unavailable.
  - Failed or skipped discovery never marks existing models/offers unavailable.
  - Provider discovery failures are isolated per provider and surfaced in synchronization results/logs.
  - Missing provider credentials are treated as Skipped, not as a valid empty catalog.
- [x] Serialize catalog synchronization in single-instance architecture.
  - Model and offer synchronization share a singleton in-process gate.
  - Automatic and manual synchronization paths therefore cannot overlap within a single API instance.
  - Waiting callers honor cancellation.
  - Multi-instance/distributed locking remains out of current scope because the current deployment architecture is single-instance.
- [x] Add production credential-master-key configuration requirements.
- [x] Align pull-request CI coverage with the active integration branch.
- [x] Add execution fallback tests proving fallback is allowed only before first streamed output.
- [x] Add provider error classification coverage for credential, transport, rate-limit and upstream failures.
- [x] Add secret/log redaction contract coverage.
- [x] Reconcile README and checklist status with the current CI evidence.
- [x] Run the complete Group 0 CI gate successfully (Build #873, commit 909a16990cfabc736a4167b7882e59f605b52808).

### Group 0 success criteria

Group 0 is complete only when:
- the active integration branch builds and tests successfully in CI;
- the production WASM/API URL model is internally consistent;
- health checks and migrations are structurally valid;
- Admin authentication and authorization contracts are covered deterministically;
- provider discovery/reconciliation cannot confuse upstream failure with valid empty discovery;
- catalog synchronization has deterministic concurrency behavior;
- production secret requirements are documented without committing secrets;
- the documentation reflects the actual current state;
- no Group 0 blocker remains open.

### Group 0 retry

For a failure:
1. Classify it as build/test, routing/proxy, authentication, migration, discovery/reconciliation, security, CI, or documentation.
2. Fix only the smallest affected layer.
3. Run the relevant deterministic tests.
4. Run the complete CI workflow again.
5. Do not proceed to the next validation group until the Group 0 gate is green.

## Planned workstream — external reference catalog bootstrap

Status: **architecture and planning only; not implemented or runtime-validated**. Follow [the models.dev Catalog Ingestion Plan](../plans/models-dev-catalog-ingestion.md) for technical decisions and acceptance gates.

Scope and intended order:

1. **Baseline and contract gate**
   - [ ] Confirm local integration/consolidated branch, exact HEAD and clean/synchronized worktree.
   - [x] Review and commit the representative models.dev fixture, manifest and deterministic fixture-integrity tests (Build #1157 is green on the recorded HEAD).
   - [ ] Complete source-adapter negative/compatibility tests with importer work.
2. **Persistence and reconciliation**
   - [ ] Add source-scoped catalog domain/persistence and additive EF Core migration.
   - [ ] Add PostgreSQL integration-test job using a real PostgreSQL service; validate lease/fencing, constraints, publication transaction, rollback and cleanup.
   - [ ] Implement staged complete-snapshot validation, count safeguards, idempotency, immutable snapshot history and last-known-good publication.
3. **Shared synchronization and bootstrap**
   - [ ] Implement one application synchronization service shared by Admin refresh and deployment bootstrap.
   - [ ] Implement a separate one-shot bootstrap executable/job after migrations; do not run per API replica or block API startup/readiness.
   - [ ] Package the reviewed offline models.dev seed and provenance manifest in the exact Staging/Production deployment artifact/image.
   - [ ] With no active snapshot, import the offline seed and then attempt online refresh. With an active snapshot, never replace it from the packaged seed; attempt online refresh only.
   - [ ] Preserve original source capture time; import time must not make an old seed fresh. A seed older than seven days is Stale but remains available.
   - [ ] Verify source outage/invalid response preserves the active snapshot and does not block API readiness or operational provider behavior.
4. **Admin and isolation**
   - [ ] Implement the separately specified Admin status/history/refresh API contract and UI.
   - [ ] Prove manual provider registration, operational discovery, offers, credentials, economics and AUTO remain independent.
5. **Real validation**
   - [ ] Validate fresh-database bootstrap, existing-database non-regression, online refresh, offline fallback, Staging/Production image contents and deployment recovery in M11.

Success criteria: every stage has deterministic evidence; PostgreSQL concurrency/publication behavior is tested against PostgreSQL; the packaged seed is hash-verified; a new environment can initialize offline; an existing environment cannot regress to the packaged seed; online refresh is safe; and catalog failure does not block the Gateway.

Retry: classify failures as source contract, parsing, identity, persistence/migration, lease/concurrency, publication, packaging/path, deployment ordering, Admin contract or runtime isolation. Fix the smallest responsible layer, rerun its deterministic tests, then rerun the complete catalog integration gate. Do not treat static inspection or a green general build as real deployment validation.

## Final Real Validation Plan

All real/runtime validation is intentionally concentrated in the final stage and must not be mixed into the consolidation work. The three validation groups are:

### Group 1 — Local environment / UI

Scope:
- Start the solution through Aspire.
- Verify PostgreSQL starts and persistent storage is available.
- Verify database migrations initialize correctly.
- Verify API startup and `/health`.
- Verify Admin WASM startup.
- Verify browser-to-API connectivity and CORS.
- Verify Admin authentication with the configured OAuth provider(s).
- Verify Admin cookie/session behavior, logout, inactive-user rejection and authorization.
- Verify Admin management calls.
- Verify catalog synchronization from the UI.
- Verify browser navigation/deep links and refresh.
- Verify API and Admin behavior after restart.

Exit criteria:
- Aspire starts the complete local topology.
- UI loads in the browser.
- Admin can authenticate and access protected management operations.
- Catalog synchronization can be initiated from the UI and returns the expected result.
- PostgreSQL data survives restart.

Retry:
- Classify the failure as Aspire/resource, database/migration, API, browser/CORS, authentication, Admin client, or persistence.
- Fix only the failing layer.
- Repeat the complete Group 1 gate.

### Group 2 — Providers / models

Status: **started**. Deterministic repository-contained validation is complete for the catalog synchronization boundary. Credentialed upstream validation remains deferred by project rule; providers requiring API keys are not used as a prerequisite for this stage.

Scope:
- [x] Deterministic provider registry initialization and registration tests.
- [x] Deterministic model catalog reconciliation tests: add, update/classification refresh, reactivate and mark unavailable.
- [x] Deterministic offer catalog reconciliation tests: add, update while preserving identity, and mark unavailable.
- [x] Reject duplicate provider-scoped model IDs (case-insensitive) before catalog reconciliation; preserve the last-known-good model state.
- [x] Reject duplicate logical offer identities across discovery adapters before offer reconciliation; preserve the last-known-good offer state.
- [x] CI Build and Test pass with the reconciliation coverage (Build #588, commit 3876da27ef874d801a9c1c86145583e1a8d92d26).
- [x] Previous deterministic catalog hardening CI: **Build #1056**, commit `7bbf699581c7269ab35eb5c0f4bf6899a5f1ae0b` ([workflow run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/44094018425)); 203/203 tests, Compose validation, and both production image builds passed.
- [x] Full CI for the H4 implementation/configuration baseline: **Build #1134**, commit `7bfa36b6ab9260009b61ceb95b049d02ea41593c` ([workflow run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/45685589496)); restore, build, tests, research validation, Compose validation, and both production image builds passed. H5 documentation changes require their own exact-HEAD CI run.
- [x] Full CI after H5 documentation reconciliation: **Build #1138**, exact H5 HEAD `4cc43192293f29756ae7c13b1603d8080b5a4b0a` ([workflow run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/45687441887)); all deterministic build/test/research/Compose/image steps passed.
- Validate real provider credentials where applicable.
- Validate provider-specific discovery.
- Validate OpenAI-compatible `/models` discovery.
- Validate providers with provider-specific discovery adapters.
- Validate model metadata parsing against real upstream responses.
- Validate model identity and Provider × Model offer persistence.
- Validate reconciliation: add, update, reactivate and mark unavailable.
- Validate offer discovery and synchronization.
- Validate classification of capabilities, pricing and allowance.
- Validate routing/AUTO eligibility using the discovered catalog.
- Validate real provider execution only where credentials and provider access are available.
- Validate streaming and execution protocol compatibility where applicable.

Exit criteria:
- Real providers/models can be discovered through the implemented discovery paths.
- The persisted catalog matches the observed upstream responses.
- Provider offers remain distinguishable from canonical model identity.
- Discovery failures do not silently create false availability.
- AUTO consumes the resulting catalog state correctly.
- At least one representative real execution path succeeds for each provider protocol that is intended to be operational.

Retry:
- Classify the failure as credential, provider contract, discovery endpoint, parser, identity, persistence/reconciliation, classification, routing, or execution.
- Deterministic test failures are fixed and revalidated in CI before any credentialed provider test is introduced.
- Fix only the failing layer.
- Re-run the affected provider/model scenario and then the complete Group 2 gate.

### Group 3 — CI/CD production

Scope:
- Validate GitHub Actions on the intended production path.
- Publish production API and Admin images to GHCR.
- Verify immutable SHA image tags.
- Validate production Compose using published images.
- Validate GHCR authentication and deployment identity.
- Deploy to Contabo.
- Validate DNS/HTTPS/Nginx and `/api` routing.
- Validate production startup, health and persistence.
- Validate production authentication and browser behavior.
- Validate deployment version recording.
- Validate restart behavior and persistence.
- Validate health-gated deployment.
- Validate rollback to the previous known-good image/version.
- Validate backups and restore as part of production hardening.

Exit criteria:
- CI builds and publishes the intended production artifacts.
- Production deployment is reproducible from GitHub Actions.
- Contabo runs the expected version and health checks pass.
- HTTPS, browser routing and `/api` proxying work.
- A failed deployment can be rolled back to a known-good version.
- Persistent data and recovery procedures are demonstrated.

Retry:
- Preserve the last known-good production version.
- Classify the failure as CI, image publication, registry authentication, deployment identity, infrastructure, DNS/HTTPS, Compose, runtime, data persistence, health gate, or rollback.
- Correct only the failing layer and repeat the complete Group 3 gate.

### Group 1 completion record

- Completed after real local validation reported on 2026-10-07.
- Development authentication bypass was used instead of external OAuth.
- Google/GitHub OAuth remains intentionally deferred.
- PostgreSQL persistence and the local UI/API flow were confirmed operational.

### Final validation order

The groups are intentionally sequential:

`Group 1 — Local environment / UI`
→ `Group 2 — Providers / models`
→ `Group 3 — CI/CD production`

A failure in Group 1 blocks Group 2. A failure in Group 2 blocks production rollout in Group 3.

No real validation is considered complete merely from static inspection or CI build/test success.


## CI/CD hardening workstream

The separate three-stage workflow-hardening plan is maintained in [CI/CD Hardening Plan](ci-cd-hardening-plan.md). It covers CI coverage/reliability, security and efficiency without changing the ordered real-validation groups above. GHCR publication and Contabo deployment remain deferred to the authorized production-validation stage.


## CI/CD efficiency — Stage 3

See [CI/CD Efficiency Plan](ci-cd-efficiency-plan.md).

- [x] Add concurrency cancellation for obsolete validation runs.
- [x] Serialize scheduled/manual FreeLLM baseline scans and manual image publication.
- [x] Set explicit workflow job timeouts.
- [x] Add deterministic NuGet package caching keyed by project/package/build inputs.
- [x] Restrict application Build to implementation branches and relevant file changes; keep global `main` governance separate.
- [x] Review runner selection and move the static GitHub Pages job to Ubuntu.
- [x] Validate Build #1622, Documentation Governance #164 and FreeLLM Semantic Diff Validation #24 on reconciled PR #39 code head `87816e48e8b39fdfe8ba7ca7b440dddf61d0b887`.
- [x] Keep GHCR publication, deployment, migrations and production-secret operations deferred; none was executed or authorized.

This workflow-efficiency stage does not replace the ordered real-validation groups above and does not authorize publishing or deployment.



## CI/CD stack validation update — 2026-12-12

The Stage 3 efficiency PR is now deliberately stacked on Stage 2 security hardening:

- [x] PR #37 Stage 2 exact head `c237d60ad17110913df119a79b58f75b79f8812a`: Build #1614, Documentation Governance #157 and FreeLLM Semantic Diff Validation #17 passed.
- [x] PR #39 Stage 3 exact head `b34e83de026d1a365fc35cdea3598317e6ac45a2`: Build #1623, Documentation Governance #165 and FreeLLM Semantic Diff Validation #25 passed.
- [x] Preserve stack order: integrate #37 before #39. PR #39 base is `security/ci-hardening-2026-12-11`, not `integration/consolidated`.
- [ ] Validate any later documentation closeout commit on its exact resulting HEAD.

These are repository-contained CI checks only. They do not authorize GHCR publication, production deployment, migrations or production-secret operations.


## CI/CD integration closeout — 2026-12-12

- [x] Stage 2 PR #37 merged into `integration/consolidated` at `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad`; its exact PR head checks had all passed.
- [x] Retarget Stage 3 PR #39 to `integration/consolidated`.
- [x] Reconcile the Stage 3 branch with the target merge commit using a non-force-pushed merge commit; resulting head `1272563a6b2d47192930326dfa5a3fcfac469591`.
- [x] Verify the new PR diff is ahead-only, 24 commits ahead / zero behind, and contains only the 11 Stage 3 workflow/documentation files.
- [x] Build #1628 passed on the retargeted exact head, including both local production-image builds.
- [x] Documentation Governance #170 and FreeLLM Semantic Diff Validation #31 passed on the retargeted exact head.
- [ ] Validate the documentation closeout commit on its exact resulting head before merging PR #39.

No GHCR image was published. Production deployment, migrations and production-secret operations remain outside this CI/CD PR sequence.
