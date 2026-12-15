param(
    [Parameter(Mandatory)]
    [string]$PackageVersion,

    [Parameter(Mandatory)]
    [string]$ReleaseNotesUrl
)

$ErrorActionPreference = 'Stop'

$archive = [IO.Compression.ZipFile]::OpenRead((Join-Path $PWD "slskdn.$PackageVersion.nupkg"))
try {
    $reader = [IO.StreamReader]::new($archive.GetEntry('slskdn.nuspec').Open())
    try { [xml]$manifest = $reader.ReadToEnd() } finally { $reader.Dispose() }
} finally {
    $archive.Dispose()
}
$metadata = $manifest.package.metadata
if ($metadata.id -ne 'slskdn' -or $metadata.version -ne $PackageVersion -or
    $metadata.releaseNotes -ne $ReleaseNotesUrl -or $metadata.iconUrl -notlike 'https://cdn.jsdelivr.net/*' -or
    $metadata.projectSourceUrl -ne "$($metadata.projectUrl)/tree/main") {
    throw 'The packed slskdN metadata does not match the release'
}

choco install slskdn --version "$PackageVersion" --source "$PWD" --yes --no-progress
if ($LASTEXITCODE -ne 0) {
    throw "Chocolatey install test failed with exit code $LASTEXITCODE"
}

$installedTools = Join-Path $env:ChocolateyInstall 'lib/slskdn/tools'
$daemon = Get-ChildItem -LiteralPath $installedTools -Filter slskd.exe -Recurse
if (-not $daemon) {
    throw "Chocolatey did not extract slskd.exe"
}

choco uninstall slskdn --yes --no-progress
if ($LASTEXITCODE -ne 0 -or (Test-Path -LiteralPath $installedTools)) {
    throw "Chocolatey uninstall test did not remove the package"
}

Write-Host "Chocolatey install and uninstall checks passed for slskdn $PackageVersion"
