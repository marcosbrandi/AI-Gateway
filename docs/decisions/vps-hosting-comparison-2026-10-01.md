# VPS Hosting Comparison — 2026-10-01

> Decision record for future infrastructure choices for AI-Gateway and other personal projects.
>
> **Scope:** VPS suitable for Docker/Compose workloads, AI-Gateway API, PostgreSQL, Blazor/Admin UI, reverse proxy, monitoring, CI/CD, and multiple future applications.
>
> **Pricing rule:** compare the real month-to-month price whenever available. Long-term discounted monthly equivalents are shown separately and are never treated as standalone monthly pricing.
>
> **Currency:** all comparison prices are presented in **BRL/month**. USD/EUR provider prices are converted for comparison using the PTAX rates recorded for 2026-10-01. The provider's native currency remains the contractual price and may differ from the card/processor exchange rate.
>
> **Decision status:** **Contabo Cloud VPS 4 is the current selected VPS for AI-Gateway.** ServerCheap NVMe-KVM-10GB is the primary alternative.

## Executive decision

### 🏆 Selected VPS — Contabo Cloud VPS 4

**R$34,37/month**

- 4 vCPU
- 8 GB RAM
- 100 GB SSD
- 200 Mbps
- Unlimited traffic*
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
| **1** | **Contabo** | **Cloud VPS 4** | **4 vCPU** | **8 GB** | **100 GB SSD** | 200 Mbps / unlimited* | **R$34,37** | **Monthly** | **Best overall cost/resource balance** | SSD rather than NVMe |
| **2** | **ServerCheap** | NVMe-KVM-10GB | 4 vCPU | **10 GB** | 80 GB NVMe | 4 TB | **R$35,41** | **Monthly** | NVMe + 10 GB RAM | 20 GB less storage |
| 3 | **Locacloud** | Medium | 4 vCPU | 4 GB | 40 GB SSD | 1 TB | **R$19,99** | Verify | Lowest advertised Brazilian price | Too little RAM/storage for preferred target |
| 4 | **Integrator** | ICP Core | 4 vCPU | 6 GB | 100 GB NVMe | 1 Gbps | **R$44,90** | **Monthly** | Management/CI-CD ecosystem | 6 GB RAM |
| 5 | **Locacloud** | Expert | 8 vCPU | 8 GB | 40 GB SSD | 4 TB | **R$49,90** | **Monthly** | 8 vCPU + Brazil | Only 40 GB storage |
| 6 | **Database Mart** | Basic Linux | 4 cores | 8 GB | **140 GB SSD** | 200 Mbps unmetered | **R$50,72** | **Monthly** | Storage capacity | Higher price |

> **Ranking meaning:** this is a project-specific shortlist, not a universal provider ranking. Contabo is selected because it best matches our current combination of price, CPU, RAM, storage, monthly flexibility, and suitability for the planned multi-container environment.

---

## Decision matrix

| Requirement | Contabo | ServerCheap | Database Mart | Locacloud Expert | Integrator |
|---|---:|---:|---:|---:|---:|
| 4+ CPU | ✅ | ✅ | ✅ | ✅ | ✅ |
| 8+ GB RAM | ✅ | ✅ | ✅ | ✅ | ❌ |
| 80+ GB storage | ✅ | ✅ | ✅ | ❌ | ✅ |
| Monthly billing | **✅** | **✅** | **✅** | **✅** | **✅** |
| Low monthly cost | **Excellent** | **Excellent** | Good | Good | Good |
| Brazil location | ❌ | ❌ | ❌ | **✅** | ❌ |
| Docker/root | ✅ | ✅ | ✅ | ✅ | ✅ |
| Multiple projects | **Excellent** | **Excellent** | **Excellent** | Good | **Excellent** |
| PostgreSQL | ✅ | ✅ | ✅ | ✅ | **Excellent tooling** |
| CI/CD | ✅ | ✅ | ✅ | ✅ | **Excellent tooling** |
| Storage headroom | **Excellent** | Good | **Excellent** | Poor | **Excellent** |
| **Current decision** | **🏆 Selected** | Primary alternative | Alternative | Alternative | Alternative |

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

