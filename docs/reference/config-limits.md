# Limits, groups, queues and blacklists

<!-- manual-nav -->
[Manual](../README.md) · [Reference](README.md) · [A–Z](../index.md)

[Global Slot and Speed Limits](#global-slot-and-speed-limits) · [Global Upload Limits](#global-upload-limits) · [Groups](#groups) · [Built-In Groups](#built-in-groups) · [User Blacklist](#user-blacklist) · [User Defined Groups](#user-defined-groups) · [Example](#example) · [Managed Blacklist](#managed-blacklist)
<!-- /manual-nav -->

[Configuration reference](../config.md) · [Example YAML](../../config/slskd.example.yml)

## Limits and User Groups

### Global Slot and Speed Limits

Global slot and speed behave as a hard limit, additive across all groups. These values should be set as high as practical for the application's environment; more granular controls should be defined at the group level.

A change to slot limits requires an application restart to take effect, while speed limits can be adjusted at runtime.

The optional Soulseek download limits below are available under
`transfers.download` (also accepted as `global.download`). `slots_per_user`
limits the number of outstanding requests to one peer, including files queued
remotely and active transfers. `max_queued_bytes_per_user` budgets the requested
file sizes for those same requests. A file larger than the budget may run on
its own. Zero disables either per-peer limit.

With `remote_queue_slots` set above zero, a file that is waiting on a peer
releases its global slot and gets a slot again before starting the transfer.
At most `slots + remote_queue_slots` requests can be outstanding across all
peers. At zero, remotely queued files continue to hold their global slot.
Files waiting for admission stay locally queued.

| Command-Line             | Environment Variable         | Description                                      |
| ------------------------ | ---------------------------- | ------------------------------------------------ |
| `--upload-slots`         | `SLSKD_UPLOAD_SLOTS`         | The limit for the total number of upload slots   |
| `--upload-speed-limit`   | `SLSKD_UPLOAD_SPEED_LIMIT`   | The total upload speed limit, in kibibytes       |
| `--download-slots`       | `SLSKD_DOWNLOAD_SLOTS`       | The limit for the total number of download slots |
| `--download-speed-limit` | `SLSKD_DOWNLOAD_SPEED_LIMIT` | The total download speed limit, in kibibytes     |
| `--download-destination-subdirectory` | `SLSKD_DOWNLOAD_DESTINATION_SUBDIRECTORY` | Relative completed-download path template. When omitted, explicit legacy layout/template settings remain active; otherwise the source directory is used. See [Transfer Operations](../transfer-operations.md) for supported tokens and safety rules. |
| `--download-destination-exists` | `SLSKD_DOWNLOAD_DESTINATION_EXISTS` | Behavior when a completed filename already exists: `rename` (default) or `overwrite` |
| `--download-destination-permissions-mode` | `SLSKD_DOWNLOAD_DESTINATION_PERMISSIONS_MODE` | Optional chmod-style mode applied to new completed files and directories on non-Windows systems |
| `--download-completed-layout` | `SLSKD_DOWNLOAD_COMPLETED_LAYOUT` | Legacy completed-download layout: `remote_folder`, `uploader_folder`, `batch_id`, or `flat`. Used only when `destination.subdirectory` is omitted. |
| `--download-completed-path-template` | `SLSKD_DOWNLOAD_COMPLETED_PATH_TEMPLATE` | Legacy path template used only when `destination.subdirectory` is omitted. Tokens: `{uploader}`, `{remote_folder}`, `{remote_parent}`, `{remote_filename}`, `{batch_id}`, `{request_name}`, `{date}` / `{date:yyyy-MM}`. |
| `--download-retry-partial` | `SLSKD_DOWNLOAD_RETRY_PARTIAL` | How to handle partial files between direct download attempts: `resume` or `overwrite` |
| `--download-retry-incomplete` | `SLSKD_DOWNLOAD_RETRY_INCOMPLETE` | Legacy alias for the retry strategy; `partial` takes precedence when both are set |
| `--download-retry-attempts` | `SLSKD_DOWNLOAD_RETRY_ATTEMPTS` | Maximum direct download attempts (1–20) |
| `--download-retry-delay` | `SLSKD_DOWNLOAD_RETRY_DELAY` | Initial delay between direct download attempts, in milliseconds |
| `--download-retry-max-delay` | `SLSKD_DOWNLOAD_RETRY_MAX_DELAY` | Maximum delay between direct download attempts, in milliseconds |

#### **YAML**
```yaml
transfers:
  upload:
    slots: 20
    speed_limit: 1000 # kibibytes
  download:
    slots: 500
    slots_per_user: 0
    max_queued_bytes_per_user: 0
    remote_queue_slots: 0
    speed_limit: 1000
    destination:
      subdirectory: '${SOURCE_DIRECTORY}'
      exists: rename # rename or overwrite
      permissions:
        # mode: '0644' # chmod-style mode; new directories get corresponding execute bits (non-Windows only)
    # Legacy layout and template keys are read only when destination.subdirectory is omitted.
    # completed_layout: remote_folder
    # completed_path_template: '{uploader}/{remote_folder}'
    retry:
      partial: resume # resume or overwrite
      # incomplete: resume # legacy alias; partial takes precedence when both are set
      attempts: 1
      delay: 5000 # milliseconds
      max_delay: 60000 # milliseconds
    auto_retry:
      enabled: true
      retry_delay_seconds: 1800
      check_interval_seconds: 300
      max_attempts: 5
      max_files_per_cycle: 10
      max_files_per_peer_per_cycle: 1
      peer_cooldown_seconds: 900
      alternate_sources_enabled: true
      max_alternate_source_searches_per_cycle: 1
      alternate_source_size_tolerance_percent: 5
```

The older `global` key is still accepted so existing deployments can upgrade without an immediate edit. New configuration should use `transfers`.

An explicit per-request destination continues to take precedence over the
global subdirectory template. Generated destinations are normalized under the
configured download roots before any file is moved. Existing legacy layout and
template settings remain effective when `destination.subdirectory` is absent.
See [Transfer Operations](../transfer-operations.md) for token behavior, API
metadata, collision handling, and directory permissions.

Download auto-retry is enabled by default, and `max_attempts: 5` bounds retry
churn per persisted download request across process restarts. Existing legacy
transfers without a request identity fall back to the process-lifetime guard.
Set `max_attempts: 0` only when you explicitly want unlimited automatic retries. The loop is
intentionally conservative for Soulseek network health: retries are delayed
after a failure, scans are bounded globally, and each scan only contacts a small
number of files per peer with a peer cooldown between attempts. When alternate
sources are enabled, auto-retry first tries cooled-down local HashDb inventory
candidates, then uses at most the configured number of bounded alternative-source
searches per scan before falling back to the original
peer. Mesh/swarm retry policies can be more aggressive because those paths use
slskdN-controlled transport budgets; direct Soulseek retry should stay
respectful of remote client queue, file, and megabyte limits.

#### Auto-replace stuck downloads

```yaml
auto_replace:
  interval_seconds: 300
  size_threshold_percent: 0 # exact-size alternatives; raise this to allow a difference
  max_retries: 3 # persisted replacement attempts per download request; 0 = unlimited
```

Auto-replace is a separate background feature from download auto-retry. It
searches for an alternative source for terminal timeout/error/rejection states,
then preserves the stable download-request identity when it swaps sources. The
retry budget is persisted with the transfer history, and failed rows remain
available for manual review. The legacy `transfers.download.auto_replace_*`
aliases remain accepted for existing configurations.

### Global Upload Limits

Global upload limits define the number of queued, daily, and weekly uploads on a _per user_ basis.  These limits behave as defaults and are applied if limits for a user's group have not been set.

Limits are evaluated when a user attempts to enqueue a file.  Queued limits behave exactly as those in other clients; if a limit would be exceeded if the requested file were accepted the request is rejected with the standard messages `Too many files` or `Too many megabytes`, depending on which limit was hit.  These messages are used by other clients to determine whether to retry the transfer later.

If a daily or weekly limit would be exceeded, the request is rejected with a message like `Too many files this week` or `Too many failures today`, depending on which limit is hit.  Transfers rejected with one of these messages should not be retried by other clients (at least, that's the goal!).

The transfers database for the application is used to calculate the statistics used to make limit decisions.  If this database is deleted, moved, cleared, or if the 'volatile' option is set (preventing the database from being persisted to disk), these limits won't work reliably.  Because of the asynchronous nature of the application it's possible for limits to be exceeded if the requests are 'in flight' while data is being persisted, but the number of excess transfers should never be significant.

Note that while it's possible to set the `failures` option for `queued`, it has no effect.

#### **YAML**
```yaml
transfers:
  upload:
    limits:
      queued:
        files: 500
        megabytes: 5000
      daily:
        files: 1000
        megabytes: 10000
        failures: 200
      weekly:
        files: 5000
        megabytes: 50000
        failures: 1000
```

The older `transfers.limits` and `global.limits` layouts are still accepted for
existing deployments. New configuration should keep upload limits under
`transfers.upload.limits`.

### Groups

User groups are used to control upload slots, speed limits, and queue behavior on a per-user basis.

Each group has a priority, starting from 1, determining the order in which groups are prioritized in the upload queue. A lower number translates to higher priority, and Upload slots are granted to higher priority groups before lower priority groups.

Groups have a queue strategy, either `FirstInFirstOut` or `RoundRobin`. This setting determines how uploads from multiple users in the same group are processed; `FirstInFirstOut` processes uploads in the order in which they were enqueued, while `RoundRobin` processes uploads in the order in which the user was ready to receive the upload.

[Upload slots and speed limits](#global-slot-and-speed-limits) configured at the group level can be used to create constraints in addition to global settings. If group-level limits exceed global settings, global settings become the constraint. Slots and speed limit settings default to `int.MaxValue`, effectively deferring to the global limits.

[Upload limits](#global-upload-limits) can be configured at the group level to override the global defaults.  If neither global defaults nor group limits are set, uploads are unlimited.  If global defaults are set and unlimited uploads for a group are desired, set values to `int.MaxValue` or `2147483647`.  While not technically unlimited, this number translates to over 2 petabytes, which would be an impressive amount of data to move peer to peer in a week.

For compatibility, slskdN still accepts `limits` as a sibling of `upload` inside each group. New configuration should nest group limits under `upload`.

The general configuration for a group is as follows:

#### **YAML**
```yaml
upload:
  priority: 500 # 1 to 2147483647
  strategy: roundrobin # roundrobin or firstinfirstout
  slots: 10 # 1 to 2147483647
  speed_limit: 100 # in KiB/s, 1 to 2147483647
  limits:
    queued:
      files: 500 # 1 to 2147483647
      megabytes: 5000 # 1 to 2147483647
    daily:
      files: 1000
      megabytes: 10000
      failures: 200 # 1 to 2147483647
    weekly:
      files: 5000
      megabytes: 50000
      failures: 1000
```

### Built-In Groups

The `default` built-in group contains all users who have not been explicitly added to a user-defined group, are not privileged, and haven't been identified as leechers.

The `leechers` built-in group contains users that have not been explicitly added to a user-defined group, are not privileged, and have shared file and/or directory counts less than the configured `thresholds` for the group. By default, users must share at least one directory with one file to avoid being identified as leechers.

The `privileged` built-in is used to prioritize users who have purchased privileges on the Soulseek network. This groups is not configurable, has a priority of 0 (the highest), a strategy of `FirstInFirstOut`, and can use any number of slots up to the global limit.  Users in this group are also not subject to any limits; they can enqueue any number of files they wish.

It is impossible to explicitly assign users to these built-in groups, but the priority, number of slots, speed, and queue strategy can be adjusted (excluding `privileged`).

Group configuration is accepted either at top level as `groups` or under
`transfers.groups`. New configuration should use `transfers.groups`.

#### **YAML**
```yaml
transfers:
  groups:
    default:
      upload:
        priority: 1
        strategy: roundrobin
        slots: 10
        speed_limit: 50000 # kibibytes
        limits:
          queued:
            files: 150
            megabytes: 1500
          daily:
            files: 2147483647 # effectively unlimited, weekly still applies
            megabytes: 2147483647
          weekly:
            files: 1500
            megabytes: 15000
            failures: 150
    leechers:
      thresholds:
        files: 1
        directories: 1
      upload:
        priority: 99
        strategy: roundrobin
        slots: 1
        speed_limit: 100
        limits:
          queued:
            files: 15
            megabytes: 150
          daily:
            files: 30
            megabytes: 300
            failures: 10
          weekly:
            files: 150
            megabytes: 1500
            failures: 30
```

### User Blacklist

A fourth built-in group, `blacklisted`, is used to disallow other users from various activities.

Blacklisted users are prevented from:
- Receiving search results
- Browsing files
- Retrieving directory contents
- Enqueueing downloads

Private and chat room messages from blacklisted users are also ignored.

Users can be blacklisted by adding their username to the `members` list. Additionally, users can be blacklisted by IP address, or range of addresses by adding a CIDR entry to the `cidrs` list. Username regular expressions can be added to `patterns` for families of abusive or disposable usernames.

Blacklisted users cannot queue new files. When the running daemon applies a change to `transfers.groups.blacklisted.members`, it tries to cancel unfinished uploads and downloads for each newly listed username. Check both queues afterwards. This cancellation step compares explicit usernames. Changes to patterns, CIDRs and managed lists do not trigger that same username comparison.

[Hiding a peer in search results](../user-guide/search.md#clean-up-without-losing-files) only changes what this browser shows.

A managed blacklist file may also be used to achieve the same effects.  Read more about this in the [Managed Blacklist](#managed-blacklist) section below.

**YAML**
```yaml
transfers:
  groups:
    blacklisted:
      members:
        - <username to blacklist>
      cidrs:
        - <CIDR to blacklist, e.g. 255.255.255.255/32>
      patterns:
        - ^spammer_[0-9]+$
```

### User Defined Groups

In the group configuration, any number of user-defined groups can be added under the `user_defined` key.

User-defined groups use the same configuration as built-in groups and allow a list of `members` containing the usernames of users assigned to the group.

Assign each username to only one explicit group. The daemon rejects duplicate memberships during configuration validation. Network privileges can still give a user the built-in `privileged` group.

To limit uploads by extension, set `upload.allowed_file_types` in the group, as in the example below. Include the leading dot. The check ignores case and applies when a peer queues a file. An empty list removes the extension restriction.

#### **YAML**
```yaml
transfers:
  groups:
    user_defined:
      my_custom_group_name:
        upload:
          allowed_file_types: [".flac", ".mp3", ".opus"]
          priority: 500
          strategy: roundrobin
          slots: 10
          speed_limit: 100
          limits:
            queued:
              files: 1000 # override global default
        members:
          - bob
          - alice
```

### Example

In the following example:

* All leechers share one slot and can download at a maximum speed of 100 KiB/s.  Leechers can only download if fewer than 20 other uploads are in progress to other users.
* Users that aren't leechers and that aren't in the `my_buddies` group (`default` users) share 10 slots among them and can download at the global maximum speed of 1000 KiB/s, but only if fewer than 20 upload slots are being used by users in the `my_buddies` group.
* Users in the `my_buddies` group share 20 slots among them and can download at the global maximum speed. Ten upload slots are reserved for users in this group, and users `alice` and `bob` are members.

```yaml
transfers:
  upload:
    slots: 20
    speed_limit: 1000
  download:
    slots: 500
    speed_limit: 1000
  groups:
    default:
      upload:
        priority: 500
        strategy: roundrobin
        slots: 10
    leechers:
      upload:
        priority: 999
        strategy: roundrobin
        slots: 1
        speed_limit: 100
    user_defined:
      my_buddies:
        upload:
          priority: 250
          queue_strategy: firstinfirstout
          slots: 20
        members:
          - alice
          - bob
```

### Managed Blacklist

A managed blacklist (also called a blocklist) can be specified to disallow interaction with known undesirable actors.  Users whose IP address matches an entry on this list are functionally the same as users added to the [User Blacklist](#user-blacklist) described above and are disallowed any interactions with shares or files.

Blacklists/blocklists designed for use with other P2P applications (such as BitTorrent) are supported; specifically the P2P, DAT, and CIDR formats.

When enabled, the specified file is validated by reading the first few lines of the file to automatically detect the format.  If the file doesn't exist, can't be read, the format can't be detected, or if it contains any lines that don't match the format, the application will exit.  Similarly, if the file changes while the application is running and there's an issue, the application will exit.

Note that the contents of the blacklist are stored in memory to ensure performance, and this will increase the amount of memory used, potentially significantly if the blacklist is large.

| Command-Line         | Environment Variable       | Description                    |
| -------------------- | -------------------------- | ------------------------------ |
| `--enable-blacklist` | `SLSKD_BLACKLIST`          | Enable the managed blacklist   |
| `--blacklist-file`   | `SLSKD_BLACKLIST_FILE`     | The path to the blacklist file |

```yaml
blacklist:
  enabled: true
  file: <path to file containing CIDRs to blacklist>
```
