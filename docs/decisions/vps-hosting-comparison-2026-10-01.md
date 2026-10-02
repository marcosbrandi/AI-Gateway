# VPS Hosting Comparison — 2026-10-01

> Decision record for future infrastructure choices for AI-Gateway and other personal projects.
>
> **Scope:** VPS suitable for Docker/Compose workloads, AI-Gateway API, PostgreSQL, Blazor/Admin UI, reverse proxy, monitoring, CI/CD, and multiple future applications.
>
> **Pricing rule:** compare the real monthly price whenever available. Do **not** treat a long-term contract's monthly equivalent as an equivalent month-to-month price. Long-term promotional prices are explicitly marked.
>
> **Ranking rule:** this is a project-specific cost/benefit ranking, not a generic VPS ranking. Price, usable CPU/RAM/storage, billing flexibility, Docker/root access, location, and suitability for several containers are considered.
>
> **Currency:** all comparison prices are presented in **BRL/month**. For providers charging in USD/EUR, conversion uses the Banco Central do Brasil PTAX closing rates for 2026-10-01: **US$1 = R$5.2079** and **€1 = R$5.8478**. citeturn0search0turn0search2 The provider's native currency remains the contractual price and may differ at the card/processor exchange rate.

## Executive conclusion

### Current shortlist

1. **Contabo Cloud VPS 4** — strongest current monthly price/resource combination among the conventional VPS options reviewed, at R$34,37/mês when billed monthly.
2. **ServerCheap** — excellent monthly option with 4 vCPU, 10 GB RAM and NVMe at R$35,41/mês.
3. **Database Mart** — strong storage/resource option with 4 cores, 8 GB RAM and 140 GB SSD at R$50,72/mês.
4. **Locacloud Medium** — lowest-cost Brazilian option advertised for the project, subject to checkout billing-period confirmation.
5. **Integrator ICP Core** — excellent tooling/ICP ecosystem, with a confirmed R$44.90 monthly price; its R$29.90 figure is the 24-month price.
6. **Locacloud Expert** — attractive at R$49.90 if 8 GB/8 vCPU are needed, but the 40 GB disk becomes the limiting factor.

### Preferred decision path

For a conventional VPS with monthly billing, **Contabo Cloud VPS 4** is currently the strongest cost/resource candidate: 4 vCPU, 8 GB RAM and 100 GB SSD for R$34,37/mês.

Choose **ServerCheap** if 10 GB RAM and NVMe storage are more valuable than the extra 20 GB of Contabo storage.

Choose **Database Mart** if 140 GB of storage and a dedicated IPv4 are more important than minimizing monthly cost.

Choose **Locacloud Medium** if Brazilian hosting and the lowest advertised local price are priorities and 4 GB/40 GB are sufficient.

Keep **Integrator** as the option for its management ecosystem rather than for lowest raw VPS cost.

---

## Detailed ranking

