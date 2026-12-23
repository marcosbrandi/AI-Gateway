# AI-Gateway — Project Roadmap

**Status:** Consolidated implementation is maintained on `integration/consolidated`; `master` owns global repository governance and the ADR index. Percentages are provisional scope estimates, not code metrics or production-readiness claims. Reassess them when acceptance criteria or implementation evidence materially changes.

## Progress overview

| Phase | Progress | Scope |
|---|---:|---|
| Architecture and repository foundation | 100% | .NET 11 baseline, architecture decisions, governance and development workflow |
| Model/provider catalog and discovery | 100% | Models.dev ingestion, synchronization, snapshots, integrity and last-known-good publication |
| Multi-user Control Plane | 90% | Registration approval, account-scoped credentials, API keys, quota observations and Admin UI |
| Inference API and Playground | 75% | OpenAI-compatible API, account-scoped eligibility and multi-turn SSE Playground; real upstream inference validation remains open |
| Auth-Gateway integration | 40% | Local identity mapping and explicit linking exist; OIDC/BFF browser-session cutover remains open |
| Integrated development and production operations | 25% | Individual Docker-backed Aspire mode exists; shared topology, production migration/deployment and recovery validation remain open |

**Estimated overall functional progress: 70%.** This weighted estimate reflects the implemented catalog and Control Plane while retaining substantial deductions for real inference, external identity cutover and production operations.

## Phase 0 — Architecture and repository foundation

- [x] Establish .NET 11, Clean Architecture, Vertical Slices and lightweight CQRS.
- [x] Define global repository governance and branch ownership.
- [x] Establish the canonical `master` branch for global memory and ADRs.
- [x] Establish `integration/consolidated` as the product implementation workstream.

## Phase 1 — Model/provider catalog and discovery

- [x] Integrate Models.dev as the authoritative model/provider catalog source.
- [x] Implement source snapshots, synchronization queue and integrity validation.
- [x] Implement lease/fencing and atomic publication.
- [x] Preserve the last-known-good catalog when refresh fails.
- [x] Add administrative status/history/enqueue capabilities.

## Phase 2 — Multi-user Control Plane

- [x] Implement account-scoped provider credentials and enablement.
- [x] Implement per-user Gateway API keys and user-scoped quota observations.
- [x] Implement registration with administrator approval and account-state enforcement.
- [x] Implement the account dashboard and operational offers view.
- [x] Implement exact issuer/subject identity mapping and explicit account linking.

## Phase 3 — Inference API and Playground

- [x] Implement the OpenAI-compatible API surface.
- [x] Implement multi-turn Playground conversations and SSE streaming.
- [ ] Complete credentialed upstream provider validation and real inference.
- [ ] Validate all routing/fallback and failure boundaries with real providers.

## Phase 4 — Auth-Gateway integration

- [x] Implement local identity mapping and provisioning boundaries.
- [ ] Integrate the Auth-Gateway OIDC/BFF callback and browser session lifecycle.
- [ ] Validate login, renewal, logout and revocation end to end.

## Phase 5 — Integrated development and production operations

- [x] Provide individual-mode Docker-backed Aspire orchestration.
- [ ] Validate the shared multi-project Aspire topology and isolated PostgreSQL databases/users.
- [ ] Validate container replacement and persistence.
- [ ] Complete production migration, deployment, HTTPS/DNS, backup/restore and rollback procedures.
- [ ] Validate telemetry, operational recovery and security controls.

## Deferred research

FreeLLM remains an optional research source. Its reusable worker must remain dormant unless the owner explicitly resumes that scope; research discovery must not change provider configuration, credentials or routing eligibility.

## Evidence and authority

- Global governance and ADR index: [governance and ADR index](governance/DECISION-INDEX.md).
- Product architecture and implementation status are maintained on `integration/consolidated`: [architecture](https://github.com/marcosbrandi/AI-Gateway/blob/integration/consolidated/docs/architecture.md) and [project status](https://github.com/marcosbrandi/AI-Gateway/blob/integration/consolidated/docs/project-status.md).
- Validate the live branch, open PRs and exact-SHA CI before treating any status in this roadmap as current.