Contabo Cloud VPS 4 meets the preferred CPU, RAM and storage targets at the lowest confirmed monthly price among the leading candidates reviewed.

The difference versus ServerCheap is only **R$1,04/month**, so ServerCheap remains a credible alternative if NVMe and an additional 2 GB RAM become more important than the additional 20 GB of Contabo storage.

---

## Provider details

### Contabo

**Site:** https://contabo.com/en/vps/

Current Cloud VPS 4 checkout reviewed on 2026-10-01:

- 4 vCPU
- 8 GB RAM
- 100 GB SSD
- 200 Mbps
- Unlimited traffic*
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

---

## Other providers evaluated

These providers were researched but are not part of the primary decision shortlist.

| Provider | Comparable configuration | Monthly price | Reason not selected |
|---|---|---:|---|
| VPSDime | 4 CPU / 6 GB / 30 GB SSD | **R$36,46** | Only 30 GB storage |
| InterServer | 2 cores / 8 GB / 160 GB SSD | **R$62,49** | Too little CPU for price |
| netcup | 4 vCore / 8 GB / up to 256 GB NVMe | **~R$58,48–64,33** | Higher price / Europe |
| OVHcloud | 4 vCPU-class / 8 GB / 75 GB NVMe | **~R$41,66–52,08** | Product/pricing varies |
| VSYS | 4 vCPU / 6 GB / 120 GB NVMe | **~R$83,33–93,74** | Higher cost |
| HostMF | 4 vCPU / 6 GB / 50 GB NVMe | **R$89,90** | Higher cost |
| BlazeHosting | 3 vCPU / 8 GB / 60 GB SSD | **R$89,99** | Higher cost / fewer CPU |
| Upuai | 4 vCPU / 4 GB / 50 GB | **~R$99** | Lower RAM |
| QNAX | 4 dedicated vCPU / 8 GB / 60 GB NVMe | **R$109,90** | Higher cost |
| StayCloud | 4 vCPU / 8 GB / NVMe | **~R$113,92** | Higher cost |
| Namecheap | 4 cores / 6 GB / 120 GB SSD | **~R$82,70** | Higher cost |
| cheapvps.co | 2 cores / 6 GB / 50 GB | **~R$116,96** | Poor cost/resource fit |
| Locaweb | 4 vCPU / 8 GB / 200 GB SSD | **R$105,90 equivalent** | Long-term price; higher renewal |
| Rubfy | 4 vCPU / 6 GB / 50 GB NVMe | **R$179,98** | Very high cost |
| Napoleon | 4 vCPU / 16 GB / 100 GB NVMe | **~R$195** | Very high cost |
| Paralela | 4 vCPU / 8 GB / 100 GB SSD | **~R$199** | Very high cost |
| ValueHost | 4 cores / 8 GB / 50 GB NVMe | **~R$229,90 renewal** | High renewal |
| LWS | Entry VPS | **from ~R$17,48** | Entry configuration too small |
| IKOULA | Configurable VPS | Variable | No better comparable value identified |
| FreeVPS.edu.pl | Educational VPS | **R$0** | Not suitable for production |

---

## Infrastructure requirements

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

## Final decision

### Current choice

**Contabo Cloud VPS 4 — R$34,37/month**

This is the VPS selected for the current AI-Gateway deployment plan.

### Primary alternative

**ServerCheap NVMe-KVM-10GB — R$35,41/month**

Use as the alternative if NVMe storage and 10 GB RAM become more important.

### Reconsideration triggers

Re-evaluate the decision if:

- Contabo's monthly price changes materially;
- ServerCheap becomes significantly cheaper;
- NVMe becomes important for PostgreSQL workload performance;
- we need more than 8 GB RAM;
- we need Brazilian server location;
- we need managed database services;
- we need stronger backup/SLA guarantees;
- the VPS must host substantially more personal applications.

**Decision date:** 2026-10-01  
**Repository:** marcosbrandi/AI-Gateway  
**Document:** `docs/decisions/vps-hosting-comparison-2026-10-01.md`
