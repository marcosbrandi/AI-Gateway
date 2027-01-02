# VPS Hosting Comparison — 2026-10-01

> **Preserved from PR #27 on 2026-12-13** (owner-authorized preservation;
> PR #27 closed unmerged, branch `research/vps-market-review-2026-12-02`
> preserved at `2aa58cea`). This document is **research**, updated
> 2026-12-02: the Oracle Cloud Always Free preference for
> development/homologation and the Contabo provisional production
> preference are recorded research positions, **not a final production
> purchase decision** — the document itself requires a fresh quote and
> live checkout/terms/performance validation before any purchase.
> Hosting/HML/PRD remains a deferred final-phase decision. October 2026
> pricing below is historical evidence, not current pricing.

> Decision record for future infrastructure choices for AI-Gateway and other personal projects.
>
> **Scope:** VPS suitable for Docker/Compose workloads, AI-Gateway API, PostgreSQL, Blazor/Admin UI, reverse proxy, monitoring, CI/CD, and multiple future applications.
>
> **Pricing rule:** compare the real month-to-month price whenever available. Long-term discounted monthly equivalents are shown separately and are never treated as standalone monthly pricing.
>
> **Currency:** all comparison prices are presented in **BRL/month**. USD/EUR provider prices are converted for comparison using the PTAX rates recorded for 2026-10-01. The provider's native currency remains the contractual price and may differ from the card/processor exchange rate.
>
>
> **Decision status (updated 2026-12-02):** Oracle Cloud Always Free is the preferred zero-cost environment for development/homologation, subject to its limits. Contabo remains the provisional production preference from the previous review, but its October price is historical and must be re-quoted. The broader market review below adds credible alternatives; no final production purchase decision should be made until live checkout, contract terms and performance are validated.

## Executive decision

### 🏆 Selected VPS — Contabo Cloud VPS 4

**R$34,37/month**

- 4 vCPU
- 8 GB RAM
- 100 GB SSD
- 200 Mbps
- Unlimited inbound traffic*
- KVM
- Monthly billing available
- No setup fee

The checkout reviewed on 2026-10-01 explicitly offers the **1 Month** option at R$34,37/month.

The same checkout offers discounted long-term terms:

| Term | Monthly equivalent | Payment |
|---|---:|---:|
| **1 month** | **R$34,37** | Monthly |
| 12 months | R$29,23 | R$350,76/year equivalent |
| 24 months | R$27,50 | **R$659,98 prepaid** |

For our requirements, the monthly option is the reference price. The 12- and 24-month values are optional discounts, not month-to-month prices.

### Primary alternative — ServerCheap NVMe-KVM-10GB

**R$35,41/month**

- 4 vCPU
- 10 GB RAM
- 80 GB NVMe
- 4 TB transfer
- Dallas
- KVM
- 1 IPv4 + IPv6
- Monthly billing
- DDoS protection

ServerCheap provides 2 GB more RAM and NVMe storage, while Contabo provides 20 GB more storage and a lower monthly price.

### Other relevant alternatives

**Database Mart Basic Linux — R$50,72/month**

- 4 CPU cores
- 8 GB RAM
- 140 GB SSD
- 200 Mbps unmetered
- Dedicated IPv4
- USA

Its main advantage is storage capacity.

**Locacloud Expert — R$49,90/month**

- 8 vCPU
- 8 GB RAM
- 40 GB SSD
- 4 TB transfer
- 1 dedicated IPv4
- Brazil
- Monthly billing confirmed

Its main advantage is CPU capacity and Brazilian infrastructure; its main limitation is the 40 GB disk.

**Integrator ICP Core — R$44,90/month**

- 4 vCPU AMD EPYC
- 6 GB RAM
- 100 GB NVMe
- 1 Gbps
- Root
- ICP management ecosystem
- Monthly billing confirmed

Its main advantage is operational tooling rather than raw price/resource ratio.

---

## Historical shortlist comparison — reviewed 2026-10-02

> This table records the earlier comparison only. It is not the current global ranking; see the 2026-12-02 market review at the end of this document.

| Historical rank | Provider | Plan | CPU | RAM | Storage | Network / transfer | **Historical monthly quote** | Billing | Main strength | Main limitation |
|---:|---|---|---:|---:|---:|---|---:|---|---|---|
| **1** | **Contabo** | **Cloud VPS 4** | **4 vCPU** | **8 GB** | **100 GB SSD** | 200 Mbps / unlimited inbound* | **R$34,37** | **Monthly** | **Best current fit for our target** | SSD rather than NVMe |
| **2** | **ServerCheap** | NVMe-KVM-10GB | 4 vCPU | **10 GB** | 80 GB NVMe | 4 TB | **R$35,41** | **Monthly** | NVMe + 10 GB RAM | 20 GB less storage |
| 3 | **Integrator** | ICP Core | 4 vCPU | 6 GB | 100 GB NVMe | 1 Gbps | **R$44,90** | **Monthly** | Management/CI-CD ecosystem | 6 GB RAM |
| 4 | **Locacloud** | Expert | 8 vCPU | 8 GB | 40 GB SSD | 4 TB | **R$49,90** | **Monthly** | 8 vCPU + Brazil | Only 40 GB storage |
| 5 | **Database Mart** | Basic Linux | 4 cores | 8 GB | **140 GB SSD** | 200 Mbps unmetered | **R$50,72** | **Monthly** | Storage capacity | Higher price |

> **Ranking meaning:** the ordering above applies only to the VPS shortlist. 
---

### Traffic qualification

