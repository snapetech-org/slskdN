# Public package notices checked on 2026-12-30

These observations cover public descriptions. They do not establish
installation support, artifact integrity or the behavior of a new build.

| Public surface | Observed | Publication work |
| --- | --- | --- |
| [Docker Hub](https://hub.docker.com/r/snapetech/slskdn) | The repository API returned an empty description and no overview. | Publish and inspect the [image overview](../../packaging/docker/overview.md). |
| [AUR source](https://aur.archlinux.org/packages/slskdn) and [binary](https://aur.archlinux.org/packages/slskdn-bin) | .362 revisions 8 and 5 mentioned DHT without explaining default participation or address exposure. Both pointed to the previous GitHub owner. | Publish the corrected descriptions and inspect the pacman prompts. |
| [Chocolatey](https://community.chocolatey.org/packages/slskdn/2026121619.0.0.362) | The .362 feed description ended after the feature maturity statement. It omitted discovery controls. | Inspect the next published [description](../../packaging/chocolatey/slskdn.nuspec) and installation prompt. |
| [Homebrew tap](https://github.com/snapetech-org/homebrew-slskdn/blob/76f055ec876b8f89fa1e8100197a7dd2d272c639/Formula/slskdn.rb) | Commit `76f055e` corrected the .362 formula's unprefixed URL and missing DHT notice. All three platform URLs return HTTP 200, and the formula hashes match the published `SHA256SUMS.txt`. | The tap formula and README are corrected. The slskdN release workflow now publishes the same caveat and exact `v` tag for future updates. |
| [Launchpad](https://launchpad.net/~keefshape/+archive/ubuntu/slskdn) | The owner and signing fingerprint matched the smoke configuration. The description omitted exposure. The Jammy index still named the [incomplete package](../../packaging/linux/qualification-20261230.md#ubuntu-and-fedora-packaging) with the same SHA-256. The Noble amd64 index returned HTTP 404. | Correct the package and listing before recommending installation. |
| [Fedora COPR](https://copr.fedorainfracloud.org/coprs/slskdn/slskdn/) | The project API returned a short RPM label and an install command. The package API returned no latest successful build. | Confirm a downloadable build, then review the description and package prompt. |

The Snap Store API for `slskdn` and Flathub API for `tech.snape.slskdN`
returned HTTP 404. The queried WinGet manifest path returned 404 and the
YunoHost catalog index contained no `slskdn` entry. These checks establish
no listing under the queried identifiers. Other names and catalog mirrors
remain unverified.

## Copy for package publishers

Public DHT discovery is on by default. Peers can learn your IP address
and port. Before launch, set `lan_only: true` under `dht` in the active
configuration to skip public discovery. After launch select **Save DHT**
in System policies and restart if prompted. A Soulseek TCP proxy does
not cover UDP discovery. Review [traffic and dependencies](../networking/privacy.md)
before connecting. Use the [installer notice checks](../../scripts/check_install_notices.py)
before publishing and review the resulting public page separately.
