using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Text.Json.Serialization;

var command = args.FirstOrDefault();
if (string.IsNullOrWhiteSpace(command) || command is "-h" or "--help")
{
    Usage();
    return command is "-h" or "--help" ? 0 : 64;
}

try
{
    return command switch
    {
        "api" => await Commands.Api(args.Skip(1).ToArray()),
        "cleanup-ingress" => await Commands.CleanupIngress(),
        "ingress" => await Commands.Ingress(),
        "renew-ingress" => await Commands.RenewIngress(),
        "split" => await Commands.Split(),
        "platform-split" => await Commands.PlatformSplit(),
        "relay-apply" => await Commands.RelayApply(),
        "relay-api" => await Commands.RelayApi(args.Skip(1).ToArray()),
        "relay-monitor" => await Commands.RelayMonitor(),
        "relay-ready" => Commands.ReadRelaySnapshot() is null ? 1 : 0,
        "relay-run" => await Commands.RelayRun(args.Skip(1).ToArray()),
        "route-status" => await Commands.RouteStatus(),
        "verify" => await Commands.Verify(args.Skip(1).Contains("--quiet")),
        "status" => await Commands.Verify(quiet: false),
        "watchdog" => await Commands.Watchdog(),
        _ => Unknown(command)
    };
}
catch (Exception ex)
{
    Console.Error.WriteLine($"slskdN-vpn-agent: {ex.Message}");
    return 1;
}

static int Unknown(string command)
{
    Console.Error.WriteLine($"Unknown command: {command}");
    Usage();
    return 64;
}

static void Usage()
{
    Console.WriteLine("""
    Usage: slskdN-vpn-agent <command>

    Commands:
      api        Run Gluetun-compatible API for slskdN
      cleanup-ingress
                 Remove transparent VPN ingress network namespaces/routes
      ingress    Configure transparent VPN ingress forwards
      renew-ingress
                 Renew existing VPN port mappings without rebuilding ingress
      split      Configure UID policy routing through the VPN table
      platform-split
                 Configure platform-native fail-closed routing/firewall
      relay-apply
                 Configure a bounded VPS Tailscale/WireGuard relay and forwarding policy
      relay-api  Run the authenticated relay health/status API
      relay-monitor
                 Apply relay networking and publish local status snapshots
      relay-ready
                 Check for a fresh local relay snapshot
      relay-run  Apply relay networking, then run the relay API
      route-status  Inspect local Linux routing for the service UID
      verify     Verify slskdN VPN health
      status     Human-readable status check
      watchdog   Run one watchdog check and recover ingress after repeated failures
    """);
}

static class Commands
{
    private const string NftIngressTable = "filter";
    private const string NftIngressChain = "slskdn_vpn_ingress";
    private const string NftInputChain = "input";
    private const string RelaySnapshotName = "relay-status.json";
    private static readonly TimeSpan RelaySnapshotMaxAge = TimeSpan.FromSeconds(20);
    private static readonly SemaphoreSlim RelayTransportStatusLock = new(1, 1);
    private static RelayTransportStatus? CachedRelayTransportStatus;
    private static DateTimeOffset CachedRelayTransportStatusAt;

    public static async Task<int> RelayApply()
    {
        if (!OperatingSystem.IsLinux())
        {
            throw new InvalidOperationException("relay-apply is supported only on Linux");
        }

        ValidateRelayConfiguration();
        await RequireCommand("iptables");
        await RequireCommand("ip");
        await RequireCommand(AppConfig.RelayTunnelType == "tailscale" ? "tailscale" : "wg");
        if (AppConfig.RelayBandwidthMbit > 0)
        {
            await RequireCommand("tc");
        }
        await ProcessUtil.Run("sysctl", "-qw", "net.ipv4.ip_forward=1");
        await MustRun("ip", "link", "show", AppConfig.RelayInterface);
        if (AppConfig.RelayTunnelType == "tailscale")
        {
            await MustRun("tailscale", "status", "--json");
        }

        await RecreateChain("iptables", "-t", "nat", "SLSKDN-RELAY-NAT");
        await RecreateChain("iptables", "SLSKDN-RELAY-FWD");
        await EnsureIptablesRule("iptables", "-t", "nat", "-C", "PREROUTING", "-j", "SLSKDN-RELAY-NAT",
            "iptables", "-t", "nat", "-A", "PREROUTING", "-j", "SLSKDN-RELAY-NAT");
        await EnsureIptablesRule("iptables", "-C", "FORWARD", "-j", "SLSKDN-RELAY-FWD",
            "iptables", "-A", "FORWARD", "-j", "SLSKDN-RELAY-FWD");
        await EnsureIptablesRule("iptables", "-t", "nat", "-C", "POSTROUTING", "-s", AppConfig.RelayTunnelCidr, "-o", AppConfig.RelayPublicIface, "-j", "MASQUERADE",
            "iptables", "-t", "nat", "-A", "POSTROUTING", "-s", AppConfig.RelayTunnelCidr, "-o", AppConfig.RelayPublicIface, "-j", "MASQUERADE");

        await MustRun("iptables", "-t", "nat", "-A", "SLSKDN-RELAY-NAT", "-i", AppConfig.RelayPublicIface,
            "-p", "tcp", "--dport", AppConfig.RelayPublicPort.ToString(), "-j", "DNAT", "--to-destination", $"{AppConfig.RelayHomeIp}:{AppConfig.RelayTargetPort}");
        await MustRun("iptables", "-A", "SLSKDN-RELAY-FWD", "-i", AppConfig.RelayPublicIface, "-o", AppConfig.RelayInterface,
            "-p", "tcp", "--dport", AppConfig.RelayTargetPort.ToString(), "-m", "conntrack", "--ctstate", "NEW",
            "-m", "connlimit", "--connlimit-above", AppConfig.RelayConnectionLimit.ToString(), "--connlimit-mask", "0", "-j", "REJECT", "--reject-with", "tcp-reset");
        await MustRun("iptables", "-A", "SLSKDN-RELAY-FWD", "-i", AppConfig.RelayPublicIface, "-o", AppConfig.RelayInterface,
            "-p", "tcp", "-d", AppConfig.RelayHomeIp, "--dport", AppConfig.RelayTargetPort.ToString(), "-m", "conntrack", "--ctstate", "NEW,ESTABLISHED", "-j", "ACCEPT");
        await MustRun("iptables", "-A", "SLSKDN-RELAY-FWD", "-i", AppConfig.RelayInterface, "-o", AppConfig.RelayPublicIface,
            "-s", AppConfig.RelayTunnelCidr, "-m", "conntrack", "--ctstate", "NEW,ESTABLISHED,RELATED", "-j", "ACCEPT");
        await MustRun("iptables", "-A", "SLSKDN-RELAY-FWD", "-i", AppConfig.RelayPublicIface, "-o", AppConfig.RelayInterface,
            "-d", AppConfig.RelayTunnelCidr, "-m", "conntrack", "--ctstate", "ESTABLISHED,RELATED", "-j", "ACCEPT");

        if (AppConfig.RelayBandwidthMbit > 0)
        {
            await MustRun("tc", "qdisc", "replace", "dev", AppConfig.RelayInterface, "root", "tbf",
                "rate", $"{AppConfig.RelayBandwidthMbit}mbit", "burst", "256kb", "latency", "100ms");
            await MustRun("tc", "qdisc", "replace", "dev", AppConfig.RelayInterface, "handle", "ffff:", "ingress");
            await MustRun("tc", "filter", "replace", "dev", AppConfig.RelayInterface, "parent", "ffff:", "protocol", "all", "u32",
                "match", "u32", "0", "0", "police", "rate", $"{AppConfig.RelayBandwidthMbit}mbit", "burst", "256kb", "drop", "flowid", ":1");
        }

        var publicIp = await ResolveRelayPublicIp();
        Directory.CreateDirectory(AppConfig.StateDir.FullName);
        await File.WriteAllTextAsync(AppConfig.StateFile("relay.env").FullName, $"public_ip={publicIp}\npublic_port={AppConfig.RelayPublicPort}\ntarget_port={AppConfig.RelayTargetPort}\nhome_ip={AppConfig.RelayHomeIp}\n");
        Console.WriteLine($"Configured TCP relay {publicIp}:{AppConfig.RelayPublicPort} -> {AppConfig.RelayHomeIp}:{AppConfig.RelayTargetPort} over {AppConfig.RelayTunnelType}/{AppConfig.RelayInterface}");
        return 0;
    }

    public static async Task<int> RelayApi(string[] args)
    {
        var useSnapshot = args.Contains("--snapshot");
        string host;
        if (useSnapshot)
        {
            var snapshot = ReadRelaySnapshot() ?? throw new InvalidOperationException("A fresh relay monitor snapshot is required");
            host = snapshot.ApiHost;
        }
        else
        {
            ValidateRelayConfiguration();
            host = Option(args, "--host") ?? await ResolveRelayApiHost();
        }

        var portText = Option(args, "--port") ?? AppConfig.RelayApiPort.ToString();
        var port = int.TryParse(portText, out var parsed) ? parsed : AppConfig.RelayApiPort;
        using var listener = new HttpListener();
        listener.Prefixes.Add($"http://{host}:{port}/");
        listener.Start();

        while (true)
        {
            var context = await listener.GetContextAsync();
            _ = Task.Run(() => HandleRelayApiRequestSafely(context, useSnapshot));
        }
    }

