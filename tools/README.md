# Tools

Repository tooling and bootstrap assets. Nothing here is part of the runtime
application.

| Directory | Purpose |
|---|---|
| [seed/](seed/README.md) | The bootstrap provider catalog (`providers.json`) and its JSON schema |
| [research/](research/) | PowerShell scripts and captured data for scanning free/OpenAI-compatible providers |

## research/

| File | Purpose |
|---|---|
| `capture-models-dev.ps1` | Captures the models.dev catalog |
| `scan-freellm.ps1` / `compare-freellm.ps1` / `test-freellm-diff.ps1` | Scan and diff free-LLM sources |
| `freellm-latest.json` | Latest captured free-LLM snapshot |
| `sources.json` / `sources.schema.json` | Research source definitions and their schema |

These scripts support research and are validated in CI; they do not call the Gateway.
