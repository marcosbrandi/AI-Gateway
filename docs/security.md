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
