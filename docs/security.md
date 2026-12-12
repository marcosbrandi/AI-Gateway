# Security

## Credential domains

The Gateway has three separate authentication/credential mechanisms. They must never be conflated.

### Gateway API keys

Used by external clients such as VS Code:

```http
Authorization: Bearer agw_xxx
```

- Each key belongs to one user.
- The owner identity is returned by key validation and becomes the data-plane user context.
- The full secret is returned only once when created. PostgreSQL stores a hash, not the plaintext.
- Users can list, create, rename and revoke only their own keys.
- Unowned, revoked and inactive-user keys fail closed.
- A Gateway API key identifies an inference caller; it does not grant Admin privileges or authenticate the browser session.

### Upstream provider credentials

Used by the Gateway to call OpenAI, Anthropic, Google and other upstream providers.

- Each credential belongs to one user/provider pair.
- Credentials are encrypted at rest in PostgreSQL.
- Uniqueness is enforced by (UserId, ProviderId).
- Credentials are never returned to the browser, exported or logged.
- Replacing a credential resets its validation state to Unknown. Validation results are applied only if the credential version used by the completed request is still current, so in-flight responses using a replaced key cannot update the new key's state.
- There is no global/instance-wide provider-key fallback in user-scoped runtime resolution.

### Browser session

The Admin/Account UI uses a secure cookie. It is separate from both Gateway API keys and upstream provider credentials. Browser routes derive the user identity from the authenticated cookie.

## Identity and privilege boundaries

- Google and GitHub external identities are linked by stable (provider, subject) values. Accounts are never linked solely because email strings match.
- External sign-in requires a verified email claim.
- The configured master email (AdminUser:Email, falling back to AI_GATEWAY_ADMIN_EMAIL) receives Admin privileges.
- Other verified external sign-ins create ordinary active users, not Admin users.
- The development-only bypass remains separate and is not available in Staging/Production.
- The cookie principal is checked against the persisted active-user and IsAdmin state.
- An Admin user's browser privileges do not grant access to another user's provider keys or inference availability.
- A user-management/promotion UI is not part of this implementation.

## Browser request integrity

- State-changing requests authenticated by the browser session must carry an Origin matching the API origin or a configured `AiGateway:AdminOrigins` entry. The public `/v1` Bearer API is not subject to this browser-cookie check.
- When Origin is absent, a valid Referer is required and checked using its origin.
- This guard is applied after cookie authentication and before authorization. It does not affect bearer-authenticated public inference requests or anonymous OAuth callbacks.
- CORS and SameSite cookies remain useful controls, but are not treated as the only CSRF defense.

## User-scoped authorization

- /account/api-keys, /account/providers, /account/dashboard and /account/playground are scoped to the authenticated browser user.
- GET /v1/models, Chat Completions and Responses are scoped to the owner of the validated Gateway API key.
- Playground and external inference use the same application-level eligibility policy.
- A provider is eligible only when the global Admin-controlled Provider.Enabled gate is on, the requesting user has enabled that provider, and that user has an active provider credential.
- Direct model IDs, AUTO routing and fallback cannot bypass that policy.
- Upstream account quota observations are scoped to the Gateway API key owner's user context; one user's quota state is never used for another user's routing.
- Read-only models.dev catalog data is global and available to authenticated users; catalog synchronization and administrative source controls remain Admin-only.

## Credential status

Provider credentials have Unknown, Valid and Invalid states.

- Saving/replacing a key sets Unknown; saving is not validation.
- A successful upstream response (2xx only; redirects are never followed) observed during normal execution marks the current user's credential Valid.
- An upstream HTTP 401 observed during normal execution marks it Invalid with a generic safe diagnostic.
- HTTP 403 is not automatically interpreted as an invalid key because it may represent account policy or insufficient scope.
- Missing and Unknown credentials are not counted as Invalid.
- No dedicated live provider-key validation is performed when a key is saved. Real-provider validation remains a separate phase.

## Credential encryption master key

Provider credentials are encrypted at rest with the credential encryption master key. The key is never stored in PostgreSQL or returned to the UI.

### Development

Development may load the key from ASP.NET Core User Secrets using:

`CredentialEncryption:MasterKey`

The environment variable `AI_GATEWAY_CREDENTIAL_MASTER_KEY` takes precedence when supplied.

### Production

Production requires the master key through:

