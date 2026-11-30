# M6 — Manual provider registration and discovery

**Date:** 2026-11-27  
**Baseline:** `9e2e799701a646e3f4759c0193a7ae08d179dd6f`  
**Branch:** `feature/models-dev-catalog-m6`

## Objective

Prove that a provider not present in the external models.dev catalog can still be registered manually and discovered through the ordinary provider-specific discovery pipeline.

## Design

- Operational provider registration remains an Admin-controlled operation.
- The shared `ProviderDefinitionMapper` remains the single mapping path for manual Admin registration and JSON seed loading.
- `IProviderRegistry` and `IProviderDiscovery` remain the runtime abstractions.
- External catalog membership is neither a prerequisite nor an authority for operational provider registration.
- External catalog ingestion must not create, enable, configure, or discover operational providers.

## Test added

`ManualProviderDiscoveryIsolationTests.Provider_absent_from_external_catalog_can_be_manually_registered_and_discovered`:

1. Reads the checked-in representative models.dev fixture.
2. Asserts `manual-only-provider` is absent from its provider map.
3. Creates a provider using `ProviderDefinitionMapper`, with discovery explicitly enabled.
4. Registers it in the normal in-memory provider registry.
5. Runs `OpenAiCompatibleProviderDiscovery` with deterministic fake credentials and HTTP.
6. Verifies the model is returned with the manually registered provider ID and that the expected endpoint and bearer credential were used.

The existing `ProviderCreateEndpointTests.PostProvider_persists_provider_and_refreshes_registry` independently verifies the Admin create endpoint persists a provider and makes it visible in the registry.

## Scope and limits

This is deterministic adapter-level validation; it does not contact a live upstream and does not prove importer isolation. The external catalog importer does not yet exist. A separate importer test is required later to prove that source publication never creates or enables operational providers.

## Validation state

- [x] Test source added.
- [ ] Build and full test suite on CI.
- [ ] Review CI result for the exact implementation commit.
- [ ] Update M6 status only after CI passes.

The remote repository connection cannot inspect the user's local worktree. No local clean/synchronized claim is made.
