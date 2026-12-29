# AI-Gateway

AI-Gateway is an OpenAI-compatible AI gateway that provides a stable API for model discovery, provider configuration, account-scoped eligibility and inference routing. It separates model/provider research from operational validation and routing decisions.

The gateway owns its routing policy. Upstream providers and third-party gateways are treated as execution providers, not as routing authorities.

## Product scope

- Maintain a normalized provider/model catalog, with Models.dev as the authoritative catalog source.
- Discover and persist provider offers and operational observations without treating discovery as proof of runtime availability.
- Provide account-scoped provider credentials, enablement, quota observations and Gateway API keys.
- Expose an OpenAI-compatible inference API and a browser Playground with multi-turn conversations and server-sent event streaming.
- Provide an administrative Control Plane for catalog and account operations.
- Apply deterministic eligibility, quota, health and routing rules before an upstream request is attempted.

AI-Gateway is an independent service. Rockpedia and other applications are consumers, not owners of its domain, routing rules or provider credentials.

## Project progress overview

**Estimated overall functional progress: 70%.** The figures are provisional scope estimates; real upstream inference, Auth-Gateway session cutover and production operations remain explicit gates.

| Phase | Progress |
|---|---:|
| Architecture and repository foundation | 100% |
| Model/provider catalog and discovery | 100% |
| Multi-user Control Plane | 90% |
| Inference API and Playground | 75% |
| Auth-Gateway integration | 40% |
| Integrated development and production operations | 25% |

See the [detailed project roadmap](docs/project-roadmap.md) for phase deliverables and acceptance gates.

## Architecture and technology

The accepted architecture and technology decisions are indexed in [the global ADR index](docs/governance/DECISION-INDEX.md). The current baseline includes:

- .NET 11 and ASP.NET Core Minimal APIs.
- Clean Architecture, Vertical Slices and lightweight CQRS.
- PostgreSQL with Entity Framework Core.
- Blazor WebAssembly and MudBlazor for the Control Plane.
- .NET Aspire for local orchestration; Docker-backed resources are required for the application and infrastructure workloads.
- Docker / Docker Compose for the separately governed production deployment design.
- GitHub Actions for build, governance and security validation.
- PowerShell-oriented Windows development workflow.

Avoid unnecessary JavaScript, large startup files, generic abstractions without demonstrated value, and browser-visible secrets.

## Ecosystem live-update architecture

