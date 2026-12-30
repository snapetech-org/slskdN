# Remote access, VPN and CGNAT

<!-- manual-nav -->
[Manual](../README.md) · [Networking and remote access](README.md) · [A–Z](../index.md)

[Reach the Web UI](#reach-the-web-ui) · [Allow peers to connect](#allow-peers-to-connect) · [Use a VPN provider](#use-a-vpn-provider) · [Behind CGNAT](#behind-cgnat)
<!-- /manual-nav -->

## Reach the Web UI

Keep HTTP on loopback when the proxy runs on the same host. First confirm the UI locally. Set a unique Web UI password, configure [reverse proxy forwarding](../reverse_proxy.md) including WebSocket upgrades and use HTTPS. In a separate proxy container, loopback refers to the proxy itself. Use a restricted shared network and only expose the proxy externally. Test login, live transfer updates and logout. Review [OIDC recovery](../oidc-authentication.md) before restricting local login.

## Allow peers to connect

Check the actual listener and NAT target. Default peer traffic uses `50300/tcp`. Public DHT, overlay and QUIC can share `50300/udp`. Web administration uses different ports. Forward only the protocols you intend to support. Check [DHT controls](../runtime-feature-gating.md#dht-controls) independently of firewall settings.

## Use a VPN provider

Follow the [VPN agent setup](../../src/slskdN.VpnAgent/GETTING_STARTED.md). Check provider port forwarding and the observed tunnel address. A provider’s external port can differ from the local listener. Test renewal, route loss and recovery before leaving the client unattended. Stop traffic if the observed route disagrees with your policy.

## Behind CGNAT

A router rule alone cannot establish a public listener behind another upstream NAT. Check whether the provider offers an inbound port. For an experimental alternative, review [self-hosted relay topology](../../src/slskdN.VpnAgent/self-hosted-relay.md) and the [test procedure](../self-hosted-relay-tester-guide.md). A [pod service tunnel](../pod-vpn/vpn-user-guide.md) only serves approved services inside the pod.
