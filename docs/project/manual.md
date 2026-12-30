# Search or save the manual

<!-- manual-nav -->
[Manual](../README.md) · [About slskdN](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

Browse [by task](../index.md#find-a-task), [by title](../index.md#manual-and-reference) or [by setting](../reference/options.md). For an older build use its tag in the GitHub version selector. The manual reflects the checkout that produced it.

## Build a searchable offline copy

Run from the repository root with Python 3.10 or later. A virtual environment keeps the renderer local to the checkout.

```bash
python3 -m venv .venv-docs
.venv-docs/bin/python -m pip install -r scripts/manual/requirements.txt
.venv-docs/bin/python scripts/build-manual.py --output dist/manual
```

Open `dist/manual/index.html` in a browser. Copy that one file to read and search the guide offline. Links to source code, historical files, releases and third-party sites require connectivity. Press `/` to search or Escape to clear. The build embeds local screenshots and does not send searches to a server.

## Publish and maintain

Serve the generated directory with a static web server. For GitHub Pages use the [publishing guide](../dev/documentation.md). To keep a versioned copy build from a clean tag that contains the builder and retain that tag’s output. Older tags without the builder remain available through GitHub.