For Contabo Core VPS, the provider currently advertises **unlimited traffic***, but the detailed product documentation qualifies this by location and fair-use terms. For EU locations, Contabo documents unlimited inbound traffic and an outbound allowance of up to 32 TB/month before additional conditions may apply. The exact traffic terms should therefore be confirmed for the selected datacenter before purchase.


## Decision matrix

| Requirement | Contabo | ServerCheap | Database Mart | Locacloud Expert | Integrator |
|---|---:|---:|---:|---:|---:|
| 4+ CPU | ✅ | ✅ | ✅ | ✅ | ✅ |
| 8+ GB RAM as a user-controlled VPS resource | ✅ | ✅ | ✅ | ✅ | ❌ |
| 80+ GB storage | ✅ | ✅ | ✅ | ❌ | ✅ |
| Monthly billing | **✅** | **✅** | **✅** | **✅** | **✅** |
| Low monthly cost | **Excellent** | **Excellent** | Good | Good | Good |
| Measured location advantage | Not measured | Not measured | Not measured | Not measured | Not measured |
| Root access | ✅ | ✅ | ✅ | ✅ | ✅ |
| Docker / Compose | ✅ | ✅ | ✅ | ✅ | ✅ |
| PostgreSQL | ✅ | ✅ | ✅ | ✅ | **Excellent tooling** |
| Redis | ✅ | ✅ | ✅ | ✅ | ✅ |
| SSH | ✅ | ✅ | ✅ | ✅ | ✅ |
| Node.js | ✅ | ✅ | ✅ | ✅ | ✅ |
| Nginx control | ✅ | ✅ | ✅ | ✅ | ✅ |
| Multiple containers | **✅** | **✅** | **✅** | ✅ | **✅** |
| GitHub Actions → Docker deployment | **✅** | **✅** | **✅** | ✅ | **✅** |
| Managed nightly backup | ❌ | ❌ | Provider-dependent | Provider-dependent | Provider-dependent |
| **Current role** | **Selected VPS** | Primary alternative | Alternative | Alternative | Alternative |

---

## Why Contabo is currently selected

Our target is not simply the cheapest VPS. The server should comfortably support:

1. Reverse proxy / TLS
2. AI-Gateway API
3. Blazor Admin
4. PostgreSQL
5. Optional Redis
6. Health/monitoring components
7. Docker image cache
8. GitHub Actions deployment
9. Multiple future personal applications

The preferred target is:

- 4+ vCPU
- 8+ GB RAM
- 80+ GB SSD/NVMe
- Root access
- Docker/KVM
- Monthly billing
- Backup strategy
- Upgrade path

Contabo Cloud VPS 4 meets the preferred CPU, RAM and storage targets at the lowest confirmed monthly price among the leading VPS candidates reviewed.

The difference versus ServerCheap is only **R$1,04/month**, so ServerCheap remains a credible alternative if NVMe and an additional 2 GB RAM become more important than the additional 20 GB of Contabo storage.

---

## Provider details

### Contabo

**Site:** https://contabo.com/en/vps/

Contabo's current public documentation confirms the Cloud VPS 4 specification as 4 vCPU, 8 GB RAM, 100 GB SSD, 200 Mbit/s and one snapshot. The provider also documents Core VPS as a cost-oriented tier for lighter workloads.

Current Cloud VPS 4 checkout reviewed on 2026-10-01:

- 4 vCPU
- 8 GB RAM
- 100 GB SSD
- 200 Mbps
- Unlimited inbound traffic*
- KVM
- No setup fee
- **R$34,37/month — 1 month**
- R$29,23/month equivalent — 12 months
- R$27,50/month equivalent — 24 months

**Pros**
- Best current monthly cost/resource balance for our target.
- 8 GB RAM.
- 100 GB storage.
- Monthly billing explicitly available.
- Long-term discounts available if we later want them.
- Suitable for Docker/Compose and multiple applications.

**Cons**
- SSD rather than NVMe.
- Shared VPS environment.
- 24-month option requires substantial upfront payment.
- Location is not Brazil.

**Pricing note:** the previous version of this document incorrectly used R$27,50 as the relevant monthly price. The checkout confirms that **R$34,37 is the actual 1-month price**. R$27,50 is only the 24-month prepaid equivalent.

### ServerCheap

**Site:** https://servercheap.com/

NVMe-KVM-10GB:

- 4 vCPU
- 10 GB RAM
- 80 GB NVMe
- 4 TB transfer
- Dallas
- KVM
- 1 IPv4 + IPv6
- 10 Gbps port
- DDoS protection
- 99.9% uptime
- **R$35,41/month**
- Monthly billing

**Pros**
- Excellent monthly price/resource ratio.
- NVMe.
- 10 GB RAM.
- Monthly billing.
- Strong alternative to Contabo.

**Cons**
- 80 GB storage.
- Dallas location.
- Shared VPS resources.

### Database Mart

**Site:** https://www.databasemart.com/

Basic Linux VPS:

- 4 CPU cores
- 8 GB RAM
- 140 GB SSD
- 200 Mbps unmetered
- 1 dedicated IPv4
- USA
- Backup every 4 weeks
- **R$50,72/month**

**Pros**
- Largest storage among the leading low-cost candidates.
- 8 GB RAM.
- Dedicated IPv4.
- KVM.
- 99.9% network/platform SLA.
- 24-hour free trial.

**Cons**
- Higher monthly cost than Contabo/ServerCheap.
- Backup frequency is not sufficient as the only database backup strategy.
- US location.

A previous promotional offer was approximately R$30,47/month. That is historical/promotional information and is not used as the current baseline.

### Locacloud

**Site:** https://locacloud.com.br/virtual-machines/

#### Medium

- 4 vCPU
- 4 GB RAM
- 40 GB SSD
- 1 TB transfer
- Windows/Linux
- Brazil
- R$19,99/month advertised