| Rank | Provider | Plan / configuration used | CPU | RAM | Storage | Network / transfer | Monthly price | Billing caveat | Main pros | Main cons |
|---:|---|---|---:|---:|---:|---|---:|---|---|---|
| 1 | **Contabo** | Cloud VPS 4 | 4 vCPU | 8 GB | 100 GB SSD | 200 Mbps; unlimited traffic* | **R$34,37** | **Monthly billing confirmed**; R$27,50/mês is the 24-month option | 8 GB/100 GB; KVM; strong monthly price/resource ratio | SSD rather than NVMe; performance depends on shared host |
| 2 | **ServerCheap** | NVMe-KVM-10GB-New | 4 vCPU | **10 GB** | 80 GB NVMe | 4 TB; 10 Gbps port | **R$35,41** | **Monthly** | NVMe; 10 GB RAM; monthly billing; KVM; DDoS | Dallas only for this plan; shared VPS resources |
| 3 | **Database Mart** | Basic Linux VPS | 4 cores | 8 GB | **140 GB SSD** | 200 Mbps, unmetered | **R$50,72** | Current monthly price shown in ordering portal; longer cycles discounted | 8 GB/140 GB; dedicated IPv4; KVM; 99.9% network/platform SLA; 24-hour free trial | US location; backup every 4 weeks; materially more expensive than the earlier $5.85 promotion |
| 4 | **Locacloud** | Cloud Medium | 4 vCPU | 4 GB | 40 GB SSD | 1 TB | **R$19.99** | Confirm billing period before purchase; checkout may require a longer initial period | Brazil; very low cost; Windows/Linux; 4 vCPU | Only 4 GB/40 GB; limited headroom for several projects |
| 5 | **Integrator** | VPS ICP Core | 4 vCPU AMD EPYC | 6 GB | **100 GB NVMe** | 1 Gbps | **R$44.90** | **Monthly checkout price**; R$29.90 is 24-month price | ICP panel; Docker; GitHub/CI/CD; database/app tooling; root; 1 Gbps | More expensive monthly; US/Canada locations rather than Brazil |
| 6 | **Locacloud** | Cloud Expert | 8 vCPU | 8 GB | 40 GB SSD | 4 TB | **R$49,90** | **Monthly billing confirmed**; quarterly R$149,70; semiannual R$299,40; annual R$598,80 | 8 vCPU/8 GB; Brazil; Windows/Linux; dedicated IPv4 | Only 40 GB storage; higher cost than several international alternatives |
| 7 | **VPSDime** | Linux6GB | 4 CPU | 6 GB | 30 GB SSD | Provider plan bandwidth | **R$36,46** | **Monthly** | Very low monthly price; multiple locations; root; many Linux images | Only 30 GB storage; backups extra; older/simple storage tier |
| 8 | **InterServer** | 4 slices Cloud Compute | 2 cores | 8 GB | 160 GB SSD | 8 TB; 10 Gbps shared | **R$62,49** | **Monthly** | Very flexible slice model; month-to-month; 160 GB; 8 TB | Only 2 CPU cores; higher price for the CPU available |
| 9 | **netcup** | VPS 1000-class configuration | 4 vCore | 8 GB | up to 256 GB NVMe | Included transfer | **~R$58,48–64,33** | Check current term/renewal | Excellent storage; strong European value; scalable | Europe latency; pricing/promotions change |
| 10 | **OVHcloud** | VPS-2 / current comparable tier | 4 vCPU-class | 8 GB | 75 GB NVMe | 1 Gbps-class | **~R$41,66–52,08** | Verify current checkout | Strong infrastructure; NVMe; broad regions | Current product lineup/pricing changes; less RAM/storage than top value options |
| 11 | **VSYS Host** | NVMe VPS 4C/6GB class | 4 vCPU | 6 GB | 120 GB NVMe | several TB | **~R$83,33–93,74** | Monthly available | NVMe; large disk; Linux/Windows; backups/snapshots | Significantly more expensive than Database Mart/ServerCheap |
| 12 | **HostMF** | Canada Pro 6GB | 4 vCPU | 6 GB | 50 GB NVMe | 1 Gbps; unlimited | **R$89.90** | Monthly | Windows/Linux; NVMe; root; Portuguese support; DDoS | Price high for 6 GB/50 GB; Canada rather than Brazil |
| 13 | **BlazeHosting** | VPS Brasil 8GB | 3 vCPU | 8 GB | 60 GB SSD SATA | 10 Gbps; unlimited | **R$89.99** | Monthly | Brazil/São Paulo; low latency; DDoS/Cloudflare; 10 Gbps | SATA storage; only 3 vCPU; more expensive than international options |
| 14 | **Upuai** | Pro | 4 vCPU | 4 GB | 50 GB | — | **~R$99** | Monthly | Brazil; PaaS-style workflow; managed PostgreSQL option; simple operations | 4 GB RAM; less raw control than a conventional VPS |
| 15 | **QNAX** | Plus | 4 dedicated vCPU | 8 GB | 60 GB NVMe | 1 Gbps | **R$109.90** | Monthly | Dedicated CPU; Brazil/São Paulo; NVMe; strong network | High price compared with international 8–10 GB options |
| 16 | **StayCloud** | Essential | 4 vCPU | 8 GB | NVMe | — | **~R$113.92** | Verify current billing | Brazil/São Paulo; 8 GB; NVMe | Price considerably higher for similar raw resources |
| 17 | **Namecheap** | Quasar-class VPS | 4 cores | 6 GB | 120 GB SSD | 3 TB | **~R$82,70** | Verify current term | Good storage; established provider; international infrastructure | Higher cost; US location; less RAM than value leaders |
| 18 | **cheapvps.co** | Platinum-class | 2 cores | 6 GB | 50 GB | 2 TB | **~R$116,96** | Monthly/plan dependent | Multiple European locations; Windows-oriented options | Expensive for the resources; not especially aligned with our Linux/Docker workload |
| 19 | **Locaweb** | VPS 8 GB | 4 vCPU | 8 GB | 200 GB SSD | Unlimited | **R$105.90 equivalent** | **24-month price; renewal R$145.90** | Brazil; 200 GB; Windows/Linux; Docker/PostgreSQL images; support in Portuguese | Long-term price is not monthly standalone; renewal is much higher |
| 20 | **Rubfy** | Cloud Avançado | 4 vCPU | 6 GB | 50 GB NVMe | Unlimited | **R$179.98** | Monthly | Brazil/São Paulo; Xeon; NVMe; DDoS; Windows/Linux | Very expensive for the resources |
| 21 | **Napoleon** | Dev-class VPS | 4 vCPU | 16 GB | 100 GB NVMe | Unlimited | **~R$195** | Monthly | High RAM; Brazilian infrastructure | High cost; CPU/storage value is weaker than international alternatives |
| 22 | **Paralela** | Pro | 4 vCPU | 8 GB | 100 GB SSD | Unlimited | **~R$199** | Monthly | Brazil; 8 GB/100 GB; SLA-oriented offer | Expensive for the resources |
| 23 | **ValueHost** | X1 Pro | 4 cores | 8 GB | 50 GB NVMe | — | **~R$229.90 renewal** | Promotional first term; renewal higher | Brazil; NVMe; conventional VPS | High renewal price; poor cost/resource ratio |
| 24 | **Audaks** | comparable 4C/6–8GB VM | 4 vCPU class | 6–8 GB | ~50–100 GB | Variable | **~R$176–240** | Verify current plan | Brazilian/managed-oriented alternatives | Insufficiently attractive versus lower-cost providers |
| 25 | **HostMF** | Canada 4GB/4vCPU Pro | 4 vCPU | 4 GB | 50 GB NVMe | 1 Gbps; unlimited | **R$72.90** | Monthly | NVMe; Windows/Linux; root | Better HostMF plans cost more; 4 GB RAM is limiting |
| 26 | **HostMF** | Canada Starter 6GB/4vCPU | 4 vCPU | 6 GB | 40 GB SSD | 250 Mbps; unlimited | **R$69.90** | Monthly | Lower-cost HostMF option; Windows/Linux | Less storage and network than Pro tier |
| 27 | **Click IP** | entry VPS class | 4 dedicated vCPU | 8 GB | 500 GB | 20 Mbps | **~R$699** | Monthly | Huge disk; corporate/local offering | Very high price; only 20 Mbps; poor fit for our budget |
| 28 | **LWS** | low-end VPS | varies | varies | SSD | 100 Mbps/unlimited class | **a partir de ~R$17,48** | Plan dependent | Very low entry price; France; Linux | Entry tier is too small for our multi-container target |
| 29 | **IKOULA** | VPS configurable | varies | varies | varies | 100 Mbps class | **variable** | Monthly options | France; Linux/Windows; DDoS; established provider | Exact comparable configuration/cost is less attractive for our target |
| 30 | **FreeVPS.edu.pl** | educational VPS | 4 cores | 4 GB | NVMe | 4 TB | **R$0** | Eligibility/educational restrictions | Free; useful for experiments | Not suitable as production infrastructure; eligibility and service limitations |