    public static async Task<int> RelayMonitor()
    {
        if (!OperatingSystem.IsLinux())
        {
            throw new InvalidOperationException("relay-monitor is supported only on Linux");
        }

        var path = AppConfig.StateFile(RelaySnapshotName).FullName;
        var pendingPath = path + ".next";
        File.Delete(path);
        File.Delete(pendingPath);
        await RelayApply();
        var state = EnvFile.Read(AppConfig.StateFile("relay.env"));
        var publicIp = state["public_ip"];
        var host = await ResolveRelayApiHost();
        if (!IPAddress.TryParse(host, out var hostAddress) ||
            hostAddress.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork ||
            !IsRelayAddressAllowed(hostAddress))
        {
            throw new InvalidOperationException("The relay status API must bind to a private tunnel IPv4 address");
        }

        var keyDigests = AppConfig.RelayApiKeys.Select(key => SHA256.HashData(Encoding.UTF8.GetBytes(key))).ToArray();
        while (true)
        {
            var transport = await GetRelayTransportStatus();
            var connections = await ActiveRelayConnections();
            var snapshot = new RelaySnapshot(DateTimeOffset.UtcNow, host, publicIp, AppConfig.RelayPublicPort, transport, connections, keyDigests);
            await using (var pending = new FileStream(pendingPath, new FileStreamOptions
            {
                Mode = FileMode.CreateNew,
                Access = FileAccess.Write,
                UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.GroupRead
            }))
            {
                await JsonSerializer.SerializeAsync(pending, snapshot, Json.Options);
            }

            File.Move(pendingPath, path, overwrite: true);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }

    public static RelaySnapshot? ReadRelaySnapshot()
    {
        try
        {
            using var file = new FileStream(
                AppConfig.StateFile(RelaySnapshotName).FullName,
                FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            var snapshot = JsonSerializer.Deserialize<RelaySnapshot>(file, Json.Options);
            if (snapshot is null)
            {
                return null;
            }

            var age = DateTimeOffset.UtcNow - snapshot.SampledAt;
            return age >= TimeSpan.Zero && age < RelaySnapshotMaxAge ? snapshot : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }

    public static async Task<int> RelayRun(string[] args)
    {
        var result = await RelayApply();
        return result == 0 ? await RelayApi(args) : result;
    }

    public static async Task<int> Api(string[] args)
    {
        var host = Option(args, "--host") ?? Env.Get("GLUETUN_COMPAT_HOST", "127.0.0.1");
        var portText = Option(args, "--port") ?? Env.Get("GLUETUN_COMPAT_PORT", "8010");
        var port = int.TryParse(portText, out var parsed) ? parsed : 8010;
        using var listener = new HttpListener();
        listener.Prefixes.Add($"http://{host}:{port}/");
        listener.Start();

        while (true)
        {
            var context = await listener.GetContextAsync();
            _ = Task.Run(() => HandleApiRequest(context));
        }
    }

    // Keep this local diagnostic separate from Verify, which can trigger watchdog recovery.
    public static async Task<int> RouteStatus()
    {
        if (!OperatingSystem.IsLinux())
        {
            Console.Error.WriteLine("route-status requires Linux iproute2");
            return 2;
        }

        var uid = AppConfig.ServiceUid.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var iface = AppConfig.VpnIface;
        var verifier = new Verifier(false);

        async Task<string?> Device(string address)
        {
            var result = await ProcessUtil.Run("ip", "-j", "route", "get", address, "uid", uid);
            if (result.ExitCode != 0)
            {
                return null;
            }

            using var json = JsonDocument.Parse(result.Stdout);
            var routes = json.RootElement;
            return routes.GetArrayLength() == 1 && routes[0].TryGetProperty("dev", out var dev)
                ? dev.GetString() : null;
        }

        verifier.Say($"Local routing snapshot for UID {uid}, expected interface {iface}");
        var table = await ProcessUtil.Run("ip", "-j", "route", "show", "table", AppConfig.VpnTable);
        using var entries = JsonDocument.Parse(table.ExitCode == 0 ? table.Stdout : "[]");
        var defaults = entries.RootElement.EnumerateArray()
            .Where(row => row.TryGetProperty("dst", out var dst) && dst.GetString() == "default").ToArray();
        verifier.Check(defaults.Any(row => row.TryGetProperty("type", out var type) && type.GetString() == "blackhole"),
            "IPv4 fallback blackhole present", "IPv4 fallback blackhole missing");
        verifier.Check(defaults.Any(row => row.TryGetProperty("dev", out var dev) && dev.GetString() == iface),
            "IPv4 tunnel default present", "IPv4 tunnel default missing");

        // Reserved documentation prefixes. Route lookups do not send packets.
        var ipv4 = await Device("198.51.100.42");
        verifier.Check(ipv4 == iface, $"IPv4 via {iface}", $"IPv4 via {ipv4 ?? "unknown or blocked"}");
        var ipv6 = await Device("2001:db8:42::1");
        if (ipv6 is null)
        {
            verifier.Warn("IPv6 route unavailable or lookup failed, coverage unverified");
        }
        else
        {
            verifier.Check(ipv6 == iface, $"IPv6 via {iface}", $"IPv6 outside tunnel via {ipv6}");
        }

        var resolvers = ResolvConfNameservers().Distinct().ToArray();
        if (resolvers.Length == 0)
        {
            verifier.Warn("No resolvers found, DNS path unknown");
        }
        foreach (var resolver in resolvers)
        {
            var device = IPAddress.TryParse(resolver, out _) ? await Device(resolver) : null;
            if (device == iface)
            {
                verifier.Pass($"Resolver first hop via {iface}");
            }
            else
            {
                verifier.Warn($"Resolver first hop via {device ?? "unknown or blocked"}, upstream DNS unverified");
            }
        }

        verifier.Say(verifier.Failures == 0 ? "IPv4 route checks passed" : "DEGRADED: check routing policy");
        return verifier.Failures == 0 ? 0 : 1;
    }

    public static async Task<int> Verify(bool quiet)
    {
        var verifier = new Verifier(quiet);

        var requiredCommands = new List<string> { "systemctl", "curl", "jq", "ip", "sudo" };
        if (AppConfig.TunnelType == "wireguard")
        {
            requiredCommands.Add("wg");
        }

        foreach (var command in requiredCommands)
        {
            verifier.Check(await ProcessUtil.CommandExists(command), $"command present: {command}", $"missing command: {command}");
        }

        foreach (var unit in new[]
        {
            AppConfig.ApplicationService,
            AppConfig.TunnelService,
            AppConfig.SplitService,
            AppConfig.ApiService,
            AppConfig.IngressRenewTimer
        }.Where(unit => !string.IsNullOrWhiteSpace(unit)))
        {
            var active = (await ProcessUtil.Run("systemctl", "is-active", "--quiet", unit)).ExitCode == 0;
            verifier.Check(active, $"unit active: {unit}", $"unit not active: {unit}");
        }

        if (AppConfig.PortForwardBackend == "natpmp")
        {
            var renewalLoaded = await IsSystemdUnitLoaded(AppConfig.IngressRenewService);
            verifier.Check(renewalLoaded, $"unit loaded: {AppConfig.IngressRenewService}", $"unit not loaded: {AppConfig.IngressRenewService}");
            if (renewalLoaded)
            {
                var renewalFailed = (await ProcessUtil.Run("systemctl", "is-failed", "--quiet", AppConfig.IngressRenewService)).ExitCode == 0;
                verifier.Check(!renewalFailed, $"unit healthy: {AppConfig.IngressRenewService}", $"unit failed: {AppConfig.IngressRenewService}");
            }
        }

        var apiKey = Slskd.ApiKey();
        verifier.Check(!string.IsNullOrWhiteSpace(apiKey), "slskdN API key found", $"could not find slskdN API key in {AppConfig.SlskdConfig}; set SLSKD_API_KEY");

        SlskdApplication? application = null;
        SlskdOptions? options = null;
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            try
            {
                application = await Slskd.GetJson<SlskdApplication>("/api/v0/application", apiKey);
                verifier.Pass("slskdN application API reachable");
            }
            catch
            {
                verifier.Fail("slskdN application API unreachable");
            }

            try
            {
                options = await Slskd.GetJson<SlskdOptions>("/api/v0/options", apiKey);
                verifier.Pass("slskdN options API reachable");
            }
            catch
            {
                verifier.Fail("slskdN options API unreachable");
            }
        }

        var serverState = application?.Server?.State ?? "";
        var vpn = application?.Vpn;
        var vpnForwarded = vpn?.ForwardedPort;
        var listenPort = options?.Soulseek?.ListenPort;

        verifier.Check(serverState == "Connected, LoggedIn", "slskdN server connected/logged in", $"slskdN server state: {Blank(serverState)}");
        verifier.Check(vpn?.IsReady == true, "slskdN VPN ready", "slskdN VPN not ready");
        verifier.Check(vpn?.IsConnected == true, "slskdN VPN connected", "slskdN VPN not connected");
        verifier.Check(vpnForwarded.HasValue, $"slskdN forwarded port: {vpnForwarded}", "slskdN forwarded port missing");
        verifier.Check(listenPort.HasValue, $"slskdN listen port: {listenPort}", "slskdN listen port missing");

        var summary = EnvFile.Read(AppConfig.StateFile("summary.env"));
        var claimed = summary.GetValueOrDefault("claimed", "");
        verifier.Check(int.TryParse(claimed, out var claimedCount) && claimedCount > 0, $"ingress claimed mappings: {claimed}", $"ingress claimed mappings invalid: {Blank(claimed)}");

        var pf0 = EnvFile.Read(AppConfig.StateFile("pf0.env"));
        var pfPublic = pf0.GetValueOrDefault("public_port", "");
        var pfTarget = pf0.GetValueOrDefault("target_port", "");
        var pfIp = pf0.GetValueOrDefault("public_ip", "");
        verifier.Check(int.TryParse(pfPublic, out var pfPublicPort), $"pf0 public port: {pfPublic}", "pf0 public port missing");
        verifier.Check(int.TryParse(pfTarget, out var pfTargetPort), $"pf0 target port: {pfTarget}", "pf0 target port missing");
        verifier.Check(!string.IsNullOrWhiteSpace(pfIp), $"pf0 public IP: {pfIp}", "pf0 public IP missing");
        if (vpnForwarded.HasValue && int.TryParse(pfPublic, out pfPublicPort))
        {
            verifier.Check(pfPublicPort == vpnForwarded.Value, "pf0 public_port matches slskdN forwardedPort", $"pf0 public_port {pfPublic} does not match slskdN forwardedPort {vpnForwarded}");
        }
        if (listenPort.HasValue && int.TryParse(pfTarget, out pfTargetPort))
        {
            verifier.Check(pfTargetPort == listenPort.Value, "pf0 target_port matches slskdN listenPort", $"pf0 target_port {pfTarget} does not match slskdN listenPort {listenPort}");
        }

        var routes = await ProcessUtil.Run("ip", "route", "show", "table", AppConfig.VpnTable);
        verifier.Check(routes.Stdout.Contains($"default dev {AppConfig.VpnIface}", StringComparison.Ordinal), $"VPN table default route uses {AppConfig.VpnIface}", $"VPN table {AppConfig.VpnTable} missing default route via {AppConfig.VpnIface}");
        verifier.Check(routes.Stdout.Contains("blackhole default", StringComparison.Ordinal), "VPN table has blackhole fallback", $"VPN table {AppConfig.VpnTable} missing blackhole fallback");

        if (AppConfig.TunnelType == "wireguard")
        {
            var handshakes = await ProcessUtil.Run("wg", "show", AppConfig.VpnIface, "latest-handshakes");
            var hasHandshake = handshakes.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                .Any(parts => parts.Length >= 2 && long.TryParse(parts[1], out var ts) && ts > 0);
            verifier.Check(hasHandshake, $"WireGuard handshake present on {AppConfig.VpnIface}", $"no WireGuard handshake on {AppConfig.VpnIface}");
            await IngressWireGuardHandshakesHealthy(verifier);
        }
        else
        {
            verifier.Pass($"external tunnel mode: {AppConfig.TunnelType}");
        }

        var slskdIp = (await ProcessUtil.Run("sudo", "-u", AppConfig.ServiceUser, "curl", "-4", "-m", AppConfig.VerifyTimeoutSeconds.ToString(), "-s", "https://ifconfig.me/ip")).Stdout.Trim();
        string hostIp;
        try
        {
            hostIp = await Http.Text("https://ifconfig.me/ip", AppConfig.VerifyTimeoutSeconds);
        }
        catch
        {
            hostIp = "";
        }

        verifier.Check(!string.IsNullOrWhiteSpace(slskdIp), $"slskdN egress IP: {slskdIp}", "could not determine slskdN egress IP");
        if (!string.IsNullOrWhiteSpace(hostIp))
        {
            verifier.Pass($"host egress IP: {hostIp}");
        }
        else
        {
            verifier.Warn("could not determine host egress IP");
        }
        if (!string.IsNullOrWhiteSpace(slskdIp) && !string.IsNullOrWhiteSpace(hostIp))
        {
            verifier.Check(slskdIp != hostIp, "slskdN egress differs from host egress", "slskdN egress matches host egress");
        }

        if (verifier.Failures == 0)
        {
            verifier.Say("OK: slskdN VPN integration verified");
            return 0;
        }

        verifier.Say($"FAILED: {verifier.Failures} check(s) failed");
        return 1;
    }

    public static async Task<int> Split()
    {
        if (OperatingSystem.IsLinux())
        {
            return await SplitLinux();
        }

        return await PlatformSplit();
    }

    public static async Task<int> PlatformSplit()
    {
        if (OperatingSystem.IsLinux())
        {
            return await SplitLinux();
        }

        if (OperatingSystem.IsWindows())
        {
            return await SplitWindows();
        }

        if (OperatingSystem.IsMacOS())
        {
            return await SplitMacOS();
        }

        Console.Error.WriteLine($"Unsupported platform: {RuntimeInformation.OSDescription}");
        return 2;
    }

    private static async Task<int> SplitLinux()
    {
        for (var i = 0; i < 20; i++)
        {
            if ((await ProcessUtil.Run("ip", "link", "show", AppConfig.VpnIface)).ExitCode == 0)
            {
                break;
            }
            await Task.Delay(TimeSpan.FromSeconds(1));
        }

        var ifaceCheck = await ProcessUtil.Run("ip", "link", "show", AppConfig.VpnIface);
        if (ifaceCheck.ExitCode != 0)
        {
            Console.Error.WriteLine($"VPN interface not found: {AppConfig.VpnIface}");
            return 1;
        }

        while (true)
        {
            var rules = await ProcessUtil.Run("ip", "rule", "show");
            if (!rules.Stdout.Contains($"uidrange {AppConfig.ServiceUid}-{AppConfig.ServiceUid}", StringComparison.Ordinal) ||
                !rules.Stdout.Contains($"lookup {AppConfig.VpnTable}", StringComparison.Ordinal))
            {
                break;
            }

            var deleted = await ProcessUtil.Run("ip", "rule", "del", "uidrange", $"{AppConfig.ServiceUid}-{AppConfig.ServiceUid}", "lookup", AppConfig.VpnTable);
            if (deleted.ExitCode != 0)
            {
                break;
            }
        }

        if (!string.IsNullOrWhiteSpace(AppConfig.ProviderGateway))
        {
            await DeleteRuleUntilGone("to", $"{AppConfig.ProviderGateway}/32", "lookup", AppConfig.VpnTable);
        }
        await DeleteRuleUntilGone("pref", "10005");
        await DeleteRuleUntilGone("pref", "10006");
        await DeleteRuleUntilGone("pref", "10010");
        await DeleteRuleUntilGone("pref", "10011");
        foreach (var cidr in AppConfig.LocalCidrs)
        {
            await DeleteRuleUntilGone("uidrange", $"{AppConfig.ServiceUid}-{AppConfig.ServiceUid}", "to", cidr, "lookup", "main");
        }
        foreach (var nameserver in ResolvConfNameservers())
        {
            await DeleteRuleUntilGone("uidrange", $"{AppConfig.ServiceUid}-{AppConfig.ServiceUid}", "to", $"{nameserver}/32", "lookup", "main");
        }

        await MustRun("ip", "route", "replace", "default", "dev", AppConfig.VpnIface, "table", AppConfig.VpnTable);
        await MustRun("ip", "route", "replace", "blackhole", "default", "table", AppConfig.VpnTable, "metric", "32767");
        var vpnAddress = await InterfaceIpv4Address(AppConfig.VpnIface);
        if (!string.IsNullOrWhiteSpace(vpnAddress))
        {
            await ProcessUtil.Run("ip", "rule", "add", "pref", "10005", "from", $"{vpnAddress}/32", "lookup", AppConfig.VpnTable);
        }

        await ProcessUtil.Run("ip", "rule", "add", "pref", "10006", "iif", AppConfig.VpnIface, "lookup", AppConfig.VpnTable);
        await ProcessUtil.Run("ip", "rule", "add", "pref", "10010", "to", $"{AppConfig.IngressHostPrefix}.0.0/16", "lookup", "main");
        await ProcessUtil.Run("ip", "rule", "add", "pref", "10011", "from", $"{AppConfig.IngressHostPrefix}.0.0/16", "lookup", "main");
        await MustRun("ip", "rule", "add", "pref", "32760", "uidrange", $"{AppConfig.ServiceUid}-{AppConfig.ServiceUid}", "lookup", AppConfig.VpnTable);
        if (!string.IsNullOrWhiteSpace(AppConfig.ProviderGateway))
        {
            await ProcessUtil.Run("ip", "rule", "add", "pref", "32754", "to", $"{AppConfig.ProviderGateway}/32", "lookup", AppConfig.VpnTable);
        }

        foreach (var cidr in AppConfig.LocalCidrs)
        {
            await ProcessUtil.Run("ip", "rule", "add", "pref", "32755", "uidrange", $"{AppConfig.ServiceUid}-{AppConfig.ServiceUid}", "to", cidr, "lookup", "main");
        }

        foreach (var nameserver in ResolvConfNameservers())
        {
            await ProcessUtil.Run("ip", "rule", "add", "pref", "32759", "uidrange", $"{AppConfig.ServiceUid}-{AppConfig.ServiceUid}", "to", $"{nameserver}/32", "lookup", "main");
        }

        Console.WriteLine($"Configured UID {AppConfig.ServiceUid} ({AppConfig.ServiceUser}) routing through {AppConfig.VpnIface} table {AppConfig.VpnTable}");
        return 0;
    }

    private static async Task<string> InterfaceIpv4Address(string iface)
    {
        var addresses = await ProcessUtil.Run("ip", "-4", "-o", "addr", "show", "dev", iface, "scope", "global");
        if (addresses.ExitCode != 0)
        {
            return "";
        }

        foreach (var line in addresses.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var inetIndex = Array.IndexOf(parts, "inet");
            if (inetIndex >= 0 && inetIndex + 1 < parts.Length)
            {
                return parts[inetIndex + 1].Split('/')[0];
            }
        }

        return "";
    }

    private static async Task<int> SplitWindows()
    {
        var appPath = AppConfig.ApplicationPath;
        if (string.IsNullOrWhiteSpace(appPath))
        {
            Console.Error.WriteLine("SLSKDN_APP_PATH is required for Windows per-program VPN enforcement");
            return 2;
        }

        var script = $$$"""
        $ErrorActionPreference = 'Stop'
        $group = 'slskdN VPN'
        $app = '{{{EscapePowerShell(appPath)}}}'
        $vpn = '{{{EscapePowerShell(AppConfig.VpnIface)}}}'
        if (-not (Test-Path -LiteralPath $app)) { throw "Application path not found: $app" }
        $vpnAdapter = Get-NetAdapter -Name $vpn -ErrorAction SilentlyContinue
        if ($null -eq $vpnAdapter -or $vpnAdapter.Status -ne 'Up') { throw "VPN adapter is missing or not up: $vpn" }
        Get-NetFirewallRule -Group $group -ErrorAction SilentlyContinue | Remove-NetFirewallRule
        $interfaces = Get-NetAdapter | Where-Object { $_.Status -eq 'Up' -and $_.Name -ne $vpn }
        foreach ($iface in $interfaces) {
            New-NetFirewallRule -DisplayName "slskdN VPN fail-closed $($iface.Name)" -Group $group -Direction Outbound -Program $app -Action Block -InterfaceAlias $iface.Name -Profile Any | Out-Null
        }
        New-NetFirewallRule -DisplayName 'slskdN VPN allow loopback' -Group $group -Direction Outbound -Program $app -Action Allow -RemoteAddress LocalSubnet -Profile Any | Out-Null
        Write-Output "Configured Windows firewall fail-closed rules for $app; allowed VPN interface: $vpn"
        """;
        var shell = await ProcessUtil.CommandExists("pwsh") ? "pwsh" : "powershell";
        var result = await ProcessUtil.Run(shell, "-NoProfile", "-ExecutionPolicy", "Bypass", "-Command", script);
        Console.Write(result.Stdout);
        if (result.ExitCode != 0)
        {
            Console.Error.Write(result.Stderr);
        }

        return result.ExitCode;
    }

    private static async Task<int> SplitMacOS()
    {
        var anchor = AppConfig.PfAnchorName;
        ValidatePfIdentifier(anchor, "SLSKDN_VPN_PF_ANCHOR");
        ValidatePfIdentifier(AppConfig.VpnIface, "SLSKDN_VPN_IFACE");
        ValidatePfIdentifier(AppConfig.ServiceUser, "SLSKDN_SERVICE_USER");
        if ((await ProcessUtil.Run("ifconfig", AppConfig.VpnIface)).ExitCode != 0)
        {
            Console.Error.WriteLine($"VPN interface not found: {AppConfig.VpnIface}");
            return 2;
        }
        if ((await ProcessUtil.Run("id", "-u", AppConfig.ServiceUser)).ExitCode != 0)
        {
            Console.Error.WriteLine($"Service user not found: {AppConfig.ServiceUser}");
            return 2;
        }

        var rules = $$$"""
        pass out quick on lo0 all
        block drop out quick on ! {{{AppConfig.VpnIface}}} proto { tcp udp } user {{{AppConfig.ServiceUser}}}
        """;

        var anchorFile = AppConfig.PfAnchorFile;
        Directory.CreateDirectory(anchorFile.DirectoryName!);
        await File.WriteAllTextAsync(anchorFile.FullName, rules);
        await EnsureMacOSPfAnchorReference(anchor, anchorFile.FullName);
        await MustRun("pfctl", "-a", anchor, "-f", anchorFile.FullName);

        var enabled = await ProcessUtil.Run("pfctl", "-s", "info");
        if (!enabled.Stdout.Contains("Status: Enabled", StringComparison.OrdinalIgnoreCase))
        {
            await MustRun("pfctl", "-e");
        }

        Console.WriteLine($"Configured macOS pf anchor {anchor} from {anchorFile.FullName}: user {AppConfig.ServiceUser} can egress only on {AppConfig.VpnIface}");
        return 0;
    }

    private static async Task EnsureMacOSPfAnchorReference(string anchor, string anchorFile)
    {
        const string pfConf = "/etc/pf.conf";
        if (!File.Exists(pfConf))
        {
            throw new InvalidOperationException($"{pfConf} does not exist; cannot install macOS pf anchor");
        }

        var anchorLine = $"anchor \"{anchor}\"";
        var loadLine = $"load anchor \"{anchor}\" from \"{anchorFile}\"";
        var content = await File.ReadAllTextAsync(pfConf);
        if (!content.Contains(anchorLine, StringComparison.Ordinal) ||
            !content.Contains(loadLine, StringComparison.Ordinal))
        {
            var backup = $"{pfConf}.slskdN-vpn.{DateTimeOffset.UtcNow:yyyyMMddHHmmss}.bak";
            File.Copy(pfConf, backup, overwrite: false);
            await File.AppendAllTextAsync(pfConf, $"""

            # slskdN VPN fail-closed anchor
            {anchorLine}
            {loadLine}
            """);
            Console.WriteLine($"Added slskdN pf anchor reference to {pfConf}; backup: {backup}");
        }

        await MustRun("pfctl", "-f", pfConf);
    }

    private static void ValidatePfIdentifier(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Contains('\n', StringComparison.Ordinal) || value.Contains('"', StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"{name} contains invalid pf syntax");
        }
    }

    public static async Task<int> Ingress()
    {
        Directory.CreateDirectory(AppConfig.StateDir.FullName);
        if (AppConfig.TunnelType == "wireguard")
        {
            await RequireCommand("wg-quick");
        }

        if (AppConfig.PortForwardBackend == "natpmp")
        {
            await RequireCommand("natpmpc");
        }

        if (AppConfig.TunnelType == "wireguard")
        {
            await ProcessUtil.Run("sysctl", "-qw", "net.ipv4.ip_forward=1");
            await EnsureIptablesRule("iptables", "-C", "FORWARD", "-s", $"{AppConfig.IngressHostPrefix}.0.0/16", "-j", "ACCEPT",
                "iptables", "-A", "FORWARD", "-s", $"{AppConfig.IngressHostPrefix}.0.0/16", "-j", "ACCEPT");
            await EnsureIptablesRule("iptables", "-C", "FORWARD", "-d", $"{AppConfig.IngressHostPrefix}.0.0/16", "-j", "ACCEPT",
                "iptables", "-A", "FORWARD", "-d", $"{AppConfig.IngressHostPrefix}.0.0/16", "-j", "ACCEPT");
            await EnsureIptablesRule("iptables", "-t", "nat", "-C", "POSTROUTING", "-s", $"{AppConfig.IngressHostPrefix}.0.0/16", "!", "-o", HostVeth(0), "-j", "MASQUERADE",
                "iptables", "-t", "nat", "-A", "POSTROUTING", "-s", $"{AppConfig.IngressHostPrefix}.0.0/16", "!", "-o", HostVeth(0), "-j", "MASQUERADE");
        }

        var ports = await DiscoverIngressPorts();
        var configs = AppConfig.TunnelType == "wireguard" && AppConfig.IngressConfigDir.Exists
            ? AppConfig.IngressConfigDir.GetFiles("*.conf").OrderBy(file => file.Name, StringComparer.Ordinal).ToArray()
            : [];

        if (ports.Count == 0)
        {
            await CleanupNftablesInputRules();
            Console.Error.WriteLine("No slskdN listener ports found");
            return 2;
        }
        if (AppConfig.TunnelType == "wireguard" && configs.Length == 0)
        {
            Console.Error.WriteLine($"No ingress VPN configs found in {AppConfig.IngressConfigDir.FullName}");
            return 3;
        }

        var ok = 0;
        var limit = AppConfig.TunnelType == "wireguard" ? Math.Min(ports.Count, configs.Length) : ports.Count;
        for (var i = 0; i < limit; i++)
        {
            var port = ports[i];
            if (AppConfig.TunnelType == "wireguard")
            {
                Console.Error.WriteLine($"pf{i}: setting up {configs[i].Name} for {port.Protocol}/{port.PrivatePort} -> {port.TargetPort}");
                await SetupIngressSlot(i, configs[i], port);
            }
            else
            {
                Console.Error.WriteLine($"pf{i}: using {AppConfig.TunnelType} tunnel interface {AppConfig.VpnIface} for {port.Protocol}/{port.PrivatePort} -> {port.TargetPort}");
            }

            if (await ClaimIngressSlot(i, port))
            {
                ok++;
            }
        }

        await ConfigureNftablesInputRules(ports.Take(limit));

        for (var i = limit; i < AppConfig.MaxIngressSlots; i++)
        {
            await CleanupIngressSlot(i);
            var stale = AppConfig.StateFile($"pf{i}.env");
            if (stale.Exists)
            {
                stale.Delete();
            }
        }

        await File.WriteAllTextAsync(AppConfig.StateFile("summary.env").FullName, $"claimed={ok}\nmode={AppConfig.IngressMode}\n");
        foreach (var state in AppConfig.StateDir.GetFiles("pf*.env").OrderBy(file => file.Name, StringComparer.Ordinal))
        {
            Console.Write(await File.ReadAllTextAsync(state.FullName));
        }

        return ok > 0 ? 0 : 4;
    }

    public static async Task<int> RenewIngress()
    {
        if (AppConfig.PortForwardBackend != "natpmp")
        {
            return 0;
        }

        await RequireCommand("natpmpc");

        var forwards = ReadPortForwards();
        if (forwards.Count == 0)
        {
            Console.Error.WriteLine("No existing ingress mappings found to renew");
            return 0;
        }

        var renewed = 0;
        foreach (var forward in forwards)
        {
            var port = new IngressPort(forward.LocalPort, forward.TargetPort, forward.Proto);
            var state = await NatPmp(forward.Slot, forward.Namespace, forward.PublicPort.ToString(), port);
            if (string.IsNullOrWhiteSpace(state.PublicPort))
            {
                state = await NatPmp(forward.Slot, forward.Namespace, "0", port);
            }

            if (string.IsNullOrWhiteSpace(state.PublicPort))
            {
                Console.Error.WriteLine($"pf{forward.Slot}: failed to renew {forward.Proto} mapping on {forward.Namespace}");
                continue;
            }

            await WriteIngressState(forward.Slot, port, state.PublicPort, state.PublicIp);
            Console.Error.WriteLine($"pf{forward.Slot}: renewed {forward.Proto} public {state.PublicPort} -> private {port.PrivatePort} -> target {port.TargetPort}");
            renewed++;
        }

        return renewed == forwards.Count ? 0 : 1;
    }

    private static async Task ConfigureNftablesInputRules(IEnumerable<IngressPort> ports)
    {
        if (!OperatingSystem.IsLinux() || AppConfig.TunnelType != "wireguard" || !await ProcessUtil.CommandExists("nft"))
        {
            return;
        }

        var input = await ProcessUtil.Run("nft", "-a", "list", "chain", "inet", NftIngressTable, NftInputChain);
        if (input.ExitCode != 0)
        {
            return;
        }

        var chain = await ProcessUtil.Run("nft", "list", "chain", "inet", NftIngressTable, NftIngressChain);
        if (chain.ExitCode != 0)
        {
            await MustRun("nft", "add", "chain", "inet", NftIngressTable, NftIngressChain);
        }
        await MustRun("nft", "flush", "chain", "inet", NftIngressTable, NftIngressChain);
        foreach (var port in ports.DistinctBy(port => (port.Protocol, port.TargetPort)))
        {
            await MustRun(
                "nft",
                "add",
                "rule",
                "inet",
                NftIngressTable,
                NftIngressChain,
                "ip",
                "daddr",
                $"{AppConfig.IngressHostPrefix}.0.0/16",
                port.Protocol,
                "dport",
                port.TargetPort.ToString(),
                "accept");
        }

        if (!input.Stdout.Contains($"jump {NftIngressChain}", StringComparison.Ordinal))
        {
            await MustRun("nft", "insert", "rule", "inet", NftIngressTable, NftInputChain, "jump", NftIngressChain);
        }
    }

    private static async Task CleanupNftablesInputRules()
    {
        if (!OperatingSystem.IsLinux() || !await ProcessUtil.CommandExists("nft"))
        {
            return;
        }

        var input = await ProcessUtil.Run("nft", "-a", "list", "chain", "inet", NftIngressTable, NftInputChain);
        if (input.ExitCode == 0)
        {
            foreach (var line in input.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                if (!line.Contains($"jump {NftIngressChain}", StringComparison.Ordinal))
                {
                    continue;
                }

                var match = Regex.Match(line, @"# handle (\d+)");
                if (match.Success)
                {
                    await MustRun("nft", "delete", "rule", "inet", NftIngressTable, NftInputChain, "handle", match.Groups[1].Value);
                }
            }

            var chain = await ProcessUtil.Run("nft", "list", "chain", "inet", NftIngressTable, NftIngressChain);
            if (chain.ExitCode == 0)
            {
                await MustRun("nft", "delete", "chain", "inet", NftIngressTable, NftIngressChain);
            }
        }
    }

    public static async Task<int> CleanupIngress()
    {
        for (var i = 0; i < AppConfig.MaxIngressSlots; i++)
        {
            await CleanupIngressSlot(i);
        }

        await CleanupNftablesInputRules();

        return 0;
    }

    public static async Task<int> Watchdog()
    {
        Directory.CreateDirectory(AppConfig.StateDir.FullName);
        var failFile = AppConfig.StateFile("watchdog.failures");
        if (await IngressRenewalFailed() || !await IngressWireGuardHandshakesHealthy())
        {
            await ProcessUtil.Run("logger", "-t", AppConfig.WatchdogLogTag, $"ingress renewal or WireGuard namespace health failed; restarting {AppConfig.IngressService}");
            await ProcessUtil.Run("systemctl", "restart", AppConfig.IngressService);
            await File.WriteAllTextAsync(failFile.FullName, "0\n");
            return 0;
        }

        var result = await Verify(quiet: true);
        if (result == 0)
        {
            if (failFile.Exists)
            {
                failFile.Delete();
            }
            await ProcessUtil.Run("logger", "-t", AppConfig.WatchdogLogTag, "slskdN VPN verification OK");
            return 0;
        }

        var failures = 0;
        if (failFile.Exists)
        {
            _ = int.TryParse(await File.ReadAllTextAsync(failFile.FullName), out failures);
        }
        failures++;
        await File.WriteAllTextAsync(failFile.FullName, $"{failures}\n");
        await ProcessUtil.Run("logger", "-t", AppConfig.WatchdogLogTag, $"slskdN VPN verification failed ({failures}/{AppConfig.WatchdogThreshold})");

        if (failures >= AppConfig.WatchdogThreshold)
        {
            await ProcessUtil.Run("logger", "-t", AppConfig.WatchdogLogTag, $"restarting {AppConfig.IngressService} after repeated failures");
            await ProcessUtil.Run("systemctl", "restart", AppConfig.IngressService);
            await File.WriteAllTextAsync(failFile.FullName, "0\n");
        }

        return 0;
    }

    private static async Task<bool> IngressRenewalFailed()
    {
        return AppConfig.PortForwardBackend == "natpmp" &&
            (!await IsSystemdUnitLoaded(AppConfig.IngressRenewService) ||
             (await ProcessUtil.Run("systemctl", "is-failed", "--quiet", AppConfig.IngressRenewService)).ExitCode == 0);
    }

    private static async Task<bool> IsSystemdUnitLoaded(string unit)
    {
        if (string.IsNullOrWhiteSpace(unit))
        {
            return false;
        }

        var result = await ProcessUtil.Run("systemctl", "show", unit, "-p", "LoadState", "--value");
        return result.ExitCode == 0 && result.Stdout.Trim().Equals("loaded", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<bool> IngressWireGuardHandshakesHealthy(Verifier? verifier = null)
    {
        if (AppConfig.TunnelType != "wireguard")
        {
            return true;
        }

        var forwards = ReadPortForwards()
            .Where(forward => !string.IsNullOrWhiteSpace(forward.Namespace))
            .ToArray();
        var healthy = true;
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        foreach (var forward in forwards)
        {
            var result = await ProcessUtil.Run(
                "ip",
                "netns",
                "exec",
                forward.Namespace,
                "wg",
                "show",
                $"pf{forward.Slot}",
                "latest-handshakes");
            var latestHandshake = result.Stdout
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                .Where(parts => parts.Length >= 2 && long.TryParse(parts[1], out _))
                .Select(parts => long.Parse(parts[1]))
                .DefaultIfEmpty(0)
                .Max();
            var age = latestHandshake > 0 ? now - latestHandshake : long.MaxValue;
            var slotHealthy = result.ExitCode == 0 &&
                latestHandshake > 0 &&
                age >= 0 &&
                age <= AppConfig.IngressHandshakeMaxAgeSeconds;
            healthy &= slotHealthy;

            if (verifier is not null)
            {
                var ageText = latestHandshake > 0 ? $"{age}s old" : "missing";
                verifier.Check(
                    slotHealthy,
                    $"ingress pf{forward.Slot} WireGuard handshake present ({ageText})",
                    $"ingress pf{forward.Slot} WireGuard handshake missing or stale ({ageText})");
            }
        }

        return healthy;
    }

    private static async Task HandleApiRequest(HttpListenerContext context)
    {
        var state = EnvFile.Read(AppConfig.StateFile("pf0.env"));
        var path = context.Request.Url?.AbsolutePath ?? "";
        var forwards = ReadPortForwards();
        if (path == "/v1/publicip/ip")
        {
            var publicIp = state.GetValueOrDefault("public_ip", "");
            if (string.IsNullOrWhiteSpace(publicIp))
            {
                await JsonResponse(context, 503, new { public_ip = "" });
                return;
            }

            await JsonResponse(context, 200, new
            {
                public_ip = publicIp,
                city = "",
                country = AppConfig.Country,
                region = "",
                location = "",
                organization = "VPN",
                postal_code = "",
                timezone = ""
            });
            return;
        }

        if (path is "/v1/portforward" or "/v1/openvpn/portforwarded")
        {
            var portText = state.GetValueOrDefault("public_port", "0");
            _ = int.TryParse(portText, out var port);
            await JsonResponse(context, 200, new { port });
            return;
        }

        if (path is "/v1/slskdn/portforwards" or "/v1/slskdN/portforwards")
        {
            var summary = EnvFile.Read(AppConfig.StateFile("summary.env"));
            _ = int.TryParse(summary.GetValueOrDefault("claimed", "0"), out var claimed);
            await JsonResponse(context, 200, new
            {
                mode = summary.GetValueOrDefault("mode", AppConfig.IngressMode),
                claimed,
                forwards
            });
            return;
        }

        if (path is "/v1/openvpn/status" or "/v1/wireguard/status" or "/v1/vpn/status")
        {
            await JsonResponse(context, 200, new { status = state.ContainsKey("public_ip") ? "running" : "stopped" });
            return;
        }

        await JsonResponse(context, 404, new { error = "not found" });
    }

    private static async Task HandleRelayApiRequest(HttpListenerContext context, bool useSnapshot)
    {
        var snapshot = useSnapshot ? ReadRelaySnapshot() : null;
        if (useSnapshot && snapshot is null)
        {
            await JsonResponse(context, 503, new { error = "relay status unavailable" });
            return;
        }

        if (!RelayRequestAuthenticated(context.Request, snapshot))
        {
            context.Response.Headers["WWW-Authenticate"] = "Bearer";
            await JsonResponse(context, 401, new { error = "unauthorized" });
            return;
        }

        var path = context.Request.Url?.AbsolutePath ?? "";
        var publicIp = snapshot?.PublicIp ?? "";
        var publicPort = snapshot?.PublicPort ?? 0;
        if (!useSnapshot)
        {
            var state = EnvFile.Read(AppConfig.StateFile("relay.env"));
            publicIp = state.GetValueOrDefault("public_ip", "");
            _ = int.TryParse(state.GetValueOrDefault("public_port", "0"), out publicPort);
        }

        if (path == "/v1/publicip/ip")
        {
            var connected = (snapshot?.Transport ?? await GetRelayTransportStatus()).Connected;
            await JsonResponse(context, 200, new
            {
                public_ip = connected ? publicIp : "",
                city = "",
                country = AppConfig.Country,
                region = "",
                location = "",
                organization = "slskdN self-hosted relay",
                postal_code = "",
                timezone = ""
            });
            return;
        }

        if (path is "/v1/portforward" or "/v1/openvpn/portforwarded")
        {
            await JsonResponse(context, 200, new { port = publicPort });
            return;
        }

        if (path is "/v1/slskdn/portforwards" or "/v1/slskdN/portforwards")
        {
            await JsonResponse(context, 200, new
            {
                mode = "self-hosted-relay",
                claimed = publicPort > 0 ? 1 : 0,
                forwards = new[]
                {
                    new PortForwardState(0, AppConfig.RelayPublicPort, AppConfig.RelayTargetPort, "tcp", publicPort, publicIp, AppConfig.RelayInterface)
                }
            });
            return;
        }

        if (path is "/v1/slskdn/relay" or "/v1/slskdN/relay")
        {
            await JsonResponse(context, 200, await RelayStatus(publicIp, publicPort, snapshot));
            return;
        }

        if (path is "/v1/openvpn/status" or "/v1/wireguard/status" or "/v1/vpn/status")
        {
            var connected = (snapshot?.Transport ?? await GetRelayTransportStatus()).Connected;
            var status = connected ? "running" : "stopped";
            await JsonResponse(context, 200, new { status });
            return;
        }

        await JsonResponse(context, 404, new { error = "not found" });
    }

    private static async Task HandleRelayApiRequestSafely(HttpListenerContext context, bool useSnapshot)
    {
        try
        {
            await HandleRelayApiRequest(context, useSnapshot);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"relay API request failed: {ex.GetType().Name}");
            if (context.Response.OutputStream.CanWrite)
            {
                await JsonResponse(context, 500, new { error = "relay status unavailable" });
            }
        }
    }

    private static bool RelayRequestAuthenticated(HttpListenerRequest request, RelaySnapshot? snapshot)
    {
        var supplied = request.Headers["X-API-Key"];
        if (string.IsNullOrWhiteSpace(supplied) && request.Headers["Authorization"]?.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) == true)
        {
            supplied = request.Headers["Authorization"]!["Bearer ".Length..].Trim();
        }

        if (string.IsNullOrWhiteSpace(supplied))
        {
            return false;
        }

        var suppliedBytes = Encoding.UTF8.GetBytes(supplied);
        if (snapshot is not null)
        {
            var digest = SHA256.HashData(suppliedBytes);
            return snapshot.ApiKeyDigests.Any(key => CryptographicOperations.FixedTimeEquals(digest, key));
        }

        return AppConfig.RelayApiKeys.Any(key =>
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            return suppliedBytes.Length == keyBytes.Length && CryptographicOperations.FixedTimeEquals(suppliedBytes, keyBytes);
        });
    }

