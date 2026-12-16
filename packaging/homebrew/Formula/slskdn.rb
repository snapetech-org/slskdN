class Slskdn < Formula
  desc "Unofficial slskd fork with batteries-included Soulseek features"
  homepage "https://github.com/snapetech/slskdn"
  license "AGPL-3.0-or-later"
  version "2026121617-slskdn.360"

  on_macos do
    on_arm do
      url "https://github.com/snapetech/slskdn/releases/download/v2026121617-slskdn.360/slskdn-main-osx-arm64.zip"
      sha256 "77192cf39b3fd35e75723281b46cba714b97b4c5bc5ebff44291367b398141d6"
    end
    on_intel do
      url "https://github.com/snapetech/slskdn/releases/download/v2026121617-slskdn.360/slskdn-main-osx-x64.zip"
      sha256 "a64b9ce6e69bdbce0490ee63e6073ee7c927b03681686ab8a259aea5b27b46bb"
    end
  end

  on_linux do
    url "https://github.com/snapetech/slskdn/releases/download/v2026121617-slskdn.360/slskdn-main-linux-glibc-x64.zip"
    sha256 "f83f60cb6628b8c6126443f0ea1912a1331bb7cb5e78afa41fe1322a0abd1e5b"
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
