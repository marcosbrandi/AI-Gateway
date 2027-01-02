# ADR-003 — AI-Gateway Adoption of SSE-Only Live UI Updates

- **Status:** Approved
- **Decision date:** 2026-12-25
- **Scope:** AI-Gateway browser-facing UI and server-to-browser live updates
- **Decision source:** Ecosystem owner decision in [Rockpedia ADR-006](https://github.com/marcosbrandi/Rockpedia/blob/517d04823e95cb273717c06bc1007176239eee6d/docs/decisions/ADR-006-live-ui-updates-sse.md)

## Context

The Rockpedia ecosystem owner has selected Server-Sent Events (SSE) as the exclusive transport for one-way server-to-browser live updates. SignalR is rejected because its infrastructure and cost assumptions do not fit the shared hosting direction. Each project records its own application of that decision; this ADR does not redefine or duplicate the ecosystem-wide source decision.

AI-Gateway exposes a browser Playground and operational UI. The Playground already streams model output to the browser using SSE. Future dashboard, account, catalog or operational-status features may also need one-way server-to-browser notifications.

## Decision

**AI-Gateway adopts SSE as its exclusive transport for server-to-browser live updates. HTTP remains authoritative for client-to-server commands and authoritative reads. SignalR is not an approved alternative.**

1. Keep the existing Playground token-by-token response stream on SSE.
2. Use SSE for future one-way dashboard, account, catalog and operational-status notifications only when a concrete product requirement needs server push.
3. Keep client commands and authoritative reads on the authenticated HTTP API. SSE is not a replacement for REST/OpenAPI contracts or authoritative data retrieval.
4. Publish only the minimum non-sensitive event data needed by the browser. The client refetches authoritative state through HTTP.
5. Authenticate and authorize each stream independently. Scope account- and user-specific events to the validated principal and permissions.
6. On initial connection and reconnection, refetch authoritative state. Durable event replay is not implied unless a future feature designs and validates it.
7. Bound subscriber queues, coalesce replaceable invalidations, emit heartbeats and configure reverse proxies to flush SSE responses without buffering.
8. Prefer supported .NET streaming APIs for Blazor clients. Do not introduce custom JavaScript when a practical .NET implementation exists.
9. Do not add, retain or recommend SignalR hubs, client packages, negotiation endpoints, backplanes, adapters, fallbacks or rollback paths.
10. This adoption does not require adding an SSE endpoint for a feature that has no live-update requirement.

## Consequences

- AI-Gateway has one approved server-push transport: SSE + HTTP.
- Existing Playground token streaming remains compatible with the ecosystem decision.
- Future live-update features must validate authorization, reconnect behavior, resource bounds, proxy flushing and component lifecycle.
- No runtime code or package change is implied by this documentation-only adoption.

## Implementation status

- The existing Playground token stream uses SSE, as documented in the implementation branch's project status.
- The local ADR/index adoption was integrated into `master` by [PR #115](https://github.com/marcosbrandi/AI-Gateway/pull/115), merge commit `0404f632edd87c3ed426d761f22907a743732198`; post-merge Global Governance run [#51857726909](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51857726909) passed and automated branch cleanup [#51857766690](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51857766690) succeeded.
- The implementation-branch documentation adoption remains proposed in [PR #114](https://github.com/marcosbrandi/AI-Gateway/pull/114) against `integration/consolidated`. Documentation Governance passed on exact head `06ec401a29d19dc03839425731e8169e6a04ef7f` (run [#51857330092](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51857330092)); Build failed during restore because YamlDotNet 18.1.0 triggers NU1903 for high-severity advisory GHSA-r5w3-c3gf-w53h (run [#51857330084](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51857330084)). Do not merge until the dependency audit blocker is resolved and exact-head Build passes.
- No production-readiness or deployment claim is made.
