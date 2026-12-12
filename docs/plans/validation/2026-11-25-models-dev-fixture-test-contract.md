# Models.dev catalog fixture and deterministic-test contract

**Date:** 2026-11-25  
**Workstream:** `docs/plans/models-dev-catalog-ingestion.md`  
**Status:** Representative fixture, provenance manifest and deterministic fixture-integrity tests delivered on 2026-11-27. Synthetic negative parser cases and importer tests remain deferred.  
**Scope:** Fixture selection, provenance, deterministic test expectations. No importer or runtime implementation.

## 1. Purpose and boundaries

This document records the contract used to select and validate the representative source fixture. The fixture, manifest and deterministic fixture-integrity tests have since been delivered; see plan §17.11 for exact artifacts and hashes.

It is not an importer specification or a persistence schema. Parser negative/compatibility tests and importer behavior remain deferred; illustrative or synthetic cases are not source observations.

The external catalog remains reference data. It must not create or update operational providers, provider credentials, provider-discovered models/offers, internal economics, quota, health, free classification, protocol eligibility, or AUTO policy.

## 2. Selected source and evidence baseline

Use exactly one source response for the initial fixture:

- Requested URL: `https://models.dev/catalog.json?type=all`
- Source identity: `models.dev`
- Source contract: combined catalog response, versioned locally as fixture contract `1.0.0`
- Selection rationale: the approved M2 analysis records that `catalog.json` is the exact combined union of `api.json` and `models.json`. Do not ingest or fixture the component endpoints as additional sources for this initial contract.

The complete M2 capture recorded:

| Population | Full-capture count |
|---|---:|
| Providers | 326 |
| Independent model records | 643 |
| Provider-specific model records | 10,021 |
| Provider-specific records with `canonical_model_id` | 8,564 (85.46%) |
| Provider-specific records without `canonical_model_id` | 1,457 |
| Distinct canonical IDs | 669 |
| Distinct canonical IDs not resolving to an independent model key | 66 |
| Provider-model records affected by unresolved canonical IDs | 94 |
| Independent model records not referenced by provider-specific records | 40 |

All provider, provider-model and independent-model map keys matched their corresponding record IDs in the captured source. These figures describe the full M2 capture, not the smaller representative fixture. Fixture counts must be measured from the checked-in fixture and recorded separately.

The source capture archive was validated against its manifest as recorded in plan §17.1. The exact response byte counts, response hashes, retrieval timestamp and selected source record IDs must be copied from that original manifest when finalizing the fixture provenance. Do not reconstruct or estimate them from this document.

## 3. Fixture artifact layout

Proposed checked-in layout:

```text
docs/plans/validation/fixtures/models-dev/catalog-v1/
  catalog.json
  manifest.json
```

- `catalog.json` is a deliberately minimized, representative subset of the original combined response.
- Each included provider/model/provider-model object must be copied from the original capture without changing source values. Formatting/whitespace may be normalized by a deterministic JSON serializer; semantic fields and JSON value types must remain unchanged.
- Preserve the original source map keys and each record's own ID. Do not rename IDs, normalize case, synthesize canonical links, or join by display name.
- Include only the minimum parent/container structure required to retain each selected source record and its original relationships.
- Do not commit the complete multi-megabyte source payload. The manifest links the subset to the exact full-response capture using source response SHA-256 and selected source identifiers.
- The fixture is immutable once reviewed. A changed source shape or a materially changed selection requires a new fixture version and review; do not silently replace `catalog-v1`.

## 4. Required real-source cases

The fixture selection must include actual records demonstrating each case below. Record the exact source IDs and JSON paths in `manifest.json`.

1. At least one provider with provider-specific model entries.
2. At least one provider-specific entry with a `canonical_model_id` that resolves to a key in the independent-model map.
3. At least one provider-specific entry with no `canonical_model_id`.
4. At least one provider-specific entry whose `canonical_model_id` is present but does not resolve to an independent-model key.
5. At least one independent model record that is not referenced by any provider-specific entry.
6. At least one provider with multiple provider-specific model entries, to prove that provider identity and model identity remain distinct.

If an exact case cannot be found in the verified original payload, do not manufacture it inside the real-source fixture. Record the gap and cover the parser/reconciliation behavior with a separately named synthetic test payload; the real-source coverage gate for that case remains open.

The fixture must retain the actual source representation for null and optional values that occur in selected records. It must not invent a null merely to create coverage.

## 5. Identity and parsing invariants

Deterministic fixture tests must establish all of the following:

