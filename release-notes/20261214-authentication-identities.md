---
category: security
audience: users, operators
area: authentication
action: Use the `jti` claim when an integration needs a unique token identifier.
breaking: true
---
JWT name identifiers now identify the user while token uniqueness remains in `jti`; API-key identities use the `key:<name>` namespace, and self-signed HTTPS certificates use ECDSA P-256.
