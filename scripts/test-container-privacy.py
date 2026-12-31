#!/usr/bin/env python3
"""Check a self-contained linux-x64 publish and the repository launcher on a local Docker daemon."""
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import tempfile
import time

ROOT = Path(__file__).resolve().parents[1]
OWNER = f"{os.getuid()}:{os.getgid()}"
APP = "/state/app"
SECRET = APP + "/data/security/initial-web-password.txt"


def docker(*args, data=None):
    return subprocess.run(["docker", *args], input=data, stdout=subprocess.PIPE,
                          check=True, timeout=30).stdout


def http(run, method, path, payload, token=""):
    body = json.dumps(payload).encode()
    headers = (f"{method} /api/v0/{path} HTTP/1.0\r\nHost: localhost\r\n"
               f"Content-Type: application/json\r\nContent-Length: {len(body)}\r\n")
    if token:
        headers += f"Authorization: Bearer {token}\r\n"
    response = run("exec 3<>/dev/tcp/127.0.0.1/5030; cat >&3; cat <&3",
                   data=(headers + "\r\n").encode() + body)
    if response.split()[1] != b"200":
        raise RuntimeError(f"Unexpected status for {path}: {response.split()[1]}")
    return response.partition(b"\r\n\r\n")[2]


def exercise(publish, image, kind, mount):
    launcher = ROOT / "packaging/docker/slskdn-container-start"
    cid = docker("run", "-d", "--network=none", "--cap-drop=ALL", "--security-opt=no-new-privileges",
                 "--read-only", "--tmpfs=/tmp", "-v", mount, "-v", f"{publish}:/release:ro",
                 "-v", f"{launcher}:/start:ro", "-w", "/release", "-e", "SLSKD_APP_DIR=" + APP,
                 "-e", "SLSKD_UMASK=0022", "-e", "HOME=/tmp", "-e", "DOTNET_PROCESSOR_COUNT=2",
                 image, "sleep", "300").decode().strip()

    def run(script, *args, user=OWNER, data=None):
        return docker("exec", "-i", "-u", user, cid, "bash", "-ec", script, "--", *args, data=data)

    try:
        if kind == "volume":
            run("chmod 1777 /state", user="0:0")
        else:
            # Let the test identities traverse the mounted child to reach the
            # public control. The host-side parent stays private throughout.
            run("chmod 0711 /state")
        run("mkdir -m 0755 /state/app; echo public >/state/app/control; chmod 644 /state/app/control")
        docker("exec", "-d", "-u", OWNER, cid, "bash", "-ec",
               'umask 077; exec bash /start "$@" >/tmp/first-start 2>&1', "--", "./slskd", "--no-connect",
               "--no-version-check", "--no-https", "--http-address", "127.0.0.1", "--remote-configuration")
        run('for i in {1..120}; do if test -s "$1" && (echo >/dev/tcp/127.0.0.1/5030) 2>/dev/null; '
            'then exit 0; fi; sleep .2; done; exit 1', SECRET)
        startup = run("cat /tmp/first-start")
        username = re.search(rb"Default Web UI username: (\w+)", startup)
        if not username or SECRET.encode() not in startup or b"default 5030" not in startup:
            raise RuntimeError("First-login account, port or generated credential location missing")
        password = run('cat "$1"', SECRET).decode().strip()
        if password.encode() in startup:
            raise RuntimeError("Temporary credential disclosed at startup")
        if not re.fullmatch("[A-F0-9]{48}", password):
            raise RuntimeError("Missing temporary credential")
        token = json.loads(http(run, "POST", "session", dict(username=username[1].decode(), password=password)))["token"]
        http(run, "PUT", "options/yaml", "remote_configuration: true\n", token)
        files = [APP + "/slskd.yml", APP + "/slskd.yml.bak", SECRET]
        for pattern in ("data/*.db", "logs/*.log"):
            files.append(run('set -- /state/app/' + pattern + '; test -s "$1"; echo "$1"').decode().strip())
        run('test "$(stat -c %a /state/app)" = 755; for f; do test -s "$f"; head -c1 "$f" >/dev/null; done', *files)
        for gid in (os.getgid(), 54322):
            run('test "$(cat /state/app/control)" = public; for f; do '
                'if head -c1 "$f" >/dev/null 2>&1; then exit 1; fi; done', *files, user=f"54321:{gid}")
        print(f"PASS {kind} mode 0755, umask 0022, owner login and save, "
              "non-owner reads denied for config, backup, credential, database and log with both groups")
    finally:
        docker("rm", "-fv", cid)


if __name__ == "__main__":
    if os.getuid() in (0, 54321) or os.getgid() == 54322:
        raise SystemExit("Use an unprivileged account distinct from the test identities")
    publish = Path(sys.argv[1]).resolve(strict=True)
    image = re.search(r"^FROM (mcr\.microsoft\.com/dotnet/runtime-deps:\S+@sha256:[a-f0-9]{64}) ",
                      (ROOT / "Dockerfile").read_text(), re.M)[1]
    with tempfile.TemporaryDirectory() as folder:
        state = Path(folder) / "state"
        state.mkdir(mode=0o700)
        exercise(publish, image, "bind", f"{state}:/state")
        if Path(folder).stat().st_mode & 0o077:
            raise RuntimeError("Host fixture parent must remain private")
    exercise(publish, image, "volume", "/state")
