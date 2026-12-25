# ADR-003 — SSE-Only Live UI Updates Across the Rockpedia Ecosystem

- **Status:** Approved
- **Decision date:** 2026-12-25
- **Scope:** Active Rockpedia ecosystem repositories: Rockpedia, Auth-Gateway, MusicHub, AI-Gateway and Sentinel, plus future active components
- **Decision owner:** Repository/project owner
- **Origin:** Explicit ecosystem-wide owner decision, first recorded in [Rockpedia ADR-006](https://github.com/marcosbrandi/Rockpedia/blob/517d04823e95cb273717c06bc1007176239eee6d/docs/decisions/ADR-006-live-ui-updates-sse.md)
- **Implementation status:** Project-specific adoption and migration are tracked independently. Approval does not mean every repository has completed migration or is production-ready.

## Context

The active ecosystem applications share a Blazor/MudBlazor UI direction and may need server-to-browser updates for dashboards, notifications, operational status or streamed responses.

The relevant live-update requirement is unidirectional: the server sends events to the browser. Client commands and authoritative reads remain ordinary HTTP operations. SignalR's bidirectional protocol surface and hosting assumptions are unnecessary for this requirement and conflict with the ecosystem's infrastructure availability and cost constraints.

AI-Gateway already documents and implements SSE token streaming in its Playground. Token streaming and domain-change invalidation are different workloads, but both are server-to-client streaming and remain within the SSE transport decision.

## Decision

**Server-Sent Events (SSE) is the exclusive approved transport for server-to-browser live updates across the active Rockpedia ecosystem. SignalR is rejected.**

1. Use SSE for one-way server-to-browser updates, including dashboard invalidations, status changes, notifications and streaming responses.
2. Use HTTP for client-to-server commands and authoritative reads. SSE does not replace REST/OpenAPI contracts or carry authoritative catalog/dashboard snapshots.
3. Publish only the minimum non-sensitive event data required by the browser. The client refetches authoritative state through the existing authenticated HTTP API.
4. Authenticate and authorize every stream independently. Scope user-, account-, tenant-, Workspace- and administrator-specific events to the validated principal and its permissions.
5. On initial connection and reconnection, refetch authoritative state. Durable replay is not implied unless a project-specific feature separately designs and validates it.
6. Bound subscriber queues, coalesce replaceable invalidations, emit heartbeats and configure reverse proxies to flush SSE responses without buffering.
7. Prefer supported .NET streaming APIs for Blazor clients. Do not introduce custom JavaScript when a practical .NET implementation exists.
8. **Do not add, retain or recommend SignalR** as a primary transport, optional adapter, fallback, rollback path or future default. Do not introduce SignalR hubs, client packages, negotiation endpoints or backplanes.
9. A project adds an SSE endpoint only when a concrete product requirement needs it. Adoption of this decision does not itself require a stream in every application.
10. Each project owns its local ADR/adoption record, event contracts, implementation, migration, authorization model, tests, operations and release decisions. A genuinely different transport would require a new explicit owner decision; SignalR is not an implicit exception.

## Consequences

- The ecosystem has one consistent, low-complexity server-push model: SSE + HTTP.
- Long-lived HTTP requests still require resource bounds, proxy flushing, reconnection and lifecycle validation; SSE is not a universal guarantee of low resource cost.
- Existing SignalR functionality, if found in a project, must be replaced with SSE + HTTP and SignalR dependencies removed after replacement validation.
- No project is represented as migrated merely because this ADR is approved.
- This is a project-owner architecture decision, not a Repo-Governance rule. Repo-Governance remains process-only and each project retains technical decision ownership.

## AI-Gateway application

- The existing Playground already uses SSE for token-by-token response streaming, as recorded in the consolidated project status.
- Future one-way dashboard, account, catalog and operational notifications use SSE when a concrete feature requires server push.
- Commands and authoritative reads remain on HTTP.
- The AI-Gateway implementation-branch adoption documentation is proposed in [PR #114](https://github.com/marcosbrandi/AI-Gateway/pull/114). That PR is not merged and must not be represented as integrated adoption.

## Validation and scope boundaries

- The owner-approved architecture is based on Rockpedia's repeatable SSE CI evidence documented in Rockpedia ADR-006. Those CI results are not production-provider benchmarks.
- No Contabo VPS or SmarterASP validation is part of the current phase. Provider-specific request-lifetime/proxy checks remain deferred until a concrete provider/deployment is selected.
- This ADR does not authorize merge of open PRs, production deployment, package publication or migration completion.
