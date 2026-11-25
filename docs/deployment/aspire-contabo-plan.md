# AI-Gateway — Aspire / Contabo Development and Deployment Plan

**Revision:** 2
**Status:** Approved execution plan  
**Target architecture:** Aspire for local development, Contabo VPS for production  
**CI/CD:** GitHub Actions  
**Container registry:** GitHub Container Registry (GHCR)  
**Production orchestration:** Docker Compose  
**Frontend:** Blazor WebAssembly
**Backend:** ASP.NET Core API
**Production database:** PostgreSQL on the Contabo VPS
**Reverse proxy:** Nginx

---

## 1. Purpose

This document is the execution plan for the AI-Gateway development and production deployment architecture.

The architecture deliberately separates local development from production:

- **Local development** is orchestrated by a dedicated .NET Aspire AppHost project in the solution.
- **The Admin UI is a Blazor WebAssembly client.**
- **Production** is deployed to a Contabo VPS using Docker Compose.
- **GitHub Actions** performs CI and CD.
- **GHCR** stores immutable production container images.
- **PostgreSQL** runs on the same Contabo VPS as the application.
- **Nginx** provides the production reverse proxy and HTTPS entry point.

The Aspire AppHost is a development tool. It is **not deployed to production**.

---

# 2. Architectural Decisions

## 2.1 Local development

The solution contains a dedicated Aspire project:

`src/AiGateway.AppHost/`

The developer starts the AppHost project from the normal .NET development environment (Visual Studio).

The AppHost orchestrates:

- AiGateway.Api
- AiGateway.Admin
- PostgreSQL

The normal developer workflow does **not** depend on manually invoking the `aspire` CLI command.

### Local topology

```
Visual Studio
     |
     v
AiGateway.AppHost
     |
     +-- AiGateway.Api
     |
     +-- AiGateway.Admin
     |
     +-- PostgreSQL container
```

---

## 2.2 Production

Production runs entirely on the Contabo VPS.

```
Contabo VPS
|
+-- Nginx
|    |
|    +-- Blazor WebAssembly static files
|    +-- /api -> AiGateway.Api
|
+-- AiGateway.Api
|
+-- PostgreSQL
```

Docker Compose is the production orchestrator.

The production environment does not require:

- Aspire
- Azure
- Supabase
- Koyeb
- Render
- a managed external PostgreSQL service

---

## 2.3 CI/CD

GitHub Actions is responsible for both CI and CD.

### CI

```
Push / Pull Request
        |
        +-- Restore
        +-- Build
        +-- Test
        +-- Research/script validation
        +-- Docker build validation
```

### CD

```
Verified commit
      |
      +-- Build production images
      |
      +-- Tag with Git SHA
      |
      +-- Push to GHCR
      |
      +-- Deploy to Contabo
      |
      +-- Pull images
      |
      +-- Docker Compose update
      |
      +-- Health check
```

Production deployment should not depend on a developer manually copying files or restarting containers.

---

# 3. Production Topology

```
                         Internet
                            |
                            v
                       +---------+
                       |  Nginx  |
                       | HTTPS   |
                       +----+----+
                            |
                 +----------+----------+
                 |                     |
                 v                     v
          Blazor Admin              API
                                       |
                                       v
                                  PostgreSQL
```

All production components run on the same VPS initially.

This is intentionally simple and inexpensive. The architecture remains portable because the application is containerized.

The Compose topology separates two networks:

- `proxy`: Nginx and API; Nginx has the configured static address `PROXY_IP`.
- `data`: API and PostgreSQL only; this network is marked internal, so the web container cannot connect directly to PostgreSQL.

The API trusts forwarded headers only from the configured proxy IP. Keep `PROXY_IP` inside `PROXY_SUBNET`; if the subnet is changed to avoid a host/VPN overlap, both values are supplied through the deployment `.env` file. For a different reverse-proxy topology, configure `AiGateway:ForwardedHeaders:KnownProxies` with the exact trusted proxy addresses rather than trusting all network clients.

---

# 4. Repository Structure

The target structure is:

