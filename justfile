# Run `just` to list recipes. Docs: docs/DEVELOPMENT.md, docs/TROUBLESHOOTING.md.

set shell := ["pwsh", "-NoLogo", "-NoProfile", "-Command"]

proj := "DisplayOffExtension/DisplayOffExtension.csproj"

[private]
default:
    @just --list

# Debug x64 build; `just build <dir>` builds into <dir> when the running extension locks bin/ (MSB3021)
[group('build')]
build out="":
    dotnet build {{ proj }} -c Debug -p:Platform=x64 {{ if out != "" { "-p:OutDir=" + out + "/" } else { "" } }}

# Release build with full trim/AOT warnings (IL2081/IL2104 from CsWinRT are known)
[group('build')]
trim:
    dotnet build {{ proj }} -c Release -p:Platform=x64 -p:SuppressSdkNoise=false --no-incremental

# Unsigned x64+arm64 MSIX bundle into AppPackages/, same as the CI bundle-build job
[group('build')]
bundle:
    dotnet restore {{ proj }}
    dotnet build {{ proj }} --no-restore -c Release -p:Platform=x64 -p:GenerateAppxPackageOnBuild=true -p:AppxBundle=Always '-p:AppxBundlePlatforms="x64|arm64"' -p:AppxPackageSigningEnabled=false -p:SuppressSdkNoise=false

# Remove bin, obj and AppPackages (after identity or publish-profile changes, NETSDK1094)
[group('build')]
clean:
    Remove-Item -Recurse -Force -ErrorAction SilentlyContinue DisplayOffExtension/bin, DisplayOffExtension/obj, DisplayOffExtension.Tests/bin, DisplayOffExtension.Tests/obj, AppPackages

# Unit tests (bootstrapper off, else the test host hangs); all native I/O is mocked
[group('check')]
test:
    dotnet test DisplayOffExtension.Tests/DisplayOffExtension.Tests.csproj -p:Platform=x64 -p:WindowsAppSdkBootstrapInitialize=false --blame-hang --blame-hang-timeout 2m

# Format check (csharpier)
[group('check')]
check:
    dotnet tool restore
    dotnet tool run csharpier check .

# csproj Version/AssemblyVersion/FileVersion and manifest Identity Version must agree (X.Y.Z / X.Y.Z.0)
[group('check')]
versions:
    pwsh -NoLogo -NoProfile -File ./scripts/versions.ps1
    exit $LASTEXITCODE

# Runtime-shared packages must not exceed the latest PowerToys release (build-only SDK.BuildTools/CsWin32 may)
[group('check')]
pins:
    ./.github/scripts/CheckPins.ps1
    exit $LASTEXITCODE

# Post-merge cleanup: switch to master, pull, delete local+remote branches with merged PRs
[group('setup')]
sync:
    pwsh -NoLogo -NoProfile -File ./scripts/sync.ps1
    exit $LASTEXITCODE

# Fresh clone / new PC: audit SDKs, tools and host setup
[group('setup')]
doctor:
    pwsh -NoLogo -NoProfile -File ./scripts/doctor.ps1
    exit $LASTEXITCODE

# Debug build + dev registration into Command Palette, then reload its extensions.
# Requires explicit approval before running (see CLAUDE.md); never run during scaffolding.
[group('deploy')]
register:
    pwsh -NoLogo -NoProfile -File ./scripts/register.ps1
    exit $LASTEXITCODE
