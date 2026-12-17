# Auth-Gateway Consumer Integration

**Status:** Identity mapping and provisioning preparation implemented and merged via PR #30 into `integration/consolidated`; reusable BFF callback, browser session lifecycle and login cutover remain deferred.  
**Consumer:** AI-Gateway.  
**Central identity source:** [marcosbrandi/Auth-Gateway](https://github.com/marcosbrandi/Auth-Gateway).  
**Technology baseline:** .NET 11 / ASP.NET Core 11.

> **Reconciled state — 2026-12-12 (evening):** The Auth-Gateway architecture
> foundation was merged to its `master` (PR #1 merged, foundation branch kept).
> Gate B (real Chromium Blazor/BFF validation of the POC) is **closed**: CI #236
> passed on the corrected exact head. Owner decisions registered on
> Auth-Gateway `master` during 2026-12-12 cover items 1–10 at principle level:
> OIDC core (ADR-003 accepted without fixing upstream providers), OpenIddict
> selected as the issuer library, credentialed SPA clients with admin block,
> token/session lifecycle, client registration, per-client access policy,
> dynamic providers, security baseline, durable BFF session, and BFF public
> API principles including the two hook invariants this consumer requires
> (provisioning before session creation; one-time linking preserving the
> original session). Exact hook signatures are not frozen: a compiled
> consumer sample was authorized and is under construction in Auth-Gateway,
> and the BFF public contract remains **Proposed** on the points not yet
> decided. This branch therefore still does not connect the OIDC/BFF callback
> and does not replace the current Google/GitHub login path. Earlier
> snapshots in this plan that describe Gate B as open, Auth-Gateway PR #1 as
> draft, or POC CI #234 as the latest evidence are superseded by this note
> and by the reconciliation section at the end of this document.
>
> **PR #30 state — 2026-12-12 (evening):** PR #29 (catalog/multi-user) and
> PR #52 (security-audit high findings) were merged into
> `integration/consolidated` (`ad9b3cd2`, then `7f602e20`). PR #30 was
> retargeted to `integration/consolidated` and synchronized with `7f602e20`
> (head `c78cd881`, only documentation conflicts; required `build` and
> `documentation-contract` checks green on that exact head). A read-only
> pre-merge review then requested three punctual fixes, applied on this
> branch before merge: idempotent provisioning/link under concurrency
> (unique-index race re-resolves instead of failing), duplicated
> `iss`/`sub` claims failing closed with the local user claim accepted only
> from a single authenticated identity, and this documentation
> reconciliation. Pending owner product decisions remain proposals, not
> recorded decisions: `AllowSelfRegistration` default, verified-email
> requirement, and definitive one-to-one cardinality.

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

The new ai_gateway_user_id claim carries the resolved local GUID inside AI-Gateway. Account-scoped endpoints consume this claim through CurrentUserClaims; they do not parse OIDC sub as a GUID. AdminUserClaimsTransformation reads the issuer only when it exactly matches AuthGateway:Authority, plus the opaque subject (raw sub, or NameIdentifier only when an issuer is present), strips any central role/local-user claims, resolves the exact mapping and projects only the local user ID and local Admin role. AuthGatewayConsumerOptions binds Authority, ClientId and Providers from the consumer-safe AuthGateway configuration section. The BFF must preserve issuer and subject in the server-side principal; they need not be exposed in the browser session response.

### Existing accounts

Existing AdminUser records and all their GUID-based relationships remain intact. The old ExternalProvider and ExternalSubject fields remain during transition and are now nullable. A new local account created from a central identity does not need a fabricated legacy provider or subject.

No migration may infer a central identity from email, Google subject or GitHub subject. Existing users must link their existing local account through an explicit flow that proves both:
1. control of the already authenticated AI-Gateway local account; and
2. control of the Auth-Gateway identity being linked.

A conflict must fail closed. Account merging is not part of this integration.

### First sign-in and local provisioning

The consumer implements this policy in AdminUserProvisioningService, controlled by the AI-Gateway-local configuration section AiGateway:Authentication:Provisioning:

- AllowSelfRegistration defaults to true to preserve the current AI-Gateway first-login registration behavior; setting it to false blocks ordinary unmapped identities.
- RequireVerifiedEmail defaults to true, preserving the current verified-email requirement.
- An email is required as local profile data, but it is never used as the identity key.
- If an unmapped central identity presents an email already used by a local AI-Gateway account, the service throws AdminUserIdentityLinkRequiredException. It does not link or merge accounts.
- A previously mapped identity resolves to the same local user even if the email changes. An inactive local account is denied and is never reactivated by login.
- A new local account is created without legacy ExternalProvider/ExternalSubject values and is linked to the exact central (iss, sub) in the same SaveChanges operation.
- The initial local administrator is bootstrapped only when both configured BootstrapIssuer and BootstrapSubject exactly match the validated central identity. Email and central roles never grant AI-Gateway Admin.

Auth-Gateway account creation alone is not sufficient authorization; the consumer's local registration and activation policy remains authoritative.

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

The consumer owns its BFF instance, session store, Data Protection key lifecycle, database resources and local authorization. AI-Gateway must not share BFF sessions, cookies, ticket tables or token caches with Auth-Gateway or another consumer. BFF session persistence must use a dedicated AI-Gateway BFF database or, at minimum, a separately owned schema and database principal; it must not use the Auth-Gateway issuer database or AI-Gateway business tables. Data Protection keys must be durable, protected and available to every BFF replica. The admin_user_identities mapping remains in the AI-Gateway business database because it is consumer-owned identity/authorization data.

The browser receives only an opaque Secure, HttpOnly session cookie and minimal presentation data. Access and refresh tokens remain server-side. State-changing cookie-authenticated requests require antiforgery protection; SameSite alone is insufficient. The BFF must not become an open proxy.

The BFF public route proposal includes /bff/login, /bff/session, /bff/csrf and /bff/logout. These names remain subject to the compiled package API; consumer code must not invent a parallel contract.

### Login callback ordering and local provisioning

The consumer callback must not create an authenticated AI-Gateway session before local account resolution has completed. After the BFF has validated the OIDC response (including issuer, subject, signature, audience, nonce/state and protocol checks), its supported callback/event extension point must call IAdminUserProvisioningService.ResolveOrProvisionAsync with the validated (iss, sub) and trusted profile claims.

The ordering is:

1. AuthGateway.Bff completes OIDC protocol validation.
2. AI-Gateway calls the provisioning service with the validated issuer, opaque subject, email, email_verified and display name.
3. If the exact identity is already mapped, the service resolves the existing local account and enforces active status.
4. If it is new, the service applies local registration policy and atomically creates AdminUser plus its central identity mapping.
5. If the email collides with an existing unmapped local account, AdminUserIdentityLinkRequiredException stops normal login. No local identity mapping or authenticated consumer session is issued.
6. After successful provisioning, the authenticated server-side principal passes through AdminUserClaimsTransformation, which projects ai_gateway_user_id and the local Admin role from AI-Gateway's database.
7. Only then may the BFF persist/issue its opaque browser session.

The exact package hook is intentionally not implemented until AuthGateway.Bff publishes a supported extension contract. Do not reimplement OIDC event plumbing in AI-Gateway or assume that a particular internal event name is public API.

Claims transformation treats the ClaimsPrincipal as a collection of identities, not a flat claim bag. It requires exactly one authenticated identity carrying the issuer and resolves the subject from that same identity. It never combines issuer and subject claims from different identities. If issuer-bearing identities are ambiguous, the consumer strips supplied local-user/role claims and fails closed.

### Explicit existing-account linking flow

Linking is a separate authenticated operation, not a fallback that silently occurs during login:

1. The user is already authenticated to the existing AI-Gateway local account. The consumer captures the local AdminUser.Id and the current local session identity.
2. The user explicitly starts “Link Auth-Gateway account”. The BFF creates a short-lived, one-time, server-side linking transaction bound to that local user and session. Browser-supplied user IDs are never trusted.
3. The BFF performs a fresh Auth-Gateway authorization challenge with state/nonce/PKCE and the intended link context.
4. On callback, Auth-Gateway's OIDC response is fully validated. The BFF revalidates that the initiating AI-Gateway local session is still authenticated as the same local user and consumes the one-time linking transaction.
5. AI-Gateway calls LinkVerifiedIdentityAsync with the server-resolved local GUID and validated central issuer/subject. Unique constraints reject an identity already linked elsewhere or a local user that already has a central identity.
6. The user receives a success result and may then use Auth-Gateway login normally. The operation never merges local accounts or changes the existing local GUID.

A callback without the matching unexpired linking transaction, a changed local session, a replayed state, a central identity already mapped elsewhere, or a second central identity for the same local user must fail closed. Email equality is not evidence for linking. The BFF package's supported API must provide the necessary server-side transaction/callback integration; AI-Gateway must not create an ad-hoc browser token or accept raw issuer/subject values from a public request body.

### OIDC client and provider selection

AI-Gateway is a confidential web/BFF consumer. Use one OIDC client registration per application/environment, not one client per end user. The intended interactive flow is Authorization Code + PKCE. The client ID is public; any confidential-client credential remains exclusively in server-side configuration.

The Auth-Gateway provider setup wizard defines three separate controls:
1. Auth-Gateway global provider registry: administrators configure, test and enable provider instances.
2. Per-client provider allowlist: an authorized Client Manager selects which globally enabled instances the OIDC client may offer. Auth-Gateway enforces this server-side.
3. AI-Gateway consumer configuration: a local list of stable provider-instance keys that can narrow the UI choices but cannot grant access to a provider.

The effective provider set is the intersection of globally enabled/operational instances, the OIDC client's server-side allowlist, and the provider keys configured by AI-Gateway. The local list is a UI preference, not a security grant. Provider-selection hints from the browser must be revalidated by Auth-Gateway.

The Auth-Gateway wizard generates consumer-safe JSON with the public Authority, ClientId and Providers values. The consumer configuration section is AuthGateway:Authority, AuthGateway:ClientId and AuthGateway:Providers, bound by AuthGatewayConsumerOptions. It contains no upstream client IDs, client secrets, API keys, access tokens or signing keys. For Blazor WebAssembly, every value is public. A confidential client credential, if required by the BFF client registration, must remain server-side and must never be placed in WASM configuration.

The wizard proposal currently generates only Authority, ClientId and Providers. The separate BFF configuration proposal also discusses callback paths, signed-out callback paths, scopes, session lifetimes and cookie settings; it explicitly leaves open whether any of those belong in the wizard-generated snippet. Until that contract is approved, AI-Gateway treats them as consumer-owned BFF runtime configuration, not as fields guaranteed by the provider wizard. Do not silently expand the generated JSON contract.

The package boundaries are also distinct: AuthGateway.Bff is the server-side runtime; AuthGateway.Bff.EntityFrameworkCore is an optional persistence adapter; AuthGateway.Blazor is an optional provider-selection/sign-in presentation component; and AuthGateway.Templates is the consumer-facing project-template package. The consumer template namespace is AuthGateway.Templates, not AuthGateway.Bff.Templates. A consumer must not need to know that its server-side authentication implementation uses the BFF pattern.

The proposed /bff/login, /bff/session, /bff/csrf and /bff/logout routes are target contract names, not a frozen public API. Bind to the package's compiled public contract when it is approved; do not implement a parallel route contract in AI-Gateway.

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
- Added AdminUserProvisioningService with local self-registration and verified-email policy, explicit-link-required handling for existing email accounts and exact issuer/subject administrator bootstrap.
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


## Cross-project BFF contract reconciliation — live update 2026-12-12 (evening)

This section supersedes earlier Auth-Gateway branch/CI snapshots and contract-gate wording in this plan where they conflict.

### Live references and validation

- Auth-Gateway architecture foundation is merged to its `master` (PR #1 merged on 2026-12-12, foundation branch kept). It registers proposed architecture; it does not by itself approve every Proposed contract or authorize production implementation.
- Gate B is closed: the POC browser flow was validated by CI #236 on the corrected exact head, after CI #234/#235 attempts that produced no valid browser evidence. Gate B validates the POC, not a published BFF package contract.
- Owner decisions for items 1–10 were registered on Auth-Gateway `master` during 2026-12-12 at principle level (OIDC core, OpenIddict, credentialed SPA, token/session, client registration, per-client access, dynamic providers, security baseline, durable BFF session, BFF API principles with the two hook invariants). Exact signatures remain open.
- A compiled consumer sample against the BFF extension surface was authorized and is under construction in Auth-Gateway. Until it closes, the BFF public contract remains **Proposed** on undecided points and AI-Gateway must not implement OIDC callback plumbing or depend on POC internals.
- AI-Gateway PR #29 was merged into `integration/consolidated` (`ad9b3cd2`) and PR #52 followed (`7f602e20`). PR #30 was retargeted to `integration/consolidated`, synchronized at head `c78cd881` with required checks green on that exact head, reviewed read-only, and corrected for concurrency idempotency, duplicated-claim fail-closed behavior, and this documentation reconciliation before its merge decision.

### Requirements-level reconciliation result

The Auth-Gateway decisions and this consumer plan agree on the following boundary:

1. OIDC protocol validation completes before the consumer identity hook runs.
2. The hook runs before ticket persistence/session-cookie issuance. Denial, exception, inactive local account, registration denial or explicit-link-required outcome must fail closed without an authenticated BFF session.
3. Auth-Gateway supplies a server-created validated identity context; browser-supplied issuer, subject, email-verification state or local user ID cannot override it.
4. AI-Gateway owns local account provisioning, exact `(iss, sub)` mapping, local roles, activation and authorization. Email equality is never identity proof or linking authority.
5. Linking is an explicit one-time server-side transaction bound to the already-authenticated local user and exact current local session. Expiry, replay, session replacement and identity/cardinality conflicts fail closed.
6. Successful linking preserves the original AI-Gateway local session; it does not replace the ticket or issue a new authenticated cookie for the linked central identity.

The documents are aligned at the requirements level. The BFF's public interface is still Proposed on undecided points and has not yet been compiled against this consumer.

### Remaining gates

- Close the compiled consumer sample in Auth-Gateway, covering callback ordering, fail-closed provisioning, trusted identity context, transaction expiry/one-time consumption, session binding/replay rejection and preservation of the original local session; freeze exact signatures only from that evidence.
- Connect the OIDC/BFF callback in AI-Gateway only against the compiled contract; keep the temporary Google/GitHub login path until end-to-end replacement validation passes.
- Owner product decisions still pending as proposals: `AllowSelfRegistration` default, verified-email requirement for provisioning, and definitive one-to-one cardinality.
- Merging PR #30 lands the stable identity-mapping base only; it does not authorize login cutover, production migration, or deployment.


## Consolidated-branch status reconciliation — 2026-12-17

This update supersedes earlier branch/PR snapshots and work-package status in this plan where they conflict:

- AI-Gateway PR #30 (identity mapping/provisioning preparation) is merged into `integration/consolidated`; the mapping, explicit-link and provisioning preparation described above is part of the consolidated implementation.
- PR #64 subsequently established the owner-approved local registration/approval policy and account limits, including verified-email provisioning and one-to-one central-identity mapping. The earlier statements in this plan that `AllowSelfRegistration`, verified-email requirements or mapping cardinality remain pending proposals are superseded; see the current `docs/project-status.md` for the implemented local policy.
- The consumer still does **not** connect the Auth-Gateway OIDC/BFF callback, replace Google/GitHub login, or implement the browser session lifecycle. Those depend on the compiled/approved Auth-Gateway BFF public contract and end-to-end browser validation.
- The last implementation-validated baseline on `integration/consolidated` is `d9954244c990f0e22ff661b76b477ff44e316628`. That exact post-merge SHA passed [Build](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50066982910/job/154352190241) and [documentation-contract](https://github.com/marcosbrandi/AI-Gateway/actions/runs/50066982927/job/154352189796); these checks do not validate real OAuth or upstream provider credentials.
- This plan remains the design and acceptance source for the deferred consumer BFF work. Older references to PR #30 as open/Draft, PR #29 as a base branch, or earlier feature-branch ownership are historical.

