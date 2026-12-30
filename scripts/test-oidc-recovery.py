#!/usr/bin/env python3
"""Run the daemon against an ephemeral loopback OIDC provider. No external identities."""
import base64
import hashlib
import json
import os
import secrets
import socket
import subprocess
import tempfile
import threading
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import parse_qs, urlencode, urlsplit

import requests
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa


def encode(data):
    return base64.urlsafe_b64encode(data).decode().rstrip("=")


def segment(fields):
    return encode(json.dumps(fields).encode())


def number(n):
    return encode(n.to_bytes((n.bit_length() + 7) // 8, "big"))


class Provider(BaseHTTPRequestHandler):
    def log_message(self, *args):
        pass  # Never log codes, cookies, or query strings.

    def reply(self, data):
        self.send_response(200)
        self.send_header("Content-Type", "application/json")
        self.end_headers()
        self.wfile.write(json.dumps(data).encode())

    def do_GET(self):
        url = urlsplit(self.path)
        if url.path == "/.well-known/openid-configuration":
            self.reply(dict(issuer=issuer, jwks_uri=issuer + "/keys", token_endpoint=issuer + "/token",
                            authorization_endpoint=issuer + "/authorize", userinfo_endpoint=issuer + "/user"))
        elif url.path == "/keys":
            public = signing_key.public_key().public_numbers()
            self.reply({"keys": [dict(kty="RSA", alg="RS256", kid="fixture", use="sig",
                                      n=number(public.n), e=number(public.e))]})
        elif url.path == "/authorize":
            query = parse_qs(url.query)
            if (query.get("redirect_uri") != [callback] or query.get("client_id") != ["fixture"]
                    or query.get("code_challenge_method") != ["S256"]):
                return self.send_error(400)
            result = {"state": query["state"][0]}
            if self.server.mode == "cancel":
                result["error"] = "access_denied"
            else:
                code = secrets.token_urlsafe()
                self.server.codes[code] = query
                result["code"] = code
            self.send_response(302)
            self.send_header("Location", callback + "?" + urlencode(result))
            self.end_headers()
        elif url.path == "/user" and self.headers.get("Authorization") == "Bearer " + access:
            self.reply(self.server.user)
        else:
            self.send_error(404)

    def do_POST(self):
        form = parse_qs(self.rfile.read(int(self.headers["Content-Length"])).decode())
        query = self.server.codes.pop(form.get("code", [""])[0], None)
        if (self.path != "/token" or not query or form.get("client_secret") != [secret]
                or form.get("redirect_uri") != [callback] or form.get("grant_type") != ["authorization_code"]
                or encode(hashlib.sha256(form["code_verifier"][0].encode()).digest()) != query["code_challenge"][0]):
            return self.send_error(400)
        self.server.user = dict(sub="operator", email_verified=self.server.mode != "unverified",
                                email="other@example.test" if self.server.mode == "unlisted" else email)
        now = int(time.time())
        claims = dict(iss=issuer, aud="fixture", iat=now, exp=now + 300,
                      nonce=query["nonce"][0], **self.server.user)
        payload = segment(dict(alg="RS256", kid="fixture")) + "." + segment(claims)
        signature = signing_key.sign(payload.encode(), padding.PKCS1v15(), hashes.SHA256())
        self.reply(dict(id_token=payload + "." + encode(signature), token_type="Bearer",
                        access_token=access, expires_in=300))


def exercise():
    client = requests.Session()
    client.trust_env = False
    client.verify = str(root / "cert.pem")

    def call(method, url, **args):
        return client.request(method, url, timeout=10, allow_redirects=False, **args)

    def sign_in(mode, destination="/system/info", expected="/system/info"):
        provider.mode = mode
        response = call("GET", session + "/oidc", params={"returnUrl": destination})
        for target in (issuer + "/authorize", callback):
            assert response.status_code == 302, (mode, response.status_code)
            location = response.headers["Location"]
            assert location.split("?")[0] == target
            response = call("GET", location)
        assert response.status_code == 302, (mode, response.status_code)
        location = response.headers["Location"]
        if mode != "success":
            assert location == "/?oidcFailed=true", mode
            return
        assert location.startswith(expected + "#oidc_token=")
        assert "no-store" in response.headers["Cache-Control"]
        assert response.headers["Referrer-Policy"] == "no-referrer"
        return parse_qs(urlsplit(location).fragment)["oidc_token"][0]

    for _ in range(120):
        if process.poll() is not None:
            raise RuntimeError("daemon exited before sign-in")
        try:
            if call("GET", session + "/oidc/enabled").json()["enabled"]:
                break
        except requests.ConnectionError:
            pass
        time.sleep(.25)
    else:
        raise TimeoutError("OIDC not ready")

    def auth(token):
        return {"Authorization": "Bearer " + token}

    local = call("POST", session, json={"username": "slskd", "password": password}).json()["token"]
    for mode in ("cancel", "unverified", "unlisted"):
        sign_in(mode)
        assert call("GET", session, headers=auth(local)).status_code == 200
        print("PASS", mode, "preserves password session")
    first = sign_in("success")
    assert call("GET", session, headers=auth(first)).status_code == 200
    assert call("DELETE", session, headers=auth(first)).status_code == 204
    assert call("GET", session, headers=auth(first)).status_code == 401
    assert call("GET", session, headers=auth(local)).status_code == 200
    second = sign_in("success", "/system/info#old", "/")
    assert second != first and call("GET", session, headers=auth(second)).status_code == 200
    print("PASS signed OIDC, PKCE, logout, independent JWT and fresh sign-in")


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Assertions must be enabled")
    signing_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
    secret, access, password = (secrets.token_hex(32) for _ in range(3))
    email = "operator@example.test"
    app = Path("src/slskd/bin/Release/net11.0/slskd.dll").resolve()
    with tempfile.TemporaryDirectory() as tmp, ThreadingHTTPServer(("127.0.0.1", 0), Provider) as provider:
        root = Path(tmp)
        (app.parent / "wwwroot").mkdir(exist_ok=True)
        issuer = "http://127.0.0.1:" + str(provider.server_port)
        provider.codes = {}
        threading.Thread(target=provider.serve_forever, daemon=True).start()
        with socket.socket() as http, socket.socket() as https:
            http.bind(("127.0.0.1", 0))
            https.bind(("127.0.0.1", 0))
            http_port = http.getsockname()[1]
            https_port = https.getsockname()[1]
        session = f"https://127.0.0.1:{https_port}/api/v0/session"
        callback = f"https://127.0.0.1:{https_port}/signin-oidc"
        for command in ("req -x509 -newkey rsa:2048 -nodes -subj /CN=localhost -days 1 "
                        "-addext subjectAltName=IP:127.0.0.1 -keyout key.pem -out cert.pem",
                        "pkcs12 -export -out test.pfx -inkey key.pem -in cert.pem -passout pass:fixture"):
            subprocess.run(["openssl", *command.split()], cwd=root, check=True, stderr=subprocess.DEVNULL)
        (root / "slskd.yml").write_text(f"""dht:
  enabled: false
web:
  address: 127.0.0.1
  port: {http_port}
  https:
    port: {https_port}
    certificate:
      pfx: '{root}/test.pfx'
      password: fixture
  authentication:
    password: {password}
    oidc:
      issuer_url: {issuer}
      allow_private_issuer: true
      client_id: fixture
      client_secret: {secret}
      redirect_uri: {callback}
      allowed_emails: {email}
""")
        env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
        with (root / "daemon.log").open("w") as log:
            process = subprocess.Popen(["dotnet", str(app), "--app-dir", tmp, "--no-connect",
                                        "--no-version-check", "--no-share-scan"], env=env, cwd=root,
                                       stdout=log, stderr=subprocess.STDOUT)
            try:
                exercise()
            finally:
                provider.shutdown()
                if process.poll() is None:
                    process.terminate()
                try:
                    process.wait(timeout=15)
                except subprocess.TimeoutExpired:
                    process.kill()
                    process.wait()
                    raise
