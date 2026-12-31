#!/usr/bin/env python3
"""Check chart environment bindings and render both Helm charts."""
from __future__ import annotations

import json
import runpy
import subprocess
import sys
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parent.parent
CHARTS = [
    ROOT / "packaging/helm/slskdn",
    ROOT / "packaging/truenas-scale/charts/slskdn",
]
ENV_PREFIX = "SLSKD_"
EXTERNAL_BINDINGS = {"SLSKD_UMASK", "DOTNET_BUNDLE_EXTRACT_BASE_DIR"}


def require(condition: bool, message: str) -> None:
    if not condition:
        raise SystemExit(f"check-helm-config-bindings: {message}")


def run(*args: str, expect_success: bool = True) -> str:
    result = subprocess.run(args, cwd=ROOT, text=True, capture_output=True)
    if expect_success and result.returncode:
        raise SystemExit(result.stdout + result.stderr)
    if not expect_success and result.returncode == 0:
        raise SystemExit("expected command to fail, but it succeeded: " + " ".join(args))
    return result.stdout + result.stderr


def check_settings(settings, bindings, source):
    seen = set()
    for item in settings:
        name = item["name"]
        require(name not in seen, f"{source} repeats {name}")
        seen.add(name)
        if name in EXTERNAL_BINDINGS:
            continue
        require(name in bindings, f"{source} has unbound env value {name}")
        value = item.get("value")
        if value in (None, ""):
            continue
        for _, kind in bindings[name]:
            if kind == "Int32":
                require(str(value).isascii() and str(value).lstrip("-").isdigit()
                        and str(value).count("-") <= 1 and -(2**31) <= int(value) < 2**31,
                        f"{source} expects an integer for {name}")
            if kind == "Boolean":
                require(str(value).lower() in ("true", "false"), f"{source} expects a boolean for {name}")


def check_claims(bindings, cases):
    for suffix, _, api_path in cases:
        name = ENV_PREFIX + suffix
        if name in EXTERNAL_BINDINGS:
            require(api_path is None, f"{name} belongs to the container launcher")
            continue
        require(name in bindings, f"unknown setting {name}")
        if api_path:
            key = "slskd:" + api_path.lower().replace(".", ":")
            require(any(path == key for path, _ in bindings[name]), f"stale claim for {name} at {api_path}")


def schema():
    bindings = {}
    for row in json.loads((ROOT / "config/environment-bindings.json").read_text()):
        bindings.setdefault(row["name"], []).append((row["path"], row["type"]))
    return bindings


def render(chart: Path, *sets: str) -> list[dict]:
    output = run(
        "helm",
        "template",
        "slskdn-check",
        str(chart),
        "--set",
        "webUiPassword.secretName=slskdn-check-webui",
        *sum((["--set", item] for item in sets), []),
    )
    docs = [item for item in yaml.safe_load_all(output) if isinstance(item, dict)]
    for doc in docs:
        if doc.get("kind") == "Deployment":
            for container in doc["spec"]["template"]["spec"]["containers"]:
                check_settings(container.get("env", []), schema(), chart)
    return docs


