# Development

Prerequisites, daily loop and project map. Boundaries: [CLAUDE.md](../CLAUDE.md).
Product contract: [PRODUCT.md](PRODUCT.md).

## Prerequisites

- .NET 11 SDK (target `net11.0-windows10.0.26100`).
- PowerToys with Command Palette (CmdPal), for live loading.
- Developer Mode enabled, for debug registration (`just register`).
- [just](https://just.systems) and PowerShell for the recipes.
- Run `just doctor` on a fresh clone or new PC to audit the environment.

## Daily loop

```
just build   # Debug x64 build
just test    # unit tests
just check   # tool restore + all pre-commit checks
```

`just trim` is a Release build with full trim/AOT analyzers. `just bundle`
builds the unsigned MSIX bundle. `just docs-check` verifies relative Markdown
links and anchors (Windows-only dev script). `just register` (approval-gated)
dev-registers the extension; verified working on the ROG - the command lists
and runs in CmdPal.

## Project map

- `DisplayOffExtension/` - the extension:
  - `Program.cs` - COM host entry point (`-RegisterProcessAsComServer`).
  - `DisplayOffExtension.cs` - `IExtension` implementation; CLSID
    `b2c6d032-d05c-4d77-a492-35cc937794e0` must match both `ClassId` entries
    in `Package.appxmanifest`.
  - `DisplayOffCommandsProvider.cs` - top-level command list and settings page.
  - `Commands/TurnOffDisplaysCommand.cs` - the single command.
  - `DisplayOffRequest.cs` - send logic and user-facing wording.
  - `Native/` - `IDisplayPowerNative` abstraction plus the CsWin32
    implementation `DisplayPowerNative`.
  - `Helpers/` - `DelaySettings`, `CancellableDelay`, `Sleeper`,
    `SettingsManager`, `Resources`.
  - `Pages/SettingsPage.cs` - extension settings page.
  - `Package.appxmanifest`, `app.manifest`, `NativeMethods.txt/json`,
    `Assets/`, `Properties/PublishProfiles/`.
- `DisplayOffExtension.Tests/` - xUnit tests; all native I/O is mocked.
- `Directory.Packages.props` - central package versions (the only place they live).
- `.githooks/`, `.github/workflows/` - pre-commit/pre-push hooks and CI.
- `scripts/Check-DocLinks.ps1` - the `just docs-check` script.
- `scripts/Generate-Assets.py` - regenerates `DisplayOffExtension/Assets/` from the repo's own monitor mark (run `uv run --no-project python scripts/Generate-Assets.py`).
- `icon.svg` - root repo icon for frontends that do file discovery (TUI etc.); OpenCode Desktop disables repo-icon file scanning, so Desktop shows the mark via a machine-local server override (data-URL PATCH on the project row, not committed); same mark as the assets.

## How the command flow works

1. `Invoke()` runs on a host background thread; the palette stays open and
   responsive. An inline status `Turning off displays...` is shown.
2. The foreground window (the palette) is captured; `CancellableDelay` waits
   the configured delay in 25 ms slices, polling that the palette is still
   visible. Escape or focus loss during the delay cancels before the send.
3. Exactly one `WM_SYSCOMMAND` / `SC_MONITORPOWER` is sent via
   `SendMessageTimeoutW` (`SMTO_ABORTIFHUNG`, 2000 ms timeout) to the Progman
   shell window. There is no fire-and-forget timer: the delay lives inside the
   active invocation, so nothing keeps running after the command returns that
   CmdPal could tear down.
4. The command returns `CommandResult.ShowToast(...)` with the wording from
   the [wording contract](PRODUCT.md#wording-contract); a cancelled delay
   returns `CommandResult.KeepOpen()` with nothing sent.

## Testing approach

- xUnit; every native I/O goes through `IDisplayPowerNative` / `ISleeper`
  fakes, so tests never touch the real shell, clock or displays.
- Mocked tests prove logic only. They never prove physical display state;
  live verification is a separate, approval-gated step (see
  [TROUBLESHOOTING.md](TROUBLESHOOTING.md#live-verification)).
- Mutation-check habit: break the clamp, the cancel guard or the
  missing-shell guard once and confirm a new test fails.

## Branding and artwork

- The monitor mark is the repo's own artwork: root `icon.svg` mirrors the geometry in `scripts/Generate-Assets.py`, which renders the package tiles and `Assets/AppIcon.png` (the provider and command icon).
- Never commit or ship Microsoft/PowerToys/CmdPal logo artwork; the MIT license covers code, not trademarks.
- `AppListEntry="none"` in `Package.appxmanifest` keeps the COM host package out of the Start/CmdPal app list so it never ranks above the command in search; re-run `just register` after manifest changes.
- Read upstream source (PowerToys Awake, Power Display, CmdPal SDK) through one-off temp clones or raw fetches; keep no repo-local `./upstream/` checkout.

## Conventions

Conventional Commits; ASCII source and docs; LF line endings. Package
versions only in `Directory.Packages.props` - see
[DEPENDENCIES.md](DEPENDENCIES.md). Packaging and release identity:
[PUBLISHING.md](PUBLISHING.md).
