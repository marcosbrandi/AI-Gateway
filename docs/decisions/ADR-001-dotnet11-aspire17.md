# ADR-001 — .NET 11 and Aspire 17 Baseline

- **Status:** Implemented
- **Decision date:** 2026-11-25
- **Scope:** Global technology baseline for AI-Gateway
- **Origin:** User-approved project direction; applied in `integration/consolidated`
- **Supersedes:** Earlier .NET 10 baseline
- **Implementation evidence:** `integration/consolidated` at snapshot SHA `9e2e799701a646e3f4759c0193a7ae08d179dd6f`

## Context

The project baseline was changed from .NET 10 to .NET 11 and from the earlier Aspire package line to Aspire 17. This decision must be reflected consistently in project configuration, central package versions, CI and repository documentation.

## Decision

- Target .NET 11 (`net11.0`).
- Pin the SDK baseline to `11.0.100` in `global.json`, with the configured feature-band roll-forward policy.
- Use .NET Aspire 17 packages (`17.0.0`) for local orchestration.
- Use the corresponding .NET 11 Microsoft packages where required.
- Do not introduce .NET 10 as a new project baseline without an explicit compatibility decision.

## Implementation evidence

At the recorded consolidated SHA:

- `global.json` specifies SDK `11.0.100`.
- `Directory.Build.props` specifies `net11.0`.
- `Directory.Packages.props` specifies Aspire `17.0.0` and Microsoft packages `11.0.0`.
- `.github/workflows/build.yml` installs .NET `11.0.x`.
- `docs/project-status.md` identifies .NET 11 / Aspire 17 as the consolidated target.

Revalidate the live branch and these files before treating this snapshot as current implementation evidence.
