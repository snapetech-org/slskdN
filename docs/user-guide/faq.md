# Frequently asked questions

<!-- manual-nav -->
[Manual](../README.md) · [Search and transfers](README.md) · [A–Z](../index.md)

[Can I close the browser during a download?](#can-i-close-the-browser-during-a-download) · [Why does my password stop working after a restart?](#why-does-my-password-stop-working-after-a-restart) · [Must I share, enable mesh or add an API key first?](#must-i-share-enable-mesh-or-add-an-api-key-first) · [Why did my Wishlist download go somewhere else?](#why-did-my-wishlist-download-go-somewhere-else) · [Does an empty mesh mean Soulseek is offline?](#does-an-empty-mesh-mean-soulseek-is-offline) · [Can I keep the original slskd installation?](#can-i-keep-the-original-slskd-installation) · [Why is a documented option missing?](#why-is-a-documented-option-missing)
<!-- /manual-nav -->

## Can I close the browser during a download?

Yes. The daemon owns the queue. Keep the service running and check [recent activity](../dashboard.md) when you return.

## Why does my password stop working after a restart?

Some builds issue a temporary password at every start. Set a [persistent Web UI password](../getting-started/login.md). An existing YAML value can override your environment. Soulseek uses a separate account.

## Must I share, enable mesh or add an API key first?

No. For an ordinary manual transfer, connect a Soulseek account and select a writable folder. [Choose a reduced networking profile](../networking/soulseek-only.md) if needed. Sharing is a separate choice.

## Why did my Wishlist download go somewhere else?

The browser remembers manual destination choices. A background job uses the daemon default unless it supplies its own destination. Check [destination selection](destinations.md) and [path templates](../transfer-operations.md).

## Does an empty mesh mean Soulseek is offline?

No. LAN-only mode can leave the public node count at zero. Check the Soulseek session and [peer listener](../troubleshooting/transfers.md) separately.

## Can I keep the original slskd installation?

Yes, with [separate state, ports and login](../migration/trial.md). Avoid pointing either installation at the other’s live database.

## Why is a documented option missing?

Check your tag against [unreleased changes](../CHANGELOG.md#unreleased), the [feature inventory](../../FEATURE_INVENTORY.md), [active switches](../runtime-feature-gating.md) and any optional media tools. A source guide may describe a newer build.
