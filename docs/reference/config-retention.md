# Search filters, download exclusions and retention

<!-- manual-nav -->
[Manual](../README.md) · [Reference](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

[Configuration reference](../config.md) · [Example YAML](../../config/slskd.example.yml)

## Filters

A number of filters can be configured to control various aspects of how the application interacts with the Soulseek network.

### Search Filters

Search filters can be used to prevent certain types of search requests from being performed against your shares.  This option is an array that can take any number of filters.  Filters must be a valid regular expression; a few examples are included below and in the example configuration included with the application, but the list is empty by default.

Filter expressions are case insensitive by default.

| Command Line              | Environment Variable          | Description                                                           |
| ------------------------- | ----------------------------- | --------------------------------------------------------------------- |
| `--search-request-filter` | `SLSKD_SEARCH_REQUEST_FILTER` | A list of regular expressions used to filter incoming search requests |

#### **YAML**
```yaml
filters:
  search:
    request:
      - ^.{1,2}$ # discard any requests shorter than 3 characters
      - ^(\.?pdf|\.?docx|\.?xlsx)$ # discard any requests that might be looking for sensitive documents
```

### Download Exclusions

Download exclusions prevent outbound transfers when a literal term appears in
the remote filename or path. Matching is case-insensitive and covers the
normal download queue, retries, wishlist automation, auto-replacements,
search-action downloads, peer-preview streams, pod downloads, multi-source
transfers, and direct probe/bridge paths. A policy update also cancels active
transfers that become blocked.

These are literal substring matches, not regular expressions, and the policy
does not inspect audio tags or infer the contents of a file. Add one term per
entry; use a phrase such as `a cappella` when the spaces are part of the match.
For day-to-day changes, open **Download filters** in the Downloads header. The
same setting is also available in **System -> Policies** for advanced YAML
administration.

| Command Line                  | Environment Variable              | Description |
| ----------------------------- | ---------------------------------- | ----------- |
| `--download-filter-exclude`   | `SLSKD_DOWNLOAD_FILTER_EXCLUDE`   | Literal terms that block outbound downloads when present in a remote filename or path; separate environment-variable entries with semicolons |

#### **YAML**
```yaml
filters:
  download:
    exclude:
      - acapella
      - instrumental
      - a cappella
```

## Data Retention

By default, most things created by the application are retained indefinitely; they have to be removed manually by the user.  Users can optionally configure certain things to be removed or deleted automatically after a period of time.

Completed searches can be configured to be removed from the UI and 'hard' deleted from the database.  It's a good idea to set this to something relatively short, as old searches have diminishing value as they age and the records contain a lot of data.

Transfers can be configured to be removed from the UI after they are complete by specifying retention periods for uploads and downloads separately, and by transfer state; succeeded, errored, and cancelled. Soft-removed transfer rows are permanently deleted after `retention.transfers.removed`. Once all attempts for a terminal download request have been removed, its request record is also deleted when its completion time (or creation time if it has no completion time) exceeds this retention period. Active requests and requests with any remaining download attempt are retained.

Files (on disk) can be configured to be deleted after the age of their last access time exceeds the configured time.  Completed and incomplete files can be configured separately.

Application logs are removed after 14 days by default. Configure at least 2 days of retention; Serilog's daily rollover needs more than one day to keep the active file safely.

Search retention may be left unset (`null`) to keep completed searches regardless
of age. Event retention is in days. Transfer, removed-transfer, and file
retention periods are in minutes; log retention is in days. The event count
limit is separate from age retention, and `0` disables that count limit.

#### **YAML**
```yaml
retention:
  search: 1440 # 1 day
  events: 30 # days
  events_max_count: 10000 # 0 disables the count limit
  transfers:
    removed: 10080 # 7 days; null keeps removed rows indefinitely
    upload:
      succeeded: 1440 # 1 day
      errored: 30
      cancelled: 5
    download:
      succeeded: 1440 # 1 day
      errored: 20160 # 2 weeks
      cancelled: 5
  files:
    complete: 20160 # 2 weeks
    incomplete: 43200 # 30 days
  logs: 14 # days (minimum 2)
```

| Command-Line | Environment Variable | Description |
| ------------ | -------------------- | ----------- |
| `--retention-search` | `SLSKD_RETENTION_SEARCH` | Age limit for completed searches, in minutes; unset or `null` keeps them regardless of age |
| `--retention-events` | `SLSKD_RETENTION_EVENTS` | Age limit for event records, in days |
| `--retention-events-max-count` | `SLSKD_RETENTION_EVENTS_MAX_COUNT` | Maximum retained event records; `0` disables the count limit |
| `--retention-transfers-removed` | `SLSKD_RETENTION_TRANSFERS_REMOVED` | Age limit for soft-removed completed transfers and unreferenced terminal download requests, in minutes; `null` keeps their history indefinitely |
| `--retention-transfers-upload-succeeded` | `SLSKD_RETENTION_TRANSFERS_UPLOAD_SUCCEEDED` | Age limit for successful uploads, in minutes |
| `--retention-transfers-upload-errored` | `SLSKD_RETENTION_TRANSFERS_UPLOAD_ERRORED` | Age limit for errored uploads, in minutes |
| `--retention-transfers-upload-cancelled` | `SLSKD_RETENTION_TRANSFERS_UPLOAD_CANCELLED` | Age limit for cancelled uploads, in minutes |
| `--retention-transfers-download-succeeded` | `SLSKD_RETENTION_TRANSFERS_DOWNLOAD_SUCCEEDED` | Age limit for successful downloads, in minutes |
| `--retention-transfers-download-errored` | `SLSKD_RETENTION_TRANSFERS_DOWNLOAD_ERRORED` | Age limit for errored downloads, in minutes |
| `--retention-transfers-download-cancelled` | `SLSKD_RETENTION_TRANSFERS_DOWNLOAD_CANCELLED` | Age limit for cancelled downloads, in minutes |
| `--retention-files-complete` | `SLSKD_RETENTION_FILES_COMPLETE` | Age limit for completed files on disk, in minutes |
| `--retention-files-incomplete` | `SLSKD_RETENTION_FILES_INCOMPLETE` | Age limit for incomplete files on disk, in minutes |
| `--retention-logs` | `SLSKD_RETENTION_LOGS` | Age limit for application logs, in days (minimum 2) |