    private static async Task<object> RelayStatus(string publicIp, int publicPort, RelaySnapshot? snapshot)
    {
        var transport = snapshot?.Transport ?? await GetRelayTransportStatus();
        return new
        {
            mode = "self-hosted-relay",
            transport = AppConfig.RelayTunnelType,
            connected = transport.Connected,
            publicIp,
            publicPort,
            targetPort = AppConfig.RelayTargetPort,
            latencyMs = transport.LatencyMs,
            rxBytes = transport.RxBytes,
            txBytes = transport.TxBytes,
            activeConnections = snapshot?.ActiveConnections ?? await ActiveRelayConnections(),
            connectionLimit = AppConfig.RelayConnectionLimit,
            bandwidthLimitMbit = AppConfig.RelayBandwidthMbit,
            latestHandshakeAt = transport.LatestActivityAt,
            path = transport.Path
        };
    }

    private static long ReadInterfaceCounter(string counter)
    {
        var path = $"/sys/class/net/{AppConfig.RelayInterface}/statistics/{counter}";
        return File.Exists(path) && long.TryParse(File.ReadAllText(path).Trim(), out var value) ? value : 0;
    }

    private static async Task<int> ActiveRelayConnections()
    {
        var result = await ProcessUtil.Run("conntrack", "-L", "-p", "tcp", "--dport", AppConfig.RelayPublicPort.ToString());
        return result.ExitCode == 0 ? result.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length : 0;
    }