`AI_GATEWAY_CREDENTIAL_MASTER_KEY`

The API fails fast during startup when the production environment does not contain this variable. The production Docker Compose file also requires the variable before the API container can be configured.

Do not commit the production value to .env, appsettings*.json, source code or documentation. Supply it through the deployment secret-management mechanism. The production value must remain stable while encrypted provider credentials exist; changing it makes previously encrypted credentials undecryptable unless an explicit re-encryption procedure is performed.

## Migration safety

The current implementation includes additive migrations:

- Existing AdminUser rows retain Admin status.
- Legacy Gateway API keys are assigned to the oldest existing Admin account without changing their IDs or hashes. Unowned keys fail closed.
- Legacy global provider credentials are assigned to the oldest existing Admin account. Their encrypted bytes are preserved; the migration does not decrypt or re-encrypt them.
- Previous global Provider.Enabled values are copied into that account's per-user provider settings.
- If legacy provider credentials exist but no Admin account exists to own them, the migration fails rather than guessing.
- A fresh install does not create a usable unowned Gateway API key before the master account exists.

No migration has been applied to production. PR #15 remains open and Draft; no merge or deployment has been performed.

## Outbound provider endpoints (SSRF guard)

Provider base URLs are operator-controlled, but the credential sent to them
belongs to a user and the response returns to that user, so outbound calls
are guarded by `ProviderEndpointGuard`:

- HTTPS is required. Plain HTTP is accepted only for a host (or exact
  `host:port`) explicitly listed in
  `AiGateway:ProviderEndpoints:AllowedLocalHosts` — the deliberate
  local-provider exception (for example the Antseed buyer proxy at
  `127.0.0.1:8377`, allowlisted by the AppHost in Development only).
- Loopback, private, CGNAT, link-local (including cloud metadata
  `169.254.169.254`), multicast, reserved and documentation addresses are
  blocked, as are `localhost`/`*.local`/`*.internal` names, unless the exact
  host is allowlisted above.
- The HTTP handlers never follow redirects automatically; a 3xx is returned
  as an upstream failure instead of being chased to an unvalidated target
  with the user's credential attached.
- The connect callback resolves the host and refuses the connection if any
  answer is a blocked address, so DNS rebinding cannot swap a public name
  for a private address between validation and connection.
- Endpoint paths are relative-only: `.`/`..` segments (including
  percent-encoded), backslashes, query and fragment are rejected, so a path
  cannot escape the configured base path.
- Creating a provider through the management API applies the same
  validation up front. A disabled local seed provider still loads; it only
  becomes reachable when its host is explicitly allowlisted.

## Rate limiting and account bounds

Registration policy is an owner product decision and is not changed by
these controls; abuse is bounded instead. Fixed-window, per-minute limits
(configurable under `AiGateway:RateLimiting`):

| Policy | Surface | Partition | Default |
|---|---|---|---|
| `auth` | anonymous auth + catalog status | remote IP | 20/min |
| `account` | `/account/api-keys`, `/account/providers`, session | user | 120/min |
| `expensive` | dashboard, catalog reads, management sync | user | 30/min |
| `gateway` | `/v1/*` | remote IP + Gateway API key hash | 60/min |
| `playground` | Playground chat | authenticated user | 60/min |

Creation is also bounded per account (configurable under
`AiGateway:AccountLimits`): at most 20 active Gateway API keys and 100
provider credentials by default. Replacing an existing credential is always
allowed. Rejections return HTTP 429 (rate) or 409 (creation bound) with a
generic error; partition keys never contain the presented secret.

## Development bypass and AppHost fail-closed defaults

- `/admin/auth/dev-login` requires **both** the Development environment
  **and** the explicit opt-in `AiGateway:DevelopmentAuth:Enabled=true`.
  Development alone no longer offers passwordless Admin.
- The AppHost only injects the bypass email and the Admin UI affordance when
  that opt-in is present in Development (the smoke test sets it).
- Committed development defaults (Postgres password, credential master key,
  admin email) are Development-only conveniences. Outside Development the
  AppHost refuses to start unless each value is supplied explicitly,
  differs from the known default, and meets a minimum length (Postgres
  password 16, master key 32). The API likewise rejects the known
  development master-key fallback and short master keys outside
  Development.
- `appsettings.Development.json` carries no personal email and is excluded
  from publish output, so development configuration does not ship in the
  production image.
