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

## 3. Current implementation gap

The current src/AiGateway.AppHost/Program.cs uses AddPostgres for PostgreSQL, which creates a Docker-managed database resource, but uses AddDotnetProject for both api and admin. Those two application projects are therefore launched as host processes by Aspire rather than as Docker containers.

This current AppHost behavior does not yet satisfy the accepted Docker-only application runtime rule. The existing deploy/api/Dockerfile and deploy/web/Dockerfile provide candidate container build definitions, but AppHost integration, environment-specific configuration, browser-to-API routing, health checks and debugging behavior must be adapted and validated before the workflow can be called compliant.

The Admin frontend's existing Nginx configuration proxies /api/ to the api service and can be reused only after verifying Aspire container DNS/network behavior and the correct internal ports.

## 4. Required implementation work

1. Replace application host-process resources with Docker/container resources in the Aspire AppHost.
2. Reuse or refine the existing API and Admin Dockerfiles; preserve the correct API/Admin development configuration without leaking development bypass settings into production images.
3. Keep the PostgreSQL container persistent and health-checked.
4. Keep service-to-service traffic on Docker networking; publish only developer-facing endpoints.
5. Ensure the Admin frontend reaches the API through the intended same-origin /api/ proxy or another explicitly validated container-safe route.
6. Provide containerized restore/build/test/migration workflows and useful logs/debugging.
7. Add an integrated mode that consumes the shared PostgreSQL resource rather than creating a competing server.
8. Verify individual mode and integrated mode independently.

## 5. Acceptance criteria

- dotnet run --project src/AiGateway.AppHost/AiGateway.AppHost.csproj starts Aspire and all application/infrastructure workloads appear as Docker containers, except the AppHost control-plane tooling itself.
- No API, Admin web server or PostgreSQL process runs directly on the host.
- API and Admin are reachable through documented host ports and service routing.
- The API reports readiness only after its own database is reachable.
- Database data persists across container replacement.
- AI-Gateway can run alone.
- Integrated mode shares one PostgreSQL container with Auth-Gateway and Rockpedia, with isolated databases/users.
- Build, test and EF migration workflows are reproducible in containers.
- HML and PRD are not prerequisites for local development.

## 6. Environment boundary

This document decides DEV only. HML and PRD hosting, domains, registry, reverse proxy, CI/CD, deployment and shared infrastructure must be decided together across AI-Gateway, Auth-Gateway and Rockpedia. Existing VPS/production Compose material is not a DEV architecture decision.