    private static async Task<RelayTransportStatus> GetRelayTransportStatus()
    {
        await RelayTransportStatusLock.WaitAsync();
        try
        {
            if (CachedRelayTransportStatus is not null && DateTimeOffset.UtcNow - CachedRelayTransportStatusAt < TimeSpan.FromSeconds(2))
            {
                return CachedRelayTransportStatus;
            }

            CachedRelayTransportStatus = AppConfig.RelayTunnelType == "tailscale"
                ? await TailscaleRelayStatus()
                : await WireGuardRelayStatus();
            CachedRelayTransportStatusAt = DateTimeOffset.UtcNow;
            return CachedRelayTransportStatus;
        }
        finally
        {
            RelayTransportStatusLock.Release();
        }
    }

    private static async Task<RelayTransportStatus> WireGuardRelayStatus()
    {
        var result = await ProcessUtil.Run("wg", "show", AppConfig.RelayInterface, "latest-handshakes");
        var handshake = result.ExitCode == 0
            ? result.Stdout.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(value => long.TryParse(value, out var parsed) ? parsed : 0).DefaultIfEmpty().Max()
            : 0;
        var connected = handshake > 0 && DateTimeOffset.UtcNow.ToUnixTimeSeconds() - handshake <= AppConfig.RelayHandshakeMaxAgeSeconds;
        var ping = await ProcessUtil.Run("ping", "-n", "-c", "1", "-W", "2", AppConfig.RelayHomeIp);
        return new RelayTransportStatus(
            connected,
            ParseLatencyMilliseconds(ping.Stdout),
            ReadInterfaceCounter("rx_bytes"),
            ReadInterfaceCounter("tx_bytes"),
            handshake > 0 ? DateTimeOffset.FromUnixTimeSeconds(handshake) : null,
            connected ? "wireguard" : "");
    }

