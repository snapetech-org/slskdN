#!/usr/bin/env bash
# Run as a normal user. The nested process is PID 1 in disposable namespaces.
set -euo pipefail
cd "$(dirname "$0")/.."
if [[ "${1:-}" != --inside ]]; then
  [[ $EUID != 0 ]] || { echo "Run as a non-root user." >&2; exit 1; }
  for tool in k3s kube-proxy helm soulfind dotnet ip iptables nsenter unshare python3 ss; do
    command -v "$tool" >/dev/null || { echo "Missing $tool" >&2; exit 1; }
  done
  [[ -d /etc/rancher && -f src/slskd/bin/Release/net11.0/slskd.dll ]] || {
    echo "Install K3s and build the Release daemon first." >&2
    exit 1
  }
  exec python3 -B - <<'PY'
import os
import shutil
from pathlib import Path
import subprocess
import tempfile

with tempfile.TemporaryDirectory() as root:
    env = dict(PATH=os.environ["PATH"], HOME=root, TMPDIR=root, DOTNET_PROCESSOR_COUNT="3",
               KUBECONFIG=root + "/config", K3S_DATA_DIR=root + "/k3s",
               DOTNET_ROOT=str(Path(shutil.which("dotnet")).resolve().parent))
    subprocess.run(["unshare", "-Urnmpf", "--mount-proc", "bash",
                    "scripts/test-peer-service.sh", "--inside"], check=True, env=env)
PY
fi
[[ $$ == 1 && $EUID == 0 && $(awk '{print $3}' /proc/self/uid_map) == 1 ]]
[[ $(ip -o link show | wc -l) == 1 ]]
mount -t tmpfs tmpfs /run
mount -t tmpfs tmpfs /etc/rancher
ip link set lo up
ip link add fixture type dummy
ip link set fixture up
ip addr add 10.16.0.1/24 dev fixture
ip route add default dev fixture

# Use a real API server and proxy. There is no kubelet or host container runtime.
k3s server --disable-agent --disable=traefik,servicelb,local-storage,metrics-server,coredns \
  --disable-cloud-controller --disable-helm-controller --disable-network-policy \
  --flannel-backend=none --egress-selector-mode=disabled --node-name=fixture \
  --advertise-address=10.16.0.1 --node-ip=10.16.0.1 --write-kubeconfig="$KUBECONFIG" \
  >"$TMPDIR/server.log" 2>&1 &
server=$!
trap 'kill "$server" 2>/dev/null || true; wait "$server" || true' EXIT
for i in {1..60}; do
  kill -0 "$server"
  if [[ -f "$KUBECONFIG" ]] && k3s kubectl get --raw=/readyz >/dev/null 2>&1; then break; fi
  sleep 1
done
k3s kubectl get --raw=/readyz
echo
k3s kubectl create -f - <<'YAML'
apiVersion: v1
kind: Node
metadata:
  name: fixture
spec:
  unschedulable: true
  podCIDR: 10.42.0.0/24
YAML
k3s kubectl patch node fixture --subresource=status --type=merge \
  -p '{"status":{"addresses":[{"type":"InternalIP","address":"10.16.0.1"}]}}'
kube-proxy --kubeconfig="$KUBECONFIG" --hostname-override=fixture --cluster-cidr=10.42.0.0/16 \
  --bind-address=10.16.0.1 --proxy-mode=iptables --conntrack-max-per-core=0 \
  --conntrack-tcp-timeout-established=0s --conntrack-tcp-timeout-close-wait=0s \
  --iptables-localhost-nodeports=false --oom-score-adj=0 --iptables-min-sync-period=0s \
  >"$TMPDIR/proxy.log" 2>&1 &
proxy=$!

# The client can reach only the simulated router. The daemon has its own IP.
unshare -n sleep 300 & router=$!
unshare -n sleep 300 & client=$!
unshare -n sleep 300 & pod=$!
for pid in "$router" "$client" "$pod"; do
  for i in {1..50}; do
    [[ /proc/1/ns/net -ef /proc/$pid/ns/net ]] || break
    sleep .1
  done
  [[ ! /proc/1/ns/net -ef /proc/$pid/ns/net ]]
  nsenter -t "$pid" -n ip link set lo up
done
ip link add edge type veth peer name outside netns "$router"
ip addr add 192.0.2.1/24 dev edge
ip link set edge up
nsenter -t "$router" -n ip addr add 192.0.2.2/24 dev outside
nsenter -t "$router" -n ip link set outside up
nsenter -t "$router" -n ip route add default via 192.0.2.1
ip route add 198.51.100.0/24 via 192.0.2.2
ip link add wan netns "$router" type veth peer name peer netns "$client"
nsenter -t "$router" -n ip addr add 198.51.100.1/24 dev wan
nsenter -t "$router" -n ip link set wan up
nsenter -t "$router" -n sysctl -q -w net.ipv4.ip_forward=1
sysctl -q -w net.ipv4.ip_forward=1
for interface in wan outside; do
  nsenter -t "$router" -n iptables -t nat -A POSTROUTING -o "$interface" -j MASQUERADE
done
nsenter -t "$client" -n ip addr add 198.51.100.2/24 dev peer
nsenter -t "$client" -n ip link set peer up
nsenter -t "$client" -n ip route add default via 198.51.100.1
ip link add bridge type veth peer name eth0 netns "$pod"
ip addr add 10.42.0.1/24 dev bridge
ip link set bridge up
nsenter -t "$pod" -n ip addr add 10.42.0.20/24 dev eth0
nsenter -t "$pod" -n ip link set eth0 up
nsenter -t "$pod" -n ip route add default via 10.42.0.1
(cd "$TMPDIR" && exec nsenter -t "$client" -n soulfind) >"$TMPDIR/soulfind.log" 2>&1 &
kill -0 "$proxy"
python3 -B scripts/test-peer-service.py "$router" "$client" "$pod" || { tail -8 "$TMPDIR/proxy.log"; iptables -t nat -S | grep fixture; exit 1; }
