# Cloudron community package (testing)

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

This community package is available in Cloudron's **testing** state. It uses
the public Docker Hub image and stores application state, downloads, and the
shared music directory under Cloudron's persistent `/app/data` mount. The
package starts with root only to assign ownership of the Cloudron-managed
`/app/data` mount. Tini, directory creation, and slskdN then run as the image's
`slskdn` user. The startup script preserves ownership of existing files.

After the source PR is merged, add the versions URL below under Cloudron's
community apps, or install it with `cloudron install --versions-url <url>`.
Run an install, backup/restore, and update cycle before changing the version
state to `published`.

Versions URL:
`https://raw.githubusercontent.com/snapetech-org/slskdN/main/packaging/cloudron/CloudronVersions.json`