---

## Provider notes

### 1. Database Mart

**Site:** https://www.databasemart.com/

Current ordering portal now shows Basic Linux VPS at:
- 4 CPU cores
- 8 GB RAM
- 140 GB SSD
- 200 Mbps unmetered bandwidth
- 1 dedicated IPv4
- USA
- backup once every 4 weeks
- **R$50,72/mês** on the current ordering portal.

A July promotion page previously showed R$30,47/mês (55% off, compared with the then-listed regular price). That promotional price should no longer be used as the current monthly baseline.

**Pros**
- Exceptional resource/price ratio.
- 8 GB RAM is much more comfortable for PostgreSQL + API + Blazor + reverse proxy.
- 140 GB gives substantially more room for Docker images, database growth and future apps.
- 1-month selection is explicitly shown.

**Cons**
- US location.
- Virtualized/shared CPU environment.
- Promotional price should be rechecked before purchase.
- Backup frequency is not enough for a serious production database by itself.

### 2. ServerCheap

**Site:** https://servercheap.com/

The NVMe-KVM-10GB plan is:
- 4 vCPU
- 10 GB RAM
- 80 GB NVMe
- 4 TB transfer
- Dallas
- KVM
- 1 IPv4 + IPv6
- 10 Gbps DDoS
- 99.9% uptime
- **R$35,41/mês e cobrança mensal**.

**Pros**
- One of the best pure monthly price/resource combinations found.
- NVMe.
- 10 GB RAM.
- No long-term payment required on this plan.
- 7-day money-back guarantee.

