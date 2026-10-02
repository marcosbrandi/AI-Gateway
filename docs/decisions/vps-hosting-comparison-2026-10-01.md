# VPS Hosting Comparison — 2026-10-01

> Decision record for future infrastructure choices for AI-Gateway and other personal projects.
>
> **Scope:** VPS suitable for Docker/Compose workloads, AI-Gateway API, PostgreSQL, Blazor/Admin UI, reverse proxy, monitoring, CI/CD, and multiple future applications.
>
> **Pricing rule:** compare the real month-to-month price whenever available. Long-term discounted monthly equivalents are shown separately and are never treated as standalone monthly pricing.
>
> **Currency:** all comparison prices are presented in **BRL/month**. USD/EUR provider prices are converted for comparison using the PTAX rates recorded for 2026-10-01. The provider's native currency remains the contractual price and may differ from the card/processor exchange rate.
>
> **Important:** Hetzner's URL supplied for this review is its **managed Web Hosting** product, not a VPS. It is therefore evaluated as a separate hosting model and does not replace the VPS shortlist.
>
> **Decision status:** **Contabo Cloud VPS 4 is the current selected VPS for AI-Gateway.** ServerCheap NVMe-KVM-10GB is the primary alternative. Hetzner Web Hosting is a **non-VPS alternative** for conventional websites and managed hosting, but it does not match the current AI-Gateway production architecture.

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
| **1** | **Contabo** | **Cloud VPS 4** | **4 vCPU** | **8 GB** | **100 GB SSD** | 200 Mbps / unlimited* | **R$34,37** | **Monthly** | **Best current fit for our target** | SSD rather than NVMe |
| **2** | **ServerCheap** | NVMe-KVM-10GB | 4 vCPU | **10 GB** | 80 GB NVMe | 4 TB | **R$35,41** | **Monthly** | NVMe + 10 GB RAM | 20 GB less storage |
| 3 | **Integrator** | ICP Core | 4 vCPU | 6 GB | 100 GB NVMe | 1 Gbps | **R$44,90** | **Monthly** | Management/CI-CD ecosystem | 6 GB RAM |
| 4 | **Locacloud** | Expert | 8 vCPU | 8 GB | 40 GB SSD | 4 TB | **R$49,90** | **Monthly** | 8 vCPU + Brazil | Only 40 GB storage |
| 5 | **Database Mart** | Basic Linux | 4 cores | 8 GB | **140 GB SSD** | 200 Mbps unmetered | **R$50,72** | **Monthly** | Storage capacity | Higher price |
| — | **Hetzner** | **Webhosting L** | Managed/shared hosting | Managed | **100 GB** | Managed web hosting | **Verify current checkout** | No minimum term | Managed websites, PostgreSQL, Redis, SSH, Node.js | **Not a VPS; no Docker/root/Compose model** |

> **Ranking meaning:** the ordering above applies only to the VPS shortlist. Hetzner Web Hosting is intentionally not ranked against VPS products because it is a different service model.

---

## Decision matrix

| Requirement | Contabo | ServerCheap | Database Mart | Locacloud Expert | Integrator | Hetzner Webhosting L |
|---|---:|---:|---:|---:|---:|---:|
| 4+ CPU | ✅ | ✅ | ✅ | ✅ | ✅ | N/A |
| 8+ GB RAM as a user-controlled VPS resource | ✅ | ✅ | ✅ | ✅ | ❌ | ❌ |
| 80+ GB storage | ✅ | ✅ | ✅ | ❌ | ✅ | ✅ (100 GB managed) |
| Monthly billing | **✅** | **✅** | **✅** | **✅** | **✅** | ✅ |
| Low monthly cost | **Excellent** | **Excellent** | Good | Good | Good | **Needs checkout verification** |
| Brazil location | ❌ | ❌ | ❌ | **✅** | ❌ | ❌ (Germany) |
| Root access | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| Docker / Compose | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| PostgreSQL | ✅ | ✅ | ✅ | ✅ | **Excellent tooling** | ✅ |
| Redis | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| SSH | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ on L/XL |
| Node.js | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ on L/XL |
| Nginx control | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| Multiple containers | **✅** | **✅** | **✅** | ✅ | **✅** | ❌ |
| GitHub Actions → Docker deployment | **✅** | **✅** | **✅** | ✅ | **✅** | ❌ |
| Managed nightly backup | ❌ | ❌ | Provider-dependent | Provider-dependent | Provider-dependent | **✅** |
| **Current role** | **Selected VPS** | Primary alternative | Alternative | Alternative | Alternative | **Non-VPS managed hosting alternative** |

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

