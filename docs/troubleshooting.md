# Troubleshooting

<!-- manual-nav -->
[Manual](README.md) · [Diagnostic guides](troubleshooting/README.md) · [A–Z](index.md)
<!-- /manual-nav -->

Start with the symptom. Check your version and the latest startup log before changing settings.

| Symptom | Start here |
| --- | --- |
| Cannot sign in or lost the password | [Recover Web UI access](getting-started/login.md) · [OIDC](oidc-authentication.md) |
| Web UI unavailable or disconnected | [Check listener, HTTPS and live updates](troubleshooting/web.md) |
| Cannot connect, download or upload | [Peer and server checks](troubleshooting/transfers.md) |
| Permission denied or file missing | [Docker writes](docker-download-permissions.md) · [Destination rules](transfer-operations.md) |
| Public DHT or mesh problems | [Network policy](runtime-feature-gating.md#dht-controls) · [Remote access](networking/remote.md) |
| Slow system or high memory use | [Performance guide](administration/performance.md) |
| Settings revert | [Configuration checks](troubleshooting/settings.md) |
| Migration failed | [Restore](migration/backup.md) · [Database diagnostics](migrations.md) |
| Wishlist, streaming or fingerprint errors | [Feature checks](troubleshooting/features.md) |

## Getting Additional Help

Use `docker logs --tail 100 slskdn`, `journalctl -u slskd -n 100` or the relevant service’s startup output. For a trial use `slskdn-trial`. See [logging options](reference/config-runtime.md#logging-options-and-configurable-loggers) and [known issues](known_issues.md).

Include the build, platform, installation method, expected and observed behaviour, a short reproduction and the relevant redacted error. Remove tokens, addresses, passwords, account names and personal paths. [Ask the community](https://discord.gg/5PyXBfvS6T) or [file an issue](https://github.com/snapetech-org/slskdN/issues/new/choose). Report vulnerabilities [privately](../SECURITY.md).

## Diagnostic guides

<a id="table-of-contents"></a><a id="troubleshooting-guide"></a>

<a id="cant-connect-to-meshpod-network"></a><a id="cant-connect-to-soulseek"></a><a id="connection-issues"></a><a id="download-problems"></a><a id="downloads-failing-with-errors"></a><a id="downloads-stuck-or-not-starting"></a><a id="downloads-very-slow"></a>

**[Connections and transfers](troubleshooting/transfers.md)**

<a id="high-cpu-usage"></a><a id="high-memory-usage"></a><a id="performance-issues"></a><a id="slow-search-results"></a>

**[Resource usage](administration/performance.md)**

<a id="configuration-not-saving"></a><a id="configuration-problems"></a><a id="invalid-configuration-errors"></a>

**[Configuration](troubleshooting/settings.md)**

<a id="authentication-issues"></a><a id="web-interface-issues"></a><a id="web-interface-not-loading"></a><a id="web-interface-slow-or-unresponsive"></a>

**[Browser and authentication](troubleshooting/web.md)**

<a id="automatic-downloads-continue-after-cancellation"></a><a id="chromaprint-fingerprint-attempts-fail"></a><a id="collections-not-sharing"></a><a id="feature-specific-issues"></a><a id="https-login-shows-a-network-error"></a><a id="live-ui-shows-disconnected-with-an-api-key"></a><a id="streaming-not-working"></a><a id="swarm-downloads-not-working"></a><a id="wishlist-not-running"></a>

**[Feature diagnostics](troubleshooting/features.md)**

<a id="check-logs"></a><a id="community-resources"></a><a id="enable-debug-logging"></a><a id="professional-support"></a><a id="reporting-issues"></a>

**[Support and reporting](#getting-additional-help)**
