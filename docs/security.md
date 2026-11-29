# Security

## Two credential domains

The Gateway has two different credential classes.

### Gateway API keys

Used by clients such as VS Code:

```text
Authorization: Bearer agw_xxx
```

Users can:
- create
- rename
- rotate
- revoke

The secret is shown only at creation time.

### Provider credentials

Used by the Gateway to call upstream providers.

Provider credentials:
- remain server-side;
- are never returned to the browser;
- are never included in exports;
- are referenced through a secret-storage abstraction;
- are never exposed through the public Gateway API.

## Admin authentication

The Admin UI uses cookie-based authentication.

Initial external identity providers:
- Google
- GitHub

The identity of an administrator is separate from the Gateway API key used by data-plane clients.

## Security rules

1. Never log provider API keys.
2. Never return provider credentials through Admin APIs.
3. Never export secrets in portable configuration packages.
4. Keep Gateway API keys separate from provider credentials.
5. Apply least privilege to provider configuration and administrative actions.
6. Treat upstream prompts and responses according to each provider's privacy policy.

## Credential encryption master key

Provider credentials are encrypted at rest with the credential encryption master key. The key is never stored in PostgreSQL or returned to the Admin UI.

### Development

Development may load the key from ASP.NET Core User Secrets using:

`CredentialEncryption:MasterKey`

The environment variable `AI_GATEWAY_CREDENTIAL_MASTER_KEY` takes precedence when supplied.

### Production

Production requires the master key to be supplied through the environment variable:

`AI_GATEWAY_CREDENTIAL_MASTER_KEY`

The API fails fast during startup when the production environment does not contain this variable. The production Docker Compose file also requires the variable before the API container can be configured.

Do not commit the production value to `.env`, `appsettings*.json`, source code, or documentation. Supply it through the deployment secret-management mechanism. A production deployment must use a stable secret: changing the master key makes previously encrypted provider credentials undecryptable.

The current consolidation phase validates only the configuration contract. Real production secret provisioning and deployment remain deferred to Group 3.


## Approved multi-user security target — not yet implemented

The current implementation predates the multi-user ownership model below. This section is the approved target and must not be interpreted as evidence that the required entities, migrations or enforcement are already present.

### Identity and privilege boundaries

- The master administrator is configured by `AdminUser:Email`; compare normalized email case-insensitively and require a verified email from the identity provider.
- Public registration always creates an ordinary active user. It cannot set Admin status.
- The master cannot be demoted or deactivated through the UI. The master may promote ordinary users through the simple `IsAdmin` flag.
- Link external identities by stable `(provider, subject)`, never by matching email alone.
- Admin browser authentication and Gateway API-key inference authentication are separate security domains. A Gateway API key identifies its owner for inference and never grants Admin privileges.

### Gateway API key ownership

Every Gateway API key is owned by one user. Existing keys must be migrated to the master while preserving identifiers, hashes, prefixes, status and timestamps. New keys belong to the user who creates them. Display the full secret only once at creation and persist only a secure hash. All key-management operations must enforce ownership; Admin access must not silently turn a user's key into another user's credential.

### User-owned upstream credentials

Provider credentials are distinct from Gateway API keys and authentication-provider identities. Each upstream credential belongs to a user and is encrypted at rest. Enforce one active credential per `(UserId, ProviderId)`; replacement rotates the credential for that owner/provider pair. The API and browser must never return plaintext provider secrets after creation.

Before migrating existing global `ProviderCredential` rows to the master, inventory the actual persisted records and verify provenance. Preserve encryption and operational metadata; do not infer ownership from provider ID alone once user ownership exists.

Provider homologation and registration are Admin-only. Ordinary users may add credentials only for already homologated providers. Provider approval, operational enablement, credential readiness, health and quota are distinct states. A newly registered credential makes models visible to its owner immediately but is not proof that upstream authentication or execution works.

### Isolation and request context

The validated Gateway API key owner must be carried through model filtering, candidate generation, credential lookup, routing, execution and audit/usage persistence. Every credential lookup must be user-scoped. No API response, catalog endpoint, diagnostic, cache key, log or error may disclose another user's credentials or model availability.

Provider-wide health and account-specific authentication/rate-limit/quota state must not be conflated. Quota observations should be scoped to the upstream account/credential when appropriate. They are not per-user Gateway quotas. Usage tracking may support audit and diagnostics but must not create per-user blocking limits.

### Secret handling and operational controls

Continue to keep upstream provider credentials server-side, encrypted at rest, excluded from exports and logs, and unavailable through public Gateway endpoints. The encryption master key remains deployment configuration, not database content. Key rotation requires an explicit re-encryption/migration procedure.


## User-scoped provider enablement, inference and credential status — approved target

### Per-user provider settings

- The provider catalog/homologation is global and Admin-managed; a user's `Enabled` choice is stored against `(UserId, ProviderId)`.
- The configured/missing API-key filter and enabled flag in the Providers area are evaluated for the signed-in user only.
- One user's provider enablement, credential presence, credential status or API-key replacement must not mutate or reveal another user's configuration.
- Enforce a unique active upstream credential per `(UserId, ProviderId)`. Replacement rotates only that user's credential.

### Gateway API key inference identity

- Every Gateway API key belongs to exactly one user.
- Validation returns the key owner identity, not only a boolean. The owner is the security context for all inference work.
- `GET /v1/models`, Chat Completions, Responses, Playground, direct model selection and AUTO all use the same user-scoped eligibility service.
- Playground derives its user from the authenticated browser session; external clients derive it from the presented Gateway API key. Both call the same policy.
- A request cannot bypass eligibility by supplying a model ID omitted from that user's model list.
- Gateway API keys never grant Admin privileges. Admin browser cookies never substitute for an external Gateway API key.

### Credential validity state

Use explicit states such as `Unknown`, `Valid` and `Invalid` for each user-owned provider credential. Saving/replacing a credential sets it to `Unknown`; do not infer validity from non-empty ciphertext or successful persistence. Only definitive upstream authentication evidence (for example, a provider response that specifically identifies an invalid/unauthorized credential) may mark it `Invalid`. Missing credentials are not invalid credentials. A 403 caused by account policy or insufficient scope must not automatically be interpreted as an invalid key.

The Dashboard's invalid-provider count and popup are scoped to the current user and include only explicitly Invalid credentials. Real validation calls and provider-specific behavior remain deferred to the dedicated real-provider validation phase.

### Migration safety

- Assign pre-existing Gateway API keys and global provider credentials to the configured master account without changing existing key hashes, prefixes, identifiers, active/revoked state, timestamps or encrypted secret bytes.
- Inventory persisted legacy credentials before migration. Preserve encryption and metadata; do not guess provenance.
- Fresh installations must not create usable unowned keys. If bootstrap runs before the master identity exists, defer key ownership/activation until the master account can be resolved.
- No migration is to be applied to production during this implementation phase.
