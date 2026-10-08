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