**Cons**
- Dallas location.
- 80 GB is smaller than Database Mart's 140 GB.
- Shared VPS resources.

### 3. Locacloud

**Site:** https://locacloud.com.br/

Current published plans:
- Medium: 4 vCPU / 4 GB / 40 GB SSD / 1 TB / Windows or Linux — R$19.99/month.
- Expert: 8 vCPU / 8 GB / 40 GB SSD / 4 TB — R$49.90/month.
- Mega I: 8 vCPU / 16 GB / 40 GB SSD / 8 TB — R$69.90/month.

**Pros**
- Brazilian infrastructure.
- Very low entry cost.
- Windows/Linux.
- Good CPU allocation for the price.
- Excellent option to start small.

**Cons**
- Medium has only 4 GB RAM and 40 GB disk.
- Expert doubles RAM/CPU but retains only 40 GB disk.
- Medium's checkout billing period should still be confirmed separately; the Expert plan's monthly billing is confirmed by checkout.

### 4. Contabo

**Site:** https://contabo.com/en/vps/

Current Cloud VPS 4 checkout, with the user's screenshot dated 2026-10-01:
- 4 vCPU
- 8 GB RAM
- 100 GB SSD
- 200 Mbit/s
- unlimited traffic*
- **R$34,37/mês for 1 month**
- R$29,23/mês for 12 months
- R$27,50/mês for 24 months
- no setup fee.

**Critical pricing correction:** the previous version of this document incorrectly treated US$5.28 as the relevant monthly price. The checkout explicitly offers **1 Month at US$6.60/month**, so R$34,37/mês is the correct month-to-month baseline for comparisons. The R$27,50/mês figure is the 24-month prepaid option and must remain marked as a long-term discount.

The checkout summary for 24 months shows R$659,98 pré-pagos, confirming the R$27,50/mês equivalent.

**Pros**
- Excellent technical specification for the monthly price.
- 8 GB RAM + 100 GB storage.
- KVM.
- Monthly billing is explicitly available.
- 12- and 24-month terms provide additional discounts if desired.

**Cons**
- SSD rather than NVMe.
- Performance depends on the underlying shared host.
- 24-month pricing requires substantial upfront commitment.

### 5. Integrator

**Site:** https://www.integrator.com.br/plano-vps-icp

The user's checkout screenshot confirmed:
- VPS ICP Core
- 4 vCPU
- 6 GB RAM
- 100 GB NVMe
- root
- **R$44.90/month for Monthly**
- R$40.41/month Semestral
- R$33.68/month Annual
- R$29.90/month Biannual.

**Pros**
- Excellent ICP management ecosystem.
- Docker and multiple applications.
- GitHub/CI/CD integration.
- PostgreSQL/database tooling.
- SSL/domain tooling.
- Root.
- 1 Gbps network.
- Good option for hosting several projects.

**Cons**
- Monthly price is R$44.90.
- The R$29.90 figure requires 24 months.
- Servers are in the US/Canada rather than Brazil.
- Higher monthly cost than Database Mart/ServerCheap.

### 6. InterServer

**Site:** https://www.interserver.net/dock/interserver.html

Current 4-slice configuration:
- 2 cores
- 8 GB RAM
- 160 GB SSD
- 8 TB transfer
- 10 Gbps shared port
- root
- R$62,49/mês.

**Pros**
- Monthly billing.
- Large storage.
- 8 GB RAM.
- High transfer allowance.
- Slice-based scaling.

**Cons**
- Only 2 CPU cores at 4 slices.
- More expensive for CPU than the leading options.

---

## Infrastructure requirements for AI-Gateway

The selected VPS should comfortably run:

1. Reverse proxy / TLS
2. AI-Gateway API
3. Blazor Admin
4. PostgreSQL
5. Optional Redis
6. Health/monitoring components
7. Docker image cache
8. GitHub Actions deployment
9. Future personal applications

### Minimum target

- 4 vCPU
- 4 GB RAM
- 40 GB storage

### Preferred target

- 4 vCPU or more
- **8 GB RAM**
- **80–140 GB SSD/NVMe**
- root access
- Docker/KVM
- monthly billing
- automated backups or an external backup strategy

### Ideal for the multi-project VPS

- 4–8 vCPU
- 8–16 GB RAM
- 100+ GB NVMe/SSD
- good network
- snapshots/backups
- easy upgrade path

---

## Current decision matrix