    private static async Task<RelayTransportStatus> TailscaleRelayStatus()
    {
        var status = await ProcessUtil.Run("tailscale", "status", "--json");
        if (status.ExitCode != 0)
        {
            return new RelayTransportStatus(false, null, 0, 0, null, "");
        }

        var backendRunning = false;
        var peerOnline = false;
        long rxBytes = 0;
        long txBytes = 0;
        DateTimeOffset? lastSeen = null;
        using (var document = JsonDocument.Parse(status.Stdout))
        {
            var root = document.RootElement;
            backendRunning = root.TryGetProperty("BackendState", out var backend) && backend.GetString() == "Running";
            if (root.TryGetProperty("Peer", out var peers) && peers.ValueKind == JsonValueKind.Object)
            {
                foreach (var peerProperty in peers.EnumerateObject())
                {
                    var peer = peerProperty.Value;
                    if (!peer.TryGetProperty("TailscaleIPs", out var addresses) ||
                        addresses.ValueKind != JsonValueKind.Array ||
                        !addresses.EnumerateArray().Any(address => address.GetString() == AppConfig.RelayHomeIp))
                    {
                        continue;
                    }

                    peerOnline = peer.TryGetProperty("Online", out var online) && online.ValueKind == JsonValueKind.True;
                    rxBytes = peer.TryGetProperty("RxBytes", out var rx) && rx.TryGetInt64(out var parsedRx) ? parsedRx : 0;
                    txBytes = peer.TryGetProperty("TxBytes", out var tx) && tx.TryGetInt64(out var parsedTx) ? parsedTx : 0;
                    if (peer.TryGetProperty("LastSeen", out var seen) && seen.ValueKind == JsonValueKind.String && DateTimeOffset.TryParse(seen.GetString(), out var parsedSeen))
                    {
                        lastSeen = parsedSeen;
                    }
                    break;
                }
            }
        }

        var ping = await ProcessUtil.Run("tailscale", "ping", "--c", "1", "--timeout", "2s", AppConfig.RelayHomeIp);
        var connected = backendRunning && peerOnline && ping.ExitCode == 0;
        var path = ping.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim() ?? "";
        return new RelayTransportStatus(
            connected,
            ParseLatencyMilliseconds(ping.Stdout),
            rxBytes,
            txBytes,
            connected ? DateTimeOffset.UtcNow : lastSeen,
            path);
    }