## Hetzner Web Hosting — evaluated separately

**Site:** https://www.hetzner.com/webhosting/

### What it is

Hetzner's supplied product is **managed Web Hosting**, not a VPS. Current plans are **S, M, L and XL**. Hetzner describes them as managed hosting packages administered through konsoleH, with no minimum contract period. citeturn827817search0turn103123view0

The current **Webhosting L** includes:

- **100 GB storage**
- 20 databases
- 10 cronjobs
- 10 PHP processes
- 384 MB memory limit
- Varnish
- Redis
- SSH
- Node.js
- PostgreSQL support
- nightly backups retained for 14 days
- Germany-based hosting
- managed Debian-based environment citeturn329044view0turn827817search0

Hetzner also states that its Web Hosting packages do not include a domain; domains are separate. citeturn103123view0

### Why it is not a replacement for the selected VPS

For AI-Gateway, the key requirement is control of the server environment:

- Docker / Docker Compose
- Nginx as our reverse proxy
- API container
- Blazor WASM static hosting
- PostgreSQL container
- GitHub Actions deployment
- future containers/services
- server-level configuration and observability

The managed Web Hosting product does not provide the same root-level infrastructure model. In particular, Webhosting L is presented as a managed hosting environment with Apache and provider-managed services, not as a user-controlled VM. citeturn827817search0

Therefore it is **not directly comparable to Contabo Cloud VPS 4 or ServerCheap NVMe-KVM-10GB** for the AI-Gateway production architecture.

### Where Hetzner Web Hosting could fit

Hetzner Web Hosting is relevant for:

- conventional websites;
- WordPress/CMS;
- PHP applications;
- email hosting;
- small business websites;
- managed PostgreSQL/Redis-backed web applications;
- personal static/web projects where server-level container control is not required. citeturn103123view0turn827817search0

It could therefore become a **separate hosting option for a future personal website or lightweight web application**, rather than the production host for AI-Gateway.

### Pricing status

The current Hetzner web-hosting page exposes the plan prices dynamically, but the retrieved page does not provide the numeric current monthly values in the rendered text. Because of that, this document does **not** invent a BRL price for Webhosting L. The exact checkout price should be recorded if we later consider it for a separate web-hosting workload.

The current plans have no minimum contract period, and Hetzner allows switching between S, M, L and XL. citeturn827817search0

> **Research note:** older Hetzner Level 1/4/9/19 pricing found in documentation is obsolete for new purchases. The current plans are S/M/L/XL. citeturn827817search2turn827817search1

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

### Hetzner Cloud — Cost-Optimized VPS

**Site:** https://www.hetzner.com/cloud/cost-optimized/

This is a **true cloud/VPS offering** and is therefore directly relevant to the AI-Gateway infrastructure comparison. It should be evaluated separately from Hetzner Web Hosting.

The current Cost-Optimized family is based on shared resources and is intended for workloads with low CPU utilization and medium traffic. Hetzner describes this tier as suitable for variable workloads such as websites, small databases, and web servers. citeturn0search0turn0search4

### CX33 reference configuration

The CX33 is the most relevant historical/current configuration for our target:

- 4 vCPU
- 8 GB RAM
- 80 GB NVMe
- KVM virtualization
- Root/server-level control
- Docker/Compose compatible
- Hetzner Cloud API
- Cloud firewall/private networking capabilities
- European cloud locations

