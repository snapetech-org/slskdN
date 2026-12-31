# Docker Permissions for Download Destinations

<!-- manual-nav -->
[Manual](README.md) · [Choose an installation](installation/README.md) · [A–Z](index.md)

[The short version](#the-short-version) · [Choose one container identity](#choose-one-container-identity) · [Configure every writable path](#configure-every-writable-path) · [Verify the actual container permissions](#verify-the-actual-container-permissions) · [Troubleshooting](#troubleshooting)
<!-- /manual-nav -->

This guide explains how to make multiple download destinations writable by
slskdN when the application runs in Docker or Docker Compose.

## The short version

Use separate host directories for new downloads and the library you share.
Keep the library read-only, including through any other bind mounts. The
examples here use a dedicated writable download tree under
`/srv/slskdn/downloads`.

For example, map the music download directory in Compose as follows.

```yaml
- /srv/slskdn/downloads/music:/downloads/music:rw
```

It is not sufficient by itself. `:rw` only says that Docker should not mount
the target read-only. The host directory still has to be writable by the
numeric user and group that run slskdN inside the container.

The path in `destinations.folders[].path` is always the **container path**.
The host path belongs only on the left side of the volume mapping:

```yaml
destinations:
  folders:
    - name: Music
      path: /downloads/music
      default: true
    - name: Audiobooks
      path: /downloads/audiobooks
```

```yaml
services:
  slskdn:
    image: ghcr.io/snapetech-org/slskdn:latest
    user: "1000:1000"
    volumes:
      - type: bind
        source: /srv/slskdn/app
        target: /app
        read_only: false
      - type: bind
        source: /srv/slskdn/downloads/music
        target: /downloads/music
        read_only: false
      - type: bind
        source: /srv/slskdn/downloads/audiobooks
        target: /downloads/audiobooks
        read_only: false
    restart: unless-stopped
```

The `source` paths are on the Docker host. The `target` paths are the paths
that must appear in the slskdN YAML configuration. Short syntax such as
`/srv/slskdn/downloads/music:/downloads/music:rw` is equivalent to the long syntax above.

### Review storage before changing it

In **System → Info → Setup Health**, sign in as an administrator and select
**Storage Review**. This on-demand check lists configuration keys. Index
`[0]` means the first configured entry. It omits paths and share aliases.
It checks the running download and incomplete folders, current named
destinations and positive share roots, even when exclusions hide a subtree.

Linux and macOS check directory access with the server's account. Windows
requests permission to list the directory and add files and subdirectories.
**Read only** indicates a read-only filesystem response. **Write denied**
can also result from permissions. **Read and write** on a share deserves
review. **Unknown** means a check was inconclusive. Verify it manually.
Directory access does not guarantee access to each file, free space, or
protection from changes through another mount. The check compares nested
roots and Linux bind mounts. It cannot identify every network filesystem
alias or mount below a root. No test file is created.

To preview a proposed layout from a source checkout, use Python 3.9+ on
Linux with the daemon's user, groups and mount namespace. Supply existing,
absolute directories. Repeat `--share` and `--destination` for additional
roots. Omit `--destination` if there are no named destinations.

```sh
python3 scripts/check-storage-layout.py --share /music \
  --downloads /downloads --incomplete /stage --destination /archive
```

Add `--target-file /downloads/album/track.flac` for each proposed file.
Use an existing parent under a declared output directory. The preview
reports collisions, duplicate targets, indirect paths and shared mount
aliases by index. It never creates, replaces or deletes files. A new
target can still be unsafe if the parent overlaps a share. Recheck just
before writing because the layout can change.

Exit 1 means review the output for overlap, writable shares, unwritable
outputs, target conflicts or unknown paths. Exit 0 covers only the supplied paths.

Before enabling deletion, tagging or remediation, keep an independent
backup of the files, configuration and mount definitions. Test any write
feature on a disposable copy first. Pause transfers before switching paths.
Keep the original directories intact, restart the application after changes
and repeat Storage Review. Verify one download before resuming transfers.
If the result is unexpected, stop writes, restore the prior mounts and
configuration, and reconcile new downloads separately. Restore changed
files from the backup before rescanning. Reverting settings alone cannot undo
file changes.

## Choose one container identity

### Recommended for bind mounts

Set the user and group to the host IDs that should own new files:

```yaml
user: "1000:1000"
```

For `docker run`, pass `--user 1000:1000`. Remove `PUID` and `PGID` in
this mode. Prepare writable host directories, including the app data mount,
before first start.

Docker can set `HOME=/` when the numeric user has no account in the image.
If the home is missing, set to the root directory or unwritable, the
non-root launcher uses the app directory for the runtime's per-user files.
Keep that directory private. An explicit writable home is preserved.

Find the owner of an existing host directory with:

```bash
stat -c '%u:%g %A %n' \
  /srv/slskdn/downloads/music \
  /srv/slskdn/downloads/audiobooks
```

If the directories should be owned by UID `1000` and GID `1000`, for example:

```bash
sudo chown -R 1000:1000 \
  /srv/slskdn/downloads/music \
  /srv/slskdn/downloads/audiobooks
sudo chmod -R u+rwX \
  /srv/slskdn/downloads/music \
  /srv/slskdn/downloads/audiobooks
```

Replace `1000:1000` with the actual host UID and GID. If the directories are
shared by several host accounts, use a dedicated group and grant that group
`rwX` access instead of making the directories world-writable.

### Default image user

Without a user override the container starts as the built-in `slskdn` user.
New Docker-managed volumes mounted at `/app` or `/downloads` inherit the image's
directory ownership. For existing volumes, keep the runtime IDs used to create
their files or update the ownership on the host before starting.

### Legacy `PUID` and `PGID` migration

Existing deployments using `PUID` or `PGID` can switch to the matching numeric
`user:` as shown above. To retain entrypoint-based identity remapping, select the
root bootstrap explicitly:

```yaml
user: "0:0"
environment:
  PUID: "1000"
  PGID: "1000"
```

For `docker run`, pass `--user 0:0` with the existing variables. The launcher
rejects `PUID=0`, sets ownership of the app directory itself, and starts Tini
and slskdN as the selected non-root user. Download bind mounts still require
host-side permissions.

## Configure every writable path

Every path used for downloads must be writable by the runtime identity. This
includes:

- each `destinations.folders[].path`;
- `directories.downloads`, when it is used as the default or fallback; and
- `directories.incomplete`, if it is configured outside the writable `/app`
  volume.

For example, if incomplete files are kept under `/downloads/incomplete`, mount
that host directory too:

```yaml
volumes:
  - /srv/slskdn/downloads/incomplete:/downloads/incomplete:rw
```

If the configured path is `/app/incomplete`, it is covered by the writable
`/app` mapping instead. A host path in the YAML does not grant access to a
directory that was mounted at a different container path.

Keep library/share mounts read-only when slskdN only needs to serve them:

```yaml
- /srv/media/library:/music:ro
```

Only application state, incomplete downloads, and final download destinations
need write access.

## Verify the actual container permissions

Changing a Compose file's volume mapping requires container recreation:

```bash
docker compose up -d --force-recreate slskdn
```

Replace `slskdn` with the service name in the Compose file. Then check the
identity and every destination from inside the running container:

```bash
docker compose exec slskdn sh -c '
  id
  for d in /downloads/music /downloads/audiobooks; do
    if test -d "$d" && test -r "$d" && test -w "$d" && test -x "$d"; then
      echo "$d: writable"
    else
      echo "$d: NOT writable"
    fi
  done
'
```

The output from `id` must match the UID/GID used when preparing the host
directories. To test an actual file creation and deletion, use a temporary
marker in the destination:

```bash
docker compose exec slskdn sh -c \
  'touch /downloads/music/.slskdn-write-test && rm /downloads/music/.slskdn-write-test'
```

## Troubleshooting

### `Permission denied`

Compare the `id` output inside the container with the owner from `stat` on the
host. Correct the host owner, group, ACL, or Compose `PUID`/`PGID` values. A
directory also needs execute (`x`) permission so the process can traverse it;
files being overwritten need write permission themselves.

### `Read-only file system` or a failed write test

Check both sides of the mount for read-only settings:

- remove `:ro` and use `:rw` for a destination;
- set `read_only: false` in long Compose syntax; and
- check whether the host filesystem or NAS export itself is mounted read-only.

### `Operation not permitted` while running `chown`

For NFS, `root_squash` and server-side ownership rules can prevent a container
from changing ownership. For CIFS/SMB, the UID/GID and mode are commonly set
when the host mounts the share, for example:

```text
uid=1000,gid=1000,dir_mode=0770,file_mode=0660
```

Fix the ownership or ACL at the NAS/export or host mount layer, then make the
container's `PUID`/`PGID` match it. Do not rely on a recursive `chown` inside
the container for network storage.

### The destination does not exist

Confirm that the YAML path exactly matches the Compose `target` path. After
adding or changing a bind mount, run `docker compose up -d --force-recreate`
so Docker creates the new container with the updated mounts.

Do not solve permission errors with `chmod 777`. Use a matching owner, a
dedicated group, or an explicit ACL so that the writable surface stays limited
to the directories that need it.