def main() -> None:
    require(bool(run("helm", "version", "--short").strip()), "helm is unavailable")
    bindings = schema()
    cases = runpy.run_path(str(ROOT / "scripts/test-helm-runtime.py"))["CASES"]
    check_claims(bindings, cases)

    for chart in CHARTS:
        values = yaml.safe_load((chart / "values.yaml").read_text())
        chart_meta = yaml.safe_load((chart / "Chart.yaml").read_text())
        env = values.get("env", {})
        check_settings([{"name": key, "value": value} for key, value in env.items()], bindings, chart)
        require(set(env) - {"DOTNET_BUNDLE_EXTRACT_BASE_DIR"} == {ENV_PREFIX + case[0] for case in cases}, f"{chart} runtime coverage drift")
        require("SLSKD_PASSWORD" not in env, f"{chart.name} stores Web UI password in ordinary values")
        require("SLSKD_SLSK_PASSWORD" not in env, f"{chart.name} stores Soulseek password in ordinary values")
        require(values["webUiPassword"]["secretName"] == "", f"{chart.name} Secret name should be unset by default")
        require(values["webUiPassword"]["secretKey"], f"{chart.name} Web UI Secret key is empty")
        require(values["soulseekPassword"]["secretKey"], f"{chart.name} Soulseek Secret key is empty")
        require(values["service"]["soulseek"]["enabled"], f"{chart.name} hides the default Soulseek listener")
        require(values["service"]["dht"]["enabled"], f"{chart.name} hides public DHT rendezvous by default")
        require(int(values["service"]["dht"]["port"]) == 50300, f"{chart.name} DHT service port differs from the daemon default")
        require(int(env["SLSKD_SLSK_LISTEN_PORT"]) == int(values["service"]["soulseek"]["port"]), f"{chart.name} Service and daemon Soulseek ports differ")
        run("helm", "lint", str(chart), "--set", "webUiPassword.secretName=slskdn-check-webui")
        run(
            "helm",
            "template",
            "slskdn-check",
            str(chart),
            expect_success=False,
        )

        default_docs = render(chart)
        legacy_limits = render(chart, "env.SLSKD_UPLOAD_SPEED_LIMIT=0", "env.SLSKD_DOWNLOAD_SPEED_LIMIT=0")
        for docs in (default_docs, legacy_limits):
            deployment = next(item for item in docs if item.get("kind") == "Deployment")
            settings = deployment["spec"]["template"]["spec"]["containers"][0]["env"]
            require(not any(item["name"] in ("SLSKD_UPLOAD_SPEED_LIMIT", "SLSKD_DOWNLOAD_SPEED_LIMIT")
                            for item in settings), f"{chart.name} must omit unsupported zero speed limits")
        positive = render(chart, "env.SLSKD_UPLOAD_SPEED_LIMIT=123", "env.SLSKD_DOWNLOAD_SPEED_LIMIT=456")
        configured = next(item for item in positive if item.get("kind") == "Deployment")
        settings = {item["name"]: item.get("value") for item in configured["spec"]["template"]["spec"]["containers"][0]["env"]}
        require(settings["SLSKD_UPLOAD_SPEED_LIMIT"] == "123" and settings["SLSKD_DOWNLOAD_SPEED_LIMIT"] == "456",
                f"{chart.name} discarded user speed limits")
        https_docs = render(chart, "service.https.enabled=true", "persistence.shares.readOnly=false")
        explicit_read_only_docs = render(chart, "persistence.shares.readOnly=true")
        custom_docs = render(
            chart,
            "env.SLSKD_HTTP_PORT=5047",
            "env.SLSKD_SLSK_LISTEN_PORT=2247",
            "service.soulseek.port=2247",
            "service.dht.port=50444",
            "service.main.port=5047" if chart.parent.name == "helm" else "service.main.ports.main.port=5047",
            "hostPath=/mnt/tank/slskdn" if chart.parent.name == "charts" else "service.type=NodePort",
        )
        deployment = next(item for item in default_docs if item.get("kind") == "Deployment")
        service = next(item for item in default_docs if item.get("kind") == "Service")
        pod = deployment["spec"]["template"]["spec"]
        container = pod["containers"][0]
        if chart.parent.name == "charts":
            legacy = render(chart, "securityContext.privileged=false", "securityContext.allowPrivilegeEscalation=false")
            legacy_pod = next(item for item in legacy if item["kind"] == "Deployment")["spec"]["template"]["spec"]
            for spec in (pod, legacy_pod):
                for key in ("privileged", "allowPrivilegeEscalation"):
                    require(key not in spec["securityContext"], f"TrueNAS renders container field {key} at pod level")
                    require(spec["containers"][0]["securityContext"][key] is False, f"TrueNAS must disable {key}")
                require(spec["securityContext"]["fsGroup"] == 568, "TrueNAS lost pod volume ownership")
        require(not any(item["name"] == "SLSKD_SLSK_PASSWORD" for item in container["env"]),
                f"{chart} must omit the unconfigured peer password")
        for slot in ("webUiPassword", "soulseekPassword"):
            error = run("helm", "template", "fixture", str(chart),
                        "--set", "webUiPassword.secretName=web,soulseekPassword.secretName=peer",
                        "--set", f"{slot}.secretKey=", expect_success=False)
            require(f"{slot}.secretKey is required" in error, f"{chart} accepted an empty key")
        secrets = render(chart, "webUiPassword.secretKey=admin", "soulseekPassword.secretName=peer",
                         "soulseekPassword.secretKey=login", "env.SLSKD_PASSWORD=must-not-render",
                         "env.SLSKD_SLSK_PASSWORD=must-not-render")
        require("must-not-render" not in str(secrets), f"{chart} exposed literal passwords")
        deployment = next(doc for doc in secrets if doc.get("kind") == "Deployment")
        variables = deployment["spec"]["template"]["spec"]["containers"][0]["env"]
        for name, secret, key in (("SLSKD_PASSWORD", "slskdn-check-webui", "admin"),
                                  ("SLSKD_SLSK_PASSWORD", "peer", "login")):
            actual = [item for item in variables if item["name"] == name]
            require(actual == [{"name": name, "valueFrom": {"secretKeyRef": {"name": secret, "key": key}}}],
                    f"{chart} must require the configured {name} Secret name and key")
        ports = service["spec"]["ports"]
        require(all(item.get("protocol") in {"TCP", "UDP"} for item in ports), f"{chart.name} has an invalid Service protocol")
        peer = next((item for item in ports if item.get("name") == "soulseek"), None)
        require(peer is not None and peer["targetPort"] == "soulseek" and peer["port"] == 50300, f"{chart.name} Soulseek Service is missing")
        dht = next((item for item in ports if item.get("name") == "dht"), None)
        require(dht is not None and dht["targetPort"] == "dht" and dht["port"] == 50300 and dht["protocol"] == "UDP", f"{chart.name} DHT UDP Service is missing")
        peer_container_port = next(item["containerPort"] for item in container["ports"] if item["name"] == "soulseek")
        require(peer_container_port == 50300, f"{chart.name} Soulseek container port differs from the Service")
        dht_container_port = next(item for item in container["ports"] if item["name"] == "dht")
        require(dht_container_port["containerPort"] == 50300 and dht_container_port["protocol"] == "UDP", f"{chart.name} DHT container port is invalid")
        mounts = {item["name"]: item for item in container["volumeMounts"]}
        require(mounts["shares"]["readOnly"] is True, f"{chart.name} shares are not read-only by default")
        explicit_read_only_deployment = next(item for item in explicit_read_only_docs if item.get("kind") == "Deployment")
        explicit_read_only_container = explicit_read_only_deployment["spec"]["template"]["spec"]["containers"][0]
        explicit_read_only_mounts = {item["name"]: item for item in explicit_read_only_container["volumeMounts"]}
        require(explicit_read_only_mounts["shares"]["readOnly"] is True, f"{chart.name} ignores explicit readOnly=true")
        https_deployment = next(item for item in https_docs if item.get("kind") == "Deployment")
        https_container = https_deployment["spec"]["template"]["spec"]["containers"][0]
        https_mounts = {item["name"]: item for item in https_container["volumeMounts"]}
        require(https_mounts["shares"]["readOnly"] is False, f"{chart.name} ignores an explicit readOnly=false")
        https_service = next(item for item in https_docs if item.get("kind") == "Service")
        require(any(item["name"] == "https" and item["protocol"] == "TCP" for item in https_service["spec"]["ports"]), f"{chart.name} HTTPS render is invalid")

        for disabled, enabled in (("dht", "soulseek"), ("soulseek", "dht")):
            docs_off = render(chart, f"service.{disabled}.enabled=false")
            svc_off = next(item for item in docs_off if item.get("kind") == "Service")
            dep_off = next(item for item in docs_off if item.get("kind") == "Deployment")
            for spec in (svc_off["spec"], dep_off["spec"]["template"]["spec"]["containers"][0]):
                names = {item["name"] for item in spec["ports"]}
                require(disabled not in names and enabled in names,
                        f"{chart} must allow disabling {disabled} independently")

        if chart.parent.name == "helm":
            policy_docs = render(chart, "networkPolicy.enabled=true", "service.dht.port=50444")
            policy = next(item for item in policy_docs if item.get("kind") == "NetworkPolicy")
            require(
                any(
                    any(port.get("protocol") == "UDP" and port.get("port") == 50444 for port in rule.get("ports", []))
                    for rule in policy.get("spec", {}).get("ingress", [])
                ),
                f"{chart.name} NetworkPolicy omits public DHT UDP",
            )

        custom_deployment = next(item for item in custom_docs if item.get("kind") == "Deployment")
        custom_container = custom_deployment["spec"]["template"]["spec"]["containers"][0]
        custom_ports = {item["name"]: item["containerPort"] for item in custom_container["ports"]}
        require(custom_ports["http"] == 5047 and custom_ports["soulseek"] == 2247, f"{chart.name} custom container ports disagree with configured values")
        custom_service = next(item for item in custom_docs if item.get("kind") == "Service")
        custom_dht = next(item for item in custom_service["spec"]["ports"] if item["name"] == "dht")
        require(custom_ports["dht"] == custom_dht["port"] == 50444 and custom_dht["protocol"] == "UDP",
                f"{chart.name} custom DHT Service does not match its UDP listener")
        custom_peer = next(item for item in custom_service["spec"]["ports"] if item["name"] == "soulseek")
        require(custom_peer["port"] == 2247, f"{chart.name} custom Soulseek Service port is inconsistent")

        if chart.parent.name == "charts":
            require(
                all("{{" not in volume.get("hostPath", {}).get("path", "") for volume in pod.get("volumes", [])),
                "TrueNAS hostPath output contains unresolved template syntax",
            )
            custom_pod = custom_deployment["spec"]["template"]["spec"]
            custom_paths = [volume["hostPath"]["path"] for volume in custom_pod["volumes"]]
            require(all(path.startswith("/mnt/tank/slskdn/") for path in custom_paths), "TrueNAS custom hostPath was not used")
            failed = run(
                "helm",
                "template",
                "slskdn-check",
                str(chart),
                "--set",
                "webUiPassword.secretName=slskdn-check-webui",
                "--set",
                "hostPath=relative/path",
                expect_success=False,
            )
            require("hostPath must be an absolute path" in failed, "TrueNAS accepts a relative hostPath")
        print(f"PASS {chart.relative_to(ROOT)} · env bindings, Secret handling, service ports, HTTPS and share modes")


if __name__ == "__main__":
    main()
