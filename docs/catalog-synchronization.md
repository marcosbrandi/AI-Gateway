# Catalog Synchronization

## Principle

Provider configuration is the manual bootstrap boundary. Model capabilities, offers, availability, and runtime observations should be discovered and refreshed automatically whenever the provider exposes enough information.

During the validation phase, synchronization is intentionally **manual-first**.

## Current flow

```
Admin action
    |
    +--> ModelCatalogSynchronizer
    |
    +--> OfferCatalogSynchronizer
              |
              +--> generic discovery
              +--> provider-specific discovery
```

The synchronizers reconcile discovered state with PostgreSQL:

- new models/offers are added;
- existing records are updated;
- disappeared records are marked unavailable;
- returning records are reactivated;
- stable identities prevent duplicate records.

Automatic background offer synchronization is currently opt-in. This lets the project validate discovery behavior and reconciliation before introducing unattended execution.

## Future automation

The same application contracts can later be invoked by:

1. a scheduled hosted service;
2. an administrator workflow;
3. an intelligent agent.

An agent should request a synchronization operation through the application contract rather than manipulating persistence directly. The agent may eventually decide **when** and **why** to investigate a provider, while deterministic discovery adapters remain responsible for extracting and validating provider data.

Potential future agent responsibilities:

- detect stale provider metadata;
- request a provider rescan;
- identify newly discovered models;
- compare economics changes;
- flag conflicting or low-confidence research evidence;
- request deeper provider-specific investigation.

Agents should not directly promote unverified research claims into operational routing data. Discovery, validation, and runtime observation remain separate stages.
