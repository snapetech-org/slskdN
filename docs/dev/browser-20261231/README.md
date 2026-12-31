# Browser checks on December 31, 2026

<!-- manual-nav -->
[Manual](../../README.md) · [Development and testing](../README.md) · [A–Z](../../index.md)

[Transfer performance](#transfer-performance) · [Narrow layouts](#narrow-layouts) · [Keyboard and navigation](#keyboard-and-navigation) · [Connection recovery](#connection-recovery) · [Proxy interruptions during an idle session](#proxy-interruptions-during-an-idle-session) · [Connection status with Web authentication disabled](#connection-status-with-web-authentication-disabled) · [Background wake and prefixed Search](#background-wake-and-prefixed-search) · [Keyboard and Orca journeys](#keyboard-and-orca-journeys)
<!-- /manual-nav -->

[Handoff](../slskdn-handoff.md) · [Register](../slskdn-remediation-register.md) · [Measurements](measurements.json)

These checks used a visible Chrome session, a 1440 × 1000 viewport, Linux x64, .NET 11.0.1 and Node 26.15.0. The workload used a local Release build with four logical processors. All accounts, peers and filenames were disposable. The published .362 packages predate these changes.

## Transfer performance

The [browser fixture](../../../src/web/performance/browser/entry.jsx) at ee11b7c85 renders the production transfer table. The [load test](../../../scripts/test-library-load.py) exports only counts, feature state, file size and byte progress. The two isolated daemons transfer a 2 MiB WAV and compare the result byte for byte. Each case also compares the read-only source tree before and after the transfer.

| Background files | Optional features | First render (ms) | Sort p95 (ms) | First to last byte count sampled by Chrome |
| ---: | --- | ---: | ---: | ---: |
| 0 | Off | 18 | 41 | 196,605 to 904,383 |
| 2,000 | Off | 8 | 41 | 157,284 to 865,062 |
| 50,000 | Off | 18 | 41 | 196,605 to 904,383 |
| 0 | On | 21 | 41 | 157,284 to 865,062 |
| 2,000 | On | 6 | 41 | 157,284 to 865,062 |
| 50,000 | On | 18 | 41 | 196,605 to 904,383 |

The fixture times rendering and button activation through two animation frames. It checks the row text and sort direction. The 19th of 20 ordered durations gives p95. These timings exclude transport and physical input delay. The browser limits are 2,000 ms to render, 250 ms for sort p95 and zero document overflow. Active measurements must span increasing byte counts. Synthetic grids must mount at most 100 data rows and at least one for nonempty data. With 10,000 queued transfers, Chrome mounted 23 rows at both 1440 px in English and 320 px in Arabic. First render took 38 and 32 ms respectively. Both sort p95 values were 41 ms.

To repeat the check, use a fresh, dedicated browser origin. The fixture resets its setup and download-column preferences. In `src/web`, run `pnpm exec vite build --config performance/browser/vite.config.mjs`. Serve only `build-browser-check` to the test browser with caching disabled. Open `/performance/browser/index.html?live=1` in the foreground. In the [offline peer environment](../slskdn-handoff.md), run the load test twice with `--features off` and `--features on`, passing `--browser-output` with the absolute path to `build-browser-check/progress.json` both times. Keep the daemon APIs inside the isolated namespace. Require six distinct complete results with `failed` false in the page title and two successful test exits. For synthetic queues use `?size=10000&measure=1`. The fixture is separate from the production build.

## Narrow layouts

The same compact dashboard shows one successful download and 24 successful uploads. Each link opens the full viewport crop. Chrome reported no document overflow. Use the fixture with `?compact=1&locale=de&width=320` and substitute the locale and width below.

| Locale | Width | What to inspect |
| --- | ---: | --- |
| [German](de-320.png) | 320 | Long heading wraps within the card beside Refresh. |
| [Arabic](ar-320.png) | 320 | Right-to-left labels, Latin DHT abbreviation and both counts. |
| [English](en-390.png) | 390 | Reference for setup, singular download and plural uploads. |
| [French](fr-390.png) | 390 | Long setup label and singular and plural file descriptions. |
| [Hebrew](he-390.png) | 390 | Right-to-left setup copy and mixed units. |
| [Persian](fa-390.png) | 390 | Wrapped disclosure and both counts. |

These are layout checks. No fluent-speaker sign-off is recorded for these captures or the newly drafted session notice. The [catalog status](../../localization-roadmap.md) tracks language coverage separately. Full RTL support and linguistic accuracy remain unconfirmed.

## Keyboard and navigation

On ee11b7c85, Enter on Discover focused Discovery Graph. Down moved to Playlist Intake and Up returned to Discovery Graph. Escape returned to Discover and Tab advanced to Network. Before the fix Escape lost focus and Tab restarted at Overview. Dismissing setup moved focus to Transfer overview. The simulated reconnect button kept focus while disabled and regained its action on authentication.

Enter and Space toggled the Requested sort. A left arrow moved the separator from 150 to 140 px in English and to 160 px in Arabic. Right restored 150 and Home set 75 in both. The [recorded sequence](measurements.json) includes the controls and widths. Screen-reader, zoom and forced-color workflows remain outstanding.

In the running prefixed build at 0aaa9052c, Compact View persisted across reload. Turning it off restored the full menu. After dismissing setup on the dashboard, System Info reopened all 12 setup checks. The footer linked to the fork and upstream repositories before and after login. These automated observations do not measure first-time operator success.

## Connection recovery

The [daemon samples](recovery.csv) and [browser transitions](browser.csv) use Unix seconds. The browser observer sampled the connection control every 250 ms and on visibility changes. The proxy recorded changes on receipt. The local peers ran on loopback with the pinned Soulfind fixture. A test proxy added 40 ms per forwarded block in each direction. Only a disposable copy of the HTML contained the observer.

On b31a1f6fa, direct visits to `/check/dashboard`, `/check/downloads` and `/check/system/info` retained the prefix. Before the fix a charset on the fallback HTML caused links to point outside the prefix. Returning HTTP 404 for the lazy Search bundle showed a recovery alert. Restoring the bundle and selecting Refresh returned to the Search form with the session intact.

The first in-progress sample was at 1798724933.89 and completion at 1798725061.41, a span of 127.52 seconds. Five server socket interruptions affected both peers. On the last interruption both login flags stayed false across eight samples. The navigation control and System Info showed “Connected, not logged in” and returned to “Connected” before reload. Reload retained both statuses. The original 2,097,152 bytes matched exactly without a second request.

With the browser idle, restarting the receiver with its session configuration preserved changed the control from stale to authenticated in 7.00 seconds. Invalidating its session on a second restart returned to login without explaining why. With 0aaa9052c the repeated test showed “Your session ended. Sign in again.” Signing in restored System Info without clearing storage. This tested server rejection of the token. The tab remained visible during the interruptions. Hidden samples at page unload do not establish sustained background wake. A longer idle run and stale service-worker cache still need verification.

## Proxy interruptions during an idle session

The [time series](proxy-recovery.csv) records one Firefox 162.0.1 session
using the production UI built from [df6022bb1](https://github.com/snapetech-org/slskdN/commit/df6022bb1bc6805a5b5dc532140b90a658c196e2)
with Node 24.24.0 and Vite under `/check/`. Two local Linux x64 Release
daemons ran with .NET 11 and four logical CPUs, isolated loopback and the
pinned Soulfind fixture from the [peer tests](../../../scripts/test-core-soulseek-journeys.sh).
The daemon was unchanged from 16bd47a02. Its DLL SHA-256 was
`288b4e487b204b06bb18187d7aa346b8e6a8ec768ea11610e61748f60e51573e`.

The browser started with a cache-first worker, an old shell cache entry
and an unrelated control cache. The app removed its worker and shell cache.
The control survived every observation. The disposable page observer sampled
the connection phase every 300 ms and on visibility changes. The proxy
logged transitions and delayed HTTP application snapshots by 600 ms.
Times are Unix seconds. Blank CSV cells mean the event did not sample that
field. Each byte sample also checked the receiver's server login.

The sender limit was 256 KiB/s. While the user was idle the proxy closed
the browser hub and rejected new hub requests for 2, 3, 5, 6 and 43 seconds.
The first four recovered automatically. The last exhausted automatic retries.
The page showed a stale status and a visible retry action below navigation.
Pressing Enter restored the authenticated indicator and populated System Info
before reload. Loading the same URL again showed the same connected state.
The single request delivered 37,748,736 matching bytes in 144.53 seconds.

This verifies the simulated idle-session scenario for F44 alongside the
server interruptions above. It does not establish the outcome in the
reporter's installation. Opening a second tab left the instrumented page
reporting visible. Genuine background wake remains outstanding under F46.

## Connection status with Web authentication disabled

The [browser observations](passthrough.csv) used a disposable loopback server,
a direct visit to `/check/system/info` and a fresh profile for each run.
The daemon started with `--no-connect`. The application API reported both
Soulseek connection and login as false, so the expected status was
“Disconnected”. Only the disposable HTML loaded an observer script. It
sampled the phase and active element type every 500 ms, recording changes,
visibility events and periodic samples.

On 05231c5bc Chrome showed “Waiting for status” throughout a minute of
observation. Passthrough sessions have no login token, so the startup check
never started the application hub. On 79191262a Chrome and Firefox showed
“Disconnected”. Chrome also recovered on the same route after stopping
the test daemon at Unix time 1798742285676 ms and launching it again at
1798742289861 ms. The stale and restored samples were 7.50 seconds apart.
Both samples show an anchor as the active element. The observer did not
record which anchor. The navigation control and System Info agreed after
recovery. The Web suite passed 1,487 tests, including checks for explicit
passthrough, required authentication and a missing authentication setting.

Opening a second tab in both browsers left the original document reporting
visible. The hidden samples coincide with closing the Chrome sessions and
do not verify background wake.

## Background wake and prefixed Search

A fresh graphical Chromium session on December 31 reported a real visibility
change when Ctrl+T opened another tab. The [recorded events](background.csv)
show the first tab staying hidden during each outage and after the proxy
restored access. Ctrl+Shift+Tab returned to the dashboard. The browser sent
a new hub negotiation and requested a snapshot without a page reload.
The [trace test](../../../scripts/test_background_wake.py) checks event order,
route, visibility, zoom and focus. It validates the recording only.

| Revision | Browser zoom | Hidden (s) | Hub unavailable (s) | First fresh status after wake (ms) |
| --- | ---: | ---: | ---: | ---: |
| b8877a86d | 100% | 56.01 | 45.98 | 162 |
| b8877a86d | 200% | 49.69 | 42.16 | 141 |
| 7287cabc4 | 200% | 53.71 | 43.88 | 162 |

The browser observed visibility, route, active element and status every
300 ms and on visibility changes. The CSV keeps transitions and periodic
samples. Browser and proxy timestamps are Unix milliseconds. Wake latency
uses the first visible sample and first subsequent fresh status. These are
sampled observations. The proxy recorded connection attempts separately.
The hidden event during a deliberate reload between trials is excluded from
the durations.

The Release daemon used a disposable profile with Web authentication off,
Soulseek disconnected and the UI mounted under `/check/`. A loopback proxy
served the production bundles and passed application hub traffic to the
daemon. It returned a synthetic disconnected HTTP snapshot and empty lists
for unrelated data, closed the hub and refused reconnects for longer than
the automatic retry sequence. The observer ran only in the disposable HTML.
The expected fresh status was “Disconnected”. Earlier trials on this page
cover real transfers, expired sessions and stale caches.

At 200% zoom the viewport was 636 CSS pixels wide. Tab focused the Search
link. The same link held focus after recovery. On the first zoomed run,
Enter navigated to `/check/searches` but the page showed its recovery alert.
Vite tried to preload stylesheets and scripts from the site root. After
7287cabc4, a direct reload and keyboard navigation after the third outage
both rendered the Search form under the prefix. The disconnected fixture
left the search input disabled. This does not test submitting a live query.
The [build check](../../../src/web/scripts/verify-build-output.mjs) rejected
the previous bundles and verified 672 relative references on the fixed build.

## Keyboard and Orca journeys

On December 31 both English and Arabic journeys passed in headed Chromium
with Orca, AT-SPI and Speech Dispatcher. The browser used forced colors,
a 640 × 470 CSS viewport and a 2× device scale to model the space available
at 200% zoom. The [earlier zoom check](#background-wake-and-prefixed-search)
used browser zoom directly. Arabic used the production translations and
right-to-left field direction. Orca's speech log verifies text sent for
speech, without assessing pronunciation.

- Tab moved from username to password. Enter submitted the form. Before
  the fix the form stayed visible.
- Space expanded Music discovery tools and Enter collapsed it. Orca
  reported both states.
- During a forced application WebSocket interruption the search field
  retained focus and the draft. Enter could not submit while status was
  stale. Before the fix disabling the field dropped focus. After the hub
  recovered the same draft submitted and the stop action returned success
  from the running daemon.
- The diagnostic dialog focused the read-only preview. Shift+Tab and Tab
  wrapped at both ends. Escape restored the opener.
- Both DHT controls changed state with Space and returned to their original
  values without saving. Orca spoke both labels and checkbox states.

The [tests](../../../src/web/e2e/accessible-journeys.spec.ts) focus the
starting control for each task and use keyboard events within it. The
[isolated launcher](../../../scripts/test-accessible-journeys.sh) uses
loopback Soulfind, a private display and container-local audio. It checks
nine spoken labels per language against fresh output from the same run.
On Linux with Docker, use a disposable checkout and a non-root account.

```bash
pnpm install --frozen-lockfile
pnpm --filter @slskdn/web build
dotnet build src/slskd/slskd.csproj -c Release
bash scripts/test-accessible-journeys.sh
```

The two journeys passed in 20.9 seconds on the clean replay. The Web suite
passed 1,490 tests in 217 files and the browser tests passed type checking.
