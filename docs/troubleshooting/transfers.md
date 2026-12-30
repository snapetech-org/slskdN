# Connection and transfer problems

<!-- manual-nav -->
[Manual](../README.md) · [Diagnostic guides](README.md) · [A–Z](../index.md)

[Cannot connect to Soulseek](#cannot-connect-to-soulseek) · [Stuck, slow or failed downloads](#stuck-slow-or-failed-downloads) · [Can't Connect to Mesh/Pod Network](#cant-connect-to-meshpod-network)
<!-- /manual-nav -->

## Cannot connect to Soulseek

Confirm that the daemon started, then check **System** for the actual failure. A successful Web UI login tests a different account. Verify [Soulseek credentials](../reference/config-soulseek.md#username-and-password) and check whether the same account is already connected elsewhere. For timeouts check DNS, outbound reachability to the configured server, proxy settings and VPN routing.

## Stuck, slow or failed downloads

1. Check whether the remote peer has a queue, is offline or has denied access. Compare a small file from another user. A queue position alone does not establish a network problem.
2. If several active peers fail, check the peer listener, advertised port and protocol across the host firewall, Docker mappings, router and VPN. The usual incoming peer listener is `50300/tcp`. Changing it to the Soulseek server port will not fix an outbound connection failure.
3. Check [upload limits](../reference/config-limits.md), current jobs, disk space and the incomplete and final paths. Confirm the service identity can write at both ends. [Docker checks](../docker-download-permissions.md#verify-the-actual-container-permissions)
4. For a completed transfer, check [destination templates, duplicates and permissions](../transfer-operations.md). For repeated attempts check [automatic retry and replacement](../automation/recovery.md) before adding another request.
5. If uploads fail after a library change, confirm the exact share root and alias, directory visibility, service read permission and scan status.

## Can't Connect to Mesh/Pod Network

1. Check **System → Overview → Network**. Public DHT discovery is enabled by
   default. In **LAN-only DHT** mode, the public node count stays at zero.
   A zero count alone says little about ordinary Soulseek transfers.
2. If you want public discovery, check [DHT controls](../runtime-feature-gating.md#dht-controls).
   Enable rendezvous, switch off LAN-only mode, save and restart. Confirm that
   your configuration has no `feature.Dht: false` override.
3. Check the [peer ports](../getting-started.md#first-run-ports). Allow outbound
   UDP to reach the public DHT. For inbound connections, verify both
   `50300/udp` and `50300/tcp` in the container, firewall and router or VPN.
   Use your configured ports if they differ.
4. If public discovery works but peers or pods remain unavailable, check
   [mesh and pod settings](../runtime-feature-gating.md#feature-and-service-lifecycle-gates)
   and the daemon logs for overlay connection failures.
