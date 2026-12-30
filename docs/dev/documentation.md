# Maintain the manual

<!-- manual-nav -->
[Manual](../README.md) · [Development and testing](README.md) · [A–Z](../index.md)

[Add or move a guide](#add-or-move-a-guide) · [Maintain the index](#maintain-the-index) · [Publication](#publication)
<!-- /manual-nav -->

Use [the documentation home](../README.md) for reader journeys and section README files for related tasks. Keep changed defaults, public network behaviour and known limitations next to the instructions that depend on them. Label source-only features and check [the inventory](../../FEATURE_INVENTORY.md) before describing something as stable.

## Add or move a guide

1. Start with a descriptive H1, give prerequisites, steps, a way to check success and links to related guides. Link the new page from its section. Keep the original URL and named anchors for existing users when splitting a page.
2. Keep commands in one place. Verify every setting against `Options.cs`, package entrypoints and the example YAML. For a release, compare the actual archived launcher and installer capabilities. Keep design proposals out of setup instructions.
3. Stage the Markdown files. Run `python3 scripts/check-manual.py --write`, stage generated indexes, then run `python3 scripts/check-manual.py` and `python3 scripts/check-markdown-links.py`. Run the README, roadmap, installer and packaging checks when editing those subjects.
4. [Build the manual](../project/manual.md). Check desktop and narrow layouts, keyboard navigation, section links, offline search and image captions. Keep screenshots free of private paths, credentials and personal information.

## Maintain the index

Update the task shortcuts in `scripts/manual/index-intro.md.in`. Its links are relative to `docs/index.md`. The manual check with `--write` copies these shortcuts above the alphabetical lists, which come from each guide’s title. Check links in the generated page before committing both files.

## Publication

With the renderer installed, use `python3 scripts/publish-manual.py` for a dry run from a clean, current main checkout. With an authorized GitHub CLI session and Git push access, `python3 scripts/publish-manual.py --publish` updates the dedicated `gh-pages` output branch and configures this repository’s Pages source. It checks the remote revision, refuses unrelated Pages content and never force-pushes. Read the printed destination and follow the deployment status before advertising a public URL. No scheduled runner is required. Once the deployment succeeds, use the verified Pages URL as the repository homepage instead of the former owner’s repository URL.
