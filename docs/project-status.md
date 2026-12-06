# AI-Gateway — Auth-Gateway Integration Status

**Active branch:** feature/auth-gateway-integration  
**Base branch:** integration/models-dev-catalog-reconciliation  
**Base PR:** [#29](https://github.com/marcosbrandi/AI-Gateway/pull/29), open and Draft  
**Base SHA:** 516549730905e9b9f9a73ffd0c81918a765acbc5  
**Current branch SHA at this documentation update:** fa117ec053df74c67191e27688f7e529b12a3b1f  
**Feature PR:** [#30](https://github.com/marcosbrandi/AI-Gateway/pull/30), open and Draft; stacked on PR #29.

## Scope

Prepare AI-Gateway to consume Auth-Gateway as its central identity provider. Keep this work separate from PR #29's catalog and Playground reconciliation.

## Implemented on this branch

- Added admin_user_identities, mapping a central identity's exact (Issuer, Subject) pair to one local AdminUser.Id.
- Enforced uniqueness for both (Issuer, Subject) and AdminUserId; a central identity cannot resolve to multiple local users and a local user cannot silently acquire a second central identity.
- Added IAdminUserIdentityStore with exact lookup and an explicit verified-link operation. Linking requires the caller to have already authenticated the local account and verified control of the central identity.
- Registered the identity store in the API.
- Introduced the consumer-local ai_gateway_user_id claim. Account-scoped endpoints resolve the local GUID from this claim instead of treating OIDC sub as a GUID.
- Added a compatibility path for existing AI-Gateway cookies only. It upgrades the old local NameIdentifier into the explicit local-user claim; the fallback is restricted to the legacy AiGateway.Admin authentication scheme.
- Added AdminUserClaimsTransformation to resolve validated central (iss, sub) into the local GUID and project local IsAdmin; central role claims and supplied local-user claims are stripped before local resolution.
- Added tests for exact issuer/subject resolution, uniqueness, no email-based linking, local claim resolution, legacy-cookie compatibility and central/local role separation.
- Added the additive EF Core migrations for central identity mapping and nullable legacy identity fields, with a downgrade guard; updated the model snapshot.
- Made legacy ExternalProvider / ExternalSubject optional so a future central-identity-created local user does not need a fabricated legacy provider identity.

## Intentionally unchanged

- Google/GitHub authentication still operates as the current temporary login path. It has not yet been replaced by Auth-Gateway.
- Existing AdminUser.Id GUIDs and their Gateway API key, provider credential, quota and configuration relationships are preserved.
- Existing ExternalProvider / ExternalSubject values remain untouched. They are not converted into Auth-Gateway identities because the central sub cannot be inferred safely from an email or upstream provider subject.
- Local IsAdmin, activation and authorization remain owned by AI-Gateway.
- Public Gateway API-key authentication, upstream provider credentials, model routing and quotas are unchanged.
- No database migration was applied to a local or production database.

## Pending

1. Connect the Auth-Gateway BFF OIDC callback/session to exact (iss, sub) resolution and local-user projection.
2. Decide the local account provisioning policy for a first Auth-Gateway sign-in.
3. Implement an explicit existing-account linking journey; never link by email.
4. Replace email-based master-admin bootstrap with an explicit configured central (iss, sub) identity.
5. Integrate the reusable AuthGateway.Bff and optional AuthGateway.Bff.EntityFrameworkCore packages when their consumer API is available.
6. Align Blazor, BFF, API and Nginx so browser traffic uses the intended same-origin BFF boundary.
7. Validate OIDC audience/scope and the API resource-server trust boundary.
8. Remove the legacy Google/GitHub login only after end-to-end integration validation.

## Validation

- CI for the current exact head has not yet reported a check run.
- New automated tests have been added but have not yet been executed in this environment.
- Real Auth-Gateway login, session persistence, token lifecycle, browser validation and database migration execution remain pending.
- PR #29 remains unchanged and unmerged. No production migration, publication or deployment has been performed.

Detailed decisions and acceptance criteria: [Auth-Gateway Integration Plan](plans/auth-gateway-integration.md).
