# Diagnose optional features

<!-- manual-nav -->
[Manual](../README.md) · [Diagnostic guides](README.md) · [A–Z](../index.md)

[Wishlist or swarm activity](#wishlist-or-swarm-activity) · [Collections or playback](#collections-or-playback) · [Chromaprint Fingerprint Attempts Fail](#chromaprint-fingerprint-attempts-fail) · [Automatic Downloads Continue After Cancellation](#automatic-downloads-continue-after-cancellation)
<!-- /manual-nav -->

Check [feature status and activation](../runtime-feature-gating.md) first. A disabled API may return 404. Confirm that both peers support the specific operation.

## Wishlist or swarm activity

Check that the item and scheduler are enabled. Review history, cooldown, excluded phrases, locked results and filters before assuming there were no matches. Run one manual search for comparison. [Wishlist details](../wishlist.md)

Try a normal single-source download. Parallel chunks require compatible, verified peers. Public Soulseek peers can use sequential failover. Check [jobs](../automation/jobs.md), peer connectivity and [transfer errors](transfers.md).

## Collections or playback

Confirm the grant still covers this item, the source is available and the daemon can read the file inside an allowed root. Test the same audio locally, then check browser support, stream permissions and range requests through the proxy. [Streaming limits](../media/streaming.md)

## Chromaprint Fingerprint Attempts Fail

Library Health requires both Chromaprint and AcoustID for automatic repairs.
Enable `integrations.acoustid.enabled` and set `integrations.acoustid.client_id`
only if you agree to send fingerprints and track durations to AcoustID.
With either integration disabled, automatic repairs stop before queuing any downloads.
A verified repair can replace an existing file at the download destination.
If AcoustID cannot confirm the requested MusicBrainz recording, the existing file stays in place.
A failed album repair can leave individually verified tracks in place.

**Symptoms:**
- Metadata processing shows `chromaprint` as failed after a completed audio download
- Logs contain `Fingerprint extraction failed`
- AcoustID lookups do not occur for the affected file

**Diagnosis:**
1. Open System -> Integrations and inspect the metadata-processing result. The
   failure detail includes the exception and, for decoder failures, ffmpeg's
   stderr output.
2. Confirm that Chromaprint is enabled only if fingerprinting is wanted:
   ```yaml
   integrations:
     chromaprint:
       enabled: true
       ffmpeg_path: ffmpeg
   ```
3. Test the configured decoder from the same environment that runs slskdN:
   ```bash
   ffmpeg -hide_banner -version
   ```
4. If the configured path is not `ffmpeg`, verify that exact path is executable
   and that the slskdN process can read the completed audio file.
5. Check that the native Chromaprint library is installed. Docker's standard
   image includes it; host installations must provide `libchromaprint`,
   `chromaprint.dll`, or `libchromaprint.dylib` on the native library path.

The common error `StandardError has not been redirected` is an application
ordering error from older builds, not evidence that the audio release is bad.
Current builds start ffmpeg before opening its redirected streams and retain
the actual decoder diagnostic when a file cannot be decoded.

## Automatic Downloads Continue After Cancellation

Auto-replace is intended only for transfers that ended because of a timeout,
error, or peer rejection. Current builds do not treat a user-cancelled transfer
as stuck, and disabling Auto-replace cancels the active replacement cycle.

Wishlist auto-download also refuses a single peer directory when it contains
more than 50 unique track names. Numeric duplicate suffixes such as `(1)` and
`(2)` are normalized to the same track identity. This prevents malformed or
overly broad releases from enqueueing hundreds of files automatically. Use the
manual search result to inspect unusually large releases.