| Requirement | Database Mart | ServerCheap | Locacloud Medium | Contabo | Integrator |
|---|---:|---:|---:|---:|---:|
| 4+ CPU | Yes | Yes | Yes | Yes | Yes |
| 8+ GB RAM | Yes | **Yes** | No | Yes | No |
| 80+ GB disk | **140 GB** | **80 GB NVMe** | No | **100 GB** | **100 GB NVMe** |
| Monthly billing | Yes | **Yes** | Verify | **Yes** | **Yes** |
| Low monthly cost | Good | **Excellent** | **Excellent** | **Excellent** | Good |
| Brazil location | No | No | **Yes** | No | No |
| Docker/root | Yes | **Yes** | Yes | **Yes** | **Yes** |
| Multiple projects | **Excellent** | **Excellent** | Limited | **Excellent** | **Excellent** |
| PostgreSQL | Yes | Yes | Yes | Yes | **Excellent tooling** |
| CI/CD | Yes | Yes | Yes | Yes | **Excellent tooling** |
| Storage headroom | **Excellent** | Good | Poor | **Excellent** | **Excellent** |

---

## Final position for future decisions

### Best low-cost Brazilian start
**Locacloud Medium — R$19.99/month advertised**

Use this if minimizing initial cost and keeping the server in Brazil are more important than having 8 GB RAM and large storage.

### Database Mart — current reference
**Database Mart Basic Linux — R$50,72/mês**

The current ordering portal shows 4 CPU cores, 8 GB RAM and 140 GB SSD at R$50,72/mês. A previous July promotion showed R$30,47/mês, but that should be treated as historical/promotional rather than the current baseline.

### Best monthly cost/resource candidate
**Contabo Cloud VPS 4 — R$34,37/mês**

The checkout explicitly offers a **1 Month** term at R$34,37/mês, with no setup fee, delivering 4 vCPU, 8 GB RAM and 100 GB SSD.

### Best monthly NVMe/RAM candidate
**ServerCheap NVMe-KVM-10GB — R$35,41/mês**

This is especially attractive because the provider explicitly states **paid monthly**, while delivering 4 vCPU, 10 GB RAM and 80 GB NVMe.

### Best storage capacity among the low-cost candidates
**Database Mart Basic Linux — R$50,72/mês**

The current ordering portal provides 4 CPU cores, 8 GB RAM and 140 GB SSD, making it attractive for multiple Dockerized applications where storage headroom matters.

### Contabo long-term discount
**Contabo Cloud VPS 4 — R$27,50/mês equivalente**

This remains the 24-month prepaid equivalent. It should be recorded separately from the month-to-month R$34,37/mês price.

### Best managed ecosystem / convenience
**Integrator ICP Core — R$44.90/month**

The value is primarily in the ICP management ecosystem, GitHub/CI/CD, Docker/app/database tooling and operational convenience—not in lowest raw VPS cost.

---

## Sources

- Integrator: https://www.integrator.com.br/plano-vps-icp
- Contabo: https://contabo.com/en/vps/
- ServerCheap: https://servercheap.com/
- Database Mart: https://www.databasemart.com/pricing
- Locacloud: https://locacloud.com.br/virtual-machines/
- InterServer: https://www.interserver.net/dock/interserver.html
- VPSDime: https://vpsdime.com/buy/linux6gb
- netcup: https://www.netcup.com/en/server/vps
- OVHcloud: https://www.ovhcloud.com/en/vps/
- VSYS Host: https://vsys.host/
- HostMF: https://hostmf.com.br/vps/canada
- BlazeHosting: https://blazehosting.com.br/vps
- Locaweb: https://www.locaweb.com.br/servidor-vps/
- Rubfy: https://www.rubfy.com.br/servidores
- Namecheap: https://www.namecheap.com/hosting/vps/
- Hostinger: https://www.hostinger.com/br/servidor-vps
- cheapvps.co: https://cheapvps.co/
- IKOULA: https://www.ikoula.com/en/vps
- LWS: https://www.lws.fr/serveur-vps
- FreeVPS: https://freevps.edu.pl/

**Last reviewed:** 2026-10-01
**Locacloud Expert billing correction:** checkout screenshot confirms R$49,90/month is a genuine monthly billing option; quarterly, semiannual and annual cycles are also available.
**Pricing correction:** Contabo Cloud VPS 4 month-to-month price confirmed at **R$34,37/mês** from checkout screenshot; R$27,50/mês is the 24-month prepaid equivalent.
**Repository:** marcosbrandi/AI-Gateway
**Purpose:** future VPS/provider selection decisions
