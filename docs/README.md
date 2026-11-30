# Documentation

Reference documentation for the AI Gateway architecture and behavior.

## Architecture and behavior

| Document | Contents |
|---|---|
| [architecture.md](architecture.md) | Logical layers, project responsibilities, architectural rules and the runtime startup sequence |
| [routing.md](routing.md) | Routing and the `auto` model, eligibility and fallback |
| [provider-model.md](provider-model.md) | Provider and model discovery, metadata parsing and model identity |
| [model-availability.md](model-availability.md) | The Provider × Model availability catalog |
| [quota-policy.md](quota-policy.md) | Quota observation and policy |
| [security.md](security.md) | User-owned Gateway/provider credentials, browser authentication, user-scoped eligibility and encryption |

## Deployment and status

| Document | Contents |
|---|---|
| [deployment/execution-checklist.md](deployment/execution-checklist.md) | Operational source of truth for the consolidation and remaining validation work |
| [deployment/aspire-contabo-plan.md](deployment/aspire-contabo-plan.md) | Development and deployment plan for Aspire and Contabo |
| [project-status.md](project-status.md) | Current project status |

## Plans and research

- [plans/](plans/) — catalog ingestion and multi-user provider-access plans, work-package status and validation checkpoints
- [research/](research/) — provider, metadata and infrastructure research notes
- [research/cloud-platform-evaluations-2026-10-14.md](research/cloud-platform-evaluations-2026-10-14.md) — hosting platform evaluations and current environment decisions (historical pricing; revalidate before provisioning)

For a local walkthrough of running the stack and signing in, see the root
[README](../README.md).
