> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

Select **Skip public discovery** during installation to set `lan_only: true` under `dht` before the first start. To change this later, use System policies, select Save DHT and restart if prompted. Known peers, mesh STUN and local advertising have separate settings.

slskdN connects to the third-party Soulseek peer-to-peer network. Installation
opens one app-selected port for both TCP and UDP in the YunoHost firewall.
Forward the same port through your router if your server is behind NAT and you
want other peers to connect directly.

No local folders are configured for sharing by default. Choose explicitly
which folders to share after installation.

While the package is under catalog review, install the testing branch with:

    sudo yunohost app install https://github.com/snapetech/slskdn_ynh/tree/testing
