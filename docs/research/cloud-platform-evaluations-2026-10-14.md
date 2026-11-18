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

## InstaBox (instabox.sh) — AI-agent cloud computers

**Site:** https://instabox.sh/  
**Pricing:** https://instabox.sh/pricing  
**Documentation:** https://instabox.sh/docs

### Capabilities verified on the official site (2026-10-14)

- Described as full Linux virtual machines for long-running AI agents, with their own kernel and root access.
- Official pricing page currently says: **“5 machines free for everyone,” each with 4 vCPUs and 8 GB memory**, while also saying future pricing will be introduced with a generous free tier. This is stronger evidence than the social post's invite-only wording, but account signup/access should still be checked directly.
- Docker and Docker Compose are explicitly advertised as supported inside each machine.
- Persistent storage; pause/resume; snapshots and starting new machines from snapshots.
- Public ports can receive HTTPS URLs; a secrets vault is advertised.
- CLI, API and TypeScript SDK are documented, including machine lifecycle, commands/files, snapshots, SSH and public ports.
- The supplied social post additionally claims 20 GB storage per machine and built-in computer use. The official pages reviewed confirm computer-use positioning and persistent storage, but the specific 20 GB quota was **not independently verified** in the pages fetched.
- If all five advertised machines are available simultaneously, the headline aggregate is 20 vCPU and 40 GB RAM. This is an advertised maximum, not a measured or guaranteed allocation.

### Fit for AI-Gateway

Potentially useful for disposable or isolated AI-agent/browser-automation experiments, CI jobs, integration tests, or a temporary Linux environment. Root access and Docker Compose make it more relevant to our architecture than a narrowly managed app platform, but do not establish suitability as the main production host.

### Reasons not to replace current infrastructure

1. The official pricing language says the free offer is current “for now” and future pricing is planned; this is not a durable production cost commitment.
2. Account-level limits, machine availability, storage quota, egress/network restrictions, uptime/SLA, region, backup guarantees and recovery behavior need validation.
3. Although Docker Compose is advertised, our complete AI-Gateway deployment and operational contract—private GHCR images pinned by immutable SHA, GitHub Actions deployment, health checks, PostgreSQL persistence/backups, and reliable rollback—has not been validated end-to-end.
4. The service is purpose-built for agent computers, so it may be excellent for auxiliary workloads without necessarily being the right replacement for a continuously available, root-controlled production VPS.
5. Changing the chosen production platform without demonstrated reliability, operational or cost benefits would add migration work and provider dependency.

**Decision:** Record InstaBox as a **candidate for experiments/auxiliary AI-agent workloads**, not as a replacement for Contabo Production or Oracle Cloud Free Tier Homologation. Keep it disabled/outside any automatic production selection until actual account access, limits, security/isolation, cost after beta, and required workflows are validated. No API key or credential was supplied or stored.

### Reconsideration triggers

Re-evaluate InstaBox for an auxiliary workload only after confirming the account's actual limits and testing machine creation/deletion, persistence across pause/resume, snapshots/restore, computer-use isolation, outbound access, and the intended agent/browser automation. Reconsider production only if durable pricing, region/SLA, backup/restore, security and the complete deployment/rollback workflow are demonstrated.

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
- InstaBox home: https://instabox.sh/
- InstaBox pricing: https://instabox.sh/pricing
- InstaBox docs: https://instabox.sh/docs
- Existing VPS decision record (default branch): https://github.com/marcosbrandi/AI-Gateway/blob/main/docs/decisions/vps-hosting-comparison-2026-10-01.md

**Review date:** 2026-10-14  
**Repository branch for this note:** `deployment/free-hosting`


## Oracle Cloud Always Free — current capacity and limits review (2026-11-18)

**Official sources:**
- https://www.oracle.com/cloud/free/
- https://docs.oracle.com/en-us/iaas/Content/FreeTier/freetier_topic-Always_Free_Resources.htm
- https://docs.oracle.com/en-us/iaas/Content/FreeTier/freetier.htm

### Verified Always Free allowances

