# UI localization roadmap

<!-- manual-nav -->
[Manual](README.md) · [About slskdN](project/README.md) · [A–Z](index.md)

[December 2026: 34 languages](#december-2026-34-languages) · [Current support and verified scope](#current-support-and-verified-scope) · [First-pass locale order](#first-pass-locale-order) · [Translation boundaries and acceptance](#translation-boundaries-and-acceptance) · [Current implementation](#current-implementation) · [Remaining work](#remaining-work)
<!-- /manual-nav -->

## December 2026: 34 languages

The interface now offers English and 33 other languages. The 21 added here (it, nl, pl, pt-PT, ru, uk, tr, cs, hu, sv, da, nb, bg, fa, he, th, ms, bn, az, kk, uz) are machine-drafted and not yet reviewed by native speakers. Persian and Hebrew render right-to-left like Arabic. The first-pass language ordering and demand estimates below remain historical context.

## Current support and verified scope

The React UI in `src/web/` offers English and localized catalogs. Catalog values use English source strings as keys, fall back to English when a value is unavailable, and preserve user-provided content such as filenames, paths, usernames, room names, and protocol values. The follow-up audit routes reviewed app-owned API-error displays through stable-code mappings where available and translated generic fallbacks otherwise; server-supplied prose remains outside the UI.

The current catalogs contain 5,764 source keys across 33 locales, supporting 34 interface languages including English. `interfaceLocaleCoverage.test.js` checks catalog key parity, non-empty values, placeholder parity, fixed source references and raw JSX prose. Run `python3 scripts/check-locale-counts.py --write` after adding keys or languages. CI checks this summary. The expanded source review covers chat and messaging, player and visualizer controls, radio status, pod channels, discovery and SongID fallbacks, system integration placeholders, jobs, logs, MediaCore, network status, transfers, users and wishlist actions. Arabic UI strings carry local language and direction metadata; this does not establish app-wide right-to-left layout support.

The [December 31 screenshot matrix](dev/browser-20261231/README.md#narrow-layouts) covers compact setup and transfer totals in English, German, French, Arabic, Hebrew and Persian. Each capture shows counts of one and 24. The session recovery notice in all 33 translated catalogs is a machine draft. No native-speaker approval is recorded for that text or these captures.

## First-pass locale order

This is a practical rollout order, not a claim about these apps' actual user base. Product-level language analytics are not available. It combines global speaker estimates with online-content usage, and keeps the requested Arabic and Asian-language coverage in the first waves:

1. Spanish (es; es-MX where the product already distinguishes it)
2. Simplified Chinese (zh-Hans / zh-CN)
3. Hindi (hi)
4. German (de)
5. Japanese (ja)
6. French (fr)
7. Brazilian Portuguese (pt-BR)
8. Arabic (ar; requires right-to-left layout support)
9. Korean (ko)
10. Traditional Chinese (zh-Hant / zh-TW)
11. Vietnamese (vi)
12. Indonesian (id)

The World Bank's 2025 report estimates Mandarin Chinese, Hindi, and Spanish at 15%, 7.6%, and 6.9% of the global population respectively; its online-content data also places German, Chinese, and Japanese among the leading languages. [World Bank, Digital Progress and Trends Report 2025](https://documents1.worldbank.org/curated/en/099112525160536089/pdf/P505350-59c98ca8-0803-4f23-b470-17f3dab010ab.pdf). W3Techs tracks website content-language share rather than app users. [W3Techs content-language survey](https://w3techs.com/technologies/cross/content_language%20/ranking). Reorder this list if maintainers later receive reliable demand signals.

## Translation boundaries and acceptance

Translate interface labels, help, empty states, validation, notifications, and errors. Keep media titles, user names, filenames and paths, commands, API identifiers, protocol values, and other user-supplied content unchanged. Use the selected UI language for date, time, number, and plural formatting. Every locale must fall back to English for a missing key; CI should check placeholder parity and report missing strings. Arabic translated labels use local `lang` and `dir` metadata. App-wide RTL still requires logical layout properties and review of core workflows at narrow and desktop widths.

## Current implementation

System > Experience Preferences offers a browser-local interface-language selector. The shipped Web UI localizes app-authored labels, statuses, messages, tooltips and accessibility labels across browsing, search, chat, rooms, collections, player, wishlist, transfers, dashboard and system screens. All non-English catalogs have the same keys, non-empty values and matching placeholders. Media and user-provided content, paths, and raw API/protocol values remain unchanged. The 21 additional locale translations are machine-drafted and have not been reviewed by native speakers.

Selected regional formatting applies to dates, numbers, byte sizes and operational metrics, including transfer request timestamps. System metrics and Network views use localized compact counts, exact sequence IDs, relative times and decimal byte sizes; zero-byte values retain locale digits. Stable mesh security warnings and backfill progress messages use translated templates with regionalized values. Saving or resetting preferences refreshes open screens immediately; another tab's changes are observed and reset clears the separately stored interface-language choice.

Stable-code API error mapping covers five codes: three SongID validation/queue errors (`songid.source-required`, `songid.request-invalid`, and `songid.analysis-queue-failed`) and two source-feed import validation errors (`source-feed-import.source-text-required` and `source-feed-import.limit-must-be-positive`). Reviewed API-error displays use those translations when a known code is returned and a localized generic message for unknown or missing codes. Arbitrary persisted or server-supplied error text is not shown.

## Remaining work

The catalog translations still need fluent-speaker review. A fresh Arabic visual review of Manual Import and additional Arabic workflows at narrow and desktop widths also remains before claiming app-wide right-to-left support. For future error cases, add stable API codes where the server contract supports them; otherwise keep server prose out of localized UI and use a translated fallback. The VM review for this change covered Arabic at desktop and mobile widths on `/system/metrics` and `/downloads`; it does not cover every screen or establish full RTL support.
