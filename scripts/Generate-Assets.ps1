# Generate package tile PNGs and the in-extension icon from icon.svg.
# Requires resvg (https://github.com/linebender/resvg).
# Run from the repo root: pwsh -File scripts/Generate-Assets.ps1

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$svg = Join-Path $root 'icon.svg'
$out = Join-Path $root 'DisplayOffExtension\Assets'

New-Item -ItemType Directory -Force -Path $out | Out-Null

$sizes = @(
    @{ Name = 'StoreLogo.png';          Width = 50;  Height = 50 },
    @{ Name = 'Square44x44Logo.png';    Width = 44;  Height = 44 },
    @{ Name = 'Square150x150Logo.png';  Width = 150; Height = 150 },
    @{ Name = 'Wide310x150Logo.png';    Width = 310; Height = 150 },
    @{ Name = 'SmallTile.png';          Width = 71;  Height = 71 },
    @{ Name = 'LargeTile.png';          Width = 310; Height = 310 },
    @{ Name = 'SplashScreen.png';       Width = 620; Height = 300 },
    @{ Name = 'AppIcon.png';            Width = 256; Height = 256 }
)

foreach ($size in $sizes) {
    $target = Join-Path $out $size.Name
    & resvg -w $size.Width -h $size.Height $svg $target
    if ($LASTEXITCODE -ne 0) { throw "resvg failed for $($size.Name)" }
    Write-Output "wrote $($size.Name) $($size.Width)x$($size.Height)"
}