    private static double? ParseLatencyMilliseconds(string output)
    {
        var latency = Regex.Match(output, @"(?:time[=<]|\bin\s+)([0-9.]+)\s*(ms|s)\b", RegexOptions.IgnoreCase);
        if (!latency.Success || !double.TryParse(latency.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
        {
            return null;
        }

        return latency.Groups[2].Value.Equals("s", StringComparison.OrdinalIgnoreCase) ? parsed * 1000 : parsed;
    }

    private static async Task<string> ResolveRelayPublicIp()
    {
        if (IPAddress.TryParse(AppConfig.RelayPublicIp, out var configured))
        {
            return configured.ToString();
        }

        var discovered = await Http.Text(AppConfig.RelayPublicIpUrl, AppConfig.VerifyTimeoutSeconds);
        return IPAddress.TryParse(discovered, out var parsed)
            ? parsed.ToString()
            : throw new InvalidOperationException($"public IP discovery returned an invalid address: {discovered}");
    }

    private static async Task<string> ResolveRelayApiHost()
    {
        if (!string.IsNullOrWhiteSpace(AppConfig.RelayApiHost))
        {
            return AppConfig.RelayApiHost;
        }

        var result = await ProcessUtil.Run("tailscale", "ip", "-4");
        var address = result.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim() ?? "";
        return result.ExitCode == 0 && IPAddress.TryParse(address, out var parsed)
            ? parsed.ToString()
            : throw new InvalidOperationException("could not discover the relay Tailscale IPv4 address; set SLSKDN_RELAY_API_HOST");
    }

    private static void ValidateRelayConfiguration()
    {
        if (AppConfig.RelayTunnelType is not ("wireguard" or "tailscale"))
        {
            throw new InvalidOperationException("SLSKDN_RELAY_TUNNEL_TYPE must be wireguard or tailscale");
        }
        if (!IPAddress.TryParse(AppConfig.RelayHomeIp, out var homeIp) || !IsRelayAddressAllowed(homeIp))
        {
            throw new InvalidOperationException("SLSKDN_RELAY_HOME_IP must be a private tunnel address");
        }
        if (AppConfig.RelayPublicPort is < 1024 or > 65535 || AppConfig.RelayTargetPort is < 1024 or > 65535)
        {
            throw new InvalidOperationException("relay ports must be between 1024 and 65535");
        }
        if (AppConfig.RelayApiKeys.Count == 0 || AppConfig.RelayApiKeys.Any(key => key.Length < 32))
        {
            throw new InvalidOperationException("SLSKDN_RELAY_API_KEY_FILE must contain at least one key of 32 or more characters");
        }
        if (AppConfig.RelayTunnelType == "tailscale" && string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SLSKDN_RELAY_HOME_IP")))
        {
            throw new InvalidOperationException("SLSKDN_RELAY_HOME_IP must be set explicitly to the home node's Tailscale IPv4 address");
        }
        if (AppConfig.RelayTunnelType == "tailscale" && AppConfig.RelayTunnelCidr != $"{homeIp}/32")
        {
            throw new InvalidOperationException("SLSKDN_RELAY_TUNNEL_CIDR must match the exact Tailscale home node /32");
        }
    }

    private static bool IsRelayAddressAllowed(IPAddress address)
    {
        var bytes = address.GetAddressBytes();
        return address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork &&
            (bytes[0] == 10 ||
             (bytes[0] == 100 && bytes[1] is >= 64 and <= 127 && AppConfig.RelayTunnelType == "tailscale") ||
             (bytes[0] == 172 && bytes[1] is >= 16 and <= 31) ||
             (bytes[0] == 192 && bytes[1] == 168));
    }

    private static async Task RecreateChain(params string[] prefix)
    {
        var chain = prefix[^1];
        var commandPrefix = prefix[..^1];
        await ProcessUtil.Run(commandPrefix.Concat(["-N", chain]).ToArray());
        await MustRun(commandPrefix.Concat(["-F", chain]).ToArray());
    }

    private static List<PortForwardState> ReadPortForwards()
    {
        var forwards = new List<PortForwardState>();
        foreach (var file in AppConfig.StateDir.GetFiles("pf*.env").OrderBy(file => file.Name, StringComparer.Ordinal))
        {
            var match = Regex.Match(file.Name, @"^pf(\d+)\.env$");
            if (!match.Success || !int.TryParse(match.Groups[1].Value, out var slot))
            {
                continue;
            }

            var state = EnvFile.Read(file);
            if (!int.TryParse(state.GetValueOrDefault("local_port", ""), out var localPort) ||
                !int.TryParse(state.GetValueOrDefault("target_port", ""), out var targetPort) ||
                !int.TryParse(state.GetValueOrDefault("public_port", ""), out var publicPort))
            {
                continue;
            }

            forwards.Add(new PortForwardState(
                slot,
                localPort,
                targetPort,
                state.GetValueOrDefault("proto", ""),
                publicPort,
                state.GetValueOrDefault("public_ip", ""),
                state.GetValueOrDefault("namespace", "")));
        }

        return forwards;
    }

    private static async Task JsonResponse(HttpListenerContext context, int status, object payload)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(payload, Json.Options);
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        context.Response.ContentLength64 = bytes.Length;
        await context.Response.OutputStream.WriteAsync(bytes);
        context.Response.Close();
    }

    private static string? Option(string[] args, string name)
    {
        for (var i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == name)
            {
                return args[i + 1];
            }
        }
        return null;
    }

    private static string Blank(string value) => string.IsNullOrWhiteSpace(value) ? "unknown" : value;

    private static string EscapePowerShell(string value) => value.Replace("'", "''", StringComparison.Ordinal);

    private static async Task MustRun(params string[] args)
    {
        var result = await ProcessUtil.Run(args);
        if (result.ExitCode != 0)
        {
            throw new InvalidOperationException($"{string.Join(' ', args)} failed: {result.Stderr.Trim()}");
        }
    }

    private static async Task RequireCommand(string command)
    {
        if (!await ProcessUtil.CommandExists(command))
        {
            throw new InvalidOperationException($"missing command: {command}");
        }
    }

    private static async Task EnsureIptablesRule(string checkCommand, params string[] args)
    {
        var separator = Array.IndexOf(args, checkCommand);
        if (separator < 0)
        {
            throw new InvalidOperationException("invalid iptables rule arguments");
        }
        var check = args.Take(separator).Prepend(checkCommand).ToArray();
        var add = args.Skip(separator + 1).Prepend(checkCommand).ToArray();
        if ((await ProcessUtil.Run(check)).ExitCode != 0)
        {
            await MustRun(add);
        }
    }

    private static async Task<List<IngressPort>> DiscoverIngressPorts()
    {
        var discovered = new SortedSet<int>();
        var sockets = await ProcessUtil.Run("ss", "-H", "-ltnup");
        var exclude = new Regex(AppConfig.ExcludePortRegex, RegexOptions.Compiled);

        foreach (var line in sockets.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            if (!line.Contains($"users:((\"{AppConfig.ProcessName}\"", StringComparison.Ordinal))
            {
                continue;
            }

            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 5)
            {
                continue;
            }

            var local = parts[4];
            var portText = local.Split(':').LastOrDefault() ?? "";
            if (int.TryParse(portText, out var port) && !exclude.IsMatch(portText))
            {
                discovered.Add(port);
            }
        }

        var soulseekTarget = await SoulseekListenPort();
        var allPorts = new List<IngressPort>
        {
            new(AppConfig.SoulseekPrivatePort, soulseekTarget, "tcp")
        };

        foreach (var port in discovered)
        {
            if (port == AppConfig.SoulseekPrivatePort || port == soulseekTarget)
            {
                continue;
            }

            var tcp = await ProcessUtil.Run("ss", "-H", "-ltnp", "sport", "=", $":{port}");
            allPorts.Add(new IngressPort(port, port, tcp.Stdout.Contains($"users:((\"{AppConfig.ProcessName}\"", StringComparison.Ordinal) ? "tcp" : "udp"));
        }

        if (AppConfig.IngressMode == "all")
        {
            return allPorts;
        }

        var compactPorts = AppConfig.IngressMode == "core"
            ? allPorts.Where(port => port.Protocol == "tcp").ToList()
            : new List<IngressPort> { allPorts[0] };
        var udpPorts = allPorts.Where(port => port.Protocol == "udp").ToArray();
        var selectedUdp = AppConfig.CompactUdpPort is > 0
            ? udpPorts.FirstOrDefault(port => port.PrivatePort == AppConfig.CompactUdpPort || port.TargetPort == AppConfig.CompactUdpPort)
            : udpPorts.FirstOrDefault();

        if (selectedUdp is not null)
        {
            compactPorts.Add(selectedUdp);
        }

        var skipped = allPorts
            .Except(compactPorts)
            .Select(port => $"{port.Protocol}/{port.PrivatePort}->{port.TargetPort}")
            .ToArray();
        if (skipped.Length > 0)
        {
            Console.Error.WriteLine($"{AppConfig.IngressMode} ingress mode: not forwarding {string.Join(", ", skipped)}");
        }

        return compactPorts;
    }

    private static async Task<int> SoulseekListenPort()
    {
        var key = Slskd.ApiKey();
        if (!string.IsNullOrWhiteSpace(key))
        {
            try
            {
                var options = await Slskd.GetJson<SlskdOptions>("/api/v0/options", key);
                if (options?.Soulseek?.ListenPort is > 0 and var port)
                {
                    return port;
                }
            }
            catch
            {
                // Fall back to the private stable listener below.
            }
        }

        return AppConfig.SoulseekPrivatePort;
    }

    private static async Task CleanupIngressSlot(int index)
    {
        var ns = Namespace(index);
        var vhost = HostVeth(index);
        var table = (12100 + index).ToString();
        var pids = await ProcessUtil.Run("ip", "netns", "pids", ns);
        foreach (var pid in pids.Stdout.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            await ProcessUtil.Run("kill", pid);
        }
        await ProcessUtil.Run("ip", "netns", "del", ns);
        await ProcessUtil.Run("ip", "link", "del", vhost);
        foreach (var legacyPrefix in AppConfig.LegacyIngressNamespacePrefixes)
        {
            await ProcessUtil.Run("ip", "netns", "del", $"{legacyPrefix}{index}");
            await ProcessUtil.Run("ip", "link", "del", $"v-{legacyPrefix}{index}h");
        }
        await ProcessUtil.Run("ip", "rule", "del", "pref", table, "from", $"{AppConfig.IngressHostPrefix}.{index}.1/32", "lookup", table);
        await ProcessUtil.Run("ip", "route", "flush", "table", table);
    }

    private static async Task SetupIngressSlot(int index, FileInfo config, IngressPort port)
    {
        var ns = Namespace(index);
        var wg = $"pf{index}";
        var vhost = HostVeth(index);
        var vns = NamespaceVeth(index);
        var hostIp = $"{AppConfig.IngressHostPrefix}.{index}.1";
        var nsIp = $"{AppConfig.IngressHostPrefix}.{index}.2";
        var table = (12100 + index).ToString();
        var endpointIp = await WireGuardEndpointIpv4(config);

        await CleanupIngressSlot(index);
        await MustRun("ip", "netns", "add", ns);
        await MustRun("ip", "link", "add", vhost, "type", "veth", "peer", "name", vns);
        await MustRun("ip", "link", "set", vns, "netns", ns);
        await MustRun("ip", "addr", "add", $"{hostIp}/30", "dev", vhost);
        await MustRun("ip", "link", "set", vhost, "up");
        await MustRun("ip", "netns", "exec", ns, "ip", "addr", "add", $"{nsIp}/30", "dev", vns);
        await MustRun("ip", "netns", "exec", ns, "ip", "link", "set", "lo", "up");
        await MustRun("ip", "netns", "exec", ns, "ip", "link", "set", vns, "up");
        await ProcessUtil.Run("ip", "link", "del", wg);
        await MustRun("ip", "link", "add", wg, "type", "wireguard");

        var stripped = await ProcessUtil.Run("wg-quick", "strip", config.FullName);
        if (stripped.ExitCode != 0)
        {
            throw new InvalidOperationException($"wg-quick strip {config.FullName} failed: {stripped.Stderr.Trim()}");
        }
        var tempConfig = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(tempConfig, stripped.Stdout);
            await MustRun("wg", "setconf", wg, tempConfig);
        }
        finally
        {
            File.Delete(tempConfig);
        }

