# Web access, HTTPS, login and API keys

<!-- manual-nav -->
[Manual](../README.md) · [Reference](README.md) · [A–Z](../index.md)

[Basic](#basic) · [HTTPS](#https) · [Authentication](#authentication)
<!-- /manual-nav -->

[Configuration reference](../config.md) · [Example YAML](../../config/slskd.example.yml)

## Web Configuration

### Basic

Both HTTP and HTTPS use `web.address` (`SLSKD_HTTP_ADDRESS`). Native installs default to `127.0.0.1`. Docker binds to all container interfaces, so publish the host ports on loopback. Use an explicit IP, `localhost` or `*` for all interfaces. Invalid addresses stop startup.

The default HTTP listen port is 5030, but can be anything between 1 and 65535.

A [unix domain socket](https://en.wikipedia.org/wiki/Unix_domain_socket) can be used on both unix-like operating systems and Windows. The specified socket file path must be absolute, and must point to a file that does not exist (slskd will manage it automatically).

The URL base option allows the application to operate behind a reverse proxy. Setting a base of "slskd" would make the web UI accessible at `http://<host>:<port>/slskd`.

The content path can be used to force the application to serve static web content from a location other than the default (`wwwroot`). The application is designed to decouple the Web UI from the rest of the application to be replaceable.

Logging of HTTP requests is disabled by default.

| Command-Line      | Environment Variable       | Description                                       |
| ----------------- | -------------------------- | ------------------------------------------------- |
| `-l\|--http-port` | `SLSKD_HTTP_PORT`          | The HTTP listen port                              |
| `--http-socket`   | `SLSKD_HTTP_SOCKET`        | The HTTP listen unix domain socket (UDS) path     |
| `--url-base`      | `SLSKD_URL_BASE`           | The base url for web requests                     |
| `--content-path`  | `SLSKD_CONTENT_PATH`       | The path to static web content                    |
| `--http-logging`  | `SLSKD_HTTP_LOGGING`       | Determines whether HTTP requests are to be logged |

#### **YAML**
```yaml
web:
  port: 5030
  socket: ~
  url_base: /
  content_path: wwwroot
  logging: false
```

### HTTPS

The default HTTPS port is 5031, but can be anything between 1 and 65535.

By default, the application generates a new, self-signed X509 certificate at each startup. If, for whatever reason, a self-signed certificate isn't sufficient, or if the certificate needs to be shared among systems or applications, a certificate `.pfx` and password can be defined.

The application can produce a self-signed `.pfx` file and random password using the `--generate-cert` command.

| Command-Line            | Environment Variable        | Description                                                    |
| ----------------------- | --------------------------- | -------------------------------------------------------------- |
| `-L\|--https-port`      | `SLSKD_HTTPS_PORT`          | The HTTPS listen port                                          |
| `-f\|--force-https`     | `SLSKD_HTTPS_FORCE`         | Determines whether HTTP requests are to be redirected to HTTPS |
| `--https-cert-pfx`      | `SLSKD_HTTPS_CERT_PFX`      | The path to the X509 certificate .pfx file                     |
| `--https-cert-password` | `SLSKD_HTTPS_CERT_PASSWORD` | The password for the X509 certificate                          |
| `--no-https`            | `SLSKD_NO_HTTPS`            | Determines whether HTTPS is to be disabled                     |

#### **YAML**
```yaml
web:
  https:
    disabled: false
    port: 5031
    force: false
    certificate:
      pfx: ~
      password: ~
```

### Authentication

The Web UI and API require authentication by default. The username defaults to
`slskd`. Set a unique password using `SLSKD_PASSWORD` or
`web.authentication.password`. On main, when the password is missing, blank or the
legacy value `slskd`, the daemon writes a fresh password on each start to
`data/security/initial-web-password.txt` under the application directory.
The Unix file mode is 0600. See [first login](../getting-started.md#first-run)
before upgrading. A nonempty YAML password overrides `SLSKD_PASSWORD`, and
`--password` overrides both. A blank YAML password leaves a nonempty
environment password in effect. The legacy YAML value `slskd` overrides the
environment and triggers a temporary password. Remove that key before
recreating a container to use the environment password. Startup identifies the winning source without logging its value and
warns when multiple providers supply a password. Restart after changing
credentials. After restart with a persistent password, the daemon removes its
stale temporary password file only if the contents match its generated format;
unrelated files and symlinks are preserved.

When authentication is disabled (`web.authentication.disabled: true` or
`SLSKD_NO_AUTH=true`), unauthenticated access is limited to loopback by
default. To allow remote clients, set `web.allow_remote_no_auth: true` and
configure `web.authentication.passthrough.allowed_cidrs` with the specific
client IP ranges that may connect. The flag alone does not allow every remote
client. For example:

```yaml
web:
  allow_remote_no_auth: true
  authentication:
    disabled: true
    passthrough:
      allowed_cidrs: 192.168.1.0/24
```

If requests pass through a reverse proxy, the application checks the address
of that proxy connection; apply any client-range restriction at the ingress
when appropriate. A 401 in passthrough mode is reported to the request caller
without clearing passthrough state or reloading the whole Web UI.

By default, a random JWT secret key is generated at each start. Restarting the application then invalidates issued JWTs and requires users to sign in again. To preserve sessions across restarts, supply a custom secret between 32 and 255 characters long. That secret can generate valid JWTs for the application, so keep it private.

The JWT TTL option determines how long issued JWTs are valid. It defaults to
`3600000` milliseconds (one hour). Changing the Web UI password affects new
sign-ins; an already issued JWT remains valid until it expires or that session
logs out. Web logout clears browser credentials and requests revocation of the
current JWT. Other tabs using that remembered login reload. An independent
tab-only login keeps its own JWT. If the daemon is unreachable, the token can
remain valid until expiry. OIDC logout here ends the application session only.
Changing the signing key and
restarting invalidates all existing JWT sessions. API keys are independent of
the Web UI password and must be rotated separately.

API keys can be configured to allow for secure communication without requiring the caller to obtain a JWT by signing in with a username and password. Each key must be given a name and a key with a length between 16 and 255 characters (inclusive). Callers may then supply one of the configured keys in the `X-API-Key` header when making web requests. Remember that API keys are secrets, so keep them safe.

Authenticated API-key identities are namespaced as `key:<name>` so they cannot collide with a JWT user's identity. Short-lived JWTs created for API-key SignalR connections keep the same namespaced identity and the key's configured scopes.

Browser SignalR connections also support API-key authentication. The web UI
passes the configured API key as a short-lived SignalR `access_token`; the
server promotes it to a scoped JWT before hub authorization. This keeps live
search, transfer, application-state, and log updates working for API-key-only
operators without requiring a browser password login.

You can generate a random, 32 bit API key by starting the application with `-k` or `--generate-secret` at the command line.

An optional comma separated list of [CIDRs](https://en.wikipedia.org/wiki/Classless_Inter-Domain_Routing) can be defined for each key, which will restrict usage of the key to callers with a remote IP address that falls within one of the defined CIDRs.  The default CIDR list for each key is `0.0.0.0/0,::0`, which applies to any IP address (IPv4 or IPv6).

A common use case for CIDR filtering might be to restrict API access to clients within your home network. Assuming your network uses the common `192.168.1.x` addressing, you could specify a `cidr` of `192.168.1.0/24`, which would apply to any IP between `192.168.1.1` and `192.168.1.254`, inclusive.

Note that CIDR filtering may not work as expected behind a reverse proxy, ingress controller, or load balancer, because the remote IP address will be that of the device that's handling ingress.  This application doesn't support the `X-Forwarded-For` header (or anything like it) because a bad actor can easily fake it.  If you wish to use CIDR filtering in this scenario, you'll need to do it at the point of ingress to your network.

Please also note that using API key authentication without HTTPS is **NOT RECOMMENDED**.  API keys are sent in HTTP headers (and in the case of SignalR, in query parameters) and will be easily accessible to anyone eavesdropping on the network.  This is a risk with JWTs as well, but JWTs expire and API keys don't.  If you choose to use API keys over plain HTTP, seriously consider using CIDR filtering.

| Command-Line     | Environment Variable       | Description                                         |
| ---------------- | -------------------------- | --------------------------------------------------- |
| `-X\|--no-auth`  | `SLSKD_NO_AUTH`            | Determines whether authentication is to be disabled |
| `-u\|--username` | `SLSKD_USERNAME`           | The username for the web UI                         |
| `-p\|--password` | `SLSKD_PASSWORD`           | Persistent Web UI password. Missing, blank or `slskd` generates a temporary password on each start. |
| `--jwt-key`      | `SLSKD_JWT_KEY`            | The secret key used to sign JWTs                    |
| `--jwt-ttl`      | `SLSKD_JWT_TTL`            | The TTL (duration) of JWTs, in milliseconds         |

#### **YAML**
```yaml
web:
  authentication:
    disabled: false
    username: slskd
    password: ""  # generate a temporary password on startup
    jwt:
      key: ~
      ttl: 604800000 # explicit 7-day override; the default is 1 hour
    api_keys:
      my_api_key:
        key: <some example string between 16 and 255 characters>
        cidr: 0.0.0.0/0,::/0
```
