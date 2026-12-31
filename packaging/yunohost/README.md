# YunoHost packaging

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

## Package status

The package tree lives in `packaging/yunohost/slskdn_ynh`. The [catalog checked on December 30](https://github.com/YunoHost/apps/blob/71f3808c0ddc8c51bf6e49750edda840b5e8b47f/apps.toml) had no slskdN entry. The expected package repository returned HTTP 404 to this checkout. Treat this package as a local candidate. A successful installation from the public catalog has yet to be demonstrated.

The manifest pins both .362 glibc bundles. The installation question **Allow public BitTorrent DHT discovery on first launch?** defaults to public. Select **Skip public discovery** to write `lan_only: true` under `dht` before the service starts. Upgrades preserve the existing configuration.

The [template check](../../scripts/test-yunohost-discovery.py) exercised both choices on the verified x64 release in a private network namespace. Both starts authenticated under `/slskdn` and reported the selected policy. This check renders the template locally. It does not run the YunoHost helpers, Nginx or firewall.

```sh
unshare --map-current-user --keep-caps -n sh -ec 'ip link set lo up && python3 -B scripts/test-yunohost-discovery.py slskdn-main-linux-glibc-x64.zip'
```

## Publication

Run the YunoHost package linter, then validate install, upgrade, backup, restore and URL changes with package_check. The [sync helper](../../scripts/sync-yunohost-package.sh) targets the separate testing branch and checks for the legacy origin. It cannot publish from the current organization checkout. Verify the destination and access before enabling sync. Keep catalog promotion separate from testing.
