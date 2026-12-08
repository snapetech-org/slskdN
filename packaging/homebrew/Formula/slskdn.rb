class Slskdn < Formula
  desc "Unofficial slskd fork with batteries-included Soulseek features"
  homepage "https://github.com/snapetech/slskdn"
  license "AGPL-3.0-or-later"
  version "2026120816-slskdn.357"

  on_macos do
    on_arm do
      url "https://github.com/snapetech/slskdn/releases/download/v2026120816-slskdn.357/slskdn-main-osx-arm64.zip"
      sha256 "feeffedea72eb5c117d6404342012be7a637814436e27e123bb693a6ddb3aa5b"
    end
    on_intel do
      url "https://github.com/snapetech/slskdn/releases/download/v2026120816-slskdn.357/slskdn-main-osx-x64.zip"
      sha256 "6127bdcd60e66635e1af65b15d1982a067213a8da74c501ae240ef65be9935cb"
    end
  end

  on_linux do
    url "https://github.com/snapetech/slskdn/releases/download/v2026120816-slskdn.357/slskdn-main-linux-glibc-x64.zip"
    sha256 "7f06dd1ba87141e59a4c429c209e15eac34f3fdbe7a26a744f10516ff482508c"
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
