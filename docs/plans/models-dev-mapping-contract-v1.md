# Models.dev mapping contract — v1 proposal

**Workstream:** `docs/plans/models-dev-catalog-ingestion.md`  
**Decision gate:** M3 — Mapping decision  
**Status:** Approved — 2026-11-30  
**Source:** `models.dev`, combined `catalog.json?type=all` contract  
**Contract version proposed:** `1.0.0`  
**Scope:** Source identity, field allowlists, mapping, provenance, precedence, conflict and unmatched-record behavior. This is not an importer implementation or persistence schema.

## 1. Decision sought

Approve a deterministic, source-scoped mapping contract for the models.dev reference catalog. The contract must preserve source identity and provenance while remaining isolated from the AI-Gateway operational provider/model/offer system.

Approval of this document would settle the M3 mapping rules only. It would **not** authorize implementation, database entities/tables, migrations, API/UI changes, CI/CD changes, deployment jobs, recurring refresh, or changes to operational provider policy. Those remain separate gates and require the applicable explicit authorization.

## 2. Source and root contract

- Source identifier: the stable literal `models.dev`.
- Initial adapter input: one complete JSON object from `https://models.dev/catalog.json?type=all`.
- The response has two independent top-level maps: `providers` (provider records with nested provider-specific `models`) and `models` (independent model-definition records).
- Do not combine `api.json` and `models.json` as separate sources. The reviewed `catalog.json` is the combined input.
- Source map keys are identity-bearing values, not display labels. Preserve their exact case and text.
- The source contract version is a local adapter contract version, not a claim that models.dev publishes a formal schema version. Record the source fingerprint and adapter contract version for each validated run/snapshot.

The committed full snapshot and fixture manifests are the provenance authorities for their respective artifacts. Their counts must not be hard-coded as permanent catalog expectations.

## 3. Identity contract

All identities are scoped to the source.

| Record | Identity |
|---|---|
| Provider | `(SourceId, ExternalProviderId)` |
| Independent model definition | `(SourceId, ExternalModelId)` |
| Provider-specific model entry | `(SourceId, ExternalProviderId, ExternalProviderModelId)` |
| Canonical relationship | `(SourceId, CanonicalModelId)` resolving to an independent model key in the same source |

Rules:

1. `SourceId` is `models.dev` for this adapter.
2. For each provider, `providers.{providerKey}.id` must be a non-empty string and exactly equal `providerKey`.
3. For each provider-specific model, `providers.{providerKey}.models.{providerModelKey}.id` must be a non-empty string and exactly equal `providerModelKey`.
4. For each independent model, `models.{modelKey}.id` must be a non-empty string and exactly equal `modelKey`.
5. Never normalize, lowercase, rewrite, infer, or substitute IDs. Do not use display name, family, suffix, similarity, endpoint, package name, or vendor heuristics to join records.
6. Provider-specific model IDs are not independent model IDs. The same provider-model ID may occur under different providers without creating a collision.
7. The same external ID under different source IDs is a different identity.
8. A missing `canonical_model_id` is distinct from a present but unresolved value. Preserve both states.
9. Resolve a present `canonical_model_id` only by exact key lookup in the same snapshot's top-level `models` map. If no exact key exists, retain the raw value and mark the relationship unresolved; do not reject the whole snapshot solely for an unresolved optional canonical reference.
10. Independent model definitions with no provider-specific references remain valid independent source records.

## 4. Field allowlists

Only fields listed below may be mapped into the external reference-catalog domain. Fields not listed are not persisted by this adapter, even if present in the source.

### 4.1 Provider record

| Source field | Mapping | Rule |
|---|---|---|
| `id` | External provider ID | Required; must equal provider map key |
| `name` | Provider display name | Optional source metadata |
| `doc` | Provider documentation reference | Optional source metadata |

Explicitly excluded provider fields:

- `env`: environment-variable/credential configuration.
- `npm`: SDK/package integration configuration.
- `api`: API endpoint configuration.
- `models`: structural container only; its entries are mapped separately.

No provider endpoint, authentication scheme, credential name/value, SDK configuration, or operational discovery setting may be imported.

### 4.2 Independent model definition

Allowlist: `id`, `name`, `description`, `family`, `attachment`, `reasoning`, `tool_call`, `temperature`, `knowledge`, `release_date`, `last_updated`, `modalities`, `open_weights`, `limit`, `weights`.

