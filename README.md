# AI Gateway

AI-Gateway is an OpenAI-compatible AI gateway that provides one stable API while dynamically discovering, classifying, routing and failing over across upstream AI providers.

## Repository memory

- Global repository memory and governance: [main/README.md](https://github.com/marcosbrandi/AI-Gateway/blob/main/README.md) and [main/docs/governance](https://github.com/marcosbrandi/AI-Gateway/tree/main/docs/governance).
- Current implementation status: [docs/project-status.md](docs/project-status.md).
- Auth-Gateway integration plan: [docs/plans/auth-gateway-integration.md](docs/plans/auth-gateway-integration.md).
- Security invariants: [docs/security.md](docs/security.md).

## Branch purpose

feature/auth-gateway-integration isolates the work required for AI-Gateway to consume the central [Auth-Gateway](https://github.com/marcosbrandi/Auth-Gateway) identity service.

This feature branch is based on integration/models-dev-catalog-reconciliation at PR #29's head. It is intentionally separate from PR #29's Models.dev catalog and Playground reconciliation scope. Its review is intended to remain stacked on that integration baseline until the repository owner decides how the branches should be consolidated.

## Integration direction

- Auth-Gateway owns central identity, upstream identity federation and OIDC authentication.
- AI-Gateway owns its local user record, Admin role, activation state, business authorization and all AI Gateway data.
- A central identity is mapped by the exact (iss, sub) pair to a local AdminUser.Id GUID.
- Email is profile data, never an identity-linking key.
- The browser integration uses the reusable Auth-Gateway BFF libraries; each consumer owns its BFF instance, session persistence and local authorization.
- Gateway API keys and upstream AI-provider credentials remain separate from interactive user authentication.

See the integration plan for implementation phases, migration rules and unresolved consumer policies.
