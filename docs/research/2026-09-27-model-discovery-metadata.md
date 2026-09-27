# Research Update — 2026-09-27 — OpenAI-compatible model metadata contract

The model discovery foundation now distinguishes explicit model metadata from provider-level classification fallback.

## Runtime discovery contract

For OpenAI-compatible `/models` responses, the Gateway reads:

- `capabilities[]`: reasoning, coding, vision, tools/tool-calling, streaming, JSON/structured output, embeddings;
- `architecture.input_modalities[]`: `image` implies Vision.

An explicit capability array is authoritative even when it contains only the baseline chat capability.

## Economics remain separate

A `pricing` object in the model record is not sufficient to classify the model as `Paid`.

The model catalog therefore keeps:

- capability metadata;
- pricing class;
- allowance type

as separate signals.

Provider/account economics remain the source for free/paid routing classification unless the Gateway later receives an explicit, trustworthy model-specific economics signal.

## Synchronization behavior

Existing catalog records now preserve whether their classification came from explicit discovery metadata.

- explicit discovery metadata -> use discovered capability metadata;
- no discovery metadata -> use the provider classifier;
- when a model later stops exposing explicit metadata, the synchronizer returns authority to the provider classifier.

This avoids treating a previous discovery result as permanently authoritative.

## Contract coverage

The test suite now covers:

1. combined reasoning/coding/vision/tools/streaming/JSON/embeddings capability parsing;
2. `architecture.input_modalities=image` Vision detection;
3. pricing metadata not implying Paid economics;
4. missing metadata allowing provider-classifier fallback;
5. explicit chat-only metadata remaining authoritative.

## Architectural conclusion

The runtime model catalog can now distinguish:

`model capability metadata` → what the upstream says the model can do

from

`provider/account economics` → how this Gateway may use that model through a particular provider.

This distinction is required before implementing AUTO candidate ranking.
