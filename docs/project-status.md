# AI-Gateway — M6 Project Status

**Last updated:** 2026-11-30  
**Owning branch:** `integration/models-dev-catalog-m6`  
**Pull request:** [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) — open, Draft  
**Target branch:** `integration/consolidated`  
**PR #14 recorded base SHA:** `9e2e799701a646e3f4759c0193a7ae08d179dd6f`  
**Live target HEAD at reconciliation:** `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`

The target branch advanced after PR #14's recorded base snapshot. Re-evaluate the merge base and diff before any future review/integration. Do not rebase, retarget, merge or synchronize branches implicitly.

## M6 scope

M6 proves that manual operational provider registration and discovery do not require membership in the external models.dev reference catalog.

The new deterministic test, `ManualProviderDiscoveryIsolationTests.Provider_absent_from_external_catalog_can_be_manually_registered_and_discovered`, does the following:

1. Reads the checked-in representative models.dev fixture and confirms `manual-only-provider` is absent.
2. Creates the provider through the shared `ProviderDefinitionMapper`, the same mapping path used by manual Admin registration and JSON seed loading.
3. Registers it in the ordinary in-memory provider registry.
4. Executes the normal `OpenAiCompatibleProviderDiscovery` adapter with deterministic fake credentials and HTTP.
5. Verifies the model is returned under the manually registered provider ID and that the expected endpoint and bearer credential were used.

The existing `ProviderCreateEndpointTests.PostProvider_persists_provider_and_refreshes_registry` independently covers persistence and registry refresh for the manual Admin create endpoint.

## Scope boundaries

- External catalog membership is neither a prerequisite nor an authority for operational provider registration.
- M6 does not change the operational provider pipeline.
- It does not implement the external catalog importer or prove importer isolation; a separate future importer test must establish that publishing an external snapshot never creates or enables operational providers.
- No live upstream provider, credentials, deployment or production operations are used.

## Validation state

- [x] Deterministic test source added.
- [x] M6 scope and validation boundary documented.
- [ ] Exact-head CI for current PR #14 head `6babc96a35642e3af907adb4af18087b8c0cd8ac` — no exact-head workflow run was verified during the 2026-11-30 reconciliation.
- [ ] No workflow run was found for original test commit `062f460dc55a07f20213d6ae1ac2c204529ee8d4`.
- [ ] Review CI result for the updated documentation head before claiming the branch is validated.

Build #1134 and other earlier consolidated-branch runs do not validate this PR head. Report CI only for the exact SHA it tested.

## Next safe step

Verify the exact PR #14 head and base relationship, then obtain the required CI result for the current head. Do not expand M6 into importer work or operational provider changes.

## Global memory

The canonical global repository memory is `main/README.md`; governance and the required documentation synchronization process live in `main/docs/governance/`. PR #19 is merged. Use the live `main/README.md` and `main/docs/governance/` as the canonical global authority.
