# Auth-Gateway Consumer Integration

**Status:** Implementation in progress on feature/auth-gateway-integration.  
**Consumer:** AI-Gateway.  
**Central identity source:** [marcosbrandi/Auth-Gateway](https://github.com/marcosbrandi/Auth-Gateway).  
**Technology baseline:** .NET 11 / ASP.NET Core 11.

## 1. Objective

Make Auth-Gateway the sole central identity and interactive authentication authority for AI-Gateway, while preserving AI-Gateway's local user model, authorization, data ownership and public inference authentication.

The consumer must use the reusable Auth-Gateway BFF integration rather than reimplementing OIDC callbacks, browser token custody or session lifecycle.

## 2. Responsibility boundaries

| Concern | Owner |
|---|---|
| Central account and external identity federation | Auth-Gateway |
| Google, GitHub and other upstream sign-in providers | Auth-Gateway |
| OIDC issuer, clients, scopes, audiences and central grants | Auth-Gateway |
| Browser OIDC callback, server-side token custody and consumer session mechanics | Reusable Auth-Gateway BFF library, hosted by AI-Gateway |
| Local AI-Gateway user record and local GUID | AI-Gateway |
| AI-Gateway Admin role, activation, permissions and resource ownership | AI-Gateway |
| Gateway API keys (agw_...) | AI-Gateway |
| OpenAI/Anthropic/other upstream AI provider credentials | AI-Gateway |
| Model eligibility, routing, fallback and quotas | AI-Gateway |

A central account is not an AI-Gateway administrator. Central authentication does not bypass local activation or local authorization.

## 3. Stable identity contract

The central identity key is the exact pair:
- iss: the validated Auth-Gateway issuer.
- sub: the opaque, stable Auth-Gateway account subject.

Email and display name are profile attributes only. They may change and must never be used to link accounts.

The consumer mapping is stored in admin_user_identities:

| Field | Meaning |
|---|---|
| Id | Local mapping row identifier |
| AdminUserId | Existing AI-Gateway AdminUser.Id GUID |
| Issuer | Exact validated OIDC issuer |
| Subject | Exact opaque OIDC subject |
| CreatedAt | Time the explicit link was created |

Current cardinality is one-to-one: unique (Issuer, Subject) and unique AdminUserId. This prevents one central identity from resolving to multiple local accounts and prevents an implicit local-account merge.

The new ai_gateway_user_id claim carries the resolved local GUID inside AI-Gateway. Account-scoped endpoints consume this claim through CurrentUserClaims; they do not parse OIDC sub as a GUID.

### Existing accounts

Existing AdminUser records and all their GUID-based relationships remain intact. The old ExternalProvider and ExternalSubject fields remain during transition and are now nullable. A new local account created from a central identity does not need a fabricated legacy provider or subject.

No migration may infer a central identity from email, Google subject or GitHub subject. Existing users must link their existing local account through an explicit flow that proves both:
1. control of the already authenticated AI-Gateway local account; and
2. control of the Auth-Gateway identity being linked.

A conflict must fail closed. Account merging is not part of this integration.

### First sign-in and local provisioning

The policy for a central identity that has no local mapping must be explicit. The consumer may create a new local user only under its own registration/activation policy. Auth-Gateway account creation alone is not sufficient authorization.

The current product behavior allows ordinary users to register, but the final first-sign-in policy must be confirmed in the consumer implementation. Until then, an unmapped central identity must not silently inherit another user's data or privileges.

### Administrator bootstrap

The current email-based master-admin bootstrap must not be reused for central OIDC identities. The target bootstrap identifies the administrator by an explicitly configured exact (iss, sub) pair, with a controlled first-use procedure. Local IsAdmin remains the authority for AI-Gateway administration.

## 4. Reusable BFF integration

The agreed consumer-facing package direction is:

| Package | AI-Gateway use |
|---|---|
| AuthGateway.Bff | ASP.NET Core OIDC relying-party integration, browser session, token custody and standard BFF endpoints |
| AuthGateway.Bff.EntityFrameworkCore | Optional durable session/ticket persistence adapter |
| AuthGateway.Templates | Consumer project templates; not a runtime dependency |
| AuthGateway.Blazor | Optional sign-in/provider-selection UI component, if its contract fits the consumer UI |

The consumer owns its BFF instance, session store, Data Protection key lifecycle, database resources and local authorization. AI-Gateway must not share BFF sessions, cookies, ticket tables or token caches with Auth-Gateway or another consumer.

The browser receives only an opaque Secure, HttpOnly session cookie and minimal presentation data. Access and refresh tokens remain server-side. State-changing cookie-authenticated requests require antiforgery protection; SameSite alone is insufficient. The BFF must not become an open proxy.

The BFF public route proposal includes /bff/login, /bff/session, /bff/csrf and /bff/logout. These names remain subject to the compiled package API; consumer code must not invent a parallel contract.

### OIDC client and provider selection

AI-Gateway is a confidential web/BFF consumer. Use one OIDC client registration per application/environment, not one client per end user. The intended interactive flow is Authorization Code + PKCE. The client ID is public; any confidential-client credential remains exclusively in server-side configuration.

The Auth-Gateway provider setup wizard defines three separate controls:
1. Auth-Gateway global provider registry: administrators configure, test and enable provider instances.
2. Per-client provider allowlist: an authorized Client Manager selects which globally enabled instances the OIDC client may offer. Auth-Gateway enforces this server-side.
3. AI-Gateway consumer configuration: a local list of stable provider-instance keys that can narrow the UI choices but cannot grant access to a provider.

The effective provider set is the intersection of globally enabled/operational instances, the OIDC client's server-side allowlist, and the provider keys configured by AI-Gateway. The local list is a UI preference, not a security grant. Provider-selection hints from the browser must be revalidated by Auth-Gateway.

The Auth-Gateway wizard generates consumer-safe JSON with the public Authority, ClientId and Providers values. The consumer configuration section is AuthGateway:Authority, AuthGateway:ClientId and AuthGateway:Providers. It contains no upstream client IDs, client secrets, API keys, access tokens or signing keys. For Blazor WebAssembly, every value is public. A confidential client credential must never be placed in WASM configuration.

Provider keys identify configured instances, not hard-coded provider brands. AI-Gateway must not introduce Google/GitHub boolean switches or a provider enum. The provider-agnostic Blazor integration direction is the AuthGateway.Blazor package and an AuthGateway component that renders the intersection of the server-permitted set and the consumer's local provider list.


## 5. API trust boundary

An ID Token proves the authentication result to the OIDC client; it is not an API access token.

If AI-Gateway API requests are authenticated with access tokens, the API must validate:
- signature and trusted issuer/JWKS;
- exact issuer;
- intended AI-Gateway audience;
- expiry and applicable time constraints;
- required scope for the requested resource.

AI-Gateway resolves the validated (iss, sub) to its local user and then applies local authorization. It must not accept a token intended for another consumer API or treat Auth-Gateway roles as AI-Gateway permissions.

If BFF and API share one host, the BFF may project the resolved local identity into its protected server-side session and invoke local endpoints under that session. If they are separate services, the BFF-to-API access-token audience and forwarding contract must be explicit. A broad token or generic proxy is not acceptable.

## 6. Browser and hosting topology

The current Admin application is Blazor WebAssembly and is served separately from the API in the deployment topology. The target browser experience should use a same-origin BFF boundary:

Browser (Blazor WASM) -- same-origin request + opaque session cookie --> AI-Gateway consumer BFF.
The BFF hosts or shares the Admin UI origin, uses AuthGateway.Bff for OIDC/session/token custody, persists AI-Gateway consumer sessions separately, and calls AI-Gateway local business endpoints. Auth-Gateway OIDC communication is server-to-server.

The exact host arrangement—integrating the BFF into the existing API host or introducing a dedicated consumer BFF host—must be selected against the reusable package API and existing Nginx/Docker topology. Do not distribute client secrets or tokens in Blazor WebAssembly configuration.

## 7. Current implementation on this branch

Completed:
- Added AdminUserIdentity and the additive admin_user_identities migration.
- Made legacy ExternalProvider / ExternalSubject columns nullable with a downgrade guard, allowing future central-identity provisioning without sentinel values.
- Enforced unique central identity and local-user mapping.
- Added IAdminUserIdentityStore exact lookup, full local-user resolution and explicit verified-link operation.
- Added AdminUserClaimsTransformation to resolve validated issuer/subject claims to local identity and local Admin role, while discarding central role/local-user claims.
- Added the ai_gateway_user_id claim contract.
- Updated account-scoped endpoints to consume the local-user claim.
- Added a compatibility path for existing AiGateway.Admin cookies only; the legacy local GUID is projected into the explicit claim.
- Added tests for identity lookup, uniqueness, no email matching, local-claim resolution, legacy-cookie compatibility and central/local role separation.

Intentionally not changed yet:
- Direct Google/GitHub OAuth remains active as the temporary login path.
- No automatic mapping of legacy external identities was attempted.
- No Auth-Gateway BFF package dependency or OIDC cutover has been added yet.
- No Gateway API-key, upstream-provider credential, quota or routing behavior was changed.

## 8. Remaining work packages

1. **Central OIDC/BFF integration**
   - Consume the reusable AuthGateway.Bff contract.
   - Configure Authority, ClientId, callback paths, scopes and server-side client authentication.
   - Keep all tokens server-side.
2. **Local account resolution and linking**
   - Resolve exact (iss, sub) on authenticated central login.
   - Implement explicit existing-account linking and conflict handling.
   - Decide first-sign-in provisioning and local activation behavior.
3. **Local authorization and admin bootstrap**
   - Preserve local IsAdmin and active state.
   - Replace email-based master-admin bootstrap with explicit central identity configuration.
   - Ensure no central role becomes an AI-Gateway permission.
4. **Browser topology**
   - Integrate BFF and Blazor same-origin requests.
   - Configure Nginx and Docker routing without exposing secrets to WASM.
   - Add antiforgery protection to state-changing browser operations.
5. **Cutover**
   - Validate login, logout, session expiry/renewal, restart persistence, local account isolation and admin separation.
   - Remove direct Google/GitHub handlers only after the replacement path is fully operational.
6. **Data and security validation**
   - Execute the additive migration against a disposable DEV database.
   - Validate exact issuer/subject mapping, duplicate-link rejection, inactive-user denial, token audience/scope and browser cookie behavior.
   - Keep real Auth-Gateway and provider credentials out of deterministic build/test jobs.

## 9. Acceptance criteria

- An Auth-Gateway account is never identified by email or an upstream provider subject inside AI-Gateway.
- A validated central (iss, sub) maps to exactly one local AdminUser.Id.
- All existing user-owned resources remain associated with their original local GUID.
- An unmapped identity cannot access another user's data.
- Existing-account linking requires proof of both identities and fails on conflicts.
- AI-Gateway local activation and IsAdmin remain authoritative.
- Browser tokens and client secrets never appear in WASM assets, local storage or browser-readable responses.
- Gateway API keys and upstream AI-provider credentials continue to work independently of interactive sign-in.
- The legacy login is removed only after end-to-end replacement validation.
