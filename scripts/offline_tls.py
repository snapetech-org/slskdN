"""Create a disposable loopback certificate and a client scoped to that certificate."""
import ssl
import subprocess
from urllib.request import HTTPSHandler, ProxyHandler, build_opener


def loopback_tls(root):
    cert, key, pfx = (root / name for name in ("cert.pem", "key.pem", "server.pfx"))
    subprocess.run(["openssl", "req", "-x509", "-newkey", "rsa:2048", "-nodes", "-days", "1",
                    "-subj", "/CN=localhost", "-addext", "subjectAltName=IP:127.0.0.1",
                    "-out", cert, "-keyout", key], stderr=subprocess.PIPE, check=True)
    subprocess.run(["openssl", "pkcs12", "-export", "-in", cert, "-inkey", key, "-out", pfx,
                    "-passout", "pass:"], check=True)
    client = build_opener(ProxyHandler({}), HTTPSHandler(context=ssl.create_default_context(cafile=str(cert))))
    return client, str(pfx)
