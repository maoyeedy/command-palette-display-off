# Dependencies

Central package management: all package versions live only in
`Directory.Packages.props` (`ManagePackageVersionsCentrally`). Never pin a
version in a csproj.

## Runtime-shared packages

These ship with or must match the PowerToys Command Palette host and must not
exceed the latest PowerToys release:

- `Microsoft.CommandPalette.Extensions` - date-versioned (for example
  `0.9.260303001`); bump only when targeting a newer PowerToys release.
- `Microsoft.WindowsAppSDK`
- `Microsoft.Windows.CsWinRT`
- `Shmuelie.WinRTServer` - not part of the `just pins` comparison; no
  major-version bump without verifying the extension still loads in a live
  PowerToys host.

Check with `just pins` (runs `.github/scripts/CheckPins.ps1`, needs `gh`);
currently all runtime packages match PowerToys v0.102.3290.

## Build-only packages

May be newer than the PowerToys release:

- `Microsoft.Windows.SDK.BuildTools`
- `Microsoft.Windows.CsWin32` (source generator; driven by
  `NativeMethods.txt` / `NativeMethods.json`)
- `Microsoft.CodeAnalysis.NetAnalyzers`, the test SDK and xUnit packages.

## Tool versions

- Local .NET tools: `.config/dotnet-tools.json` (csharpier, dotnet-outdated),
  restored by `dotnet tool restore` (part of `just check`).
- Hook tool pins (actionlint, gitleaks): `.githooks/pins.ps1`; `just doctor`
  compares the installed binaries against the pins.

## Version invariants

- `just versions`: csproj `Version` / `AssemblyVersion` / `FileVersion` and
  the manifest `Identity Version` must agree (`0.1.0` / `0.1.0.0`).
- `just pins`: runtime-shared packages must not exceed the latest PowerToys
  release.

## Related

- [Development](DEVELOPMENT.md)
- [Product](PRODUCT.md)