```
AI-Gateway/
|
+-- src/
|   +-- AiGateway.Api/
|   +-- AiGateway.Admin/
|   +-- AiGateway.Domain/
|   +-- AiGateway.Infrastructure/
|   +-- AiGateway.AppHost/
|
+-- tests/
|
+-- deploy/
|   +-- api/
|       +-- Dockerfile
|   +-- web/
|       +-- Dockerfile
|       +-- nginx.conf
|
+-- docker-compose.yml
+-- .env.example
|
+-- tools/
|   +-- research/
|   +-- seed/
|
+-- docs/
|   +-- architecture/
|   +-- decisions/
|   +-- deployment/
|   +-- research/
|
+-- Dockerfile(s)
+-- Directory.Build.props
+-- Directory.Packages.props
+-- AiGateway.sln
```

---

# 5. Environment Separation

## Development

Configuration is supplied through the normal .NET development configuration and Aspire resource references.

PostgreSQL is local.

Development secrets must remain development-only.

## Production

Production configuration is supplied through Docker Compose environment variables and/or Docker secrets.

Production secrets remain on the VPS.

Examples:

- `POSTGRES_PASSWORD`
- `AI_GATEWAY_API_KEY`
- provider credentials when credentialed providers are enabled

Application secrets must not be committed to Git.

---

# 6. Database Strategy

PostgreSQL is part of both environments.

### Development

Aspire provisions the PostgreSQL `18.7` container and connection information. The AppHost pins the image tag before attaching its persistent data volume, so the volume layout matches PostgreSQL 18.

### Production

Docker Compose runs the same pinned PostgreSQL `18.7` image on the Contabo VPS. The Compose data volume is mounted at `/var/lib/postgresql`, which is the PostgreSQL 18 official-image volume target.

The production database uses a persistent Docker volume.

```
postgres
   |
   +-- postgres-data
```

The database must never depend on the lifecycle of the PostgreSQL container.

Both environments use the database name `ai-gateway`. PostgreSQL image tags are pinned to an explicit patch release; upgrades are deliberate changes, not floating `18`, `18-alpine`, or `latest` tags.

**Existing-volume safety:** PostgreSQL 17 and earlier use a different data-directory layout from PostgreSQL 18. Never point PostgreSQL 18 at an existing PostgreSQL 17 volume. Before any rollout, confirm whether a target volume already contains data. If it does, take and verify a backup and perform a supported major-version migration (for example, `pg_upgrade` or dump/restore); do not attempt an in-place image-tag change. The documented production VPS is not yet provisioned, but any out-of-band database must be checked before deployment. A same-major patch update (18.6 to 18.7) still requires a backup and a persistence/restart check.

Backups are a required production-hardening phase.

---

# 7. Container Strategy

Production images are immutable and identified by Git commit SHA.

Example:

```
ghcr.io/marcosbrandi/ai-gateway-api:<git-sha>
ghcr.io/marcosbrandi/ai-gateway-web:<git-sha>
```

Avoid relying exclusively on `latest`.

This allows:

- reproducible deployments
- deployment history
- rollback
- identification of the exact source commit running in production

---

# 8. Gateway Architecture

The hosting architecture does not change the AI-Gateway application architecture.

The gateway remains responsible for:

- provider registry
- provider discovery
- model catalog
- provider offers
- pricing/economics
- provider health
- quota observations
- routing
- fallback
- OpenAI-compatible API

External AI gateways remain upstream providers rather than routing authorities.

---

# 9. Provider and Credential Rules

The project continues to follow the established provider rules.

### Provider registration

A provider may be registered without credentials.

### Credential-dependent validation

All runtime validation that requires API keys, OAuth, or other credentials is consolidated into the future credential-validation task.

Current consolidated task:

- **#8 — Runtime validation for credentialed providers**

Do not introduce individual credential-management tasks for every provider.

Do not store provider secrets in:

- Git
- seed data
- research artifacts
- browser/client code
- source-controlled configuration

---

# 10. Existing Product Foundation

The deployment plan builds on the existing AI-Gateway foundation.

Completed areas include:

- provider registry
- provider discovery foundation
- model catalog
- provider offer catalog
- offer economics
- Antseed adapter
- FreeLLM semantic candidate diff
- offer-aware routing
- OpenAI-compatible public API foundation
- quota observation integration
- EF Core migrations
- PostgreSQL persistence
- persistent gateway API keys
- gateway API authentication foundation
- API health endpoint
- API container foundation
- Aspire AppHost foundation

Important open work includes:

- **#2 — recurring FreeLLM discovery**
- **#8 — credentialed provider runtime validation**

These remain separate from the hosting migration.

---

# 11. Execution Phases

## Phase 0 — Architecture Reset

