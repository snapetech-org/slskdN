# Experimental mesh transport status

This file replaces an obsolete setup guide. The former instructions claimed
that WebSocket, HTTP tunnel, obfs4 and meek settings make general slskdN traffic
look like ordinary web traffic. That claim was too broad and the examples were
not qualified as a complete route. Do not rely on those settings to bypass
network controls or to conceal all application traffic.

Experimental transport selection is limited to selected mesh paths. It does
not wrap the official Soulseek server connection or the separate public
BitTorrent DHT rendezvous path. A fallback to the ordinary route may expose the
same address and traffic metadata as before. See the current
[Soulseek type-1 obfuscation guide](../soulseek-type1-obfuscation.md) and
[security non-goals](../security/security-non-goals.md).

Soulseek type-1 obfuscation is a separate protocol feature. It is not encryption
or anonymity; see [its runtime scope and limits](../soulseek-type1-obfuscation.md).