The independent model definition owns only the metadata supplied in the top-level `models` map. Preserve nested source meaning and structure for allowed fields; do not derive operational compatibility or execution support from descriptive metadata alone.

### 4.3 Provider-specific model entry

Allowlist: `id`, `type`, `name`, `description`, `family`, `attachment`, `reasoning`, `tool_call`, `temperature`, `knowledge`, `release_date`, `last_updated`, `modalities`, `open_weights`, `limit`, `status`, `cost`, `canonical_model_id`.

Interpretation boundaries:

- `status` is source-provided reference metadata, not provider health, operational availability, enablement, deprecation policy, or routing eligibility.
- `cost` is source-provided reference metadata only. It must not populate or update `ProviderOffer`, internal economics, free/paid classification, quota, or routing cost.
- `canonical_model_id` is a source relationship hint with the exact-match semantics in §3. It is not a replacement for provider-specific model identity.
- The provider-specific entry remains a separate record from its linked independent model definition. Do not merge overlapping fields or let one record overwrite the other.

### 4.4 Nested values and JSON types

The nested-shape baseline is the models.dev v1 schema at source commit `b24ad09df7cea2ec83feb1ecbb414ed1b1b5bfdd` (2026-10-07), the latest `packages/core/src/schema.ts` revision returned by the repository history query through 2026-11-28. The schema file blob SHA is `eb51ccc5747a3f90491c0475e0da316a53770e19`. This is the schema evidence used for the 2026-11-27 catalog snapshot; it is not a claim that a future source revision cannot change.

#### `modalities`

A JSON object with exactly these recognized members:

| Member | Type | Constraints |
|---|---|---|
| `input` | Array of strings | Each item is one of `text`, `audio`, `image`, `video`, `pdf` |
| `output` | Array of strings | Same enum |

Both arrays are required whenever `modalities` is present. The object itself is optional on independent model metadata and required on provider-model records in the source v1 schema. Preserve array order and values; do not infer modalities from `attachment` or model type.

#### `limit`

A JSON object with these recognized members:

| Member | Independent model definition | Provider-specific model entry |
|---|---|---|
| `context` | Required number, >= 0 | Required number, >= 0 |
| `input` | Optional number, >= 0 | Optional number, >= 0 |
| `output` | Optional number, >= 0 | Required number, >= 0 |

No integer-only constraint is imposed by the source schema: these are JSON numbers with a non-negative constraint. Do not synthesize an omitted optional `input` or independent-model `output`.

#### `cost` (provider-specific model entry only)

The outer value is an optional object. Its recognized shape is:

| Member | Type | Required? | Constraints |
|---|---|---:|---|
| `input` | Number | Yes | >= 0 |
| `output` | Number | Yes | >= 0 |
| `reasoning` | Number | No | >= 0 |
| `cache_read` | Number | No | >= 0 |
| `cache_write` | Number | No | >= 0 |
| `input_audio` | Number | No | >= 0 |
| `output_audio` | Number | No | >= 0 |
| `context_over_200k` | Cost object | No | Same scalar members as Cost; no nested `context_over_200k` or `tiers` |
| `tiers` | Array of CostTier | No | Each tier follows the shape below |

Each `CostTier` is an object with all Cost scalar members above (required `input` and `output`; optional remaining scalar members) and a required `tier` object:

| `tier` member | Type | Required? | Constraints |
|---|---|---:|---|
| `type` | String literal | No | Only `context`; source schema defaults an omitted value to `context` |
| `size` | Integer number | Yes | >= 0 |

The source schema rejects duplicate `tier.size` values within one `tiers` array. The source API's provider-model output shape allows `context_over_200k` and `tiers`; the authored-input schema is not the API output contract and must not be substituted for it. All cost values remain source reference metadata only and must not populate operational offers or internal economics.

#### Validation-only provider-model member: `reasoning_options`

The source v1 schema uses `reasoning_options` to validate provider-model records, but this field is not in the approved persistence allowlist and must not be stored by this adapter. It must nevertheless be recognized for source-contract validation when present/required:

- It is an array of discriminated objects.
- `{ "type": "toggle" }` has no other members.
- `{ "type": "effort", "values": [...] }` requires an array whose entries are null or one of `none`, `minimal`, `low`, `medium`, `high`, `xhigh`, `max`, `default`. The source parser also converts the literal string `"null"` to null.
- `{ "type": "budget_tokens", "min"?: number, "max"?: number }` allows `min >= -1`, `max >= 0`, and requires `min <= max` when both are supplied.
- When provider-model `reasoning` is true, `reasoning_options` is required. When `reasoning` is false, it must be absent. A `cost.reasoning` value is invalid when `reasoning` is false.

