class Slskdn < Formula
  desc "Unofficial slskd fork with batteries-included Soulseek features"
  homepage "https://github.com/snapetech/slskdn"
  license "AGPL-3.0-or-later"
  version "2026121618-slskdn.361"

  on_macos do
    on_arm do
      url "https://github.com/snapetech/slskdn/releases/download/v2026121618-slskdn.361/slskdn-main-osx-arm64.zip"
      sha256 "613de0d18f0a415858aeba8fba63e047b336c3b8a0f72571f75fd7743882f957"
    end
    on_intel do
      url "https://github.com/snapetech/slskdn/releases/download/v2026121618-slskdn.361/slskdn-main-osx-x64.zip"
      sha256 "ddf6f0064faae70e5d7519483341cdee895b0bb9ea15b479db077d442e37fd51"
    end
  end

  on_linux do
    url "https://github.com/snapetech/slskdn/releases/download/v2026121618-slskdn.361/slskdn-main-linux-glibc-x64.zip"
    sha256 "27d893b123faa74e42f207488b490deefac05e5474b18934a2eda440d531b6f9"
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
