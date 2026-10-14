# Cloud Platform Evaluations — 2026-10-14

> Research note for AI-Gateway infrastructure decisions.
>
> **Status:** Shard Cloud and InstaCloud evaluated and not selected. Existing environment decisions remain unchanged.
> **Scope:** Record the relevant capabilities, caveats, and reasons for retaining the current deployment architecture. Prices and feature limits are research snapshots, not permanent guarantees; revalidate before any future purchase.

## Current environment decisions — unchanged

- **Development:** local development using .NET Aspire + Docker.
- **Homologation:** Oracle Cloud Free Tier.
- **Production:** Contabo Cloud VPS 4.
- **Deployment model:** Docker Compose on the VPS, versioned container images published to GHCR, and GitHub Actions for CI/CD. Keep configuration and secrets separated by environment; promote the same immutable image version where supported.
- **Existing Contabo reference:** 4 vCPU, 8 GB RAM, 100 GB SSD, monthly billing; checkout price recorded as **R$34.37/month on 2026-10-01**. This is a historical observed checkout price, not a guarantee of today's price.

## Shard Cloud

**Site:** https://shardcloud.app/

### Capabilities identified

- Managed application hosting and virtual machines.
- VM offering advertises Linux VMs with root access over SSH.
- Docker/custom container image support is documented.
- GitHub integration and CLI/CI workflows are documented.
- Managed PostgreSQL and other managed databases are offered.
- Monitoring and backup-related features are advertised.
- Published managed application tiers reviewed during research: Basic R$7.70/month, Core R$21/month, Pro R$59.50/month, Enterprise R$182/month. These tiers are not directly equivalent to a traditional VPS and may have different resource and feature limits.
- VM pricing page reviewed during research listed examples including 4 vCPU / 4 GB RAM / 68 GB NVMe at R$33.90/month; 4 vCPU / 6 GB / 102 GB at R$47.90; 5 vCPU / 8 GB / 136 GB at R$61.90; and 6 vCPU / 12 GB / 204 GB at R$72.40. A separate R$12.90/month IPv4 charge was documented, but the applicability/inclusion needs written confirmation.

### Reasons not selected

1. No confirmed cost advantage over Contabo for an equivalent production VM. The entry VM advertised at R$33.90 has only 4 GB RAM and 68 GB storage, below the selected Contabo's 8 GB RAM and 100 GB SSD, and IPv4 pricing is ambiguous.
2. The exact full-stack Docker Compose deployment path has not been demonstrated for managed application hosting. A VM with root access may allow the desired deployment model, but it does not by itself establish a better price/performance ratio.
3. GitHub integration is useful, but the complete required flow—private GHCR images pinned by immutable SHA, automated deployment, health validation, and rollback—has not been validated end-to-end.
4. Production-critical details remain unverified: applicable IPv4 cost, data-center location and latency, contractual SLA, backup/restore guarantees, and rollback/recovery behavior.
5. Migrating would introduce work and possible platform dependency without a proven benefit over the already selected VPS.

**Decision:** Do not replace Contabo. Keep Shard Cloud as a future candidate if it offers a materially better verified total cost, reliability, or operational advantage.

## InstaCloud

**Site:** https://www.instacloud.com/pricing

### Capabilities and pricing model identified

- Serverless/application platform oriented toward applications and AI-agent workloads, rather than a conventional VPS.
- Containerized services, managed deployment features, service networking, environment configuration/secrets, CLI/API automation, and managed PostgreSQL are documented.
- Free plan advertised at US$0/month with US$10 monthly credits. The plan can pause projects after credits are exhausted.
- Pro plan advertised at US$20/month with US$20 monthly credits; additional consumption is billed and services can continue running.
- Team plan advertised at US$499/month, with resource usage charged separately.
- Published per-resource rates reviewed: CPU US$0.00000772 per vCPU-second; memory US$0.00000386 per GB-second; persistent volume US$0.000000057833 per GB-second; outbound traffic US$0.05/GB.
- Plan limits, per-service caps, credit rules, and included features should be rechecked against the live pricing page before any use.

### Cost illustration from the evaluation

For a hypothetical service continuously active for 730 hours/month with 2 vCPU, 4 GB RAM, a 10 GB persistent volume, and 100 GB outbound traffic, the published rates yield an estimate of about US$87.68/month before taxes, currency/processor charges, or other services. This estimate assumes CPU and memory capacity are billed throughout the active period; it is an illustration, not a checkout quote. Actual costs depend on the platform's billing semantics and workload behavior.

### Reasons not selected

1. The usage-based model can be economical for intermittent workloads, but may be much more expensive than a fixed VPS for services that must stay active continuously.
2. The Free plan's credit exhaustion behavior (pausing projects) is unsuitable for an always-available production gateway.
3. Scale-to-zero or suspension can introduce cold-start latency, which is undesirable for a public API gateway requiring predictable response times.
4. The platform's service model is not the same as running our entire Docker Compose stack on a root-controlled VPS; full Compose compatibility and all required deployment semantics were not established.
5. GHCR private-image deployment, immutable SHA promotion, complete health verification, and application-plus-database rollback have not been validated for our use case.
6. Switching the main stack would add migration and platform-specific operational work without demonstrated benefits for our current low-cost, continuously running workload.

**Decision:** Do not move Production to InstaCloud. Consider it only for isolated experiments, temporary environments, or intermittent auxiliary services if actual metered cost is favorable.

## Why current choices remain appropriate

The current architecture prioritizes:

- Predictable monthly production cost.
- Root-level control and native Docker Compose support.
- Portability through standard container images and PostgreSQL.
- CI/CD controlled by our GitHub Actions workflows.
- Clear separation between local Development, Homologation, and Production.
- Avoiding provider-specific redesign before a measurable advantage is proven.

Contabo remains the selected Production VPS because the recorded checkout provided 4 vCPU, 8 GB RAM, and 100 GB SSD at R$34.37/month, meeting the current preferred target with a fixed monthly price. Oracle Cloud Free Tier remains the Homologation candidate, with availability and free-tier capacity to be verified at provisioning time. Local .NET Aspire + Docker remains Development.

## Reconsideration triggers

Re-evaluate Shard Cloud or InstaCloud only if at least one of these conditions applies:

- A current, itemized quote proves a meaningful total-cost advantage for equivalent always-on capacity.
- A managed service materially reduces maintenance while meeting reliability, backup, and recovery requirements.
- Full CI/CD with private GHCR images, immutable versions, health checks, and rollback is demonstrated.
- Workload patterns become intermittent enough to benefit from usage-based billing.
- Production requirements change (capacity, location, SLA, or managed database needs).

## Source links

- Shard Cloud: https://shardcloud.app/en
- Shard Cloud pricing: https://shardcloud.app/pt-br/pricing
- Shard Cloud virtual machines: https://shardcloud.app/en/resources/virtual-machines
- Shard Cloud tools / CI/CD: https://shardcloud.app/en/resources/tools
- Shard Cloud terms: https://shardcloud.app/en/terms
- InstaCloud pricing: https://www.instacloud.com/pricing
- Existing VPS decision record (default branch): https://github.com/marcosbrandi/AI-Gateway/blob/main/docs/decisions/vps-hosting-comparison-2026-10-01.md

**Review date:** 2026-10-14
**Repository branch for this note:** `deployment/free-hosting`
