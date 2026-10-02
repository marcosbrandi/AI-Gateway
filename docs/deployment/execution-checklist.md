# AI-Gateway - Deployment Execution Checklist

Branch: integration/free-hosting-architecture
Scope: review and stabilize the consolidated architecture branch. The source branches deployment/free-hosting and foundation/architecture remain frozen and are not modified by consolidation work.

## Operating rules
- Work only on integration/free-hosting-architecture for consolidation work.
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
- [ ] **Deferred — runtime:** Validate Google/GitHub external login.
- [ ] **Deferred — runtime:** Validate external-session isolation from Admin cookie.
- [ ] **Deferred — runtime:** Validate bootstrap-admin policy.
- [ ] **Deferred — runtime:** Validate inactive-user behavior.
- [ ] **Deferred — runtime:** Validate /admin/auth/me.
- [ ] **Deferred — runtime:** Validate logout.
- [ ] **Deferred — runtime:** Validate Admin authorization on management endpoints.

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
- Runtime/browser validation is intentionally deferred to the later real-validation phase. B2 static/deterministic work continues now.

Success: configured Admin authenticates through Google/GitHub, external and Admin sessions remain separated, inactive users are denied, and protected management endpoints require Admin authorization.
Retry: classify failures as OAuth configuration, external session, Admin cookie, bootstrap policy, authorization, or browser integration; fix only the failing layer and rerun the complete B2 gate.

### B3 - Admin/API
- [ ] **Deferred — runtime:** Validate CORS with browser.
- [ ] **Deferred — runtime:** Validate browser credentials/cookies.
- [ ] **Deferred — runtime:** Validate authenticated Admin API calls.
- [ ] **Deferred — runtime:** Validate unauthenticated rejection.
- [ ] **Deferred — runtime:** Validate deep-link navigation and refresh.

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
- [ ] **Deferred — runtime:** API health check.
- [ ] **Deferred — runtime:** Visual Studio AppHost startup.
- [ ] **Deferred — runtime:** API starts.
- [ ] **Deferred — runtime:** Admin starts.
- [ ] **Deferred — runtime:** PostgreSQL starts.
- [ ] **Deferred — runtime:** Migrations initialize.
- [ ] **Deferred — runtime:** /health succeeds.
- [ ] **Deferred — runtime:** Gateway API authentication succeeds.
- [ ] **Deferred — runtime:** Admin authentication/authorization succeeds.
- [ ] **Deferred — runtime:** Admin management calls succeed.
Success for this phase: Aspire composition is structurally correct and the Admin resource remains a pure WASM/browser application. Runtime startup validation is deferred.
Retry for static/deterministic failures: isolate the affected resource and correct it. Runtime startup failures belong to the later real-validation phase.

## Phase D - Production containerization
### D1 - Static topology
- [x] API production image.
- [x] Admin/WASM static web image.
- [x] Nginx configuration.
- [x] Docker Compose.
- [x] PostgreSQL persistent volume.
- [x] Internal Docker network.
- [x] `/api` reverse proxy.
- [x] SPA fallback.
- [x] Production environment template.
- [x] No production secrets committed.
- [x] CI is configured to build both production images and validate Compose configuration.

### D2 - Runtime validation — deferred
- [ ] **Deferred — runtime:** Build all production images locally.
- [ ] **Deferred — runtime:** Start Compose stack.
- [ ] **Deferred — runtime:** Validate Admin, API, PostgreSQL persistence, authentication, health and restart behavior.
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
- [ ] Successful CI run for the current consolidated branch HEAD after consolidation-specific CI coverage is added.
Success for G1: CI contains all deterministic deployment checks. G2 requires a successful run for the current consolidated HEAD; runtime smoke remains deferred.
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
- [x] Freeze deployment/free-hosting.
- [x] Freeze foundation/architecture.
- [x] Record exact source HEADs.
- [x] Compare source branches.
- [x] Define target consolidated architecture.
- [x] Create integration/free-hosting-architecture from foundation/architecture.
- [x] Integrate deployment/free-hosting deliberately through PR #12.
- [ ] Run CI against the consolidated branch.
- [ ] Complete deterministic structural review.
- [ ] Reconcile documentation and workflow branch coverage.
- [ ] Record consolidation review exit.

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
