# Cannot open the Web UI or sign in

<!-- manual-nav -->
[Manual](../README.md) · [Diagnostic guides](README.md) · [A–Z](../index.md)

[Web Interface Not Loading](#web-interface-not-loading) · [Web Interface Slow or Unresponsive](#web-interface-slow-or-unresponsive) · [Authentication Issues](#authentication-issues) · [HTTPS Login Shows a Network Error](#https-login-shows-a-network-error) · [Live UI Shows Disconnected With an API Key](#live-ui-shows-disconnected-with-an-api-key)
<!-- /manual-nav -->

## Web Interface Not Loading

Test `http://127.0.0.1:5030` on the host. The isolated service uses 5032. Look for startup failures and the logged listener. On Linux check `ss -ltn`, `systemctl status slskd` or `docker ps` as appropriate. Check which process owns the configured port. A loopback-only listener is intentionally unreachable from another machine. Use the [proxy guide](../reverse_proxy.md) instead of exposing the UI to diagnose it.

## Web Interface Slow or Unresponsive

Compare local and proxied access. Try a clean browser profile, a shorter result list and a small transfer. Check WebSocket forwarding, service restarts and [server resources](../administration/performance.md).

## Authentication Issues

Check that you are using the Web UI account and the correct instance. Follow [password recovery](../getting-started/login.md) or [OIDC recovery](../oidc-authentication.md). Keep the authentication database intact.

## HTTPS Login Shows a Network Error

If Firefox or LibreWolf reports repeated messages such as:

```text
Cookie XSRF-COOKIE-5030 has been rejected because there is an existing secure cookie
```

the same host has usually been opened through both HTTP and HTTPS. Cookies are
host-scoped, not port-scoped or scheme-scoped, so the two listeners were
competing over the same antiforgery cookie name. Current builds mark these
cookies `Secure` on HTTPS and do not mint them from HTTP, preventing the HTTP
listener from replacing the HTTPS cookie. If HTTPS is intentionally disabled,
the HTTP-only deployment uses non-secure cookies as expected.

For an existing browser profile, close the affected tabs and clear site data
for the slskdN host once, then open the HTTPS URL directly. If login still
shows a network error, use the browser's certificate warning page to trust the
configured certificate, or configure a trusted PFX certificate under
`web.https.certificate.pfx` and restart slskdN. A self-signed certificate can
also be valid but still rejected by the browser for API requests until its
exception is accepted.

## Live UI Shows Disconnected With an API Key

If REST API calls work with `X-API-Key` but the browser shows `Disconnected`
and the console reports 401 responses from `/hub/application/negotiate`,
`/hub/search/negotiate`, or `/hub/transfers/negotiate`, the server is likely an
older build that does not promote SignalR query tokens. Current builds support
the API key in both REST headers and SignalR's `access_token` query parameter.
Verify the running version under System -> Info and upgrade to the current
release. Do not put an API key in a normal URL or share it in browser history.
