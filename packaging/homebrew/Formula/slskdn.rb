class Slskdn < Formula
  desc "Unofficial slskd fork with batteries-included Soulseek features"
  homepage "https://github.com/snapetech-org/slskdN"
  license "AGPL-3.0-or-later"
  version "2026121619-slskdn.362"

  on_macos do
    on_arm do
      url "https://github.com/snapetech-org/slskdN/releases/download/v2026121619-slskdn.362/slskdn-main-osx-arm64.zip"
      sha256 "c4944de2e9dbc3dcc77e7aba3f8adcb4810094dc18c5d48bf24d7f66a7a8d799"
    end
    on_intel do
      url "https://github.com/snapetech-org/slskdN/releases/download/v2026121619-slskdn.362/slskdn-main-osx-x64.zip"
      sha256 "9401fb40ce51b16f69006e89298a18dedff229b191130e165e4a640d36a3fca5"
    end
  end

  on_linux do
    url "https://github.com/snapetech-org/slskdN/releases/download/v2026121619-slskdn.362/slskdn-main-linux-glibc-x64.zip"
    sha256 "6b3093b6fdfdc6ca31dba18d02858b4be5c3ce80a2370104980b27d99c307e4a"
  end

  def caveats
    <<~EOS
      Public DHT discovery is on by default. Peers can learn your IP address and port.
      Before first launch, set lan_only: true under dht in slskd.yml to skip public discovery.
      After launch, use System policies, select Save DHT and restart if prompted.
      Known peers, mesh STUN and local advertising have separate settings.
    EOS
  end

  def install
    libexec.install Dir["*"]
    (bin/"slskd").write_exec_script libexec/"slskd"
    (bin/"slskdn").write_exec_script libexec/"slskd"
    if (libexec/"vpn-agent/slskdN-vpn-agent").exist?
      (bin/"slskdN-vpn-agent").write_exec_script libexec/"vpn-agent/slskdN-vpn-agent"
    end
  end

  test do
    assert_match "slskd", shell_output("#{bin}/slskd --help", 1)
    if (bin/"slskdN-vpn-agent").exist?
      assert_match "slskdN-vpn-agent", shell_output("#{bin}/slskdN-vpn-agent --help")
    end
  end
end
