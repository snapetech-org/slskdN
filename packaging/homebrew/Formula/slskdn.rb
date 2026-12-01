class Slskdn < Formula
  desc "Unofficial slskd fork with batteries-included Soulseek features"
  homepage "https://github.com/snapetech/slskdn"
  license "AGPL-3.0-or-later"
  version "2026113020-slskdn.355"

  on_macos do
    on_arm do
      url "https://github.com/snapetech/slskdn/releases/download/v2026113020-slskdn.355/slskdn-main-osx-arm64.zip"
      sha256 "c0b25bf0680c26e8efe76d041a951713efe6bbde1bc90f90e43d2c8aecec282c"
    end
    on_intel do
      url "https://github.com/snapetech/slskdn/releases/download/v2026113020-slskdn.355/slskdn-main-osx-x64.zip"
      sha256 "9c54add8a753ddfd36c7eda50b95a73ac0afd3f3bf1684a79382f75b32569a49"
    end
  end

  on_linux do
    url "https://github.com/snapetech/slskdn/releases/download/v2026113020-slskdn.355/slskdn-main-linux-glibc-x64.zip"
    sha256 "0eac6178e8d0444dd3679a2249bc3a7c7a98774c5f6192eaa25a1f24b079a77c"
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