The exact checkout billing period for Medium should be confirmed before purchase.

#### Expert

- 8 vCPU
- 8 GB RAM
- 40 GB SSD
- 4 TB transfer
- 1 dedicated IPv4
- Windows/Linux
- Brazil
- **R$49,90/month**

The checkout confirms:

- Monthly: R$49,90
- Quarterly: R$149,70
- Semiannual: R$299,40
- Annual: R$598,80

**Pros**
- Brazilian infrastructure.
- Expert provides 8 vCPU and 8 GB RAM.
- Monthly billing confirmed for Expert.

**Cons**
- Only 40 GB storage on both relevant plans.
- Medium does not meet our preferred RAM/storage target.
- Expert is more expensive than Contabo while offering less storage.

### Integrator

**Site:** https://www.integrator.com.br/plano-vps-icp

ICP Core:

- 4 vCPU AMD EPYC
- 6 GB RAM
- 100 GB NVMe
- 1 Gbps
- Root
- **R$44,90/month**
- R$40,41/month semestral
- R$33,68/month annual
- R$29,90/month equivalent for 24 months

**Pros**
- ICP management ecosystem.
- Docker and multiple applications.
- GitHub/CI/CD integration.
- PostgreSQL/database tooling.
- SSL/domain tooling.
- Root.
- 1 Gbps network.

**Cons**
- Only 6 GB RAM.
- More expensive monthly than Contabo/ServerCheap.
- Infrastructure outside Brazil.

### Hetzner Cloud — Cost-Optimized VPS

**Site:** https://www.hetzner.com/cloud/cost-optimized/

This is a **true cloud/VPS offering** and is therefore directly relevant to the AI-Gateway infrastructure comparison.

The Cost-Optimized family uses shared resources and is intended for low-to-medium CPU usage and medium traffic. Hetzner positions it for test/development environments, smaller projects, and workloads that can tolerate variable CPU performance.

### CX33 reference configuration

The CX33 is the most relevant reference configuration for our target, but it is currently unavailable:

- 4 vCPU
- 8 GB RAM
- 80 GB NVMe
- KVM virtualization
- Root/server-level control
- Docker/Compose compatible
- Hetzner Cloud API
- Cloud firewall/private networking capabilities
- European cloud locations

Hetzner confirms that Cloud servers use KVM and local NVMe SSD storage.

**Availability:** the Cost-Optimized category is currently marked as **not available** on the public Hetzner Cloud page. Hetzner explains that limited offerings depend on the availability of the underlying hardware and may take weeks to return.

**Pricing:** do not use an old CX33 price as the current baseline. Hetzner changed Cloud pricing in June 2026, and Cost-Optimized prices were also affected. The exact current price should be read from the checkout/API when the product is available.

### Comparison with our selected Contabo VPS

| | Contabo Cloud VPS 4 | Hetzner CX33 |
|---|---:|---:|
| CPU | 4 vCPU | 4 vCPU |
| RAM | 8 GB | 8 GB |
| Storage | 100 GB SSD | **80 GB NVMe** |
| Root | ✅ | ✅ |
| Docker/Compose | ✅ | ✅ |
| KVM/cloud VM | ✅ | ✅ |
| API automation | Available | **Hetzner Cloud API** |
| Current availability | ✅ | **❌ Cost-Optimized currently unavailable** |
| Current reference price | **R$34,37/month** | **Not safely comparable while unavailable** |

The CX33 is technically a very close match to our preferred infrastructure target. Its principal differences are the smaller 80 GB NVMe disk and the shared-resource Cost-Optimized CPU model. Hetzner states that dedicated-resource Cloud servers are intended for sustained high CPU workloads, while shared tiers target variable/lower CPU utilization.

### Operational advantages

Hetzner Cloud has several characteristics that are particularly useful for our planned GitHub Actions deployment model:

- REST API for infrastructure automation;
- project-scoped API tokens;
- Cloud firewall;
- private networks;
- server rescaling;
- infrastructure automation integrations;
- 99.9% monthly availability SLA for Cloud Servers.

### Decision impact

**Hetzner Cloud should now be considered a first-class VPS alternative in this document.**

However, it **does not replace the current Contabo decision yet**, because:

1. the Cost-Optimized tier is currently unavailable;
2. there is currently no purchasable CX33 instance against which to compare a live checkout price;
3. our Contabo monthly price of R$34,37 is confirmed from the reviewed checkout;
4. the CX33 has 20 GB less storage.

If a CX33 becomes available again at a competitive price, it should be re-evaluated before the production VPS is purchased.

---

### Minimum target

- 4 vCPU
- 4 GB RAM
- 40 GB storage

### Preferred target

- 4+ vCPU
- **8+ GB RAM**
- **80–140 GB SSD/NVMe**
- Root access
- Docker/KVM
- Monthly billing
- Backup strategy

### Ideal multi-project target

- 4–8 vCPU
- 8–16 GB RAM
- 100+ GB SSD/NVMe
- Good network
- Snapshots/backups
- Easy upgrade path

---

## Operational considerations before purchase

The VPS decision is only one part of the infrastructure.

Before production deployment we should verify:

1. Exact VPS location and latency from Brazil.
2. Docker and Docker Compose support.
3. Root access.
4. PostgreSQL persistence and disk performance.
5. Backup mechanism.
6. Snapshot availability and cost.
7. Reverse proxy and TLS setup.
8. GitHub Actions deployment.
9. Monitoring and alerting.
10. Upgrade path for CPU/RAM/storage.
11. Provider cancellation and refund terms.
12. Actual network performance after provisioning.

