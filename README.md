# AI-Gateway

> **Repository memory and navigation guide**
>
> This README is the global map of the repository. It records the project structure, branch responsibilities, major decisions, development phases, and rules for continuing work safely across parallel branches.

## 1. Repository purpose

AI-Gateway is an OpenAI-compatible AI gateway designed to discover providers and models dynamically, understand provider/model offers and economics, apply quota and health information, make deterministic routing decisions, and expose a stable Gateway API.

The repository separates:

- **Product foundation** — domain, application, API, persistence, discovery, routing, health and quota.
- **Control Plane** — browser-based administration.
- **Deployment** — local Aspire orchestration and production container deployment.
- **Research** — provider/catalog discovery and candidate validation.
- **Runtime validation** — actual credentialed provider execution.

## 2. Branch map

```text
main
│
│  Global memory, decisions and roadmap
│
├── foundation/architecture
│     Product foundation
│     API + Domain + Application + Infrastructure
│     PostgreSQL + discovery + offers + routing + health + quota
│
└── deployment/free-hosting
      Deployment work derived from foundation/architecture
      Admin → Blazor WebAssembly
      Local Aspire
      Production Contabo + Docker Compose + Nginx
```

### Branch responsibilities

| Branch | Responsibility | Rule |
|---|---|---|
| `main` | Global memory, consolidated decisions and roadmap | Reference branch; not automatically the work branch |
| `foundation/architecture` | Product architecture and gateway foundation | Product changes belong here unless a task explicitly targets another branch |
| `deployment/free-hosting` | Deployment architecture, Admin WASM and infrastructure work | Current documented active work branch |

### Important

**Never assume `main` is the active development branch.**

Before changing anything:

1. Identify the task.
2. Identify the branch responsible for that task.
3. Verify the branch HEAD.
4. Check its PR and base branch when applicable.
5. Read the relevant branch documentation.
6. Work only on that branch.
7. Do not merge, rebase, cherry-pick, reset, force-push, or modify another branch without explicit authorization.

## 3. Pull requests and branch lineage

Current deployment relationship:

```text
foundation/architecture
        │
        │ base
        ▼
deployment/free-hosting
        │
        └── PR #11 → foundation/architecture
```

PR #11 is a deployment PR. Its historical description may contain older hosting assumptions; the approved deployment architecture is defined by the current deployment documentation, especially:

- `docs/deployment/aspire-contabo-plan.md`
- `docs/project-status.md`

Do not infer the current architecture from an old PR description.

## 4. Current architecture decisions

### Technology

- .NET 10
- C#
- ASP.NET Core Minimal APIs
- PostgreSQL
- Entity Framework Core
- Blazor WebAssembly for Admin
- MudBlazor
- .NET Aspire for local orchestration
- Docker / Docker Compose for production
- Nginx for production static hosting and API routing
- GitHub Actions for CI/CD
- OpenTelemetry where applicable
- PowerShell for Windows development workflows

### Local environment

```text
Visual Studio
    │
    ▼
AiGateway.AppHost
    ├── Admin (Blazor WASM)
    ├── API
    └── PostgreSQL
```

Aspire is a **local orchestration tool**, not the production hosting platform.

### Production environment

```text
Internet
   │
   ▼
 Nginx
   ├── /        → Blazor WASM
   └── /api     → API
                    │
                    ▼
                PostgreSQL
```

Production target:

- Contabo VPS
- Docker Compose
- Nginx
- API container
- PostgreSQL container
- immutable images identified by Git SHA
- deployment performed by GitHub Actions

The currently selected VPS decision is documented in:

`docs/decisions/vps-hosting-comparison-2026-10-01.md`

## 5. Gateway architecture

The Gateway owns routing.

External providers and upstream gateways are treated as providers, not as routing authorities.

Core flow:

```text
Provider / Model identity
        ↓
Quota / Rate Limits
        ↓
Health / Retirement
        ↓
Routing Eligibility
        ↓
AUTO Router
        ↓
Gateway execution
```

Routing eligibility can include:

- Eligible
- MissingCredential
- QuotaExhausted
- Unhealthy
- Retired
- CapabilityMismatch
- PolicyBlocked
- ProviderDisabled

Provider registration does not imply that credentials are available or that the provider is eligible for AUTO routing.

## 6. Authentication model

The project has two distinct security planes.

### Control Plane

The Admin application is a browser client.

Target model:

- Google/GitHub external login
- ASP.NET Core cookie authentication
- ASP.NET Core Identity
- authorization based on the authenticated Admin user

### Data Plane

The Gateway API uses bearer API keys:

```text
Authorization: Bearer agw_xxx
```

Rules:

- each user can have their own Gateway API key
- Admin must call the Gateway API as a real client
- never embed a Gateway API key in Blazor WebAssembly
- never place secrets in Git or browser-visible configuration
- credential-dependent runtime validation remains a separate concern

