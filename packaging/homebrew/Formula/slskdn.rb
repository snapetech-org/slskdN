class Slskdn < Formula
  desc "Unofficial slskd fork with batteries-included Soulseek features"
  homepage "https://github.com/snapetech/slskdn"
  license "AGPL-3.0-or-later"
  version "2026121415-slskdn.359"

  on_macos do
    on_arm do
      url "https://github.com/snapetech/slskdn/releases/download/v2026121415-slskdn.359/slskdn-main-osx-arm64.zip"
      sha256 "4eb04da86a7864b40184eaf3f083065f8f3595e0739083da742034b4bcbdf2a9"
    end
    on_intel do
      url "https://github.com/snapetech/slskdn/releases/download/v2026121415-slskdn.359/slskdn-main-osx-x64.zip"
      sha256 "3f1c53bf0e248efbe84f8c5a4e408dfe2ce1f864003ea8ad46fbd516f30457df"
    end
  end

  on_linux do
    url "https://github.com/snapetech/slskdn/releases/download/v2026121415-slskdn.359/slskdn-main-linux-glibc-x64.zip"
    sha256 "a15ee6633d3805d2b926d23bf61d5b5d6c636b5d96894b0245b5de149814bc54"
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