- Provider identity is scoped by source and external provider ID.
- Independent model identity is scoped by source and external model ID.
- Provider-model identity is scoped by source, external provider ID and external model ID.
- A `canonical_model_id` is optional. Missing is represented as missing/unknown, not replaced with the provider-specific model ID.
- A present canonical ID is retained even when it does not resolve to an independent model record.
- A resolved canonical reference is linked only by the explicit source ID; never by display name, family, suffix, similarity, or inferred provider ownership.
- Independent model records without provider references remain represented as independent source records.
- Map key and record ID equality is checked for every selected provider, independent model and provider-model record.
- Unknown optional fields do not cause accidental source-data loss or silent type coercion. The adapter's explicit allowlist/compatibility behavior is tested separately from fixture fidelity.
- Parsing is deterministic and offline: no live HTTP request, wall-clock dependency, random selection, environment-specific source mutation, or external service is used by fixture tests.

## 6. Synthetic negative/compatibility payloads

Keep synthetic cases in test source/builders or separate clearly named files. Never merge them into `catalog.json` or report them as source observations.

At minimum, synthetic tests should cover:

- malformed and truncated JSON;
- wrong JSON root type and incompatible required-field types;
- missing required fields;
- null and absent optional fields;
- additive unknown optional fields;
- duplicate provider IDs, independent model IDs and provider-model identities;
- a provider-model entry with an unresolved canonical ID;
- same external IDs under two different source identities;
- misleading equal display names with different source IDs, proving no name-based join;
- empty populations and suspicious population reductions;
- a valid fixture followed by a rejected payload, proving the last-known-good snapshot is not replaced (when importer tests are later implemented).

Negative payloads should be minimal and deterministic. Each test must state whether it tests JSON parsing, source-contract validation, identity resolution, snapshot validation, or persistence/reconciliation; do not conflate those layers.

## 7. Provenance manifest contract

The checked-in `manifest.json` must contain:

| Field | Requirement |
|---|---|
| `manifestVersion` | Version of the manifest shape |
| `fixtureContractVersion` | `1.0.0` for this initial contract |
| `source.id` | `models.dev` |
| `source.requestedUrl` | Exact requested `catalog.json?type=all` URL |
| `source.finalUrl` | Final URL after redirects, from original capture |
| `source.retrievedAtUtc` | Original retrieval timestamp in UTC |
| `source.httpStatus` / `source.contentType` | Original response metadata |
| `source.byteCount` / `source.sha256` | Exact original response byte count and SHA-256 |
| `source.captureArtifact` | Name/version of the verified M2 archive/manifest used |
| `fixture.path` | Relative path to `catalog.json` |
| `fixture.byteCount` / `fixture.sha256` | Exact checked-in fixture byte count and SHA-256 |
| `fixture.counts` | Actual provider, independent-model and provider-model counts in this fixture |
| `fixture.selectedRecords` | Exact source IDs and JSON paths selected for each required real-source case |
| `fixture.selectionMethod` | Deterministic, reviewable selection/extraction procedure |
| `validation` | Full source JSON parse, fixture JSON parse, source-to-fixture fidelity and independent hash verification results |

Use the accompanying `models-dev-catalog-fixture-manifest.template.json` as the field template. Null values in that template are intentional placeholders, not evidence. Do not mark provenance complete until the exact original capture metadata and checked-in fixture hashes have been populated and independently verified.

Do not include credentials, request headers containing secrets, raw API keys, or full raw payloads in the manifest.

## 8. Fixture delivery status and remaining test work

- [x] Original verified M2 archive/manifest was used.
- [x] The single combined source response was selected; component endpoint payloads were not duplicated.
- [x] Full original source JSON was parsed before extraction.
- [x] Required real-source edge cases in §4 were selected and recorded in the checked-in manifest.
- [x] Fixture preserves source values, IDs, map keys and explicit relationships.
- [x] Fixture JSON parses and is small enough for ordinary repository review.
- [x] Original response and fixture byte counts/SHA-256 values were independently verified.
- [x] Manifest contains provenance and actual fixture counts.
- [x] Fixture-based deterministic tests cover parsing and the selected identity/canonical-reference invariants.
- [ ] Synthetic negative parser/compatibility tests cover §6. These are deferred to source adapter implementation and remain separate from the real-source fixture.
- [x] Fixture tests run offline and deterministically.
- [x] Review confirms no display-name join, guessed canonical ID, price import, or operational-provider mutation is implied.

The checked-in fixture has 1 provider, 2 independent models and 9 provider-model records. Its SHA-256 is ec07cfa57b16ce2ab2de774d6d3a7a2b321b7346c179d5f9fe142d26c82f1afc. Full-capture hashes are recorded in plan §17.1/§17.11.

## 9. Explicit non-goals and next gate

This contract does not implement the parser, importer, entities, migrations, database constraints, distributed lease, snapshot publication, Admin API/UI, CI service container, bootstrap job, or runtime behavior.

The real fixture, manifest and deterministic fixture-integrity tests are delivered. The remaining gate is just-in-time M0 baseline revalidation (including local worktree confirmation), followed by separately authorized importer implementation. Parser negative cases listed in §6 remain future adapter tests.
