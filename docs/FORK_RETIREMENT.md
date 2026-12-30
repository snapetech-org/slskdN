# What slskd needs before slskdN can disappear

<!-- manual-nav -->
[Manual](README.md) · [About slskdN](project/README.md) · [A–Z](index.md)

[How this was checked](#how-this-was-checked) · [The gates](#the-gates) · [Languages](#languages) · [Keeping this page current](#keeping-this-page-current)
<!-- /manual-nav -->

**Last checked: December 28, 2026.**

slskdN is a fork of [slskd](https://github.com/slskd/slskd). slskd aims to be a focused Soulseek client with a good
API, and leaves automation to other programs. slskdN builds that automation in.
We offered our first change in [PR #1553](https://github.com/slskd/slskd/pull/1553). It was declined the same day because
the maintainer felt it belonged in an external script using the API. That is a
fair choice for slskd, and it is why this work lives in a fork.

slskd doesn't have to adopt any of this. A supported companion app that uses
slskd's API would count too.

## How this was checked

We compared slskdN [`5b63702`](https://github.com/snapetech-org/slskdN/commit/5b63702ed8de) with slskd's development code at
[`cf5b556`](https://github.com/slskd/slskd/commit/cf5b556ccaf9) (December 24, 2026), searching both for each feature and
comparing their API controllers and screens. We also checked each linked slskd
issue. We also opened a slskdN data folder with the official slskd 0.26.2
container. We did not run downloads on the live Soulseek network. Most slskdN additions are still marked experimental in the
[feature inventory](../FEATURE_INVENTORY.md).

## The gates

| What a replacement must provide                                                                                                 | Does slskd have it?                                                                                                                                                                                                                          |
| ------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Saved searches that keep running.** A wishlist searches in the background and can download matches.                           | **No.** [Requested in #957](https://github.com/slskd/slskd/issues/957), still open.                                                                                                                                                          |
| **Stuck downloads recover on their own.** A failed or stalled file is retried, then replaced from another user.                 | **Partly.** Its development code has configurable retries. It does not look for another source.                                                                                                                                              |
| **Better source choice.** Results are ranked using speed, queue, and your history with each user.                               | **Partly.** Results sort by speed or queue length. History is not used.                                                                                                                                                                      |
| **Search filters.** Defaults can be saved, and file size can be capped.                                                         | **No.** Open requests: [#813](https://github.com/slskd/slskd/issues/813) and [#1443](https://github.com/slskd/slskd/issues/1443).                                                                                                            |
| **Lidarr and MusicBrainz.** Wanted albums sync from Lidarr and are matched to releases.                                         | **No.** No code for either.                                                                                                                                                                                                                  |
| **Phone notifications** through ntfy and Pushover.                                                                              | **No.** Pushbullet, webhooks, and scripts are supported. ntfy and Pushover were [closed as not planned](https://github.com/slskd/slskd/issues/1171).                                                                                         |
| **Single sign-on** with OpenID Connect.                                                                                         | **No.** Both requests are closed ([#1117](https://github.com/slskd/slskd/issues/1117), [#1946](https://github.com/slskd/slskd/issues/1946)) and there is no such code.                                                                       |
| **Removing a download can delete its file.**                                                                                    | **Partly.** Files can be deleted on their own page. Doing it while removing a download is [still open](https://github.com/slskd/slskd/issues/1361).                                                                                          |
| **Download into different folders.**                                                                                            | **Partly.** The API accepts a folder inside the download directory. Separate named destinations are not supported.                                                                                                                           |
| **Browse several users at once, and keep notes on them.**                                                                       | **No.** [Requested in #1373](https://github.com/slskd/slskd/issues/1373), still open. No user notes.                                                                                                                                         |
| **Upload rules by group,** including allowed file types, and banning someone stops their transfers.                             | **Partly.** Groups have slots, speed, and limits. There are no file-type rules, and we found no cancel-on-ban.                                                                                                                               |
| **Play music in the browser,** and show what is playing.                                                                        | **No.** No player.                                                                                                                                                                                                                           |
| **Install as a phone app.**                                                                                                     | **No.** [Requested in #1241](https://github.com/slskd/slskd/issues/1241), still open.                                                                                                                                                        |
| **The experimental network features** people choose to keep: multi-source downloads, SongID, mesh, pods, and listening parties. | **No.** None of these exist. They matter only if they prove useful enough to keep.                                                                                                                                                           |
| **A way to move over.** Settings, shares, and history survive the switch.                                                       | **Partly.** slskd 0.26.2 opened slskdN's data folder. Settings, the login, the blacklist, and download history all came across. It ignores slskdN's added settings and leaves its extra databases (such as wishlists and user notes) unused. |

## Languages

slskd's web interface is English only. slskdN offers English and 33 other
languages, including right-to-left Arabic, Persian and Hebrew. Each has all 5,738
messages, and 96% to 98% of them differ from the English. The rest are mostly
names and short technical terms. The translations added on 2026-12-28 are machine
drafts that native speakers have not reviewed.

A replacement would need a translated interface. slskd has no translation system
to add one to today.

## Keeping this page current

Check each gate against the parent's current code or release before changing its
answer, and update the date, revision, and language counts at the same time.