The owner-approved ecosystem decision is **SSE-only for server-to-browser live updates**; HTTP remains authoritative for commands and reads, and SignalR is rejected. This is a project architecture decision, not a Repo-Governance rule. See [ADR-003](docs/decisions/ADR-003-live-ui-updates-sse.md). The master-branch ADR/index adoption was integrated by [PR #115](https://github.com/marcosbrandi/AI-Gateway/pull/115) at `0404f632edd87c3ed426d761f22907a743732198`. The implementation-branch documentation was integrated by [PR #118](https://github.com/marcosbrandi/AI-Gateway/pull/118) at `9a8f482f30166364ccdadc7a79868d30a93f8014`; exact PR-head Build and Documentation Governance both passed, and post-merge Documentation Governance passed. Post-merge Build run [#51861269944](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51861269944) is the remaining validation item at the time of this snapshot. The earlier implementation-branch PR #114 was closed unmerged as superseded by PR #118.

## Repository and branch model

This repository deliberately separates global repository governance from product implementation:

- `master` is the canonical default branch for global repository memory, governance and the ADR index.
- `integration/consolidated` is the owning implementation branch for the consolidated product workstream. Its code, implementation status and branch-specific plans must be read from that branch and verified at its live HEAD.

Do not infer implementation state from an old SHA, dated README snapshot, branch name alone or an assistant summary. Before development, inspect the live branch refs, open PR lineage, exact-head CI and the owning branch's `AGENTS.md`, `README.md` and `docs/project-status.md`.

The [global current-state record](docs/governance/CURRENT-STATE.md) is a historical navigation snapshot and must be reconciled against live GitHub state before it is used for operational decisions. Implementation details belong to the owning branch's project-status and architecture documents.

## Implemented product capabilities

The consolidated implementation status has documented the following capabilities:

- Models.dev catalog ingestion, source snapshots, synchronization queue, lease/fencing, atomic publication and last-known-good preservation.
- Multi-user provider credentials and enablement, per-user Gateway API keys, user-scoped quota observations and account dashboard.
- OpenAI-compatible API and multi-turn SSE Playground.
- Registration with administrator approval and account-state enforcement.
- Exact `(Issuer, Subject)` identity mapping and explicit account linking; email alone is not an identity key.
- Individual-mode Aspire orchestration using Docker-backed API, Admin and PostgreSQL resources.

These statements describe implementation recorded on the consolidated workstream, not production deployment or successful credentialed inference. Verify the owning branch and its latest CI before relying on them.

## Security and validation boundaries

- Control Plane authentication and Data Plane Gateway API-key authentication are separate mechanisms.
- Gateway API keys authenticate inference callers; they do not grant administrative privileges.
- Never expose provider credentials, Gateway API keys or other secrets in Blazor WebAssembly or browser-visible configuration.
- Provider credentials must be protected at rest and resolved only within the correct account/ownership boundary.
- Discovery, offer availability, configured credentials and routing eligibility are distinct states.
- FreeLLM is an optional research source only. Its reusable worker remains dormant unless the owner explicitly resumes that scope; it must not silently change provider configuration or AUTO eligibility.
- Credentialed upstream calls, real inference, Auth-Gateway OIDC/BFF browser-session cutover, integrated multi-project Aspire topology, production migration/deployment, backup/restore and rollback require explicit real-world validation. Green deterministic CI is not evidence that these external flows work.

## Mandatory development workflow

Before every task or continuation:

1. Read this README and the global governance documents on `master`.
2. Identify the task-owning branch and read its live remote HEAD SHA.
3. Inspect every open PR involving that branch, including head/base, draft state, review state and exact-head CI.
4. Read the owning branch's `AGENTS.md`, README, `docs/project-status.md` and relevant plans/ADRs.
5. Inspect the code, configuration, package versions and workflows at the verified SHA.
6. Report material contradictions before proceeding; do not guess when sources disagree.

During closeout, update branch-specific status and plans, reconcile material global-memory changes through a separate PR to `master`, validate documentation links and report exact branch/SHA/CI evidence. Never claim an external integration, deployment or security validation without actual evidence.

## Authoritative documents

- [Current-state navigation snapshot](docs/governance/CURRENT-STATE.md) — dated; verify live GitHub refs before use.
- [Branch strategy](docs/governance/BRANCH-STRATEGY.md) — branch ownership and PR lineage.
- [Development rules](docs/governance/DEVELOPMENT-RULES.md) — mandatory preflight and closeout.
- [Documentation synchronization](docs/governance/DOCUMENTATION-SYNC.md) — global/branch documentation contract.
- [Global ADR index](docs/governance/DECISION-INDEX.md) — accepted global decisions.
- [Product architecture](https://github.com/marcosbrandi/AI-Gateway/blob/integration/consolidated/docs/architecture.md) — consolidated product architecture; read from the owning implementation branch.
- [Implementation status](https://github.com/marcosbrandi/AI-Gateway/blob/integration/consolidated/docs/project-status.md) — consolidated status; read from `integration/consolidated` and verify its current SHA.
- [Security policy](SECURITY.md) — repository security reporting and handling policy.

## License

See [LICENSE](LICENSE).


## Validated merged-branch cleanup harmonization — 2026-12-29

- Proposed on branch `governance/validated-branch-cleanup-2026-12-29`; this work is not integrated until its pull request is merged.
- The cleanup workflow now supports target-specific exact-SHA validation: `Global Governance` for PRs merged into `master`, and both `Build` and `Documentation Governance` for PRs merged into `integration/consolidated`. It also supports scheduled backfill and controlled manual verification by validation run ID (manual runs default to dry-run).
- Deletion requires exactly one merged same-repository PR for the exact merge SHA, successful required validation on that SHA, no open PR using the source branch, an unprotected/non-retained source branch, and an unchanged source head. Merges into `main` and other historical/stacked targets remain outside the cleanup scope.
- No branch was deleted by this change. The workflow change itself requires review and exact-SHA CI before merge.
