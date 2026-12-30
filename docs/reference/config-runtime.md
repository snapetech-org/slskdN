# Logging, metrics, feature flags and commands

<!-- manual-nav -->
[Manual](../README.md) · [Reference](README.md) · [A–Z](../index.md)

[Instance Name](#instance-name) · [Logging Options and Configurable Loggers](#logging-options-and-configurable-loggers) · [Metrics](#metrics) · [Features](#features) · [Development Flags](#development-flags)
<!-- /manual-nav -->

[Configuration reference](../config.md) · [Example YAML](../../config/slskd.example.yml)

## Other Configuration

### Instance Name

The instance name uniquely identifies the running instance of the application. It is primarily helpful for structured logging in cases where multiple instances are logging to the same remote source.

| Command-Line          | Environment Variable       | Description                              |
| --------------------- | -------------------------- | ---------------------------------------- |
| `-i\|--instance-name` | `SLSKD_INSTANCE_NAME`      | The unique name for the running instance |

#### **YAML**
```yaml
instance_name: default
```

### Logging Options and Configurable Loggers

By default, the application logs to console with colors enabled and writes a rolling log file under `/logs` in the application directory. Disk logs are retained for 14 days. Set `logger.disk` to `false` to disable them, or change `retention.logs` to adjust how many days are kept.

Console colors can be disabled via typical application configuration described below, or by setting the environment variable `NO_COLOR` in accordance with https://no-color.org/.

| Command Line       | Environment Variable           | Description                        |
| ------------------ | ------------------------------ | ---------------------------------- |
| `--disk-logger`    | `SLSKD_DISK_LOGGER`            | Enable logging to disk (enabled by default; set `false` to disable) |
| `--no-color`       | `SLSKD_NO_COLOR` or `NO_COLOR` | Disable console log colors         |

Logs can optionally be forwarded to external services, and the targets can be expanded to any service supported by a [Serilog Sink](https://github.com/serilog/serilog/wiki/Provided-Sinks). Support for targets is added on an as-needed basis and within reason.

The current list of available targets is:

| Command Line       | Environment Variable       | Description                        |
| ------------------ | -------------------------- | ---------------------------------- |
| `--loki`           | `SLSKD_LOKI`               | The URL to a Grafana Loki instance |

#### **YAML**
```yaml
logger:
  loki: ~
  disk: true
  no_color: false
```

### Metrics

The application captures metrics internally and can optionally expose these metrics to be consumed by an instance of Prometheus.  This is a good option for those wanting to tune performance characteristics of the application.

Metrics are disabled by default, and enabling them will make them available at `/metrics`. Authentication is enabled by default, but the password must be set explicitly before the endpoint will start serving authenticated requests.

If the application will be exposed to the internet, it's a good idea to leave this disabled or to set credentials other than the defaults.  Elements of the system configuration, like operating system, architecture, and drive configuration are included and can this can make it easier for an attacker to exploit a vulnerability in your system.

The configured scrape path and the authenticated metrics API routes accept
repeatable `include` and `exclude` query parameters for filtering metric-family
names. Multiple includes match any listed pattern; an exclude match removes
the family. Each parameter accepts up to 8 regular expressions of up to 128
characters, with a 100 ms match timeout. No filter parameters preserve the
existing complete output. These are per-request HTTP filters; CLI and
environment options continue to control endpoint enablement and authentication.

`slskd_enqueue_queue_limit_snapshot_rejections` counts requests rejected from a recent per-user queue snapshot. It helps distinguish repeated queue-limit denials from requests that needed a fresh transfer-history query; it carries no peer labels.


| Command Line         | Environment Variable       | Description                                               |
| -------------------- | -------------------------- | --------------------------------------------------------- |
| `--metrics`          | `SLSKD_METRICS`            | Determines whether the metrics endpoint should be enabled |
| `--metrics-url`      | `SLSKD_METRICS_URL`        | The URL of the metrics endpoint                           |
| `--metrics-no-auth`  | `SLSKD_METRICS_NO_AUTH`    | Disables authentication for the metrics endpoint          |
| `--metrics-username` | `SLSKD_METRICS_USERNAME`   | The username for the metrics endpoint                     |
| `--metrics-password` | `SLSKD_METRICS_PASSWORD`   | The password for the metrics endpoint                     |

#### **YAML**

```yaml
metrics:
  enabled: false
  url: /metrics
  authentication:
    disabled: false
    username: slskd
    password: "" # set a non-empty password before enabling metrics auth
```

### Features

#### slskdN experimental feature flags

The slskdN-specific `feature.Mesh`, `feature.Dht`, `feature.Pods`,
`feature.SocialFederation`, `feature.VirtualSoulfind`, and
`feature.MultiSourceDownloads` values gate their controllers/APIs and related
hosted-service activation. `feature.IdentityFriends` gates Identity/Friends
APIs. These networked experimental flags default to true and can be disabled
independently. Automatic LAN advertising has its own default-off setting,
separate from the Identity/Friends API gate:

```yaml
lan_discovery:
  advertise: false # Set true to advertise the local profile over mDNS at startup
```

Nearby-peer browsing remains user-triggered. Metrics and OpenTelemetry tracing
also remain disabled by default. When the metrics endpoint is enabled,
authentication stays on by default; `metrics.authentication.disabled: true`
is an explicit unauthenticated override.

There is no `mesh.enabled` option. Use the actual independent settings such as
`mesh.enable_dht`, `mesh.enable_overlay`, `dht.enabled`, `overlay.enable`, and
`overlay_data.enable`. `feature.Pods: false` prevents Gold Star pod creation,
publication, and enrollment. Gold Star is independently strictly opt-in:
creation, publication, and automatic enrollment require the daemon environment
variable `SLSKDN_POD_GOLD_STAR_CLUB_AUTOJOIN=true` exactly. Missing, malformed,
or non-`true` values leave it dormant.
See [Runtime Feature Gates and Network Defaults](../runtime-feature-gating.md) for
the current lifecycle boundary, enabled defaults, and explicit reduction examples.

These settings expose separate layers: public BitTorrent DHT rendezvous finds
mesh overlay endpoints, the slskdN mesh DHT stores bounded metadata, and the
mesh overlay carries control messages and file bytes. See [DHT and Mesh
Architecture](../DHT_MESH_ARCHITECTURE.md) for the complete boundary.

#### Public DHT discovery

Public BitTorrent DHT rendezvous is enabled by default. Under **System →
Security & Trust → Policies → Search and Network Policy**, turn on **LAN-only
DHT** to stop public discovery or turn off **Enable DHT rendezvous** to stop
the service. Select **Save DHT**. This dedicated administrator action works
with broad remote YAML editing disabled. Restart when the app reports a pending
restart. See [DHT controls](../runtime-feature-gating.md#dht-controls) for the
equivalent `slskd.yml` settings and the read-only configuration case.

A nonempty `dht.bootstrap_routers` list replaces the default public routers.
Entries may use `host:port` for a custom endpoint.
Host-only entries continue to use the standard UDP port `6881`.

#### VirtualSoulfind v2 BitTorrent

Torrent acquisition is off by default. To enable it, set
`virtualSoulfindV2.backends.torrent.enabled: true`. The default
`private_only: true` mode removes tracker and web-seed URLs from magnets,
disables BitTorrent DHT and PEX, and admits only peers from the configured
source policy. `allowed_peer_sources` accepts `overlay`, `invite_list`, or
`both`; `invite_list` entries use `host:port`. The standalone resolver fetch
uses invite-list peers because its source records do not carry overlay peer
endpoints. Cross-peer Swarm fallback is currently rejected until sender-side
activation and job cancellation are connected; it does not start a torrent
manager. `private_only` also disables local peer discovery engine-wide, which
affects public-mode torrent transfers in the same process.

```yaml
virtualSoulfindV2:
  backends:
    torrent:
      enabled: false
      min_seeders: 3
      private_only: true
      disable_dht: true
      disable_pex: true
      allowed_peer_sources: both
      invite_list: []
```

Several features have been added that aid in the application's development, debugging, and operation but are generally not valuable for most users.

The application can publish Prometheus metrics to `/metrics` using [prometheus-net](https://github.com/prometheus-net/prometheus-net).  This is especially useful for anyone attempting to tune performance characteristics.

The application can publish a Swagger (OpenAPI) definition and host SwaggerUI at `/swagger` using [Swashbuckle](https://github.com/domaindrivendev/Swashbuckle.AspNetCore).  This is useful for anyone developing against the application API and/or creating a new web interface.

| Command-Line   | Environment Variable       | Description                                                                               |
| -------------- | -------------------------- | ----------------------------------------------------------------------------------------- |
| `--swagger`    | `SLSKD_SWAGGER`            | Determines whether Swagger (OpenAPI) definitions and UI should be available at `/swagger` |

#### **YAML**
```yaml
feature:
  swagger: false
```

### Development Flags

Several additional feature flags are provided to change the application's runtime behavior, which is helpful during development. Available feature flags are:

| Flag                             | Environment Variable                 | Description                                                      |
| -------------------------------- | ------------------------------------ | ---------------------------------------------------------------- |
| `-d\|--debug`                    | `SLSKD_DEBUG`                        | Run the application in debug mode.  Produces verbose log output. |
| `--experimental`                 | `SLSKD_EXPERIMENTAL`                 | Run the application in experimental mode.  YMMV.                 |
| `-n\|--no-logo`                  | `SLSKD_NO_LOGO`                      | Don't show the application logo on startup                       |
| `-x\|--no-start`                 | `SLSKD_NO_START`                     | Bootstrap the application, but don't start                       |
| `--no-config-watch`              | `SLSKD_NO_CONFIG_WATCH`              | Don't watch the configuration file for changes                   |
| `--no-connect`                   | `SLSKD_NO_CONNECT`                   | Start the application, but don't connect to the server           |
| `--no-share-scan`                | `SLSKD_NO_SHARE_SCAN`                | Don't perform a scan of shared directories on startup            |
| `--force-share-scan`             | `SLSKD_FORCE_SHARE_SCAN`             | Force a scan of shared directories on startup                    |
| `--force-migrations`             | `SLSKD_FORCE_MIGRATIONS`             | Force database migrations to be applied on startup               |
| `--no-version-check`             | `SLSKD_NO_VERSION_CHECK`             | Don't perform a version check on startup                         |
| `--log-sql`                      | `SLSKD_LOG_SQL`                      | Log SQL queries generated by Entity Framework                    |
| `--log-unobserved-exceptions`    | `SLSKD_LOG_UNOBSERVED_EXCEPTIONS`    | Log unobserved Exceptions (caution: verbose)                     |
| `--volatile`                     | `SLSKD_VOLATILE`                     | Use volatile data storage (all data will be lost at shutdown)    |
| `--case-sensitive-regex`         | `SLSKD_CASE_SENSITIVE_REGEX`         | User-defined regular expressions are case sensitive              |
| `--legacy-windows-tcp-keepalive` | `SLSKD_LEGACY_WINDOWS_TCP_KEEPALIVE` | Use a legacy TCP keepalive strategy for older Windows versions   |

#### **YAML**
```yaml
debug: false
flags:
  no_logo: false
  no_start: false
  no_config_watch: false
  no_connect: false
  no_share_scan: false
  force_share_scan: false
  force_migrations: false
  no_version_check: false
  log_sql: false
  experimental: false
  volatile: false
  case_sensitive_reg_ex: false
  legacy_windows_tcp_keepalive: false
```

## Commands

The application can be run in "command mode", causing it to execute a command and quit immediately. Available commands are:

| Command                          | Description                                         |
| -------------------------------- | --------------------------------------------------- |
| `-v\|--version`                  | Display the current application version             |
| `-h\|--help`                     | Display available command-line arguments            |
| `-e\|--envars`                   | Display available environment variables             |
| `-g\|--generate-cert`            | Generate an X509 certificate and password for HTTPS |
| `-k\|--generate-secret <length>` | Generate a random secret of the specified length    |

#### Legacy Virtual Soulfind bridge

The optional `virtualSoulfind.bridge` listener binds to `127.0.0.1` and requires
authentication by default. Set `bindAddress` to a non-loopback IP only when
`requireAuth` is `true` and `password` contains a strong secret; insecure
non-loopback configurations are rejected at startup. `maxRequestsPerMinute`
and `maxTransfersPerSession` bound work initiated by each legacy connection.