### Backup strategy

Provider backups should **not** be considered the only PostgreSQL backup.

The production architecture should eventually have:

- PostgreSQL backups;
- off-server backup storage;
- retention policy;
- periodic restore test.

---

## Review status

**Original review:** 2026-10-02  
**Latest market and architecture review:** 2026-12-02

This document was reviewed against the current provider information available on 2026-10-02. The following rules apply:

- Provider specifications and availability should be revalidated at purchase time.
- Historical checkout prices are retained as historical decision evidence and are not presented as permanently current prices.
- Hetzner CX33 is currently unavailable; its specifications remain useful only as a reference configuration.
- The Contabo R$34,37/month figure remains the project's **confirmed 1-month checkout price from 2026-10-01**, not a claim about every current Contabo checkout or every location.
- The document compares infrastructure models relevant to AI-Gateway; it does not attempt to rank providers universally.

## Sources

Primary provider sources used for this review:

- Contabo current pricing: https://contabo.com/en-us/pricing/
- Contabo VPS portfolio documentation: https://docs.contabo.com/docs/servers-hosting/vps/
- Contabo Cloud VPS overview: https://contabo.com/en-us/vps/
- Hetzner Cost-Optimized Cloud: https://www.hetzner.com/cloud/cost-optimized/
- Hetzner Cloud server overview: https://docs.hetzner.com/cloud/servers/overview/
- Hetzner Cloud pricing adjustment (June 2026): https://docs.hetzner.com/general/infrastructure-and-availability/price-adjustment/
- Hetzner Cloud SLA: https://docs.hetzner.com/general/company-and-policy/slas-cloud/

Third-party provider specifications and prices previously recorded in this document should be revalidated against their current checkout before purchase.

## Final decision

### Current production preference (provisional)

**Contabo Cloud VPS 4** remains the provisional production preference from the 2026-10-01 checkout comparison. The recorded R$34,37/month is historical evidence, not a verified 2026-12-02 offer. Reconfirm the current one-month checkout, renewal price, traffic terms and snapshot/backup costs before purchase. The new candidates in the 2026-12-02 review must be evaluated against it.

### Previous primary alternative

**ServerCheap NVMe-KVM-10GB — R$35,41/month (historical quote)**

This remains a relevant alternative if the plan is still available at a comparable price. Revalidate the live checkout before comparing it with the new candidates.

### Reconsideration triggers

Re-evaluate the VPS decision if:

- Contabo's monthly price changes materially;
- ServerCheap becomes significantly cheaper;
- NVMe becomes important for PostgreSQL workload performance;
- we need more than 8 GB RAM;
- measured latency, throughput or service requirements show a material advantage for a particular location;
- we need managed database services;
- we need stronger backup/SLA guarantees;
- the VPS must host substantially more personal applications.

**Decision date:** 2026-10-02  
**Repository:** marcosbrandi/AI-Gateway  
**Document:** `docs/decisions/vps-hosting-comparison-2026-10-01.md`


---

# Market and architecture review — 2026-12-02

> This review supersedes older statements in this document whenever they conflict with the current market status below. Historical prices and earlier decisions are retained as evidence, not as current quotations.

## Updated decision framework

The comparison is global. **Brazilian versus international location is not a preference or scoring criterion by itself.** Location matters only when it has a measurable effect on latency, network quality, availability, performance, price, taxes, legal/operational requirements or another concrete project constraint.

Use this priority order:

1. Total cost over the intended ownership period: regular monthly price, renewal price, prepaid commitment, taxes, currency conversion, payment fees, setup and optional services.
2. Effective resources: CPU generation/model and contention, RAM, storage type/capacity and measured I/O.
3. Infrastructure quality: stability, network performance, bandwidth/transfer policy, availability and SLA.
4. Flexibility: hourly/monthly billing, contract term, cancellation, upgrade/downgrade and migration.
5. Backup and recovery: included frequency, retention, restore process, off-server copies and price.
6. Location only as a measurable performance or commercial variable.

Do not rank providers solely by vCPU counts. A vCPU/core is not a comparable performance unit across providers without CPU model, allocation policy and workload benchmarks. Likewise, distinguish advertised NVMe from verified sustained disk performance.

## Current architecture decision: development versus production

### Development and homologation — Oracle Cloud Always Free

**Preferred zero-cost environment**, provided the project stays within the documented free limits and its ARM64 dependencies are compatible.

Official Always Free A1 limits:

- Ampere A1 ARM compute: first 1,500 OCPU-hours and 9,000 GB-hours/month free, equivalent to **2 OCPUs and 12 GB RAM** for an Always Free tenancy.
- **200 GB total Block Volume storage**, shared by boot and block volumes.
- The resources must be created in the tenancy's home region.
- A1 capacity is not guaranteed at provisioning time; an "Out of host capacity" error may require retrying another availability domain or waiting.
- Always Free instances can be reclaimed if, over a 7-day period, CPU p95 is below 20%, network utilization is below 20%, and (for A1) memory utilization is below 20%.
- Always Free does not include an SLA or Oracle Support for customers using only free resources.
- Oracle's Free Tier also includes a US$300 / 30-day trial credit, separate from the ongoing Always Free allocation.

**Important distinctions and safeguards**

- The 2 OCPU / 12 GB figure is the documented Always Free tenancy allowance; do not treat the larger Ampere allowance advertised for paid tenancies as a universal Always Free entitlement.
- Upgrading to Pay As You Go does not automatically make Always Free resources billable, but resources above free limits can incur charges.
- Oracle documents a temporary card authorization of US$1 at sign-up and US$100 when upgrading; the authorization is reversed by Oracle, while the bank controls when the available limit is restored.
- A budget/usage alert is a warning, not a hard spending cap. Use compartment quotas and avoid creating paid resources unintentionally.
- Validate the complete Docker image stack on ARM64, including PostgreSQL, API, reverse proxy, monitoring and any native dependencies.

