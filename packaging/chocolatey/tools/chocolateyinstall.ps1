$toolsDir   = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
$url        = "https://github.com/snapetech-org/slskdN/releases/download/v2026121619-slskdn.362/slskdn-main-win-x64.zip"
$checksum   = "671656dda85f31da13af380536b7cdc68ced8e24a22a050c506db258c99bcf8a"

Write-Host @'
Public DHT discovery is on by default. Peers can learn your IP address and port.
Before first launch, set lan_only: true under dht in slskd.yml to skip public discovery.
After launch, use System policies, select Save DHT and restart if prompted.
Known peers, mesh STUN and local advertising have separate settings.
'@

Install-ChocolateyZipPackage -PackageName 'slskdn' -Url $url -UnzipLocation $toolsDir -Checksum $checksum -ChecksumType 'sha256'

$vpnAgent = Join-Path $toolsDir "vpn-agent\slskdN-vpn-agent.exe"
if (Test-Path $vpnAgent) {
    Install-BinFile -Name "slskdN-vpn-agent" -Path $vpnAgent
}