Hetzner confirms that Cloud servers use KVM and local NVMe SSD storage. citeturn0search4turn0search5

**Availability:** the Cost-Optimized category is currently marked as **not available** on the public Hetzner Cloud page. Hetzner explains that limited offerings depend on the availability of the underlying hardware and may take weeks to return. citeturn0search0turn0search1

**Pricing:** do not use an old CX33 price as the current baseline. Hetzner changed Cloud pricing in June 2026, and Cost-Optimized prices were also affected. The exact current price should be read from the checkout/API when the product is available. citeturn0search2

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

The CX33 is technically a very close match to our preferred infrastructure target. Its principal differences are the smaller 80 GB NVMe disk and the shared-resource Cost-Optimized CPU model. Hetzner states that dedicated-resource Cloud servers are intended for sustained high CPU workloads, while shared tiers target variable/lower CPU utilization. citeturn0search0

### Operational advantages

Hetzner Cloud has several characteristics that are particularly useful for our planned GitHub Actions deployment model:

- REST API for infrastructure automation;
- project-scoped API tokens;
- Cloud firewall;
- private networks;
- server rescaling;
- infrastructure automation integrations;
- 99.9% monthly availability SLA for Cloud Servers. citeturn0search3turn0search5

### Decision impact

**Hetzner Cloud should now be considered a first-class VPS alternative in this document.**

However, it **does not replace the current Contabo decision yet**, because:

1. the Cost-Optimized tier is currently unavailable;
2. the exact currently purchasable CX33 price cannot be used as a reliable baseline while unavailable;
3. our Contabo monthly price of R$34,37 is confirmed from the reviewed checkout;
4. the CX33 has 20 GB less storage.

If a CX33 becomes available again at a competitive price, it should be re-evaluated before the production VPS is purchased.

---

### Hetzner Web Hosting

**Site:** https://www.hetzner.com/webhosting/

Current plan family: **S / M / L / XL**.

For the largest realistically relevant managed plan in this comparison:

**Webhosting L**

- 100 GB storage
- 20 databases
- 10 cronjobs
- 10 PHP processes
- 384 MB memory limit
- Varnish
- Redis
- SSH
- Node.js
- PostgreSQL support
- Nightly backups, retained for 14 days
- No minimum contract term
- Managed environment
- Germany
- Exact current price: **not recorded here because the public page renders the amount dynamically and the retrieved text did not expose it**. citeturn329044view0turn827817search0

**Pros**
- Managed hosting.
- Nightly backups.
- PostgreSQL and Redis.
- SSH and Node.js on L/XL.
- No minimum contract period.
- Good fit for websites and managed web applications.
- German hosting/GDPR positioning. citeturn827817search0turn103123view0

**Cons**
- Not a VPS.
- No root-controlled Docker/Compose environment.
- No equivalent of our planned Nginx + containers + PostgreSQL stack.
- Server/runtime administration is provider-managed.
- Current pricing needs checkout verification before any cost comparison.

**Conclusion for AI-Gateway:** **do not substitute Hetzner Web Hosting for the selected VPS.** Keep it as a separate option for conventional web projects where managed hosting is preferable.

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

### Additional non-VPS option

**Hetzner Web Hosting L**

Keep this as a separate managed-hosting candidate for future conventional websites or lightweight managed web applications. It is **not** a substitute for the AI-Gateway VPS because the product does not provide the server-level Docker/root/Compose model required by our architecture. citeturn827817search0turn103123view0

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

Evaluate Hetzner Web Hosting separately if:

- the future workload is a conventional managed website;
- Docker/root access is not required;
- provider-managed PostgreSQL/Redis and nightly backups are desirable;
- email/web hosting is part of the workload.

**Decision date:** 2026-10-02  
**Repository:** marcosbrandi/AI-Gateway  
**Document:** `docs/decisions/vps-hosting-comparison-2026-10-01.md`
