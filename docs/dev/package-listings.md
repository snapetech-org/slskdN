# Public package notices checked on 2026-12-31

These observations cover public descriptions. They do not establish
installation support, artifact integrity or the behavior of a new build.

| Public surface | Observed | Publication work |
| --- | --- | --- |
| [Docker Hub](https://hub.docker.com/r/snapetech/slskdn) | The repository API returned an empty description and no overview. | Publish and inspect the [image overview](../../packaging/docker/overview.md). |
| [AUR source](https://aur.archlinux.org/packages/slskdn) and [binary](https://aur.archlinux.org/packages/slskdn-bin) | The maintained repositories accepted source revision 9 and binary revision 6 with the current owner URL and explicit default-DHT/IP-port warning. An immediate public RPC read still returned revisions 8 and 5, so public-page propagation is unconfirmed. | Recheck the public API after propagation. The new package prompts also describe DHT, UDP coverage and login setup. |
| [Chocolatey](https://community.chocolatey.org/packages/slskdn/2026121619.0.0.362) | The .362 feed description ended after the feature maturity statement. It omitted discovery controls. | Inspect the next published [description](../../packaging/chocolatey/slskdn.nuspec) and installation prompt. |
| [Homebrew tap](https://github.com/snapetech-org/homebrew-slskdn/blob/76f055ec876b8f89fa1e8100197a7dd2d272c639/Formula/slskdn.rb) | Commit `76f055e` corrected the .362 formula's unprefixed URL and missing DHT notice. All three platform URLs return HTTP 200, and the formula hashes match the published `SHA256SUMS.txt`. | The tap formula and README are corrected. The slskdN release workflow now publishes the same caveat and exact `v` tag for future updates. |
| [Launchpad](https://launchpad.net/~keefshape/+archive/ubuntu/slskdn) | The owner and signing fingerprint matched the smoke configuration. A December 31 API read still returned a generic description that omits exposure. The Jammy index still named the [incomplete package](../../packaging/linux/qualification-20261230.md#ubuntu-and-fedora-packaging) with the same SHA-256. The Noble amd64 index returned HTTP 404. | Correct the package and listing before recommending installation. |
| [Fedora COPR](https://copr.fedorainfracloud.org/coprs/slskdn/slskdn/) | The project API returned a short RPM label and an install command. The package API returned no latest successful build. | Confirm a downloadable build, then review the description and package prompt. |

The Snap Store API for `slskdn` and Flathub API for `tech.snape.slskdN`
returned HTTP 404. The queried WinGet manifest path returned 404 and the
YunoHost catalog index contained no `slskdn` entry. These checks establish
no listing under the queried identifiers. Other names and catalog mirrors
remain unverified.

## AUR package revisions

On December 31, the AUR source and binary repositories accepted [revision 9](https://aur.archlinux.org/cgit/aur.git/commit/?h=slskdn&id=03e11242c4135b1c7b598fb55b0d71ff4c049256) and [revision 6](https://aur.archlinux.org/cgit/aur.git/commit/?h=slskdn-bin&id=95351e346ed732f01ead13cfcbbfc85e865dbe0c). Both recipes now use the current repository URL, pin the .362 payload and local packaging files, install the default config as mode 0600, set managed state directories to 0750, and print public-DHT, UDP and login guidance. The source recipe now pins SDK 11.0.101, matching `global.json`.

The source recipe's checksum validation and x86_64 package build passed; the binary recipe's checksum validation and x86_64 package build passed. The source build still emits NuGet vulnerability warnings for dependencies in the existing .362 source archive. An immediate AUR RPC read returned the old revisions, so the public listing must be checked again after propagation. These builds do not qualify a new release.

## Copy for package publishers

Public DHT discovery is on by default. Peers can learn your IP address
and port. Before launch, set `lan_only: true` under `dht` in the active
configuration to skip public discovery. After launch select **Save DHT**
in System policies and restart if prompted. A Soulseek TCP proxy does
not cover UDP discovery. Review [traffic and dependencies](../networking/privacy.md)
before connecting. Use the [installer notice checks](../../scripts/check_install_notices.py)
before publishing and review the resulting public page separately.