        await MustRun("ip", "link", "set", wg, "netns", ns);
        await MustRun("ip", "netns", "exec", ns, "ip", "addr", "add", "10.2.0.2/32", "dev", wg);
        await MustRun("ip", "netns", "exec", ns, "ip", "link", "set", "mtu", "1280", "up", "dev", wg);
        await MustRun("ip", "netns", "exec", ns, "ip", "route", "replace", $"{endpointIp}/32", "via", hostIp, "dev", vns);
        await MustRun("ip", "netns", "exec", ns, "ip", "route", "replace", "default", "dev", wg);
        await MustRun("ip", "netns", "exec", ns, "ip", "route", "replace", $"{hostIp}/32", "dev", vns);
        await MustRun("ip", "route", "replace", "default", "via", nsIp, "dev", vhost, "table", table);
        await ProcessUtil.Run("ip", "rule", "add", "pref", table, "from", $"{hostIp}/32", "lookup", table);
        await ProcessUtil.Run("ip", "netns", "exec", ns, "sysctl", "-qw", "net.ipv4.ip_forward=1");
        await ProcessUtil.Run("ip", "netns", "exec", ns, "iptables", "-t", "nat", "-F", "PREROUTING");
        await MustRun("ip", "netns", "exec", ns, "iptables", "-t", "nat", "-A", "PREROUTING", "-p", port.Protocol, "--dport", port.PrivatePort.ToString(), "-j", "DNAT", "--to-destination", $"{hostIp}:{port.TargetPort}");
    }

    private static async Task<string> WireGuardEndpointIpv4(FileInfo config)
    {
        foreach (var rawLine in File.ReadLines(config.FullName))
        {
            var line = rawLine.Trim();
            var equals = line.IndexOf('=');
            if (equals <= 0 || !line[..equals].Trim().Equals("Endpoint", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var endpoint = line[(equals + 1)..].Trim();
            var host = endpoint;
            if (endpoint.StartsWith("[", StringComparison.Ordinal))
            {
                var closingBracket = endpoint.IndexOf(']');
                host = closingBracket > 1 ? endpoint[1..closingBracket] : endpoint;
            }
            else
            {
                var lastColon = endpoint.LastIndexOf(':');
                if (lastColon > 0)
                {
                    host = endpoint[..lastColon];
                }
            }

            IPAddress? address;
            if (IPAddress.TryParse(host, out var literal))
            {
                address = literal;
            }
            else
            {
                try
                {
                    address = (await Dns.GetHostAddressesAsync(host))
                        .FirstOrDefault(candidate => candidate.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                }
                catch (System.Net.Sockets.SocketException exception)
                {
                    throw new InvalidOperationException(
                        $"Unable to resolve WireGuard ingress endpoint '{host}' from {config.FullName} to IPv4",
                        exception);
                }
            }

            if (address?.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                return address.ToString();
            }

            throw new InvalidOperationException($"WireGuard ingress endpoint '{host}' in {config.FullName} must be an IPv4 address or resolve to IPv4 so the namespace can bypass the VPN default route");
        }

        throw new InvalidOperationException($"WireGuard ingress config {config.FullName} has no Endpoint");
    }

    private static async Task<bool> ClaimIngressSlot(int index, IngressPort port)
    {
        return AppConfig.PortForwardBackend switch
        {
            "natpmp" => await ClaimNatPmp(index, port),
            "static" => await ClaimStatic(index, port),
            _ => throw new InvalidOperationException($"unsupported VPN_PORT_FORWARD_BACKEND={AppConfig.PortForwardBackend}")
        };
    }

    private static async Task<bool> ClaimNatPmp(int index, IngressPort port)
    {
        var ns = Namespace(index);
        var state = EnvFile.Read(AppConfig.StateFile($"pf{index}.env"));
        state.TryGetValue("public_port", out var oldPublic);

        for (var attempt = 0; attempt < AppConfig.PortForwardAttempts; attempt++)
        {
            if (!string.IsNullOrWhiteSpace(oldPublic))
            {
                var renewed = await NatPmp(index, ns, oldPublic, port);
                if (renewed.PublicPort == oldPublic)
                {
                    await WriteIngressState(index, port, renewed.PublicPort, renewed.PublicIp);
                    Console.Error.WriteLine($"pf{index}: renewed {port.Protocol} public {renewed.PublicPort} -> private {port.PrivatePort} -> target {port.TargetPort}");
                    return true;
                }
            }

            var claimed = await NatPmp(index, ns, "0", port);
            if (!string.IsNullOrWhiteSpace(claimed.PublicPort))
            {
                await WriteIngressState(index, port, claimed.PublicPort, claimed.PublicIp);
                Console.Error.WriteLine($"pf{index}: {port.Protocol} public {claimed.PublicPort} -> private {port.PrivatePort} -> target {port.TargetPort}");
                return true;
            }
            await Task.Delay(TimeSpan.FromSeconds(1));
        }

        return false;
    }

    private static async Task<NatPmpResult> NatPmp(int index, string ns, string requestedPublicPort, IngressPort port)
    {
        if (string.IsNullOrWhiteSpace(AppConfig.ProviderGateway))
        {
            throw new InvalidOperationException("PF_GATEWAY is required when VPN_PORT_FORWARD_BACKEND=natpmp");
        }

        var args = AppConfig.TunnelType == "wireguard"
            ? new[] { "ip", "netns", "exec", ns, "timeout", "8", "natpmpc", "-g", AppConfig.ProviderGateway, "-a", requestedPublicPort, port.PrivatePort.ToString(), port.Protocol, AppConfig.PortForwardLifetime.ToString() }
            : new[] { "timeout", "8", "natpmpc", "-g", AppConfig.ProviderGateway, "-a", requestedPublicPort, port.PrivatePort.ToString(), port.Protocol, AppConfig.PortForwardLifetime.ToString() };
        var result = await ProcessUtil.Run(args);
        var output = result.Stdout + result.Stderr;
        foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            Console.Error.WriteLine($"pf{index} {port.Protocol}.{port.PrivatePort}: {line}");
        }

        var mapped = Regex.Match(output, @"Mapped public port\s+(\d+)");
        var publicIp = Regex.Match(output, @"Public IP address\s*:\s*(\S+)");
        return new NatPmpResult(
            mapped.Success ? mapped.Groups[1].Value : "",
            publicIp.Success ? publicIp.Groups[1].Value : "");
    }

    private static async Task<bool> ClaimStatic(int index, IngressPort port)
    {
        var config = new FileInfo(Path.Combine(AppConfig.StaticForwardDir.FullName, $"pf{index}.env"));
        var values = EnvFile.Read(config);
        if (values.Count == 0)
        {
            Console.Error.WriteLine($"pf{index}: missing static forward config {config.FullName}");
            return false;
        }

        var publicPort = values.GetValueOrDefault("public_port", "");
        var publicIp = values.GetValueOrDefault("public_ip", "");
        var localPort = values.GetValueOrDefault("local_port", "");
        var proto = values.GetValueOrDefault("proto", "");
        if (!int.TryParse(publicPort, out _) || string.IsNullOrWhiteSpace(publicIp))
        {
            Console.Error.WriteLine($"pf{index}: {config.FullName} must define public_port and public_ip");
            return false;
        }
        if (!string.IsNullOrWhiteSpace(localPort) && localPort != port.PrivatePort.ToString())
        {
            Console.Error.WriteLine($"pf{index}: {config.FullName} local_port={localPort} does not match discovered private port {port.PrivatePort}");
            return false;
        }
        if (!string.IsNullOrWhiteSpace(proto) && proto != port.Protocol)
        {
            Console.Error.WriteLine($"pf{index}: {config.FullName} proto={proto} does not match discovered protocol {port.Protocol}");
            return false;
        }

        await WriteIngressState(index, port, publicPort, publicIp);
        Console.Error.WriteLine($"pf{index}: static {port.Protocol} public {publicPort} -> private {port.PrivatePort} -> target {port.TargetPort}");
        return true;
    }

    private static Task WriteIngressState(int index, IngressPort port, string publicPort, string publicIp)
    {
        var content = $"""
        local_port={port.PrivatePort}
        target_port={port.TargetPort}
        proto={port.Protocol}
        public_port={publicPort}
        public_ip={publicIp}
        namespace={(AppConfig.TunnelType == "wireguard" ? Namespace(index) : "")}

        """;
        return File.WriteAllTextAsync(AppConfig.StateFile($"pf{index}.env").FullName, content);
    }

    private static string Namespace(int index) => $"{AppConfig.IngressNamespacePrefix}{index}";

    private static string HostVeth(int index) => $"v-{AppConfig.IngressNamespacePrefix}{index}h";

    private static string NamespaceVeth(int index) => $"v-{AppConfig.IngressNamespacePrefix}{index}n";

    private static async Task DeleteRuleUntilGone(params string[] args)
    {
        for (var i = 0; i < 50; i++)
        {
            var fullArgs = new[] { "ip", "rule", "del" }.Concat(args).ToArray();
            var result = await ProcessUtil.Run(fullArgs);
            if (result.ExitCode != 0)
            {
                return;
            }
        }
    }

    private static IEnumerable<string> ResolvConfNameservers()
    {
        const string resolvConf = "/etc/resolv.conf";
        if (!File.Exists(resolvConf))
        {
            yield break;
        }

        foreach (var line in File.ReadLines(resolvConf))
        {
            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2 && parts[0] == "nameserver")
            {
                yield return parts[1];
            }
        }
    }
}

