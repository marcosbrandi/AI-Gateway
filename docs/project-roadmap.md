# AI-Gateway — Project Roadmap

**Baseline date:** 2026-12-19  
**Owning implementation branch:** `integration/consolidated`  
**Global governance branch:** `master`  
**Tracking issue:** [#94](https://github.com/marcosbrandi/AI-Gateway/issues/94)  
**Status:** Initial baseline based on repository governance and consolidated project status; estimates are provisional.

## Project autonomy and README synchronization

This project owns its scope, architecture, priorities, roadmap, acceptance criteria and releases independently. Other projects are integration partners, not governance authorities. Record cross-project dependencies as versioned contracts, risks and integration status; each owner validates its own deliverables with repository evidence. Contract changes require coordination, not unilateral changes to another project's priorities.

After each completed activity, update this roadmap and its tracking issue. Keep the master README's compact phase/percentage table and roadmap link synchronized with this document; do not duplicate task details there. Update the README through a PR, respecting branch protection. Percentages remain estimates, not production-readiness claims.

## Purpose and measurement rules

AI-Gateway is an OpenAI-compatible AI gateway. It discovers providers/models, evaluates offers, quotas and health, and makes deterministic routing/fallback decisions. It includes a Control Plane, provider/model research and deployment/operations workstreams.

- The product implementation is owned by `integration/consolidated`; global governance and ADRs remain on `master`.
- Do not assume implementation-branch work is part of `master`.
- Complete means merged into the owning branch with required checks green on the exact merged SHA.
- Credentialed external-provider validation and production deployment are separate gates from deterministic provider-independent implementation.
- Update this roadmap and the tracking issue after each completed activity. Keep exact SHA/CI evidence and deferred-scope boundaries.
- Percentages are provisional planning estimates, not test coverage or production-readiness scores.

## Executive baseline

| Workstream | Estimate | State |
|---|---:|---|
| Global governance and architecture | 100% | Established |
| Core gateway API and deterministic routing | 75% | Substantial implementation |
| Models.dev catalog lifecycle | 90% | Implemented with integrity and synchronization controls |
| Accounts, credentials, quotas and offers | 80% | Multi-user and operational-offers features implemented |
| Playground and Control Plane | 75% | Admin and user-facing UI implemented; polish remains |
| Provider execution and real inference | 45% | Provider-independent logic exists; credentialed validation deferred |
| Auth-Gateway identity/BFF cutover | 20% | Identity mapping groundwork exists; browser/session cutover not connected |
| Aspire/Docker and deployment operations | 55% | Docker-backed DEV smoke test evidence exists; integrated topology and production remain |
| Research automation | 15% | Models.dev authoritative; FreeLLM automation explicitly deferred |

**Provisional overall progress: 66%.** This is a weighted planning estimate; it does not mean real provider inference or production deployment is ready.

## Phases and activities

### Phase 0 — Governance and architecture
**Estimate: 100% — established**

- [x] .NET 11 architecture and repository branch strategy.
- [x] Global governance on `master`, implementation ownership on `integration/consolidated`.
- [x] CI/documentation contracts and exact-SHA validation discipline.
- [x] Product, security and provider-routing boundaries.

### Phase 1 — Core gateway and deterministic routing
**Estimate: 75% — substantial implementation**

- [x] OpenAI-compatible API foundation.
- [x] Provider/model abstraction and routing policy foundation.
- [x] Offer, quota and eligibility concepts.
- [ ] Complete end-to-end deterministic routing/fallback acceptance matrix.
- [ ] Complete provider health, timeout, retry and failure-mode validation.
- [ ] Close remaining API compatibility and operational edge cases.

### Phase 2 — Model/provider catalog
**Estimate: 90% — implemented**

- [x] Models.dev ingestion and authoritative catalog source.
- [x] Integrity-checked offline seed and source snapshots.
- [x] Synchronization queue with PostgreSQL lease/fencing.
- [x] Atomic publication and last-known-good preservation.
- [x] Admin status/history/enqueue API and UI.
- [ ] Finalize operational monitoring and recovery acceptance criteria.
- [ ] Keep FreeLLM as optional research only unless the owner explicitly resumes it.

### Phase 3 — Accounts, credentials, quotas and offers
**Estimate: 80% — implemented, integration validation pending**

- [x] Multi-user accounts and per-user provider credentials/enablement.
- [x] Per-user Gateway API keys with hashed storage.
- [x] User-scoped quota observations and eligibility.
- [x] Account Dashboard and authenticated read-only operational offers.
- [x] Registration approval and Pending/Approved/Rejected access lifecycle.
- [ ] Complete end-to-end account lifecycle and quota/offer consistency tests.
- [ ] Validate provider credential lifecycle with authorized real accounts (deferred external gate).

### Phase 4 — Playground and Control Plane
**Estimate: 75% — usable implementation, completion review pending**

- [x] Browser Playground with multi-turn history and token-by-token SSE.
- [x] Admin and account-facing pages.
- [x] Operational offers page that does not trigger discovery or expose credentials.
- [ ] Complete UI workflow audit, accessibility and error-state handling.
- [ ] Validate admin operations and account experience against acceptance criteria.
- [ ] Keep tool calls and multimodal behavior out of MVP unless separately approved.

### Phase 5 — Provider execution and real-world validation
**Estimate: 45% — deterministic groundwork, external validation deferred**

- [x] Provider-independent routing and eligibility foundation.
- [ ] Complete supported provider adapter matrix.
- [ ] Run authorized credentialed upstream calls and real inference.
- [ ] Validate rate limits, quota reporting, provider errors and fallback behavior against real services.
- [ ] Document provider-specific capability and limitations.
- [ ] Never change model eligibility, credentials or AUTO routing as a side effect of research automation.

### Phase 6 — Auth-Gateway integration
**Estimate: 20% — identity groundwork only**

- [x] Exact issuer + subject mapping and explicit account-linking groundwork.
- [ ] Integrate Auth-Gateway OIDC/BFF callback and browser session lifecycle.
- [ ] Remove/transition current Google/GitHub login only after parity and migration plan.
- [ ] Validate session, logout, account provisioning and authorization end-to-end.
- [ ] Synchronize consumer contracts with Auth-Gateway and its roadmap.

### Phase 7 — DEV topology, deployment and operations
**Estimate: 55% — DEV smoke evidence, production deferred**

- [x] Individual-mode Aspire AppHost with Docker-backed API, Admin and PostgreSQL resources.
- [x] Docker-backed Aspire AppHost smoke test in CI.
- [ ] Integrated AppHost/shared PostgreSQL topology across projects.
- [ ] Persistence across container replacement and containerized migration workflows.
- [ ] GHCR, HTTPS/DNS, deployment, rollback and environment configuration.
- [ ] Backup/restore, monitoring, alerting and production operations review.
- [ ] Credentialed and production validation only in the designated phase.

### Phase 8 — Research and optional automation
**Estimate: 15% — intentionally constrained**

- [x] Models.dev confirmed as authoritative catalog source.
- [x] FreeLLM reusable worker exists but remains dormant.
- [ ] No FreeLLM scheduled dispatcher unless owner explicitly resumes the scope.
- [ ] If resumed, keep research-only and prevent automatic changes to credentials, provider configuration, model eligibility or AUTO routing.

## Current queue

| Order | Activity | Priority | Status |
|---:|---|---|---|
| 1 | Audit current consolidated branch against the roadmap and exact-SHA CI | Critical | In progress |
| 2 | Close provider-independent routing/catalog/control-plane gaps | High | Planned |
| 3 | Complete DEV integrated topology and persistence/migration validation | High | Partially implemented |
| 4 | Plan Auth-Gateway BFF/session cutover with Auth-Gateway owner contract | High | Deferred until contract readiness |
| 5 | Credentialed real-provider inference validation | Later | Explicitly deferred |
| 6 | Production deployment and operations readiness | Later | Deferred |
| 7 | FreeLLM scheduler/automation | Parked | Owner-deferred; do not resume implicitly |

## Explicitly parked work

- PR #82 — default-branch FreeLLM discovery scheduler: open, non-Draft and explicitly deferred. Do not merge or dispatch unless the owner resumes this scope.
- PR #48 — optional GitHub Actions MCP controller: open Draft, stale/diverged and untouched. Do not synchronize, retarget, activate, merge or close without authorization.

## Change history

- **2026-12-19:** Initial roadmap created on the implementation-owning branch. Percentages are provisional and subject to exact-SHA reconciliation.
