---
category: security
audience: users, operators
area: security
action: Set a unique Web UI password before upgrading. Check web.address for remote HTTPS and review the Flatpak migration guide.
breaking: true
---
The shared Web UI password is replaced by a per-start password when no unique password is configured. HTTPS follows the HTTP bind address. Linux installers protect configuration files, AUR verifies archives and Flatpak uses a fork-specific ID with read-only library access. The WebID parser no longer pulls in Lucene.
