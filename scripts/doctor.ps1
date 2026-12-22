$missing = 0
function Check($name, $ok, $fix, [switch]$Optional) {
    if ($ok) { "OK       $name" }
    elseif ($Optional) { "OPTIONAL $name -> $fix" }
    else { "MISSING  $name -> $fix"; $script:missing++ }
}
function Has($cmd) { [bool](Get-Command $cmd -ErrorAction SilentlyContinue) }
Check '.NET SDK 11 or newer' ((Has dotnet) -and (dotnet --list-sdks | Where-Object { [int]($_ -split '[.]')[0] -ge 11 })) 'winget install Microsoft.DotNet.SDK.11'
Check 'dotnet local tools' ((Has dotnet) -and ((dotnet tool restore *> $null) -or $LASTEXITCODE -eq 0)) 'dotnet tool restore'
$dev = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock' -ErrorAction SilentlyContinue).AllowDevelopmentWithoutDevLicense
Check 'Developer Mode (debug register)' ($dev -eq 1) 'Settings > System > For developers > Developer Mode'
Check 'PowerToys' ((Test-Path "$env:LOCALAPPDATA\PowerToys\PowerToys.exe") -or (Test-Path "$env:ProgramFiles\PowerToys\PowerToys.exe")) 'winget install Microsoft.PowerToys'
Check 'gh (just pins, releases)' (Has gh) 'winget install GitHub.cli' -Optional
Check 'winapp (dev registration, UI inspect)' (Has winapp) 'winget install Microsoft.WinAppCli' -Optional
Check 'msstore (Store submissions)' (Has msstore) 'winget install "Microsoft Store Developer CLI"' -Optional
if ($missing) { "$missing required item(s) missing"; exit 1 }
