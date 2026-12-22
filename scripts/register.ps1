$ErrorActionPreference = 'Stop'
$oldIds = @(Get-Process DisplayOffExtension -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Id)
# Uninstall first: a release install blocks -Register (0x80073CFB), and a running dev
# registration locks bin/ (MSB3021). Removal also stops the extension, so Command Palette can
# stay open. Dev data (settings) is kept; a release install's settings are not.
$packages = @(Get-AppxPackage CommandPalette.DisplayOff* -ErrorAction SilentlyContinue) + @(Get-AppxPackage YidiMao.DisplayOff* -ErrorAction SilentlyContinue)
foreach ($installed in $packages) {
    if ($installed.IsDevelopmentMode) {
        $kind = 'dev registration'
        $remove = @{ Package = $installed.PackageFullName; PreserveApplicationData = $true }
    } else {
        $kind = 'release package'
        $remove = @{ Package = $installed.PackageFullName }
    }
    "Removing $kind $($installed.Version)"
    try {
        Remove-AppxPackage @remove
        "Removed $kind $($installed.Version)"
    } catch {
        # A concurrent register/uninstall can make the package disappear between
        # Get-AppxPackage and Remove-AppxPackage (0x80073CF1). That is fine; any
        # other removal failure still stops the recipe.
        if ($_.Exception.Message -match '0x80073CF1|Package was not found') {
            "$kind $($installed.Version) is already gone; continuing"
        } else {
            throw
        }
    }
}
dotnet build DisplayOffExtension/DisplayOffExtension.csproj -c Debug -p:Platform=x64 -p:WindowsPackageType=MSIX
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$manifest = Get-ChildItem DisplayOffExtension/bin/x64/Debug -Recurse -Filter AppxManifest.xml | Where-Object { $_.Directory.Name -eq 'win-x64' } | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (-not $manifest) { 'No AppxManifest.xml under DisplayOffExtension/bin/x64/Debug/*/win-x64'; exit 1 }
$assets = New-Item -ItemType Directory -Force (Join-Path $manifest.DirectoryName 'Assets')
Copy-Item -Recurse -Force DisplayOffExtension/Assets/* $assets
Add-AppxPackage -Register $manifest.FullName -ForceUpdateFromAnyVersion
"Registered $($manifest.FullName)."
# Remove-AppxPackage blocks until the old provider process exits, so the only unsettled
# event is CmdPal discovering the new registration: its package-catalog event auto-starts
# the new provider process (measured ~1s after register). Wait for a new process id
# instead of a fixed sleep -- a reload sent before the catalog settles still lists the
# old provider next to the new one. Needs Command Palette running and "Enable external
# command links" on.
if (Get-Process Microsoft.CmdPal.UI -ErrorAction SilentlyContinue) {
    $started = $false
    for ($i = 0; $i -lt 100; $i++) {
        $new = @(Get-Process DisplayOffExtension -ErrorAction SilentlyContinue | Where-Object { $oldIds -notcontains $_.Id })
        if ($new.Count) { $started = $true; break }
        Start-Sleep -Milliseconds 100
    }
    if (-not $started) { "No new provider process within 10s; reloading anyway" }
    Start-Process x-cmdpal://reload
    "Sent x-cmdpal://reload; confirm in Command Palette if it asks."
} else {
    "Command Palette is not running; start it to load the extension."
}