## 7. Provider lifecycle

Keep these stages separate:

```text
Research
   ↓
Discovery
   ↓
Validation
   ↓
Runtime observation
   ↓
Operational policy
```

Important rules:

- Research does not automatically change runtime policy.
- Discovery does not prove runtime availability.
- A free offer does not automatically make a provider eligible for AUTO.
- Credentialed runtime validation requires an actual runtime test.
- Provider economics belong at the provider/model/offer level.
- Model identity is separate from provider offers.
- Preserve provider-specific semantics when a generic OpenAI-compatible abstraction is insufficient.

## 8. Current research status

FreeLLM discovery/diff is established as a research sensor.

It captures semantic signals such as:

- API accessibility
- coding capability
- time-limited access
- expiration information

It can classify candidates as:

- added
- removed
- changed
- newly API-accessible
- newly coding-capable
- expiring/time-limited

It must **not** automatically enable providers in AUTO.

Credential-dependent runtime validation is consolidated under issue #8.

## 9. Development phases

The approved deployment roadmap is:

| Phase | Description | Status |
|---|---|---|
| 0 | Architecture Reset | Complete |
| 1 | Convert Admin to Blazor WASM | Implemented; validation/integration remains |
| 2 | Local Aspire Environment | Next |
| 3 | Production Containerization | Planned |
| 4 | Production-like Validation | Planned |
| 5 | Contabo Infrastructure | Planned |
| 6 | GitHub Actions CI | Planned |
| 7 | GitHub Actions CD | Planned |
| 8 | Rollback | Planned |
| 9 | Production Hardening | Planned |

The authoritative execution plan is:

`docs/deployment/aspire-contabo-plan.md`

The branch-specific current status is:

`docs/project-status.md`

## 10. What belongs where

### Put product behavior in

`foundation/architecture`

Examples:

- domain models
- provider/model/offer logic
- routing
- health
- quota
- execution
- persistence
- Gateway API
- provider discovery

### Put deployment work in

`deployment/free-hosting`

Examples:

- Admin WASM hosting
- Aspire orchestration
- Dockerfiles
- Nginx
- Docker Compose
- VPS deployment
- CI/CD
- production infrastructure

### Put global decisions in

`main`

Examples:

- architecture decisions
- branch map
- roadmap
- hosting decisions
- repository-wide rules
- links to authoritative documents

### Put detailed implementation knowledge in the owning branch

Do not duplicate large implementation documents into `main`. The main README should point to the authoritative document instead.

## 11. Repository working rules

1. **Branch first.** Determine the correct branch before making changes.
2. **Read before editing.** Read the branch status and relevant architecture documents.
3. **Preserve parallel work.** Never overwrite another branch's work.
4. **No implicit synchronization.** Do not copy commits or files between branches merely because they look related.
5. **No destructive Git operations without authorization.**
6. **Do not mix deployment and product-foundation changes without an explicit reason.**
7. **Keep secrets out of source control.**
8. **Keep research, discovery, validation and runtime observation separate.**
9. **Do not claim runtime validation from static documentation alone.**
10. **Do not claim CI is green without a successful workflow for the current code state.**
11. **Keep startup wiring small.** Prefer extension classes and vertical slices.
12. **Prefer deterministic and explainable routing decisions.**
13. **Keep selection, execution, health, quota and persistence as separate responsibilities.**
14. **Use PowerShell for Windows development instructions.**

## 12. How to continue work in a new conversation

Use this sequence:

```text
1. Read main/README.md
        ↓
2. Identify the requested task
        ↓
3. Identify the owning branch
        ↓
4. Read that branch's project-status / architecture docs
        ↓
5. Verify current HEAD and PR/base
        ↓
6. Inspect the existing implementation
        ↓
7. Make changes only on the owning branch
        ↓
8. Run the relevant tests/validation
        ↓
9. Update branch documentation if the state changed
        ↓
10. Update main only when a global decision/state/map changed
```

This README is the **repository map**, not a substitute for the detailed documentation of each branch.

## 13. Authoritative documents

### Global / main

- `docs/decisions/vps-hosting-comparison-2026-10-01.md`
- `docs/catalog-synchronization.md`

### Deployment

- `docs/project-status.md`
- `docs/deployment/aspire-contabo-plan.md`

### Research

- `docs/research/free-llm-scan-2026-09-28.md`

### GitHub work tracking

- Issue #2 — FreeLLM recurring discovery
- Issue #8 — Runtime validation for credentialed providers
- PR #11 — deployment/free-hosting → foundation/architecture

---

**Repository memory principle:** when a new conversation starts, this README establishes the global context first. The owning branch then provides the detailed and current implementation context.
