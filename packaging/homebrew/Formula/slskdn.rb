class Slskdn < Formula
  desc "Unofficial slskd fork with batteries-included Soulseek features"
  homepage "https://github.com/snapetech/slskdn"
  license "AGPL-3.0-or-later"
  version "2026121014-slskdn.358"

  on_macos do
    on_arm do
      url "https://github.com/snapetech/slskdn/releases/download/v2026121014-slskdn.358/slskdn-main-osx-arm64.zip"
      sha256 "b108cbceedacb8dc96580dd1361790b6fbd37a1a864094ad1d9d3c437cbaaee1"
    end
    on_intel do
      url "https://github.com/snapetech/slskdn/releases/download/v2026121014-slskdn.358/slskdn-main-osx-x64.zip"
      sha256 "cde4357ed7453911bb2c5cd53010bf26c6a0f54efb93a5678961019268fc6ef2"
    end
  end

  on_linux do
    url "https://github.com/snapetech/slskdn/releases/download/v2026121014-slskdn.358/slskdn-main-linux-glibc-x64.zip"
    sha256 "a9f179b83024889faa9fc03566b40e9f42cca489e66b825ec91581bc14430170"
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
