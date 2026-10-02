# VPS Hosting Comparison — 2026-10-01

> Decision record for future infrastructure choices for AI-Gateway and other personal projects.
>
> **Scope:** VPS suitable for Docker/Compose workloads, AI-Gateway API, PostgreSQL, Blazor/Admin UI, reverse proxy, monitoring, CI/CD, and multiple future applications.
>
> **Pricing rule:** compare the real month-to-month price whenever available. Long-term discounted monthly equivalents are shown separately and are never treated as standalone monthly pricing.
>
> **Currency:** all comparison prices are presented in **BRL/month**. USD/EUR provider prices are converted for comparison using the PTAX rates recorded for 2026-10-01. The provider's native currency remains the contractual price and may differ from the card/processor exchange rate.
>
>
> **Decision status:** **Contabo Cloud VPS 4 is the current selected VPS for AI-Gateway.** ServerCheap NVMe-KVM-10GB is the primary alternative.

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

## Shortlist comparison

| Rank | Provider | Plan | CPU | RAM | Storage | Network / transfer | **Monthly** | Billing | Main strength | Main limitation |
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
| Brazil location | ❌ | ❌ | ❌ | **✅** | ❌ |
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

**Reviewed:** 2026-10-02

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

### Current choice

**Contabo Cloud VPS 4 — R$34,37/month**

This remains the VPS selected for the current AI-Gateway deployment plan, based on the confirmed 2026-10-01 one-month checkout price and the project's current resource requirements.

### Primary alternative

**ServerCheap NVMe-KVM-10GB — R$35,41/month**

Use as the alternative if NVMe storage and 10 GB RAM become more important.

### Reconsideration triggers

Re-evaluate the VPS decision if:

- Contabo's monthly price changes materially;
- ServerCheap becomes significantly cheaper;
- NVMe becomes important for PostgreSQL workload performance;
- we need more than 8 GB RAM;
- we need Brazilian server location;
- we need managed database services;
- we need stronger backup/SLA guarantees;
- the VPS must host substantially more personal applications.

**Decision date:** 2026-10-02  
**Repository:** marcosbrandi/AI-Gateway  
**Document:** `docs/decisions/vps-hosting-comparison-2026-10-01.md`