static class AppConfig
{
    public static string SlskdUrl { get; } = Env.Get("SLSKD_API_URL", "http://127.0.0.1:5030");
    public static FileInfo SlskdConfig { get; } = new(ResolveSlskdConfig());
    public static string ServiceUser { get; } = Env.GetAny(["SLSKDN_SERVICE_USER", "SLSKD_USER"], ResolveServiceUser());
    public static int ServiceUid => OperatingSystem.IsLinux() ? ResolveServiceUid() : 0;
    public static string ProcessName { get; } = Env.GetAny(["SLSKDN_PROCESS_NAME", "SLSKD_PROCESS_NAME"], ResolveServiceName());
    public static string ApplicationService { get; } = Env.GetAny(["SLSKDN_SERVICE_NAME", "SLSKD_SERVICE_NAME"], ResolveServiceName());
    public static string ApplicationPath { get; } = Env.Get("SLSKDN_APP_PATH", "");
    public static string TunnelType { get; } = Env.Get("SLSKDN_VPN_TUNNEL_TYPE", "wireguard").Trim().ToLowerInvariant();
    public static string VpnIface { get; } = Env.GetAny(["SLSKDN_VPN_IFACE", "SLSKD_VPN_IFACE"], "slskdN-vpn");
    public static string VpnTable { get; } = Env.GetAny(["SLSKDN_VPN_TABLE", "SLSKD_VPN_TABLE"], "51820");
    public static string TunnelService { get; } = Env.Get("SLSKDN_VPN_TUNNEL_SERVICE", TunnelType == "wireguard" ? $"wg-quick@{VpnIface}" : "");
    public static string ProviderGateway { get; } = Env.Get("PF_GATEWAY", TunnelType == "wireguard" ? "10.2.0.1" : "");
    public static IReadOnlyList<string> LocalCidrs { get; } = Array.AsReadOnly(
        Env.GetAny(["SLSKDN_LOCAL_CIDRS", "SLSKD_LOCAL_CIDRS"], "127.0.0.0/8 10.0.0.0/8 172.16.0.0/12 192.168.0.0/16")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    public static DirectoryInfo StateDir { get; } = new(Env.Get("SLSKDN_VPN_STATE_DIR", "/var/lib/slskdN-vpn"));
    public static DirectoryInfo IngressConfigDir { get; } = new(Env.Get("SLSKDN_VPN_INGRESS_CONFIG_DIR", "/etc/wireguard/slskdN-vpn-ingress"));
    public static DirectoryInfo StaticForwardDir { get; } = new(Env.GetAny(["SLSKDN_VPN_STATIC_FORWARD_DIR", "VPN_STATIC_FORWARD_DIR"], "/etc/slskdN-vpn/static-forwards"));
    public static string IngressHostPrefix { get; } = Env.Get("SLSKDN_VPN_INGRESS_HOST_PREFIX", "10.251");
    public static string IngressNamespacePrefix { get; } = Env.Get("SLSKDN_VPN_INGRESS_NAMESPACE_PREFIX", "slskdNpf");
    public static IReadOnlyList<string> LegacyIngressNamespacePrefixes { get; } = Array.AsReadOnly(
        Env.Get("SLSKDN_VPN_LEGACY_INGRESS_NAMESPACE_PREFIXES", "slskdpf")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    public static string PortForwardBackend { get; } = Env.Get("VPN_PORT_FORWARD_BACKEND", "natpmp");
    public static string IngressMode { get; } = Env.Get("SLSKDN_VPN_INGRESS_MODE", "core").Trim().ToLowerInvariant();
    public static int CompactUdpPort { get; } = Env.GetInt("SLSKDN_VPN_COMPACT_UDP_PORT", 0);
    public static string ExcludePortRegex { get; } = Env.Get("PF_EXCLUDE_RE", "^(5030|5031|5353)$");
    public static int PortForwardLifetime { get; } = Env.GetInt("PF_LIFETIME", 60);
    public static int PortForwardAttempts { get; } = Env.GetInt("PF_ATTEMPTS", 90);
    public static int IngressHandshakeMaxAgeSeconds { get; } = Env.GetInt("SLSKDN_VPN_INGRESS_HANDSHAKE_MAX_AGE", 300);
    public static int SoulseekPrivatePort { get; } = Env.GetInt("SOULSEEK_PRIVATE_PORT", 50300);
    public static int MaxIngressSlots { get; } = Env.GetInt("SLSKDN_VPN_MAX_INGRESS_SLOTS", 20);
    public static string Country { get; } = Env.Get("SLSKDN_VPN_INGRESS_REGION", "");
    public static int VerifyTimeoutSeconds { get; } = Env.GetIntAny(["SLSKDN_VPN_VERIFY_TIMEOUT", "SLSKD_VPN_VERIFY_TIMEOUT"], 10);
    public static int WatchdogThreshold { get; } = Env.GetIntAny(["SLSKDN_VPN_WATCHDOG_THRESHOLD", "SLSKD_VPN_WATCHDOG_THRESHOLD"], 3);
    public static string SplitService { get; } = Env.Get("SLSKDN_VPN_SPLIT_SERVICE", "slskdN-vpn-split");
    public static string ApiService { get; } = Env.Get("SLSKDN_VPN_API_SERVICE", "slskdN-vpn-gluetun-compat");
    public static string IngressService { get; } = Env.GetAny(["SLSKDN_VPN_INGRESS_SERVICE", "SLSKD_VPN_INGRESS_SERVICE"], "slskdN-vpn-ingress.service");
    public static string IngressRenewService { get; } = Env.Get("SLSKDN_VPN_INGRESS_RENEW_SERVICE", "slskdN-vpn-ingress-renew.service");
    public static string IngressRenewTimer { get; } = Env.Get("SLSKDN_VPN_INGRESS_RENEW_TIMER", "slskdN-vpn-ingress-renew.timer");
    public static string WatchdogLogTag { get; } = Env.Get("SLSKDN_VPN_WATCHDOG_LOG_TAG", "slskdN-vpn-watchdog");
    public static string PfAnchorName { get; } = Env.Get("SLSKDN_VPN_PF_ANCHOR", "slskdN/vpn");
    public static FileInfo PfAnchorFile { get; } = new(Env.Get("SLSKDN_VPN_PF_ANCHOR_FILE", "/etc/pf.anchors/slskdN-vpn"));
    public static string RelayTunnelType { get; } = Env.Get("SLSKDN_RELAY_TUNNEL_TYPE", "wireguard").Trim().ToLowerInvariant();
    public static string RelayInterface { get; } = Env.GetAny(["SLSKDN_RELAY_IFACE", "SLSKDN_RELAY_WG_IFACE"], RelayTunnelType == "tailscale" ? "tailscale0" : "slskdN-relay");
    public static string RelayPublicIface { get; } = Env.Get("SLSKDN_RELAY_PUBLIC_IFACE", "eth0");
    public static string RelayHomeIp { get; } = Env.Get("SLSKDN_RELAY_HOME_IP", "10.77.0.2");
    public static string RelayTunnelCidr { get; } = Env.Get("SLSKDN_RELAY_TUNNEL_CIDR", RelayTunnelType == "tailscale" ? $"{RelayHomeIp}/32" : "10.77.0.0/30");
    public static int RelayPublicPort { get; } = Env.GetInt("SLSKDN_RELAY_PUBLIC_PORT", 50300);
    public static int RelayTargetPort { get; } = Env.GetInt("SLSKDN_RELAY_TARGET_PORT", 50300);
    public static int RelayConnectionLimit { get; } = Env.GetInt("SLSKDN_RELAY_CONNECTION_LIMIT", 128);
    public static int RelayBandwidthMbit { get; } = Env.GetInt("SLSKDN_RELAY_BANDWIDTH_MBIT", 100);
    public static int RelayHandshakeMaxAgeSeconds { get; } = Env.GetInt("SLSKDN_RELAY_HANDSHAKE_MAX_AGE", 180);
    public static string RelayPublicIp { get; } = Env.Get("SLSKDN_RELAY_PUBLIC_IP", "");
    public static string RelayPublicIpUrl { get; } = Env.Get("SLSKDN_RELAY_PUBLIC_IP_URL", "https://ifconfig.me/ip");
    public static string RelayApiHost { get; } = Env.Get("SLSKDN_RELAY_API_HOST", RelayTunnelType == "tailscale" ? "" : "10.77.0.1");
    public static int RelayApiPort { get; } = Env.GetInt("SLSKDN_RELAY_API_PORT", 8010);
    private static readonly Lazy<IReadOnlyList<string>> RelayKeys = new(ReadRelayApiKeys);
    public static IReadOnlyList<string> RelayApiKeys => RelayKeys.Value;
    public static FileInfo StateFile(string name) => new(Path.Combine(StateDir.FullName, name));

    private static IReadOnlyList<string> ReadRelayApiKeys()
    {
        var path = Env.Get("SLSKDN_RELAY_API_KEY_FILE", "/etc/slskdN-relay/api-keys");
        if (!File.Exists(path))
        {
            return Array.Empty<string>();
        }

        return File.ReadLines(path)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0 && !line.StartsWith('#'))
            .Distinct(StringComparer.Ordinal)
            .Take(2)
            .ToArray();
    }

    private static string ResolveSlskdConfig()
    {
        var configured = Env.GetAny(["SLSKDN_CONFIG", "SLSKD_CONFIG"], "");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        return File.Exists("/etc/slskd/slskd.yml")
            ? "/etc/slskd/slskd.yml"
            : "/etc/slskdN/slskd.yml";
    }

    private static string ResolveServiceName()
    {
        var configured = Env.GetAny(["SLSKDN_SERVICE_NAME", "SLSKD_SERVICE_NAME"], "");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        if (OperatingSystem.IsLinux() && File.Exists("/etc/systemd/system/slskd.service"))
        {
            return "slskd";
        }

        if (OperatingSystem.IsLinux() && File.Exists("/usr/lib/systemd/system/slskd.service"))
        {
            return "slskd";
        }

        return "slskdN";
    }

    private static string ResolveServiceUser()
    {
        if (OperatingSystem.IsLinux() && UserExists("slskd"))
        {
            return "slskd";
        }

        return "slskdN";
    }

    private static bool UserExists(string name)
    {
        try
        {
            return File.Exists("/etc/passwd") &&
                File.ReadLines("/etc/passwd").Any(line => line.StartsWith($"{name}:", StringComparison.Ordinal));
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static int ResolveServiceUid()
    {
        var fromEnv = Env.GetIntNullable("SLSKDN_SERVICE_UID") ?? Env.GetIntNullable("SLSKD_UID");
        if (fromEnv.HasValue)
        {
            return fromEnv.Value;
        }

        foreach (var line in File.ReadLines("/etc/passwd"))
        {
            var parts = line.Split(':');
            if (parts.Length >= 3 && parts[0] == ServiceUser && int.TryParse(parts[2], out var uid))
            {
                return uid;
            }
        }

        throw new InvalidOperationException($"could not resolve UID for service user '{ServiceUser}'; set SLSKDN_SERVICE_UID");
    }
}

static class Env
{
    public static string Get(string name, string fallback) => Environment.GetEnvironmentVariable(name) ?? fallback;

    public static string GetAny(string[] names, string fallback)
    {
        foreach (var name in names)
        {
            var value = Environment.GetEnvironmentVariable(name);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }
        return fallback;
    }

    public static int GetInt(string name, int fallback)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return int.TryParse(value, out var parsed) ? parsed : fallback;
    }

    public static int GetIntAny(string[] names, int fallback)
    {
        foreach (var name in names)
        {
            var value = GetIntNullable(name);
            if (value.HasValue)
            {
                return value.Value;
            }
        }
        return fallback;
    }

    public static int? GetIntNullable(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return int.TryParse(value, out var parsed) ? parsed : null;
    }
}

static class Slskd
{
    public static string ApiKey()
    {
        var fromEnv = Environment.GetEnvironmentVariable("SLSKD_API_KEY");
        if (!string.IsNullOrWhiteSpace(fromEnv))
        {
            return fromEnv;
        }

        try
        {
            var inApi = false;
            foreach (var line in File.ReadLines(AppConfig.SlskdConfig.FullName))
            {
                var trimmed = line.Trim();
                if (trimmed == "api_keys:")
                {
                    inApi = true;
                    continue;
                }
                if (inApi && trimmed.StartsWith("jwt:", StringComparison.Ordinal))
                {
                    return "";
                }
                if (inApi && trimmed.StartsWith("key:", StringComparison.Ordinal))
                {
                    return trimmed.Split(':', 2)[1].Trim();
                }
            }
        }
        catch (IOException)
        {
            return "";
        }
        catch (UnauthorizedAccessException)
        {
            return "";
        }

        return "";
    }

    public static async Task<T?> GetJson<T>(string path, string apiKey)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        client.DefaultRequestHeaders.TryAddWithoutValidation("X-API-Key", apiKey);
        return await client.GetFromJsonAsync<T>(AppConfig.SlskdUrl.TrimEnd('/') + path, Json.Options);
    }
}

static class Http
{
    public static async Task<string> Text(string url, int timeoutSeconds)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(timeoutSeconds) };
        return (await client.GetStringAsync(url)).Trim();
    }
}

static class EnvFile
{
    public static Dictionary<string, string> Read(FileSystemInfo path)
    {
        var data = new Dictionary<string, string>(StringComparer.Ordinal);
        if (!File.Exists(path.FullName))
        {
            return data;
        }

        foreach (var line in File.ReadLines(path.FullName))
        {
            var trimmed = line.Trim();
            if (trimmed.Length == 0 || trimmed.StartsWith('#') || !trimmed.Contains('='))
            {
                continue;
            }
            var parts = trimmed.Split('=', 2);
            data[parts[0].Trim()] = parts[1].Trim();
        }
        return data;
    }
}

static class ProcessUtil
{
    public static async Task<bool> CommandExists(string name)
    {
        if (OperatingSystem.IsWindows())
        {
            var windowsResult = await Run("where.exe", name);
            return windowsResult.ExitCode == 0;
        }

        var result = await Run("sh", "-c", $"command -v {EscapeForShell(name)} >/dev/null 2>&1");
        return result.ExitCode == 0;
    }

    public static async Task<ProcessResult> Run(params string[] args)
    {
        var psi = new ProcessStartInfo(args[0])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        foreach (var arg in args.Skip(1))
        {
            psi.ArgumentList.Add(arg);
        }

        using var process = Process.Start(psi) ?? throw new InvalidOperationException($"Failed to start {args[0]}");
        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        return new ProcessResult(process.ExitCode, await stdoutTask, await stderrTask);
    }

    private static string EscapeForShell(string value) => "'" + value.Replace("'", "'\"'\"'", StringComparison.Ordinal) + "'";
}

sealed record ProcessResult(int ExitCode, string Stdout, string Stderr);

sealed record IngressPort(int PrivatePort, int TargetPort, string Protocol);

sealed record NatPmpResult(string PublicPort, string PublicIp);

sealed record PortForwardState(
    int Slot,
    int LocalPort,
    int TargetPort,
    string Proto,
    int PublicPort,
    string PublicIp,
    string Namespace);

sealed record RelayTransportStatus(
    bool Connected,
    double? LatencyMs,
    long RxBytes,
    long TxBytes,
    DateTimeOffset? LatestActivityAt,
    string Path);

sealed record RelaySnapshot(
    DateTimeOffset SampledAt,
    string ApiHost,
    string PublicIp,
    int PublicPort,
    RelayTransportStatus Transport,
    int ActiveConnections,
    byte[][] ApiKeyDigests);

sealed class Verifier(bool quiet)
{
    public int Failures { get; private set; }

    public void Say(string message)
    {
        if (!quiet)
        {
            Console.WriteLine(message);
        }
    }

    public void Pass(string message) => Say($"PASS: {message}");

    public void Fail(string message)
    {
        Failures++;
        Say($"FAIL: {message}");
    }

    public void Warn(string message) => Say($"WARN: {message}");

    public void Check(bool condition, string ok, string bad)
    {
        if (condition)
        {
            Pass(ok);
        }
        else
        {
            Fail(bad);
        }
    }
}

sealed class SlskdApplication
{
    [JsonPropertyName("server")]
    public SlskdServer? Server { get; set; }

    [JsonPropertyName("vpn")]
    public VpnState? Vpn { get; set; }
}

sealed class SlskdServer
{
    [JsonPropertyName("state")]
    public string? State { get; set; }
}

sealed class VpnState
{
    [JsonPropertyName("isReady")]
    public bool IsReady { get; set; }

    [JsonPropertyName("isConnected")]
    public bool IsConnected { get; set; }

    [JsonPropertyName("forwardedPort")]
    public int? ForwardedPort { get; set; }
}

sealed class SlskdOptions
{
    [JsonPropertyName("soulseek")]
    public SoulseekOptions? Soulseek { get; set; }
}

sealed class SoulseekOptions
{
    [JsonPropertyName("listenPort")]
    public int? ListenPort { get; set; }
}

static class Json
{
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web);
}
