$ErrorActionPreference = 'Stop'
$p = ([xml](Get-Content DisplayOffExtension/DisplayOffExtension.csproj)).Project.PropertyGroup
$v = @($p.Version | Where-Object { $_ })[0]
$a = @($p.AssemblyVersion | Where-Object { $_ })[0]
$f = @($p.FileVersion | Where-Object { $_ })[0]
$m = ([xml](Get-Content DisplayOffExtension/Package.appxmanifest)).Package.Identity.Version
"csproj Version=$v AssemblyVersion=$a FileVersion=$f; manifest Identity Version=$m"
if ($a -ne "$v.0" -or $f -ne "$v.0" -or $m -ne "$v.0") { "MISMATCH: expected $v.0 for all three"; exit 1 }
