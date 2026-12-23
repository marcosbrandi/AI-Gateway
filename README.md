# AI-Gateway

AI-Gateway is an OpenAI-compatible AI gateway that provides a stable API across upstream providers and models. It evaluates offers, quotas and health, then applies deterministic routing and fallback policies. The Gateway owns routing; upstream providers and gateways are treated as providers, not routing authorities.

## Project overview

The repository contains:
- **Gateway runtime:** API, domain, application, persistence, provider discovery, catalog, routing, health and quota.
- **Control Plane:** browser-based Admin application and account-facing experience.
- **Development and deployment:** .NET Aspire orchestration, Docker and production Compose.
- **Research and validation:** provider/model discovery, candidate evaluation, credentialed upstream calls and operational readiness.

## Technology

The approved baseline is .NET 11 / C#, .NET Aspire 17, ASP.NET Core Minimal APIs, Blazor WebAssembly and MudBlazor, with PostgreSQL and Docker-backed development orchestration. See the architecture and ADR documents for the authoritative details.

## Repository navigation

| Resource | Purpose |
|---|---|
| [PROJECT_MEMORY.md](PROJECT_MEMORY.md) | Canonical global project memory, repository purpose, branch map, PR lineage and cross-branch context |
| [AGENTS.md](AGENTS.md) | Agent instructions and mandatory repository workflow |
| [Governance index](docs/governance/DECISION-INDEX.md) | Approved decisions and normative governance documents |
| [Current repository state](docs/governance/CURRENT-STATE.md) | Dated branch, SHA, PR and validation snapshots |
| [Branch strategy](docs/governance/BRANCH-STRATEGY.md) | Branch ownership and information authority |
| [Development rules](docs/governance/DEVELOPMENT-RULES.md) | Preflight, remote-only operation and change discipline |
| [Documentation synchronization](docs/governance/DOCUMENTATION-SYNC.md) | Required documentation updates and closeout |
| [Architecture](https://github.com/marcosbrandi/AI-Gateway/blob/integration/consolidated/docs/architecture.md) | System architecture and technical boundaries |
| [Implementation status](https://github.com/marcosbrandi/AI-Gateway/blob/integration/consolidated/docs/project-status.md) | Current implementation status on the owning branch |
| [Project roadmap proposal — PR #95](https://github.com/marcosbrandi/AI-Gateway/pull/95) | Detailed implementation roadmap; open and not yet merged |
| [README progress summary proposal — PR #96](https://github.com/marcosbrandi/AI-Gateway/pull/96) | Executive progress summary; open and not yet merged |

## Branch ownership

- `master` owns canonical global memory, repository-wide governance and global ADRs.
- `integration/consolidated` currently owns the consolidated product implementation, branch-specific status, plans and technical documentation.
- Task ownership is explicit and must be verified from live refs and PR lineage; do not infer it from the default branch or conversation history.

## Project status

Implementation status, roadmap estimates, exact-SHA CI evidence, deferred work and active PR relationships are maintained in the canonical [project memory](PROJECT_MEMORY.md), the governance snapshot and the owning branch's implementation status. Open PRs are proposals, not integrated work.

## Contributing

Read [AGENTS.md](AGENTS.md), [PROJECT_MEMORY.md](PROJECT_MEMORY.md) and the applicable [governance documents](docs/governance/DECISION-INDEX.md) before starting work. All repository changes must follow the owning branch's workflow and be reviewed through pull requests.