**Role:** development, CI smoke tests and homologation. Do not make this the only production environment for a service requiring predictable availability, SLA or support.

### Production — Contabo remains provisional, not reconfirmed

Contabo remains the previous production preference because its reviewed 2026-10-01 one-month checkout was R$34,37 for 4 vCPU, 8 GB RAM and 100 GB SSD. That price is historical. It has not been reconfirmed in this review.

Before purchase, compare a fresh Contabo checkout against the new alternatives below. Do not assume the October price, availability, traffic conditions or snapshot terms remain unchanged.

## New candidates — verified public offers on 2026-12-02

Prices below are the values displayed by provider pages during this review. USD/EUR prices remain in their native currency; no synthetic BRL conversion is used here. Tax treatment, checkout location, renewal and payment fees must be checked before a final comparison.

| Provider / plan | CPU | RAM | Storage | Network / backup | Displayed price | Assessment |
|---|---:|---:|---:|---|---:|---|
| **netcup VPS 1000 G12** | 4 vCore x86 | 8 GB DDR5 ECC | **256 GB NVMe** | Traffic included; snapshots; hourly billing possible | **€10.37/month incl. 19% VAT** | Strongest apparent specification/price candidate; verify checkout eligibility, tax treatment, CPU allocation and exact traffic terms |
| **OVHcloud VPS-2** | 4 vCores | 8 GB | 75 GB NVMe | 1 Gbps; unlimited traffic; daily backup (previous 24h) | **US$8.50/month before taxes** | Very strong candidate; confirm final taxes, region, renewal and current checkout configuration |
| **Nuvits VPS 8 GB** | 4 vCPU | 8 GB | 100 GB SSD | 3,000 GB; IPv4; DDoS; no native backup | **R$49.90 / 30 days** | Available, monthly/no lock-in; Germany; KVM/CPU model and disk performance still require confirmation |
| **Nuvem Virtual BR-04** | 4 vCPU | 8 GB | 60 GB NVMe | Up to 500 Mbps; dedicated IPv4; São Paulo | **R$0.175/hour, capped at R$104.99/month** | Flexible hourly/prepaid billing; KVM; smaller disk and higher full-month ceiling; balance exhaustion suspends service |
| **FTX VPS Start** | 4 vCPU | 8 GB | 100 GB NVMe | Dedicated IP; root + panel; backup optional; managed setup/support | **R$79.90/month** or R$799/year | Interesting managed-support option; clarify what "managed" includes and CPU/storage performance |
| **Servla Pro (campaign offer)** | 4 vCPU | 8 GB | 50 GB NVMe | São Paulo; root; IPv4/IPv6; DDoS; weekly backup optional | **R$69.90/month** | Candidate only; campaign and regular plan specifications conflict; backup extra and SLA/refund terms need written confirmation |

### Candidate notes

#### netcup VPS 1000 G12

Official offer lists 4 x86 vCores, 8 GB DDR5 ECC, 256 GB NVMe, included traffic, snapshots, remote console/API, hourly billing and no minimum contract term. Displayed monthly starting price is €10.37 including 19% VAT.

This is the strongest apparent resource-per-price offer found in the current review. It should receive priority in the next evaluation, but the advertised price must be checked for the user's billing country, applicable VAT, payment method and exact contract configuration. Verify whether the selected G12 plan is still available at checkout and clarify CPU contention/guarantees and traffic fair-use terms.

Official page: https://www.netcup.com/en/server/vps

#### OVHcloud VPS-2

The current public VPS page displays the 2027 range: 4 vCores, 8 GB RAM, 75 GB NVMe, daily backup of the previous 24 hours, unlimited traffic and 1 Gbps public bandwidth, from US$8.50/month before taxes.

This is a strong price/specification candidate with a useful included backup. The displayed page is already presenting a 2027 product range; verify the actual order flow, selected region, taxes, renewal and whether the advertised backup retention meets our recovery requirements.

Official page: https://www.ovhcloud.com/en/vps/

#### Nuvits VPS 8 GB

Current listing: 4 vCPU, 8 GB RAM, 100 GB SSD, 3,000 GB traffic, one public IPv4, DDoS protection and Germany location, at R$49.90 per 30 days. The offer is available with no long-term commitment; native backup is not included.

The page describes this as SSD, not NVMe. Confirm virtualization, CPU model/limits, storage performance, network policy and backup approach before promotion.

Official pages:
- https://nuvits.net/vps/vps-8-gb
- https://nuvits.net/vps-barata

#### Nuvem Virtual BR-04

Current listing: KVM, São Paulo, NVMe, 4 vCPU, 8 GB RAM, 60 GB NVMe, dedicated IPv4 and up to 500 Mbps. Billing is R$0.175/hour with a monthly ceiling of R$104.99. The service is prepaid from a balance (minimum top-up R$30); if the balance runs out, the VPS is suspended and, without a top-up, is terminated after 5 days according to the provider's terms.

Its hourly billing can be useful for temporary environments, but the full-time ceiling is materially higher than the leading low-cost monthly offers and the 60 GB disk is below our preferred target.

Official page: https://nuvemvirtual.com.br/planos

#### FTX VPS Start

Current listing: 4 vCPU, 8 GB RAM, 100 GB NVMe, dedicated IP, root access and panel, at R$79.90/month or R$799/year. FTX describes setup as managed and support as available in Portuguese; backup is optional.