- **Ampere A1 (Arm):** 1,500 OCPU-hours and 9,000 GB-hours per month, equivalent to **2 OCPUs and 12 GB RAM total** for an Always Free tenancy.
- **AMD E2.1.Micro:** up to two instances, each with **1/8 OCPU and 1 GB RAM**.
- **Block Volume:** **200 GB total**, shared by boot volumes and attached block volumes; the minimum boot volume is 47 GB per compute instance in the current documentation.
- **Outbound data transfer:** **10 TB/month** Always Free.
- Always Free compute instances must be created in the tenancy's **home region**.
- A Free Tier signup also advertises US$300 in trial credits for 30 days; these are separate from Always Free entitlements and must not be treated as recurring free capacity.

### Important qualifications

1. The resource limits are tenancy-wide and storage is shared. Do not assume all advertised compute shapes can be combined in every arrangement; verify actual limits, quotas, boot-volume requirements and available capacity in the OCI Console before provisioning.
2. Oracle documents that idle Always Free compute instances may be reclaimed. The documented test uses a seven-day period: CPU utilization at the 95th percentile below 20%, network utilization below 20%, and, for A1, memory utilization below 20%.
3. Ampere capacity can be unavailable in the home region. An out-of-host-capacity error is a capacity constraint, not a configuration issue.
4. The 10 TB allowance is outbound transfer, not a guaranteed network throughput or a promise of 10 TB of usable application bandwidth.
5. Account verification and card requirements should be checked in the live signup flow; do not treat the social post as the definitive policy.

### Fit and decision

Oracle remains the selected **Homologation** candidate. The A1 allocation (2 OCPU / 12 GB) is materially more useful for a containerized .NET/PostgreSQL test stack than the AMD micro instances. The AMD instances are best treated as tiny auxiliary/test nodes, not as equivalent alternatives to the A1 VM.

**Decision unchanged:** keep Oracle Cloud Always Free for Homologation, subject to successful provisioning in the home region and explicit budget/quota controls. Do not rely on it as the only copy of important data or as a production availability guarantee. Keep backups external and validate restore.

## Google Cloud Free Tier — Compute Engine e2-micro (2026-11-18)

**Official source:** https://docs.cloud.google.com/free/docs/free-cloud-features

### Verified allowance

- One non-preemptible `e2-micro` VM per month in one of three US regions: Oregon (`us-west1`), Iowa (`us-central1`) or South Carolina (`us-east1`).
- 30 GB-months of standard persistent disk.
- 1 GB/month of outbound data transfer from North America to eligible destinations (China and Australia excluded).
- The free instance allowance is time-based and shared across eligible regions; it is not one free VM in each region.
- Billing-account setup is required for Google Cloud Free Tier usage; confirm the current card/verification requirements during signup.

### Fit and decision

The e2-micro is a very small shared-core instance with 1 GB RAM. Its 1 GB/month outbound transfer allowance is especially restrictive for a public-facing gateway or regular integration testing. The US-only region restriction may also increase latency for users and systems in Brazil.

**Decision:** keep Google Cloud as a secondary learning/utility candidate only. Do not select it for AI-Gateway Homologation or Production while Oracle A1 remains provisionable and meets the test workload more closely.

## Comparison — free compute candidates

| Criterion | Oracle Always Free | Google Cloud Free Tier |
|---|---|---|
| Main VM | A1: 2 OCPU / 12 GB RAM total | e2-micro: shared-core / 1 GB RAM |
| Additional micro VMs | Up to 2 AMD E2.1.Micro, 1 GB each | No equivalent additional always-free VM allocation |
| Disk | 200 GB combined boot + block | 30 GB-month standard persistent disk |
| Outbound transfer | 10 TB/month | 1 GB/month |
| Region | Tenancy home region | Three eligible US regions |
| Main caveat | Capacity and idle-instance reclamation | Very low RAM and egress allowance |

**Overall decision:** Oracle remains the substantially stronger free-tier candidate for AI-Gateway Homologation. Google Cloud does not justify changing the current environment decision. Both offers remain subject to account-level eligibility, quotas, billing setup and live availability.

**Review date:** 2026-11-18
