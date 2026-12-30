# Webhooks, scripts, Lidarr and media services

<!-- manual-nav -->
[Manual](../README.md) · [Reference](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

[Configuration reference](../config.md) · [Example YAML](../../config/slskd.example.yml)

## Integrations

### User-Defined

User-defined integrations allow users to configure external applications to receive data from slskd as things happen internally.  slskd uses an internal [event bus](https://www.akamai.com/glossary/what-is-an-event-bus) over which event data is sent from application logic to whatever destination(s) users choose.

The number and type of events will change as the application matures, but each event should have some minimal properties:

|Name|Description|
|-|-|
|Id|The unique ID for the event.  Events may be delivered to external consumers more than once; use this property to de-duplicate them.|
|Timestamp|The time (UTC) at which the event was raised.  Events can arrive out of chronological order; use this property to determine if that has taken place.|
|Version|The event version, used to disambiguate event shapes if a breaking change is made to the data in the future.|
|Type|The event type.  Use this to determine what other data will be included.  See: [Events.cs](https://github.com/slskd/slskd/blob/master/src/slskd/Events/Types/Events.cs).|

Here's an example of what a `DownloadFileComplete` event (at the time of this writing; review Events.cs!) looks like:

```json
{
    "type": "DownloadFileComplete",
    "version": 0,
    "localFilename": "asdfasfdasfdlocal.file",
    "remoteFilename": "asdfasfdasfdremote.file",
    "transfer": {
        "id": "00000000-0000-0000-0000-000000000000",
        "direction": "Download",
        "size": 0,
        "startOffset": 0,
        "state": "None",
        "requestedAt": "0001-01-01T00:00:00",
        "bytesTransferred": 0,
        "averageSpeed": 0,
        "bytesRemaining": 0,
        "percentComplete": 0
    },
    "id": "973bed18-8516-4b7d-ab24-e13888385237",
    "timestamp": "2024-11-28T00:54:13.8939864Z"
}
```

Users developing integrations can use the internal `RaiseEvent` HTTP endpoint to create sample events and put them on the bus.  This will help test integrations end to end without having to take action within the application, but be aware; using this endpoint after testing is complete is not a good idea!

Here's an example cURL command for the endpoint:

```bash
curl --location 'localhost:5030/api/v0/events/downloadfilecomplete' \
  --header 'Content-Type: application/json' \
  --header 'X-API-Key: <an API key from your config>' \
  --data '"asdfasfdasfd"'
```

The data passed is a 'disambiguator' that's prepended to sample data.  This helps differentiate between different event instances.

#### Webhooks

Webhooks (outbound HTTP requests) can be configured to be called when application events are raised.  Webhooks are given a name (useful for troubleshooting!), a list of triggering events, a `call` configuration that defines the HTTP request to be made, and timeout and retry configuration.

Webhook HTTP requests are always a `POST`, and will always include the event data in the body, serialized as JSON.  Users define a fully-qualified endpoint address, an optional collection of headers, and an optional flag to ignore HTTPS errors caused by invalid (e.g. self signed) certificates.

If unconfigured, the default timeout for requests is 5 seconds, and each request will be attempted only once per event.

#### **YAML**
```yaml
integrations:
  webhooks:
    my_basic_webhook_using_defaults:
      on:
        - All
      call:
        url: http://localhost:4224
    my_webhook_using_detailed_config:
      on:
        - DownloadFileComplete
      call:
        url: https://192.168.1.42:8080/slskd_webhook
        headers:
          - name: X-API-Key # if using API key style authentication
            value: foobar1234
          - name: Authorization # if using JWT authentication
            value: Bearer eyJ...ssw5c
          - name: User-Agent # can be useful!
            value: slskd/0.0
        ignore_certificate_errors: true # defaults to false
      timeout: 5000 # in milliseconds
      retry:
        attempts: 3
```

The older singular `integration` key remains readable for existing files. New configuration should use `integrations`.

#### Scripts

User-defined scripts can be configured to run when application events are raised.  Scripts are given a name (useful for troubleshooting!), a list of triggering events, and a `run` configuration that's used to execute the script.

The `run` configuration can take a few different forms (see examples below), but in all cases a new process is started using either the `executable` you specify or, if you don't specify one, the executable set in your system's `$SHELL` environment variable, or `cmd.exe` on Windows.

Processes are started in the `/scripts` directory (meaning the working directory), and stdout and stderr are redirected to slskd for logging purposes.  Depending on the `run` configuration your defined command will be passed as either a single argument or list of arguments, with the latter being easier to properly quote and escape.

The data associated with the event that's invoking your script is stringified to JSON and set as the value of the `SLSKD_SCRIPT_DATA` environment variable.  Whatever command or script you specify will need to read this value and handle the data.

> [!CAUTION]
> **Remote Code Execution Risk**: The event data in `$SLSKD_SCRIPT_DATA` originates from the Soulseek network and may contain malicious content. Passing this data as command-line arguments could allow attackers to inject shell commands through specially crafted filenames, usernames, or other fields. For example, a filename like `song"; rm -rf /; echo "` could delete your entire filesystem if passed unsafely to a shell command.
>
> **Best practices:**
> - ✅ Read `$SLSKD_SCRIPT_DATA` as an environment variable
> - ✅ Parse the JSON and validate/sanitize individual fields before use
> - ✅ Use programming languages with proper JSON parsing (Python, Node.js, etc.)
> - ❌ Avoid using `$SLSKD_SCRIPT_DATA` in shell command substitution like `$(echo $SLSKD_SCRIPT_DATA)`
> - ❌ Avoid passing the raw data as arguments: `my_script.sh "$SLSKD_SCRIPT_DATA"`

#### **YAML**
```yaml
integrations:
  scripts:
    my_post_download_script:
      on:
        - DownloadFileComplete
        - DownloadDirectoryComplete
      run:
        command: "echo "new event!" >> event_log.txt # command is run with system $SHELL/cmd.exe on Windows
    my_logging_script:
      on:
        - All
      run:
        executable: /bin/sh # explicitly setting executable; if omitted, $SHELL/cmd.exe is used
        args: '-c "echo "new event!" >> event_log.txt"'
    another_script:
      on:
        - All
      run:
        executable: /bin/sh # as above, can omit to use $SHELL/cmd.exe
        arglist: # easier to properly quote
          - /c
          - 'echo "new event!" >> event_log.txt'
```

### System-Defined

System-defined integrations are part of the application logic.  Users can configure settings, but don't have any control over behavior.

#### Chromaprint and AcoustID

Chromaprint fingerprinting is opt-in. When enabled, completed audio downloads
are decoded with the configured `ffmpeg` executable, fingerprinted with the
native `chromaprint` library, and stored in HashDb. AcoustID lookup is a
separate opt-in step that uses the resulting fingerprint and requires an
AcoustID client ID.

```yaml
integrations:
  chromaprint:
    enabled: true
    ffmpeg_path: ffmpeg
    spectral_transcode_detection_enabled: false
    spectral_transcode_detection_frame_budget: 600
    sample_rate: 44100
    channels: 2
    duration_seconds: 120
  acoustid:
    enabled: true
    client_id: "your-acoustid-client-id"
```

The `ffmpeg_path` value may be a command available on `PATH` or an absolute
path. In Docker, the standard image includes `ffmpeg` and the native
Chromaprint library. The System -> Integrations metadata-processing panel
shows each fingerprint attempt and preserves the failure detail, including
ffmpeg's diagnostic output when decoding fails.

Local FLAC spectral transcode detection is a separate, opt-in use of the same
`ffmpeg_path`; it does not require Chromaprint fingerprinting to be enabled. It
decodes up to `spectral_transcode_detection_frame_budget` 8192-sample windows
after skipping the first 30 seconds of long tracks. Clear low-pass evidence is
recorded as a transcode warning, while borderline mastering cutoffs remain
review-only. Existing HashDb rows are not decoded by the startup analyzer
migration, so spectral fields are populated when a local file is analyzed again.

When both the built-in HTTP and HTTPS listeners are enabled, slskdN marks
antiforgery cookies as `Secure` on HTTPS and does not mint them from HTTP.
Browsers scope cookies by host rather than port or scheme; this prevents an HTTP
response from trying to replace the HTTPS cookie and producing Firefox/LibreWolf errors such as
`Cookie XSRF-COOKIE-5030 has been rejected because there is an existing secure
cookie`. Authenticated UI requests use the JWT returned by login, so this does
not prevent the optional HTTP listener from being used. When HTTPS is disabled,
the HTTP-only deployment continues to use non-secure antiforgery cookies.

Auto-replace does not act on user-cancelled downloads. It only considers
timeouts, transfer errors, and peer rejections. Disabling Auto-replace also
cancels an active replacement cycle. Wishlist automatic directory downloads
are bounded at 50 unique track names; duplicate suffixes such as `(1)` and
`(2)` are treated as the same track, and larger candidates are left for manual
review.

#### Lidarr

Lidarr is a first-class slskdN integration for music acquisition. slskdN uses
Lidarr's supported HTTP API to read Wanted/Missing albums, apply per-entry
quality-profile filters, create album or missing-track Wishlist searches,
optionally auto-download those searches, and safely submit completed directories
back to Lidarr for import. No Lidarr plugin is required.

The safest rollout is to enable Lidarr, verify `/status`, preview
`/wanted/missing`, run a small one-time `/wanted/sync`, then enable scheduled
sync and auto-download/import after the paths are confirmed.

| Command-Line                         | Environment Variable                  | Description                                                        |
| ------------------------------------ | ------------------------------------- | ------------------------------------------------------------------ |
| `--lidarr`                           | `LIDARR`                              | Determines whether Lidarr integration is enabled                   |
| `--lidarr-url`                       | `LIDARR_URL`                          | Lidarr base URL, such as `http://lidarr:8686`                      |
| `--lidarr-api-key`                   | `LIDARR_API_KEY`                      | Lidarr API key from Settings, General, Security                    |
| `--lidarr-timeout`                   | `LIDARR_TIMEOUT`                      | HTTP timeout for Lidarr requests, in seconds                       |
| `--lidarr-sync-wanted`               | `LIDARR_SYNC_WANTED`                  | Sync Lidarr Wanted/Missing albums and tracks into slskdN Wishlist  |
| `--lidarr-sync-interval`             | `LIDARR_SYNC_INTERVAL`                | Interval between wanted syncs, in seconds                          |
| `--lidarr-sync-max-items`            | `LIDARR_SYNC_MAX_ITEMS`               | Maximum wanted albums to sync per run                              |
| `--lidarr-auto-download`             | `LIDARR_AUTO_DOWNLOAD`                | Auto-download Wishlist items created from Lidarr wanted albums     |
| `--lidarr-wishlist-filter`           | `LIDARR_WISHLIST_FILTER`              | Fallback filter when no recognizable Lidarr quality mapping exists  |
| `--lidarr-wishlist-max-results`      | `LIDARR_WISHLIST_MAX_RESULTS`         | Maximum search results retained by Lidarr-created Wishlist items   |
| `--lidarr-edition-match-mode`        | `LIDARR_EDITION_MATCH_MODE`           | Handling for candidates that don't match Lidarr's monitored release's track count/duration/edition: `exclude`, `prefer`, or `off` |
| `--lidarr-auto-import-completed`     | `LIDARR_AUTO_IMPORT_COMPLETED`        | Submit completed slskdN download directories to Lidarr for import  |
| `--lidarr-import-delay`              | `LIDARR_IMPORT_DELAY`                 | Delay before the first automatic import attempt, in seconds; lets a path-mapped or network-shared destination become visible to Lidarr first. Only applies to auto-triggered imports |
| `--lidarr-import-retry-max-attempts` | `LIDARR_IMPORT_RETRY_MAX_ATTEMPTS`    | Additional automatic retries when a manual-import call fails transiently (non-2xx response or timeout); `0` disables auto-retry |
| `--lidarr-import-retry-delay`        | `LIDARR_IMPORT_RETRY_DELAY`           | Base delay between automatic retries, in seconds; doubles after each failed attempt |
| `--lidarr-import-path-from`          | `LIDARR_IMPORT_PATH_FROM`             | Local slskdN completed path prefix to rewrite before calling Lidarr |
| `--lidarr-import-path-to`            | `LIDARR_IMPORT_PATH_TO`               | Lidarr-visible completed path prefix                               |
| `--lidarr-import-mode`               | `LIDARR_IMPORT_MODE`                  | Lidarr import mode: `move` or `copy`                               |
| `--lidarr-import-replace-existing`   | `LIDARR_IMPORT_REPLACE_EXISTING`      | Allow Lidarr import to replace existing files                      |
| `--lidarr-skip-already-owned-albums` | `LIDARR_SKIP_ALREADY_OWNED_ALBUMS`    | Skip auto-import, without calling Lidarr, when the identified album is already fully owned; ignored when `--lidarr-import-replace-existing` is set |

#### **YAML**
```yaml
integrations:
  lidarr:
    enabled: false
    url: "http://127.0.0.1:8686"
    api_key: ""
    timeout_seconds: 20
    sync_wanted_to_wishlist: false
    sync_interval_seconds: 3600
    max_items_per_sync: 100
    auto_download: false
    wishlist_filter: "" # fallback; a recognizable Lidarr quality profile takes precedence per entry
    wishlist_max_results: 100
    edition_match_mode: "exclude" # exclude, prefer, or off
    auto_import_completed: false
    import_delay_seconds: 0 # only applies to auto-triggered imports, not manual ones
    import_retry_max_attempts: 2 # 0 disables auto-retry
    import_retry_delay_seconds: 30 # doubles after each attempt
    import_path_from: ""
    import_path_to: ""
    import_mode: "move"
    import_replace_existing_files: false
    skip_already_owned_albums: true
```

A Lidarr manual-import call can fail transiently right after a download
completes — for example if the destination hasn't become visible to Lidarr
yet across a network share or path-mapped mount. When that happens, slskdN
automatically retries up to `import_retry_max_attempts` additional times,
doubling `import_retry_delay_seconds` between attempts, before giving up and
recording the failure in the Lidarr import history (retryable manually from
there). Set `import_delay_seconds` to wait before the very first automatic
attempt if the destination consistently needs a moment to become visible.
Failures that aren't transient (Lidarr disabled, bad credentials, a
permanently missing path) are not retried automatically.

Separately, some Lidarr versions throw an internal error scanning a download
folder that duplicates an album already fully present in the library (a
re-download or a second search hitting the same release), rather than
returning a normal "no changes" result. When `skip_already_owned_albums` is
enabled (the default), slskdN identifies the release via Lidarr's `/parse`
endpoint before scanning it and, if every track of the matched album already
has a file in Lidarr, skips the import outright instead of calling the
manual-import endpoint at all. This check is skipped when
`import_replace_existing_files` is enabled, since that setting means
existing files should intentionally be replaced.

If slskdN and Lidarr see completed downloads at different paths, set both
`import_path_from` and `import_path_to`. `import_path_from` must match the path
inside the slskdN process; it does not change `directories.downloads`. For
example, Docker slskdN can rewrite `/music/downloaded` to
`D:\downloaded` for a native Windows Lidarr instance. Write the YAML value with
single quotes (`import_path_to: 'D:\downloaded'`) so its backslash remains
literal. If both
applications see the same Windows directory, leave the mapping empty and set
`directories.downloads` to that Windows path.

See [Lidarr Integration](../lidarr-integration.md) for setup, Docker volume
examples, operator API calls, and import safety rules.

#### FTP

Files can be uploaded to a remote FTP server upon completion. Files are uploaded to the server and remote path specified using the directory and filename with which they were downloaded; the FTP will match the layout of the local disk.

Uploads are attempted up to the maximum configured retry count and then discarded.

| Command-Line                      | Environment Variable                  | Description                                              |
| --------------------------------- | ------------------------------------- | -------------------------------------------------------- |
| `--ftp`                           | `SLSKD_FTP`                           | Determines whether FTP integration is enabled            |
| `--ftp-address`                   | `SLSKD_FTP_ADDRESS`                   | The FTP address                                          |
| `--ftp-port`                      | `SLSKD_FTP_PORT`                      | The FTP port                                             |
| `--ftp-username`                  | `SLSKD_FTP_USERNAME`                  | The FTP username                                         |
| `--ftp-password`                  | `SLSKD_FTP_PASSWORD`                  | The FTP password                                         |
| `--ftp-remote-path`               | `SLSKD_FTP_REMOTE_PATH`               | The remote path for uploads                              |
| `--ftp-encryption-mode`           | `SLSKD_FTP_ENCRYPTION_MODE`           | The FTP encryption mode (none, implicit, explicit, auto) |
| `--ftp-ignore-certificate-errors` | `SLSKD_FTP_IGNORE_CERTIFICATE_ERRORS` | Determines whether to ignore FTP certificate errors      |
| `--ftp-overwrite-existing`        | `SLSKD_FTP_OVERWRITE_EXISTING`        | Determines whether existing files should be overwritten  |
| `--ftp-connection-timeout`        | `SLSKD_FTP_CONNECTION_TIMEOUT`        | The connection timeout value, in milliseconds            |
| `--ftp-retry-attempts`            | `SLSKD_FTP_RETRY_ATTEMPTS`            | The number of times failing uploads will be retried      |

#### **YAML**
```yaml
integrations:
  ftp:
    enabled: false
    address: ~
    port: ~
    username: ~
    password: ~
    remote_path: /
    encryption_mode: auto
    ignore_certificate_errors: false
    overwrite_existing: true
    connection_timeout: 5000
    retry_attempts: 3
```

#### Pushbullet

Pushbullet notifications can be sent when a private message is sent, or the current user's username is mentioned in a chat room. Notifications are prefixed with a user-definable string to differentiate these notifications from others.

A Pushbullet account must be created, and users must create an API key within the Pushbullet application and configure it through options. Complete documentation for the Pushbullet API, including the latest instructions for obtaining an API key or "Access Token" can be found [here](https://docs.pushbullet.com/).

The Pushbullet integration is one-way, meaning the application cannot know whether a user is active or receiving notifications. To prevent an inappropriate number of notifications from being sent, for example, if a user is carrying on an active conversation, a "cooldown" option is provided to ensure that notifications are sent only after the cooldown has expired. By default, this is every 15 minutes.

Notification API calls are made up to the maximum configured retry count and then discarded.

| Command-Line                          | Environment Variable                         | Description                                                                                        |
| ------------------------------------- | -------------------------------------------- | -------------------------------------------------------------------------------------------------- |
| `--pushbullet`                        | `SLSKD_PUSHBULLET`                           | Determines whether Pushbullet integration is enabled                                               |
| `--pushbullet-token`                  | `SLSKD_PUSHBULLET_ACCESS_TOKEN`              | The Pushbullet API access token                                                                    |
| `--pushbullet-prefix`                 | `SLSKD_PUSHBULLET_NOTIFICATION_PREFIX`      | The prefix for notification titles                                                                 |
| `--pushbullet-notify-on-pm`           | `SLSKD_PUSHBULLET_NOTIFY_ON_PRIVATE_MESSAGE` | Determines whether to send a notification when a private message is received                       |
| `--pushbullet-notify-on-room-mention` | `SLSKD_PUSHBULLET_NOTIFY_ON_ROOM_MENTION`    | Determines whether to send a notification when the current user's name is mentioned in a chat room |
| `--pushbullet-retry-attempts`         | `SLSKD_PUSHBULLET_RETRY_ATTEMPTS`            | The number of times failing API calls will be retried                                              |
| `--pushbullet-cooldown`               | `SLSKD_PUSHBULLET_COOLDOWN_TIME`             | The cooldown time for notifications, in milliseconds                                               |

#### **YAML**
```yaml
integrations:
  pushbullet:
    enabled: false
    access_token: ~
    notification_prefix: "From slskdN:"
    notify_on_private_message: true
    notify_on_room_mention: true
    retry_attempts: 3
    cooldown_time: 900000
```
