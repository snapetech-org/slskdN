"""Send short Timeways notices for projects without their own Matrix token."""
import hashlib
import html
import json
import os
import sys
from http.client import HTTPSConnection, HTTPException
from urllib.parse import quote

PROJECTS = {
    "seerrng": "SeerrNG",
    "slskr": "slskr",
    "TorrentNG": "TorrentNG",
    "ROMarrNG": "ROMarrNG",
    "QuestarrNG": "QuestarrNG",
    "chaptarrng": "ChaptarrNG",
    "bookshelfng": "BookshelfNG",
}
# Never backfill releases published before the owner's future-only request.
START = "2026-12-15T21:34:00Z"
MATRIX = "/_matrix/client/v3"
ROOM_ID = "!feVqoCPCPPaCQmTCEE:timeways.net"
ROOM = quote(ROOM_ID, safe="")
STATE = "/user/%40releasebot%3Atimeways.net/account_data/net.timeways.releases.v1"


def request(host, path, token, data=None):
    if not token:
        raise ValueError("Missing API token")
    conn = HTTPSConnection(host, timeout=25)
    try:
        headers = {"Authorization": "Bearer " + token, "User-Agent": "Timeways-Releases",
                   "Content-Type": "application/json"}
        body = None if data is None else json.dumps(data)
        conn.request("GET" if body is None else "PUT", path, body, headers)
        response = conn.getresponse()
        if response.status == 404 and path == MATRIX + STATE and body is None:
            return {}
        if response.status != 200:
            raise OSError(f"{host} returned HTTP {response.status}")
        return json.load(response)
    finally:
        conn.close()


def matrix(path, data=None):
    return request("matrix.timeways.net", MATRIX + path, os.environ["TIMEWAYS_MATRIX_RELEASE_TOKEN"], data)


def releases(repo):
    return request("api.github.com", f"/repos/snapetech-org/{repo}/releases?per_page=100",
                   os.environ["GH_TOKEN"])


def message(repo, tag):
    title = f"{PROJECTS[repo]} {tag}"
    link = f"https://github.com/snapetech-org/{repo}/releases/tag/{quote(tag, safe='')}"
    return {"msgtype": "m.text", "format": "org.matrix.custom.html",
            "body": f"{title}\nRead the changelog: {link}",
            "formatted_body": f'<strong>{html.escape(title)}</strong><br>'
                              f'<a href="{link}">Read the changelog</a>'}


def check(repo, state, preview):
    # Keep a per-project watermark in private bot account data. GitHub lists
    # releases by creation, which can differ from publication order.
    cursor = state.get(repo, [START, 0])
    pending = sorted((r["published_at"], r["id"], r["tag_name"])
                     for r in releases(repo)
                     if not r["draft"] and not r["prerelease"] and r["published_at"]
                     and [r["published_at"], r["id"]] > cursor)
    print(f"{repo}: {len(pending)} new stable releases")
    for published, release_id, tag in pending:
        payload = message(repo, tag)
        if preview:
            continue
        # A retry after a lost response must use the same Matrix transaction.
        txn = hashlib.sha256(f"{repo}:{release_id}".encode()).hexdigest()
        result = matrix(f"/rooms/{ROOM}/send/m.room.message/{txn}", payload)
        if not result.get("event_id"):
            raise ValueError("No Matrix event ID")
        state[repo] = [published, release_id]
        matrix(STATE, state)


def main():
    preview = os.environ.get("GITHUB_EVENT_NAME") != "schedule"
    if preview:
        if ROOM_ID not in matrix("/joined_rooms")["joined_rooms"]:
            raise RuntimeError("Bot is not in the announcements room")
    state = matrix(STATE)
    failed = False
    for repo in PROJECTS:
        try:
            check(repo, state, preview)
        except (HTTPException, OSError, ValueError, KeyError) as error:
            print(f"::error::{repo} check failed: {error}", file=sys.stderr)
            failed = True
    return int(failed)


if __name__ == "__main__":
    sys.exit(main())