The adapter validates these source semantics but does not persist `reasoning_options`. The source schema's default of `context` for an omitted `tier.type` is likewise not materialized into AI-Gateway's reference record: preserve the original absence.

#### `weights` (independent model definition only)

An optional array of objects. Each object has this recognized shape:

| Member | Type | Required? | Constraints |
|---|---|---:|---|
| `url` | String | Yes | Valid absolute URL |
| `label` | String | No | Non-empty when present |
| `format` | String | No | Non-empty when present |
| `quantization` | String | No | Non-empty when present |

The provider-model v1 schema does not define `weights`; do not import it from provider-specific entries. Preserve the full URL string and optional labels/format/quantization without deriving availability or download behavior.

#### Shared validation behavior

- Preserve the source JSON type for every allowed field. Do not coerce strings to numbers, numbers to strings, booleans to strings, or absent properties to fabricated defaults.
- All objects above use strict known-member schemas in the referenced source contract. The adapter's approved allowlist policy remains: unrecognized additive properties, including unknown nested members, are not persisted and may be ignored with field-name diagnostics. For the four recognized nested objects, validate every recognized member against the shapes above; do not persist unknown nested values.
- Optional properties may be absent. Absence means unknown/not supplied; it does not mean false, zero, empty string, empty array, or free.
- Explicit JSON `null` is not valid for these optional nested members unless a future source schema explicitly permits it; it must not be silently treated as absence.
- A present recognized nested property with an incompatible JSON type or invalid constraint rejects the candidate snapshot.
- The deterministic positive source fixture remains `catalog-v1/catalog.json`. The synthetic nested-shape fixture is `catalog-v1/nested-shapes-v1.json`; it is explicitly synthetic and is not represented as a live models.dev record.
- Negative nested-shape cases (wrong primitive types, missing required nested members, invalid modality enum, negative numbers, malformed URLs, duplicate tier sizes, and unknown nested members expected to be ignored with a diagnostic and never persisted) are required deterministic test cases when parser tests are implemented. They must be generated as synthetic mutations and never described as source observations.
## 5. Ownership and precedence

There is no cross-domain field precedence.

1. The external source owns only its allowlisted reference metadata inside its own source-scoped snapshot.
2. Manual provider registration and operational provider configuration remain independently owned by AI-Gateway.
3. Provider discovery owns operational discovered-model observations.
4. Offer discovery owns runtime offer/economics observations.
5. Health, quota, credentials, protocol execution evidence, enablement, AUTO eligibility, and routing policy remain operationally owned.
6. A field with a similar name in two domains does not imply shared ownership or synchronization.
7. Provider-specific model metadata and independent model metadata remain separate, even where both contain overlapping properties such as `name`, `family`, `modalities`, or `limit`.
8. Within models.dev, a newly validated complete snapshot supersedes the prior active source snapshot as a whole through the already specified atomic publication policy. Prior snapshots and provenance remain historical; partial field-level patching is not used.
9. A failed or rejected snapshot never supersedes the active snapshot. A missing record in a valid complete snapshot means it is no longer present in the current source snapshot; it does not authorize deletion or disabling of operational AI-Gateway records.

## 6. Conflict and invalid-record policy

Reject the candidate snapshot before publication if any of the following occurs:

- The JSON root is not an object or required root maps `providers` or `models` are missing or have incompatible types.
- A provider, independent model, or provider-specific model identity is missing, empty, has an incompatible type, or does not exactly match its containing map key.
- Duplicate JSON object property names make identity interpretation ambiguous. The parser must detect duplicates rather than silently accepting last-value-wins behavior.
- Two records within the same identity scope resolve to the same identity with conflicting content.
- An allowlisted field is present with an incompatible JSON type or malformed known nested structure.
- A required source-contract condition or supported contract version is not met.

Additional handling:

- A present but unresolved canonical model reference is retained and reported; it is not a duplicate identity and does not by itself invalidate the snapshot.
- A missing canonical reference is retained as missing and reported separately from unresolved references.
- An unreferenced independent model is retained.
- Unknown additive optional fields are ignored and reported by field name/count, not treated as a conflict.
- No last-write-wins, arbitrary ordering, display-name winner, or heuristic conflict resolution is permitted.
- Empty snapshots, suspicious population reductions, and last-known-good behavior follow the already approved rules in plan §17.4. This mapping decision does not weaken or replace those safeguards.

