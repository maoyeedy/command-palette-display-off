# Command Palette Display Off

Read `docs/PRODUCT.md` (scope, UX contract) and `docs/DEVELOPMENT.md` (dev loop) before acting; this file records only non-negotiable boundaries.

Template reference: `E:/Repos/command-palette-unity` (MIT); the COM/MSIX/build skeleton derives from it and this repo's checks are self-contained.

- Target ROG S3 laptop plus external monitor in Extend mode; never claim RDP or Modern Standby support without separate verification.
- Request display-off only; never call `SetThreadExecutionState`, `PowerCreateRequest` or `PowerSetRequest`, and never change sleep, power plans, registry, lid actions or another app's requests.
- Never install or copy `tanchekwei.turn-off-monitor`; never use Start > Sleep as display-off.
- Never copy PFX files, signing secrets, another product's Store ID, publisher certificate, gallery metadata or domain code; the package identity (`CommandPalette.DisplayOff` / `CN=CommandPaletteDisplayOff-Dev`) is a dev placeholder and release identity is a separate later decision.
- Run `just register`, package installs, tags, Store publish and gallery submission only with explicit user approval for that phase.
- Use Conventional Commits, ASCII source and docs, LF line endings; test changed behavior only, mock native I/O, and never claim mocked tests prove physical display state.
- Never commit or ship Microsoft/PowerToys/CmdPal logo artwork (trademark; the MIT license covers code only); use the repo's own monitor mark (`icon.svg`, `scripts/Generate-Assets.py`, `DisplayOffExtension/Assets/`).

## Invariants

- Keep CLSID `b2c6d032-d05c-4d77-a492-35cc937794e0` identical in the `[Guid]` (`DisplayOffExtension/DisplayOffExtension.cs`) and both `ClassId` entries (`DisplayOffExtension/Package.appxmanifest`).
- Keep `just versions` and `just pins` passing (csproj/manifest versions agree; runtime-shared packages not above the latest PowerToys release).
- Keep code trim/AOT-safe with no reflection and `sealed partial` where generators need it; package versions live only in `Directory.Packages.props`.
- Keep success wording exactly `Display-off requested` (a sent request, never verified hardware state); failure wording states the actual failure and never presents error 0 as a cause.
- Parse and clamp the starting delay to 0-5000 ms (`DelaySettings`, default 500); run it inside the active command invocation, never a fire-and-forget timer; dismissing the palette cancels before the send.
- Send exactly one `WM_SYSCOMMAND`/`SC_MONITORPOWER` per invocation via `SendMessageTimeoutW` with `SMTO_ABORTIFHUNG` to the Progman shell window.
- Keep `AppListEntry="none"` on `uap:VisualElements` so the COM host package never shows as a launchable app above the command in CmdPal search.
- Never probe or write monitor capabilities over DDC/CI; PowerToys Power Display documents a Windows kernel BSOD risk when probing malformed capability strings (https://learn.microsoft.com/en-us/windows/powertoys/power-display).
- Read upstream source through one-off temp clones or raw fetches, never a repo-local `./upstream/` checkout.

## Awake interop

Read before touching anything power-related: https://github.com/microsoft/PowerToys/tree/main/src/modules/awake, `src/modules/awake/Awake/Core/AwakeStateCalculator.cs` (`keepDisplayOn` adds `ES_DISPLAY_REQUIRED`, otherwise only `ES_SYSTEM_REQUIRED | ES_CONTINUOUS`), `src/modules/awake/Awake/Core/Manager.cs` (applies via `SetThreadExecutionState`; reset is plain `ES_CONTINUOUS`), https://learn.microsoft.com/en-us/windows/powertoys/awake (modes 0 passive, 1 indefinite, 2 timed, 3 expirable; Keep screen on; lock-screen behavior).

- Awake owns execution states; never call `SetThreadExecutionState`, `PowerCreateRequest` or `PowerSetRequest`, not even to save, restore or clear anything; the only outward action is the single `WM_SYSCOMMAND` send.
- Target configuration is Awake `keepDisplayOn: false`: Awake holds only `ES_SYSTEM_REQUIRED | ES_CONTINUOUS`, so the machine stays awake while the request turns displays off.
- With Keep screen on (`keepDisplayOn: true`), Awake's `ES_DISPLAY_REQUIRED` overrides the request; displays stay on and the wording stays honest.
- Confirm via elevated `powercfg /requests` that Awake's SYSTEM request survives the send; verified live for the native send path, re-confirm after registration or manifest changes.