**Objective:** remove obsolete cloud deployment assumptions and establish Aspire/Contabo as the authoritative architecture.

### Checklist

- [x] Remove Azure AppContainers dependency from the AppHost.
- [x] Remove Azure Container Apps environment configuration.
- [x] Remove Supabase-specific AppHost parameters.
- [x] Remove obsolete cloud deployment logic.
- [x] Remove obsolete Azure deployment documentation.
- [x] Make AppHost responsible only for local development.
- [x] Confirm no production configuration is required by AppHost.
- [x] Document Aspire/Contabo architecture.
- [ ] Build solution.
- [ ] Run tests.
- [ ] Verify CI is green.

### Exit criteria

```
Aspire = local development only
Contabo = production only
```

---

## Phase 1 — Convert Admin to Blazor WebAssembly

**Objective:** make `AiGateway.Admin` a pure browser client.

### Checklist

- [ ] Convert `AiGateway.Admin` from server-side Blazor to Blazor WebAssembly.
- [ ] Preserve MudBlazor.
- [ ] Remove `AddInteractiveServerComponents()`.
- [ ] Remove server-side Razor component hosting.
- [ ] Configure the application as a WebAssembly client.
- [ ] Create the API client abstraction.
- [ ] Configure the API base URL for local development.
- [ ] Configure the production API base path.
- [ ] Ensure browser code contains no secrets.
- [ ] Implement API authentication flow.
- [ ] Verify authorization behavior.
- [ ] Verify navigation and routing.
- [ ] Verify browser refresh on deep routes.
- [ ] Verify Admin-to-API communication.

### Exit criteria

```
AiGateway.Admin = Blazor WebAssembly client
```

The Admin application no longer requires an ASP.NET Core server process.

---

## Phase 2 — Local Aspire Environment

**Objective:** make the entire application runnable locally through the AppHost project.

### Checklist

- [ ] Create/clean `AiGateway.AppHost`.
- [ ] Add AppHost to `AiGateway.sln`.
- [ ] Reference AiGateway.Api.
- [ ] Reference AiGateway.Admin.
- [ ] Add PostgreSQL resource.
- [ ] Add persistent development PostgreSQL volume.
- [ ] Wire API to PostgreSQL.
- [ ] Wire Admin to API.
- [ ] Configure development environment.
- [ ] Configure health checks.
- [ ] Make AppHost the normal startup project in Visual Studio.
- [ ] Start the AppHost from Visual Studio.
- [ ] Verify API starts.
- [ ] Verify Admin starts.
- [ ] Verify PostgreSQL starts.
- [ ] Verify API can connect to PostgreSQL.
- [ ] Verify database migrations.
- [ ] Verify `/health`.
- [ ] Verify public API authentication.
- [ ] Verify Admin-to-API communication.

### Exit criteria

A developer can clone the repository, open the solution, start `AiGateway.AppHost`, and obtain the complete local environment without manually assembling services.

---

## Phase 3 — Production Containerization

**Objective:** create a production topology that can run independently of Aspire.

### Checklist

- [x] Create `deploy/api/` and `deploy/web/` deployment directories.
- [x] Create production `docker-compose.yml` at repository root.
- [x] Create API production image.
- [x] Create Web/WASM production image.
- [x] Build Blazor WebAssembly assets into the Web image.
- [x] Add PostgreSQL service.
- [x] Add persistent PostgreSQL volume.
- [x] Add Nginx service.
- [ ] Configure internal Docker networking.
- [ ] Configure API environment variables.
- [ ] Configure Web/Nginx routing.
- [ ] Configure `/api` reverse proxy.
- [ ] Configure SPA fallback.
- [ ] Create `.env.example`.
- [ ] Ensure real `.env` is gitignored.
- [ ] Add production health checks.
- [ ] Configure restart policies.
- [ ] Document production Compose commands.
- [ ] Build all production images locally.
- [ ] Start the complete production stack locally.

### Exit criteria

The production topology runs locally using Docker Compose without starting the Aspire AppHost.

---

## Phase 4 — Production-Like Validation

**Objective:** verify that the production containers behave correctly before provisioning the VPS.

### Checklist

