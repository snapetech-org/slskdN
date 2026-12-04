class Slskdn < Formula
  desc "Unofficial slskd fork with batteries-included Soulseek features"
  homepage "https://github.com/snapetech/slskdn"
  license "AGPL-3.0-or-later"
  version "2026120417-slskdn.356"

  on_macos do
    on_arm do
      url "https://github.com/snapetech/slskdn/releases/download/v2026120417-slskdn.356/slskdn-main-osx-arm64.zip"
      sha256 "7e48c738802dd4b84049412b698907dc389ef34ee2ba5d96e691fdb13ea91420"
    end
    on_intel do
      url "https://github.com/snapetech/slskdn/releases/download/v2026120417-slskdn.356/slskdn-main-osx-x64.zip"
      sha256 "a36c55581fa849e5d25c4c9537544fd6ee2caed8e56e7fad6ae00351c2480ad1"
    end
  end

  on_linux do
    url "https://github.com/snapetech/slskdn/releases/download/v2026120417-slskdn.356/slskdn-main-linux-glibc-x64.zip"
    sha256 "7f0fda5ea74879536ecab2dd457754a85281c37bb68973a1e8a194a08f4f4fc1"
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
