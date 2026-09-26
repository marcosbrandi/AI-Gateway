# AI Gateway

AI Gateway is a .NET-hosted, OpenAI-compatible AI gateway that gives clients one stable API while dynamically discovering, classifying, routing, and failing over across upstream AI providers.

## Core principle

> **Stable API for the client; dynamic AI infrastructure behind it.**

A client should not need to know which upstream provider or model is serving a request.

## Target capabilities

- OpenAI-compatible Gateway API
- Stable Gateway API keys
- Logical model aliases such as `auto`
- Dynamic provider and model discovery
- Model × Provider availability catalog
- Free-first routing with explicit policy controls
- Health-aware routing and automatic fallback
- Quota and rate-limit awareness
- Automatic retirement and recovery
- Streaming/SSE
- Administrative UI built with Blazor and MudBlazor
- PostgreSQL persistence
- OpenTelemetry and operational diagnostics
- Configuration-driven OpenAI-compatible providers

## Architecture

```text
Client / VS Code
       |
       v
Gateway API
       |
 Authentication
       |
 Model / Capability Resolver
       |
 Routing Engine
       |
 Fallback / Health / Quota Policy
       |
 Selected Provider + Model
       |
 Upstream OpenAI-compatible API
```

The Gateway owns the routing decision. External gateways may be configured as upstream providers, but they do not become the Gateway's routing authority.

## Technology direction

- .NET 10 / ASP.NET Core
- C#
- Minimal APIs
- Vertical Slices
- PostgreSQL + EF Core
- Blazor + MudBlazor
- Aspire for local orchestration
- HttpClientFactory and resilience pipelines
- OpenTelemetry
- No JavaScript
- No Linux-specific development workflow

## Repository structure

```text
src/
  AiGateway.Api
  AiGateway.Admin
  AiGateway.Application
  AiGateway.Domain
  AiGateway.Infrastructure
  AiGateway.AppHost
  AiGateway.Tests

docs/
tools/
```

## Documentation

- [Architecture](docs/architecture.md)
- [Routing](docs/routing.md)
- [Provider and Model Discovery](docs/provider-model.md)
- [Model Availability](docs/model-availability.md)
- [Quota and Policy](docs/quota-policy.md)
- [Security](docs/security.md)

## Status

The repository is currently in the foundation stage. The architecture and contracts are being established before implementation.

Research and product decisions are maintained separately from source code.