Potentially useful if support and infrastructure assistance have real value. Before comparing it with unmanaged providers, obtain a written definition of the managed scope, backup cost/retention, CPU model/allocation, virtualization and disk performance.

Official page: https://cloud.ftxbrasil.com/

#### Servla Pro

The campaign reviewed advertises 4 vCPU, 8 GB RAM and 50 GB NVMe for R$69.90/month. Earlier review found a weekly backup add-on at R$25/month, VPS unmanaged, and a stated 99.9% SLA described in best-effort terms. The campaign's Pro configuration conflicts with the regular product page, which displayed different CPU/RAM/storage combinations.

Do not use the campaign specification as a confirmed contract until Servla confirms the exact plan, renewal price, backup details, SLA and refund eligibility in writing.

Campaign: https://black2026.servla.com.br/  
Regular VPS page: https://servla.com.br/

## Additional candidates retained for evaluation

These offers are not promoted to the leading shortlist until their current checkout, terms and performance are validated:

| Provider / plan | Previously observed configuration | Previously observed price | Open questions |
|---|---|---:|---|
| **Gradsky Plus** | 4 vCPU, 8 GB RAM, 160 GB NVMe, São Paulo, weekly backup | R$44.90/month equivalent on 24-month prepaid term (R$1,077.60 upfront); renewal previously indicated at R$109.90/month | Company operating history/reputation, CPU and IOPS guarantees, backup retention, renewal and cancellation terms |
| **MagnoHost Ryzen 9 9950X** | 4 vCPU, 8 GB, 80 GB NVMe, São Paulo; daily backup advertised | R$118.90/month | Shared/guaranteed CPU, backup restore and performance |
| **Online Hosting VPS 8 GB** | 4 vCPU, 8 GB, 160 GB NVMe, 8 TB, snapshots daily and external weekly backup | R$129.90/month | Current checkout, snapshot retention and actual backup restore process |
| **ServerSP Cloud VPS** | Previously listed 4 vCPU, 8 GB ECC, 100 GB NVMe; SP/Miami | Approximately R$87/month in prior comparison | Exact official price and CPU/network guarantees |
| **HostUs BR-8G** | 4 vCPU, 8 GB, 110 GB NVMe, daily backup, 30 TB and 99.9% SLA advertised | R$139.90/month | Current availability, SLA exclusions and checkout |
| **Hospedagem Segura** | 4 shared vCPU, 8 GB, 100 GB NVMe | R$119.90/month | CPU limits, backup and current offer |
| **WFree** | 4 vCPU, 8 GB, 80 GB NVMe; snapshots and weekly backup advertised | R$139.90/month or R$1,399/year | Current availability and exact snapshot/backup terms |
| **QNAX VPS Plus** | 4 vCPU, 8 GB, 60 GB NVMe, up to 1 Gbps | R$109.90/month | CPU and disk performance |
| **HospedaC** | 4 vCPU, 8 GB, 150 GB NVMe | R$169.90/month | Current checkout and backup |
| **Cloudero Business** | 8 vCPU, 8 GB, 160 GB SSD | R$199.90/month | CPU model and whether additional CPU is useful with only 8 GB RAM |
| **HypeHost Terra** | 4 vCPU, 8 GB, 100 GB SSD | R$199/month | Current checkout and resource guarantees |
| **Rivervo** | 4 vCPU, 8 GB, 160 GB NVMe | R$378.02/month | Not price-competitive on observed quote |

Historical values in this table are leads for further verification, not current guaranteed prices.

## Updated shortlist and next evaluation priority

Do not publish a definitive global rank yet: the native currencies, tax treatment, renewal terms, CPU allocation and performance evidence are not sufficiently normalized. The next detailed comparison should prioritize:

1. **netcup VPS 1000 G12** — best apparent storage/specification per euro.
2. **OVHcloud VPS-2** — strong specification, daily backup and low displayed USD entry price.
3. **Contabo Cloud VPS 4** — retain as production incumbent until a fresh quote is obtained.
4. **ServerCheap NVMe-KVM-10GB** — retain as historical primary alternative; refresh quote.
5. **Nuvits VPS 8 GB** — clear Brazilian-real monthly price and no long commitment.
6. **Nuvem Virtual BR-04** — useful hourly model, but evaluate full-month cost and 60 GB disk.
7. **FTX VPS Start** — evaluate only if managed support is a meaningful benefit.
8. **Gradsky Plus / Servla Pro** — keep as conditional offers until contract discrepancies and business/operational risks are cleared.

The next comparison should collect, for each finalist, a dated checkout capture, renewal price, VAT/taxes, CPU model and allocation policy, storage type and benchmark, network transfer/port policy, backup retention and restore cost, SLA exclusions, cancellation/refund terms, and latency/throughput tests from our actual deployment region.

## Updated operational plan

- **Development/homologation:** Oracle Cloud Always Free A1, after ARM64 compatibility checks.
- **Production:** keep Contabo as provisional preference, but do not treat the October price as current and do not purchase until the new finalists are compared.
- **Portability:** keep Docker Compose and GitHub Actions provider-neutral; deployment should be switched by configuration/secrets and image tags, not by provider-specific application assumptions.
- **Database:** keep PostgreSQL backups independent of provider snapshots; maintain off-server copies, retention and restore tests.
- **Validation:** postpone tests requiring account creation, payment, API credentials or live provisioning to the final real-validation phase, as previously agreed.

## Sources for the 2026-12-02 update

Official provider and Oracle sources checked for this update:

- Oracle Always Free resources and limits: https://docs.oracle.com/pt-br/iaas/Content/FreeTier/freetier_topic-Always_Free_Resources.htm
- Oracle Free Tier FAQ (support, account, capacity and upgrade): https://www.oracle.com/br/cloud/free/faq/
- Oracle account upgrade and temporary card authorization: https://docs.oracle.com/pt-br/iaas/Content/Billing/Tasks/changingpaymentmethod.htm
- Oracle Ampere A1 pricing note for paid tenancies: https://www.oracle.com/br/cloud/price-list/
- netcup VPS offers: https://www.netcup.com/en/server/vps
- OVHcloud VPS offers: https://www.ovhcloud.com/en/vps/
- Nuvits VPS 8 GB: https://nuvits.net/vps/vps-8-gb
- Nuvits monthly pricing and terms: https://nuvits.net/vps-barata
- Nuvem Virtual plans and hourly billing: https://nuvemvirtual.com.br/planos
- FTX VPS plans: https://cloud.ftxbrasil.com/
- Servla campaign: https://black2026.servla.com.br/
- Servla regular VPS page: https://servla.com.br/

**Review date:** 2026-12-02  
**Repository:** marcosbrandi/AI-Gateway  
**Document:** `docs/decisions/vps-hosting-comparison-2026-10-01.md`


---

## AWS Amplify Gen 3 — managed hosting assessment (2027-01-01)

### Scope and classification

AWS Amplify Gen 3 is a managed application hosting platform, not a general-purpose VPS. It is relevant as an alternative deployment model, rather than a directly comparable replacement for a root-access Docker/Compose server.

Reference: https://us-east-2.console.aws.amazon.com/amplifygen3/landing?region=us-east-2

### Capabilities and fit

- Managed frontend hosting and deployment can reduce infrastructure administration.
- Backend integration, authentication and managed PostgreSQL capabilities can simplify application delivery, subject to the supported architecture and service limits.
- The managed model does not provide the same operating-system control or unrestricted Docker Compose topology as a VPS.
- AI-Gateway requires evaluation of its .NET API, Blazor UI, PostgreSQL, reverse proxy and multi-application deployment needs before adopting this model.
- Existing authentication architecture must remain compatible with Auth-Gateway; managed authentication is not a reason to replace the established authentication boundary.

### Cost and operational considerations

The reviewed Amplify offering includes Basic, Pro and Pro Plus tiers. Tier prices alone are not a complete hosting cost: verify usage allowances, build and hosting consumption, database charges, data transfer and other AWS resources before comparing with VPS monthly costs. Do not treat managed hosting as a fixed-price VPS.

The AWS console link is region-specific. Verify service availability and pricing in the intended deployment region, as well as database backup and restore, operational limits, and deployment portability.

### Decision impact

Amplify is a candidate for a managed-hosting evaluation, not the selected production infrastructure. It does not supersede the provisional Contabo preference or the Oracle Always Free development/homologation plan. A conventional AWS VPS option such as Lightsail is a closer comparison to the existing VPS shortlist.

Before any decision, compare the complete workload and total recurring cost against the current VPS candidates using a dated quote and the same requirements. Validate .NET deployment, PostgreSQL persistence, Auth-Gateway integration, backups, and operational control. No account creation, purchase or provisioning is implied by this assessment.

### References

- AWS Amplify console: https://us-east-2.console.aws.amazon.com/amplifygen3/landing?region=us-east-2
- AWS Amplify pricing: https://aws.amazon.com/amplify/pricing/
- AWS Lightsail: https://aws.amazon.com/lightsail/


---

## AWS Lightsail — VPS assessment (2027-01-01)

### Scope and classification

Amazon Lightsail is AWS's simplified VPS offering. Unlike Amplify Gen 3, it provides a conventional Linux virtual server with operating-system access and is therefore directly comparable to the existing VPS shortlist.

This assessment considers a public-IPv4 Linux/Unix instance in the South America (São Paulo) region, because that is the relevant AWS region for a Brazil-hosted deployment. Prices below are AWS's published USD monthly bundle prices checked on 2027-01-01; they are not converted to BRL and do not include any applicable taxes, currency conversion or payment fees. Recheck the live regional checkout before purchase.

### Instance plans relevant to AI-Gateway

| Linux/Unix plan | Monthly price | vCPU | RAM | SSD | Published transfer allowance | São Paulo allowance* |
|---|---:|---:|---:|---:|---:|---:|
| Medium | USD 24 | 2 | 4 GB | 80 GB | 4 TB | 2 TB |
| Large | USD 44 | 2 | 8 GB | 160 GB | 5 TB | 2.5 TB |
| Xlarge | USD 84 | 4 | 16 GB | 320 GB | 6 TB | 3 TB |

*São Paulo receives half the standard instance data-transfer allowance. Both inbound and outbound traffic count toward the allowance; only outbound traffic beyond the allowance is charged. The documented excess-transfer price for São Paulo is USD 0.15/GB.

The plans include a public IPv4 address, SSD storage, static IP capability, DNS management, monitoring and SSH access. Lightsail supports ordinary Linux server administration, so Docker and Docker Compose can be installed and managed on the instance.

### CPU performance model

Lightsail's general-purpose instance plans use burstable CPU performance. The published sustainable CPU baselines are 20% per vCPU for the USD 24 plan, 30% for the USD 44 plan and 40% for the USD 84 plan. Instances can temporarily exceed the baseline by consuming accrued burst capacity; sustained CPU demand above the baseline is therefore not equivalent to having dedicated, continuously available CPU capacity.

This is a material consideration for AI-Gateway workloads, especially when API processing, database activity, background jobs, builds or multiple applications compete for CPU. CPU burst metrics would need to be monitored during a real workload test.

### Database and additional service costs

