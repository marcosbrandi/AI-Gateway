# Security Policy

AI-Gateway handles third-party provider credentials and Gateway API keys. Please
report suspected vulnerabilities privately so that details and any exposed
secret are not published before the issue can be assessed.

## Reporting a vulnerability

Use GitHub's private vulnerability reporting for this repository:

- [Report a vulnerability privately](https://github.com/marcosbrandi/AI-Gateway/security/advisories/new)

Do **not** open a public issue, pull request, discussion or comment for a
suspected vulnerability.

Never include any of the following in a report, screenshot, log excerpt or
reproduction:

- real provider credentials or API keys;
- Gateway API keys;
- access tokens, refresh tokens, cookies or session identifiers;
- passwords, private keys or connection strings;
- personal data or unredacted production data.

Use synthetic values and redact logs. If you believe a real secret was exposed,
say only that an exposure may have occurred, without reproducing the secret, and
rotate or revoke it through the issuing provider as soon as possible.

A useful private report includes:

- the affected branch, commit, version or deployment configuration, if known;
- the affected component or endpoint;
- the prerequisites and impact;
- minimal reproduction steps using synthetic data;
- any suggested mitigation.

## Supported versions

AI-Gateway is under active development and has no stable supported release line
yet. Security fixes are prepared for the current development state and the
relevant owning branch. Older snapshots, historical branches and unmerged pull
requests are not supported releases.

This policy does not claim that a deployment is production-ready or that
credentialed provider, OAuth or production validation has been completed. Those
remain separate validation gates for the project.

## Scope

Reports are especially relevant for issues involving:

- authentication or authorization boundaries;
- exposure or misuse of provider credentials or Gateway API keys;
- cross-user or cross-owner data access;
- server-side request forgery or unsafe upstream-provider handling;
- injection, unsafe deserialization or remote code execution;
- secrets reaching browser-visible code or configuration;
- workflow, build or release-process compromise.

General bugs without a security impact should use the public issue templates.
Questions about configuring a provider should not include real credentials.

## What to expect

The maintainer will review private reports and may ask for additional
information. No response-time or remediation SLA is promised at this stage.

Please allow the maintainer an opportunity to assess and address the issue
before public disclosure. If a fix or advisory is published, reporter credit
can be discussed in the private report.