- [ ] API starts from its production image.
- [ ] Web/Nginx starts from its production image.
- [ ] Blazor WebAssembly loads correctly.
- [ ] Browser routes work.
- [ ] Browser refresh on deep routes works.
- [ ] `/api` requests reach AiGateway.Api.
- [ ] PostgreSQL persists data across container recreation.
- [ ] API connects to PostgreSQL.
- [ ] EF migrations work.
- [ ] Gateway API key validation works.
- [ ] Provider registry initializes.
- [ ] Provider/model/offer persistence works.
- [ ] Nginx routes traffic correctly.
- [ ] Admin reaches the API.
- [ ] API health endpoint is reachable through Nginx.
- [ ] Logs are usable.
- [ ] Containers restart correctly.
- [ ] Compose stack can be stopped and started without data loss.

### Exit criteria

The production topology is technically deployable before Contabo is involved.

---

## Phase 5 — Contabo Infrastructure Provisioning

**Objective:** prepare the selected Contabo VPS as the production host.

This phase provisions infrastructure only. Normal application deployment remains the responsibility of GitHub Actions.

### Checklist

- [ ] Create/activate Contabo account.
- [ ] Provision the selected Cloud VPS.
- [ ] Install supported Linux distribution.
- [ ] Configure SSH keys.
- [ ] Disable unnecessary password-based SSH access.
- [ ] Configure firewall.
- [ ] Install Docker.
- [ ] Install Docker Compose.
- [ ] Create production application directory.
- [ ] Configure production environment storage.
- [ ] Configure DNS.
- [ ] Configure required ports.
- [ ] Prepare persistent Docker volumes.
- [ ] Establish production backup location/strategy.
- [ ] Prepare GHCR authentication strategy.
- [ ] Prepare deployment identity for GitHub Actions.

### Exit criteria

The VPS can securely receive and run the production Compose deployment.

---

## Phase 6 — GitHub Actions CI

**Objective:** ensure every deployable version is automatically validated.

### Checklist

- [ ] Restore solution.
- [ ] Build solution.
- [ ] Run tests.
- [ ] Validate PowerShell research scripts.
- [ ] Run FreeLLM diff validation.
- [ ] Build API production image.
- [ ] Build Web/WASM production image.
- [ ] Validate Docker Compose configuration.
- [ ] Run production-container smoke tests where practical.
- [ ] Publish CI results.

Aspire may be validated as a development artifact where useful, but CI must not treat Aspire publish output as the production deployment mechanism.

### Exit criteria

A failing build/test prevents the version from becoming deployable.

---

## Phase 7 — GitHub Actions CD

**Objective:** automate production deployment.

### Checklist

- [ ] Configure GitHub deployment environment.
- [ ] Configure deployment SSH credentials.
- [ ] Configure GHCR authentication.
- [ ] Build immutable images.
- [ ] Tag images with Git SHA.
- [ ] Push images to GHCR.
- [ ] Connect to Contabo.
- [ ] Pull the selected images.
- [ ] Run Docker Compose deployment.
- [ ] Wait for services.
- [ ] Run production health check.
- [ ] Fail deployment if health check fails.
- [ ] Record deployed version.
- [ ] Keep previous known-good version available.

### Exit criteria

A successful GitHub deployment automatically updates production without manual server intervention.

---

## Phase 8 — Rollback

**Objective:** make failed deployments recoverable.

### Checklist

- [ ] Store current deployed Git SHA.
- [ ] Store previous known-good Git SHA.
- [ ] Keep previous images available.
- [ ] Implement health verification after deployment.
- [ ] Implement automated rollback on failed deployment where appropriate.
- [ ] Implement manual rollback command.
- [ ] Document rollback procedure.
- [ ] Test rollback intentionally.

### Exit criteria

A bad deployment can be reverted to a known-good version without rebuilding the application.

---

## Phase 9 — Production Hardening

**Objective:** make the VPS reliable for continuous use.

### Checklist

- [ ] HTTPS with automatic certificate renewal.
- [ ] Firewall rules reviewed.
- [ ] SSH hardened.
- [ ] Container restart policies verified.
- [ ] PostgreSQL backups automated.
- [ ] Backup restoration tested.
- [ ] Docker log rotation configured.
- [ ] Resource limits reviewed.
- [ ] Disk usage monitoring.
- [ ] Basic uptime/health monitoring.
- [ ] Deployment logs retained.
- [ ] Production documentation completed.

### Exit criteria

The production environment is maintainable without constant manual intervention.

---

# 12. CI/CD Deployment Flow

The target automated flow is:

