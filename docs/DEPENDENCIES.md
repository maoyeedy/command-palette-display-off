# Dependencies

Shared guide: farm `reference/dependencies.md` (package pins, bump order,
Windows SDK moves, validation). Repo-specific notes below.

- All package versions live only in `Directory.Packages.props`; never pin in
  csproj, never touch the extension's own `<Version>` elements or manifest
  `Identity Version`.
- Runtime-shared packages (`Microsoft.CommandPalette.Extensions`,
  `Microsoft.WindowsAppSDK`, `Microsoft.Windows.CsWinRT`,
  `Shmuelie.WinRTServer`) must not exceed the latest PowerToys release;
  `just pins` enforces the first three.
- This repo uses CsWin32 via `NativeMethods.txt` / `NativeMethods.json`.
- WinRTServer research: farm `reports/shmuelie-winrtserver.md`.