## 7. Provenance requirements

Every validated source run/snapshot must be traceable to source ID (`models.dev`), requested and final URL, UTC retrieval timestamp, HTTP status/content type, original byte count/SHA-256, adapter contract version, schema/shape fingerprint, validation outcome/diagnostics, provider/model/provider-model counts, missing/unresolved canonical-reference counts, publication timestamp/outcome (separate from retrieval time), snapshot identity/hash, and previous active snapshot reference where applicable.

Do not persist full raw response bodies indefinitely. The committed offline seed and its manifest remain the reproducible bootstrap artifact defined in plan §17.12.

## 8. Deterministic mapping test matrix

When the adapter is implemented under its separate authorization, deterministic tests must prove:

| Case | Expected result |
|---|---|
| Exact provider map key equals provider `id` | Accepted |
| Provider map key differs from provider `id` | Reject candidate snapshot |
| Exact provider-model map key equals entry `id` | Accepted |
| Provider-model map key differs from entry `id` | Reject candidate snapshot |
| Exact independent-model map key equals model `id` | Accepted |
| Independent-model map key differs from entry `id` | Reject candidate snapshot |
| Canonical ID exactly matches an independent-model key | Link within same source |
| Canonical ID absent | Preserve missing state |
| Canonical ID present but unmatched | Preserve raw ID and unresolved state |
| Same canonical ID under another source only | Do not resolve across sources |
| Independent model has no provider reference | Preserve independent model |
| Provider and model records share display name but IDs differ | Keep separate; no name join |
| Same provider-model ID appears under two providers | Keep both provider-scoped entries |
| Unknown additive optional field | Ignore for mapping; emit diagnostic |
| Optional allowlisted field absent | Preserve unknown/absent; no default |
| Allowlisted field has incompatible type | Reject candidate snapshot |
| Duplicate identity/property collision | Reject candidate snapshot |
| Source `env`, `npm`, `api` fields change | No operational configuration change |
| Source `status` or `cost` changes | No operational status/economics/AUTO change |
| Provider is absent from models.dev | Manual provider registration/discovery remains unaffected |

The real fixture in `docs/plans/validation/fixtures/models-dev/catalog-v1/` remains the source-derived positive/edge-case fixture. Malformed, duplicate-property, incompatible-type, and other negative cases must be explicitly synthetic and must never be described as observations from the live source.

## 9. Explicit non-goals

This proposal does not define literal database table/entity names, EF mappings, migrations, indexes, repository interfaces, application services, HTTP endpoints, Admin UI, bootstrap executable, CI service containers, deployment packaging, scheduled refresh, or runtime integration.

It does not authorize importer code or changes to operational providers, discovered models, offers, credentials, health, quota, internal economics, free classification, protocol eligibility, or AUTO/routing policy.

## 10. Approval record

- **Decision:** Approved by the user on 2026-11-30
- **Status:** Approved — M3 mapping decisions accepted
- **Approver:** User
- **Approval scope:** The source-scoped identity, top-level field allowlists, ownership/precedence, canonical-reference handling, conflict policy, provenance requirements, and deterministic test strategy in this document.
- **Implementation authorization:** Granted by the user on 2026-11-30 after M3 approval and completion of the nested-shape specification. Scope: implement the approved models.dev ingestion workstream on its designated implementation branch while preserving every source/operational boundary in this contract. This does not authorize production migration execution, GHCR publication, deployment, or credential-dependent real-world validation.
- **Nested-shape specification:** completed in §4.4 from the models.dev v1 schema revision `b24ad09df7cea2ec83feb1ecbb414ed1b1b5bfdd`; schema blob `eb51ccc5747a3f90491c0475e0da316a53770e19`.
- **Synthetic positive fixture:** `docs/plans/validation/fixtures/models-dev/catalog-v1/nested-shapes-v1.json` covers nested optional members not all represented by the source-derived fixture. It is explicitly synthetic.
- **Remaining implementation prerequisite:** deterministic parser tests must exercise the positive fixtures and synthetic negative mutations listed in §4.4. These tests are implementation work and have not been run or claimed complete.
- **Implementation outcome:** the Application-layer parser and ingestion pipeline implement this contract. The retained synthetic nested-shape fixture is exercised by the Application parser tests on the consolidated reconciliation branch. Exact-HEAD CI for the new reconciliation commit remains pending.