```
Developer
    |
    v
Git push / Pull Request
    |
    v
GitHub Actions - CI
    |
    +-- restore
    +-- build
    +-- test
    +-- validation
    +-- production image build
    |
    v
GHCR
    |
    v
GitHub Actions - CD
    |
    +-- connect to Contabo
    +-- pull immutable images
    +-- docker compose up -d
    +-- health check
    |
    v
Production
```

The developer should not need to SSH into the production server for normal deployments.

---

# 13. Rollback Model

Deployments use immutable Git SHA versions.

Example:

```
Production
    |
    +-- API: abc1234
    +-- Web: abc1234
```

A new deployment:

```
Production
    |
    +-- API: def5678
    +-- Web: def5678
```

If the new version fails validation:

```
def5678
   |
   X health check failed
   |
   v
abc1234
```

This keeps production reproducible and makes rollback deterministic.

---

# 14. Security Rules

The following rules are mandatory:

- [ ] Never commit production secrets.
- [ ] Never put provider API keys in source control.
- [ ] Never expose provider credentials to Blazor/browser code.
- [ ] Keep production secrets on the server unless a deployment secret is genuinely required by CI/CD.
- [ ] Use least-privilege GitHub Actions permissions.
- [ ] Use a dedicated deployment identity where practical.
- [ ] Use SSH keys rather than passwords for automated deployment.
- [ ] Do not use `latest` as the sole production version identifier.
- [ ] Keep the PostgreSQL data volume separate from application containers.

---

# 15. Non-Goals

The current plan intentionally does **not** include:

- Azure production deployment
- Supabase production database
- Koyeb production deployment
- Render production deployment
- Aspire production orchestration
- Kubernetes
- managed PostgreSQL
- multi-server production
- cloud-provider-specific application architecture

These may be reconsidered later if the application's requirements justify them.

---

# 16. Future Scaling Path

The architecture remains portable.

Current:

```
One Contabo VPS
    |
    +-- Nginx
    +-- Web / Blazor WASM
    +-- API
    +-- PostgreSQL
```

Possible future evolution:

```
Load Balancer
     |
     +-- API instance
     +-- API instance
     |
     +-- Web / static assets
     |
     +-- Managed / dedicated PostgreSQL
```

The application architecture should not need to change merely because the infrastructure grows.

---

# 17. Definition of Done

The Aspire/Contabo deployment architecture is considered complete when all of the following are true:

- [ ] Local development starts from `AiGateway.AppHost` in Visual Studio.
- [ ] Aspire starts API, Admin WebAssembly, and PostgreSQL.
- [ ] Admin is a pure Blazor WebAssembly client.
- [ ] Admin communicates with the API.
- [ ] No server secrets are exposed to the browser.
- [ ] Local database migrations work.
- [ ] Production stack runs entirely through Docker Compose.
- [ ] Production stack contains Nginx, API, and PostgreSQL.
- [ ] Blazor WebAssembly static files are served by Nginx.
- [ ] Nginx routes `/api` to the API.
- [ ] SPA fallback works for client-side routes.
- [ ] Production stack runs successfully on Contabo.
- [ ] PostgreSQL data survives container recreation.
- [ ] HTTPS works.
- [ ] API authentication works.
- [ ] GitHub Actions CI builds and tests the solution.
- [ ] GitHub Actions builds production images.
- [ ] Images are stored in GHCR.
- [ ] GitHub Actions deploys automatically to Contabo.
- [ ] Deployment performs a health check.
- [ ] Production versions are identified by Git SHA.
- [ ] Rollback is documented and tested.
- [ ] PostgreSQL backups are automated.
- [ ] Backup restoration has been tested.
- [ ] No production dependency on Azure, Supabase, or Aspire exists.

---

# 18. Final Architecture Decision

**AI-Gateway uses .NET Aspire as the local development orchestrator and Docker Compose as the production orchestrator.**

**Contabo is the production infrastructure.**

**GitHub Actions is responsible for CI/CD.**

**GHCR is the production image registry.**

**PostgreSQL runs on the Contabo VPS with persistent storage and backups.**

The core separation is:

```
LOCAL

Visual Studio
     |
AiGateway.AppHost
     |
Aspire
     |
API + Admin WebAssembly + PostgreSQL


PRODUCTION

GitHub
     |
GitHub Actions
     |
GHCR
     |
Contabo
     |
Docker Compose
     |
Nginx + Blazor WebAssembly + API + PostgreSQL
```

This revision supersedes the previous execution plan and is the baseline for the next implementation phase.
