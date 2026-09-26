# Provider and Model Discovery

## Provider model

Providers are configuration-driven.

A standard OpenAI-compatible provider should be registerable without code deployment.

Provider configuration includes:
- Name
- Base URL
- Protocol
- Authentication type
- Provider credential reference
- Models endpoint
- Chat endpoint
- Responses endpoint
- Discovery enabled
- Provider enabled

Protocol-specific adapters are reserved for providers that do not implement a supported common protocol.

## Discovery flow

```text
Provider configuration
        |
        v
Provider discovery endpoint
        |
        v
Discovered model catalog
        |
        v
Capability / pricing / policy classification
        |
        v
Health / quota state
        |
        v
Routing candidates
```

## Core rule

> **Known providers are bootstrap data; models are discovered dynamically.**

A provider may disappear, add models, or retire models without requiring a deployment.

## Interfaces

The application is expected to expose abstractions equivalent to:

```csharp
public interface IProviderDiscovery;
public interface IProviderClient;
public interface IModelCatalog;
public interface IModelRouter;
public interface IFallbackPolicy;
public interface IHealthTracker;
public interface IQuotaTracker;
public interface ISecretStore;
```

Exact contracts will be defined during implementation.
