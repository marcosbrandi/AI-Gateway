
# Development Environment — Aspire + Docker

**Status:** Accepted cross-project DEV baseline  
**Scope:** Local development only  
**Date:** 2026-12-04

## 1. Baseline

.NET Aspire is mandatory for DEV orchestration. Docker is mandatory for application and infrastructure execution. Aspire AppHost is the entry point and source of truth for the local application model, dependencies, service references, startup ordering and health-aware orchestration.

Application workloads must run as Docker/container resources. Aspire's default project resource can launch .NET applications as host processes; that behavior does not satisfy the accepted Docker-first runtime rule. Use Dockerfile-backed or other supported container resources and verify the actual containers.

The AppHost/IDE/CLI control-plane process is developer tooling. Its exact execution location may be host-side; this does not permit application services or databases to run outside Docker.

## 2. Individual and integrated workflows

### Individual project workflow

AI-Gateway must remain independently runnable through its own Aspire AppHost. Its API, Admin frontend and PostgreSQL run in Docker containers. The workflow must not require Auth-Gateway or Rockpedia application containers.

### Integrated ecosystem workflow

When AI-Gateway, Auth-Gateway and Rockpedia are developed together, one shared PostgreSQL container serves all three projects. It contains a separate database and least-privilege login role for each application. No application tables, credentials or migrations are shared.

The final integrated Aspire AppHost ownership and cross-repository resource composition are open decisions. Do not create three competing copies of the shared PostgreSQL service. Individual project AppHosts must be able to attach to the shared infrastructure when running in integrated mode.

## 3. Individual AppHost container implementation

The individual AI-Gateway AppHost now declares all application/infrastructure workloads as containers:

- PostgreSQL remains the Aspire PostgreSQL resource with pinned image tag `18.7`, health-aware startup and persistent volume `aigateway-postgres-data`.
- API is built from `deploy/api/Dockerfile` with the repository root as its build context. The AppHost publishes host port `5100` to container port `8080`, injects the database reference and Development configuration, and probes `/health/ready`.
- Admin is built from `deploy/web/Dockerfile`. The AppHost publishes host port `5200` to Nginx port `80` and waits for the API health check.
- Nginx routes same-origin browser API calls under `/api/` to the API container. It also routes root-level `/admin/auth/` paths so OAuth middleware callback redirects reach the API.
- The development login bypass is off by default, including in Development. It requires the explicit opt-in `AiGateway:DevelopmentAuth:Enabled=true` (environment variable `AiGateway__DevelopmentAuth__Enabled=true`) on the AppHost; only then does the AppHost inject the bypass email and enable the Admin UI affordance. The smoke test sets this opt-in explicitly. Production Compose leaves the option disabled.
- No API, Admin or PostgreSQL host process is intentionally started by Aspire.

**Validation boundary:** this is an implementation description, not yet proof that Docker networking, container DNS, health-aware ordering, persistent-volume behavior, browser sign-in or OAuth callback routing works at runtime. Those require an actual Docker-backed AppHost run.

## 4. Remaining implementation work

1. Provide containerized restore/build/test/EF migration workflows and useful logs/debugging.
2. Add an integrated mode that consumes the shared PostgreSQL resource rather than creating a competing server. Integrated AppHost ownership and cross-repository resource composition remain open decisions.
3. Verify individual mode and integrated mode independently. Individual-mode verification must cover container inventory, host ports, API readiness, Admin same-origin API routing, Development bypass, OAuth callback routing when credentials are available, and database persistence across container replacement.

## 5. Acceptance criteria

- [ ] `dotnet run --project src/AiGateway.AppHost/AiGateway.AppHost.csproj` starts Aspire and all application/infrastructure workloads appear as Docker containers, except the AppHost control-plane tooling itself.
- [ ] No API, Admin web server or PostgreSQL process runs directly on the host.
- [ ] API and Admin are reachable through documented host ports and service routing.
- [ ] The API reports readiness only after its own database is reachable.
- [ ] Database data persists across container replacement.
- [x] AI-Gateway has an individual AppHost model and does not require Auth-Gateway or Rockpedia application containers.
- [ ] Integrated mode shares one PostgreSQL container with Auth-Gateway and Rockpedia, with isolated databases/users.
- [ ] Build, test and EF migration workflows are reproducible in containers.
- [x] HML and PRD are not prerequisites for local development.

The checkboxes above distinguish code/configuration implementation from runtime validation. The container topology is implemented in the AppHost, but the runtime criteria remain unchecked until Docker-backed verification.

## 6. Environment boundary

This document decides DEV only. HML and PRD hosting, domains, registry, reverse proxy, CI/CD, deployment and shared infrastructure must be decided together across AI-Gateway, Auth-Gateway and RockPedia. Existing VPS/production Compose material is not a DEV architecture decision.


## 7. Exact-head CI evidence

The individual container implementation at `b4bc9328e5bf2ed33d86f5df0a2ca6401a413f77`
passed [Build #49011659645](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49011659645):
0 warnings/errors, 388 tests passed, and both API/Admin production Docker images built.
[Documentation Governance #49011659655](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49011659655)
also passed on that exact SHA.

CI validates compilation, automated tests, Compose configuration and image construction.
It does not validate an Aspire AppHost runtime. The runtime acceptance criteria in
section 5 remain unchecked until a Docker-backed AppHost smoke test exercises the
actual containers, network routing, readiness and persistent data.


## 8. Automated Docker-backed AppHost smoke test

The Build workflow builds the solution and both production images in Release, then builds the AppHost in Debug because the bundled Aspire CLI launches the AppHost from its Debug output by default. It then runs 'tools/dev/Invoke-AppHostSmokeTest.ps1'. The script starts the AppHost with the Development environment (without the HTTPS launch profile, so headless CI needs no trusted developer certificate) and verifies:

- Three new running Docker workloads exist: API, Admin and PostgreSQL 18.7.
- The API and Admin endpoints answer on the fixed host ports 5100 and 5200 (Aspire/DCP publishes the 8080/80 container ports on ephemeral host ports and proxies the fixed endpoint ports), and both container target ports are published.
- API readiness reports the database dependency as ready.
- Admin serves the Blazor root and its same-origin '/api/health/ready' route reaches the API through Docker service DNS/Nginx.
- The Development-only login bypass (explicitly opted in by the script via `AiGateway__DevelopmentAuth__Enabled=true`) is reachable through the Admin Nginx route and redirects to the configured Admin origin without contacting an external identity provider.

The script stops/removes only containers created by that run and deliberately preserves the named PostgreSQL volume. It does not claim persistence across container replacement; that remains a separate runtime acceptance test. OAuth provider callbacks and real credentials remain deferred.


The smoke-test launcher intentionally uses the repository's documented 'dotnet run --project src/AiGateway.AppHost/AiGateway.AppHost.csproj' entry point. Do not assume that passing a Release configuration to this Aspire CLI wrapper selects the Release AppHost executable; the CI job prepares the expected Debug AppHost output separately while retaining the Release application/image validation.

Nginx note: because the API upstream is resolved at request time through a variable, `proxy_pass` must not carry a URI part — with a variable, Nginx replaces the whole request path instead of substituting the location prefix (observed in CI: `/api/health/ready` reached the API as `/`). The `/api/` location strips its prefix with an explicit `rewrite ... break` and both proxy locations forward the resulting path unchanged.

Exact-head evidence: `61c26e4522d3891c3bc5681ab02896123979ca0a` passed Build runs [49026663398](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49026663398) and [49026670529](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49026670529), including this smoke test, plus Documentation Governance on the same SHA.
