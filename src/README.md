# Source

The AI Gateway is a single .NET 10 solution (`AiGateway.sln`) organized into vertical
slices with a strict, one-directional dependency graph:

```text
AiGateway.Domain          (no project references)
     ^
AiGateway.Application     -> Domain
     ^
AiGateway.Infrastructure  -> Application, Domain
     ^
AiGateway.Api             -> Application, Infrastructure
AiGateway.Admin           (Blazor WebAssembly client; calls the API over HTTP)
AiGateway.AppHost         -> Api, Admin (Aspire orchestration only)
AiGateway.Tests           -> Api, Application, Domain, Infrastructure
```

| Project | Responsibility |
|---|---|
| [AiGateway.Api](AiGateway.Api/README.md) | Public OpenAI-compatible Gateway API and the Admin API |
| [AiGateway.Admin](AiGateway.Admin/README.md) | Blazor WebAssembly administration UI |
| [AiGateway.Application](AiGateway.Application/README.md) | Use cases, contracts, routing and execution abstractions |
| [AiGateway.Domain](AiGateway.Domain/README.md) | Provider, model, routing, quota, health and security domain models |
| [AiGateway.Infrastructure](AiGateway.Infrastructure/README.md) | EF Core/PostgreSQL, provider clients, discovery, secrets, telemetry |
| [AiGateway.AppHost](AiGateway.AppHost/README.md) | Local Aspire orchestration (no business logic) |
| [AiGateway.Tests](AiGateway.Tests/README.md) | Unit, integration and contract tests |

Business logic must not depend on Aspire, and the Domain project depends on nothing.
See [docs/architecture.md](../docs/architecture.md) for the layer responsibilities and
the architectural rules.

Build and test from the repository root:

```powershell
dotnet build AiGateway.sln
dotnet test src\AiGateway.Tests\AiGateway.Tests.csproj
```