Lightsail also offers managed databases as a separate service. Published standard database bundles start at USD 15/month (1 GB RAM, 1 processor core, 40 GB SSD and 100 GB transfer); larger standard tiers are USD 30, USD 60 and USD 115/month. High-availability variants are priced separately, starting at USD 30/month.

A managed database is therefore an additional recurring cost rather than something included in the VPS bundle. The smallest database tier is not a like-for-like substitute for the memory and storage capacity of a self-managed PostgreSQL instance. A complete comparison must include the database tier appropriate to the actual workload, backups, storage, transfer and availability requirements.

### Fit against the current AI-Gateway target

- The USD 24 plan meets the minimum 4 GB RAM / 80 GB storage level, but provides only 2 vCPU and would leave little headroom for the complete multi-container target.
- The USD 44 plan provides 8 GB RAM and 160 GB SSD, but still has only 2 vCPU. Its burstable CPU model is less attractive for sustained workloads than a VPS with comparable dedicated or less-constrained CPU resources.
- The USD 84 plan provides 4 vCPU and 16 GB RAM, but its USD-denominated monthly cost is materially above the historical Contabo Cloud VPS 4 quote already recorded in this document. That Contabo quote is historical and must be revalidated before any current price comparison.
- São Paulo's reduced transfer allowance and USD 0.15/GB excess rate must be included in any realistic total-cost estimate.
- A separate managed PostgreSQL service may improve operational convenience, but increases the monthly total. Self-hosting PostgreSQL on the VPS keeps the architecture closer to the existing Docker/Compose model but leaves backup, restore, patching and database operations under our responsibility.

### Decision impact

**AWS Lightsail is a credible conventional-VPS alternative, but it is not selected as the current production preference.** The USD 44 / 8 GB plan has only 2 vCPU and burstable CPU capacity; the USD 84 / 4-vCPU plan raises the recurring cost substantially. The São Paulo transfer allowance is also lower than the headline global bundle allowance.

Contabo therefore remains the provisional production preference already recorded in this document, subject to a fresh quote and the existing final validation gates. Lightsail should remain in the comparison as a documented alternative, not be treated as rejected for all future use. It may be reconsidered if AWS integration, managed database convenience, measured latency, operational simplicity or a future price change materially alters the trade-off.

No AWS account creation, instance provisioning, database creation, purchase or migration is implied by this assessment.

### References

- AWS Lightsail pricing and instance bundles: https://aws.amazon.com/lightsail/pricing/
- AWS Lightsail Linux/Unix bundle specifications: https://docs.aws.amazon.com/pt_br/lightsail/latest/userguide/amazon-lightsail-bundles.html
- AWS Lightsail regional transfer allowances and excess charges: https://docs.aws.amazon.com/pt_br/lightsail/latest/userguide/amazon-lightsail-faq-data-transfer-allowance.html
- AWS Lightsail CPU baseline and burst capacity: https://docs.aws.amazon.com/lightsail/latest/userguide/baseline-cpu-performance.html
- AWS Lightsail instance performance FAQ: https://docs.aws.amazon.com/lightsail/latest/userguide/amazon-lightsail-faq-instances.html

**Review date:** 2027-01-01

---

## Additional candidates — 2026-12-25

Research only; no change to the provisional production preference or purchase authorization. Prices are provider-displayed, not verified checkout or renewal quotes. Revalidate taxes, term, renewal, location and performance before purchase.

### SSD Nodes

Source: https://www.ssdnodes.com/

| Plan | vCPU | RAM | Storage | Outbound | Advertised price |
|---|---:|---:|---:|---:|---:|
| KVM Small | 2 | 8 GB | 160 GB SSD | 4 TB/month | US$66/year equivalent (US$5.50/month) |
| KVM Medium | 4 | 16 GB | 320 GB SSD | 8 TB/month | US$113/year equivalent (US$9.42/month) |
| KVM 2X-Large | 8 | 32 GB | 480 GB SSD | 16 TB/month | US$133/year equivalent (US$11.08/month) |

The provider labels these prices as three-year billing cycles; the annual figures are displayed annual amounts, not month-to-month prices. Confirm total upfront cost, renewal, monthly option and location surcharge in checkout. Larger plans advertise NVMe; storage choice may affect price. Brazil (João Pessoa) is listed among locations; confirm plan availability there. The Medium is a candidate for the preferred resource target; verify CPU allocation, Docker compatibility, backups, SLA and traffic policy. Provider describes proprietary Vippy virtualization; do not assume all plans use the same hypervisor.

### SmarterASP.NET

Sources: https://www.smarterasp.net/hosting_plans ; https://www.smarterasp.net/vps_linux ; https://www.smarterasp.net/vps

The supplied link is shared Windows ASP.NET hosting, not a like-for-like VPS. The separate Linux VPS page is more relevant to Docker Compose and PostgreSQL.

| Linux plan | Cores | RAM | Disk | Displayed monthly fee |
|---|---:|---:|---:|---:|
| V61A | 4 | 8 GB | 200 GB | US$49.95 |
| V61B | 6 | 12 GB | 400 GB | US$69.95 |
| V61C | 8 | 24 GB | 600 GB | US$89.95 |
| V61D | 12 | 48 GB | 800 GB | US$129.95 |

Linux page advertises root, snapshots, static IP and selectable SSD/NVMe; verify NVMe surcharge, billing term, renewal, region, CPU allocation, backup retention and actual checkout. Windows VPS is also offered, but is not the preferred Linux container baseline. Shared hosting advertises .NET and PostgreSQL with application-pool and database limits; assess separately only if the deployment architecture changes. The Linux VPS is materially more expensive at displayed prices than the low-cost shortlist; no final ranking until normalized checkout and performance evidence.

