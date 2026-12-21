# DisplayOff

Repo-specific invariants for the DisplayOff extension. Shared upstream refs:
[`../../CLAUDE.md`](../../CLAUDE.md). Product contract: [`docs/PRODUCT.md`](docs/PRODUCT.md).

- Target: any Windows laptop/desktop in an interactive session (single or multi-monitor, Extend or duplicate); verified live on an ROG S3 laptop plus external monitor in Extend mode. The send is OS-level shell-wide, not driver- or vendor-specific; never claim RDP or Modern Standby support without separate verification.
- Request display-off only; never call `SetThreadExecutionState`, `PowerCreateRequest` or `PowerSetRequest`, and never change sleep, power plans, registry, lid actions or another app's requests.
- Never install or copy `tanchekwei.turn-off-monitor`; never use Start > Sleep as display-off.
- Never copy PFX files, signing secrets, another account's Store ID, publisher certificate, gallery metadata or domain code; the package identity (`YidiMao.DisplayOff` / `CN=14082027-D5E5-4961-AD08-D8C58587DB71`, Store ID `9NR0JTCL82BF`) is the real Partner Center one, and its account-level publisher CN is shared with the unity product by design.
- Run package installs, tags, Store publish and gallery submission only with explicit user approval for that phase. Run `just register` after code changes so CmdPal picks up the latest build.
- Never commit or ship Microsoft/PowerToys/CmdPal logo artwork (trademark; the MIT license covers code only); use the repo's own monitor mark (`icon.svg`, `scripts/Generate-Assets.ps1`, `DisplayOffExtension/Assets/`).

## Invariants

- Keep CLSID `b2c6d032-d05c-4d77-a492-35cc937794e0` identical in the `[Guid]` (`DisplayOffExtension/DisplayOffExtension.cs`) and both `ClassId` entries (`DisplayOffExtension/Package.appxmanifest`).
- Keep `just versions` and `just pins` passing (csproj/manifest versions agree; runtime-shared packages not above the latest PowerToys release).
- Keep code trim/AOT-safe with no reflection and `sealed partial` where generators need it; package versions live only in `Directory.Packages.props`.
- Keep success wording exactly `Display-off requested` (a sent request, never verified hardware state); failure wording states the actual failure and never presents error 0 as a cause.
- Parse and clamp the starting delay to 0-5000 ms (`DelaySettings`, default 500); run it inside the active command invocation, never a fire-and-forget timer; dismissing the palette cancels before the send.
- Send exactly one `WM_SYSCOMMAND`/`SC_MONITORPOWER` per invocation via `SendMessageTimeoutW` with `SMTO_ABORTIFHUNG` to the Progman shell window.
- Keep `AppListEntry="none"` on `uap:VisualElements` so the COM host package never shows as a launchable app above the command in CmdPal search.
- Never probe or write monitor capabilities over DDC/CI; PowerToys Power Display documents a Windows kernel BSOD risk when probing malformed capability strings (https://learn.microsoft.com/en-us/windows/powertoys/power-display).
- Read upstream source via the farm's `upstreams/powertoys/` sparse checkout, never a repo-local `./upstream/` or `./vendor/` checkout.

## Awake interop

Read before touching anything power-related: the Awake module in the farm's `upstreams/powertoys/`
sparse checkout (`src/modules/awake/`), specifically `Awake/Core/AwakeStateCalculator.cs` (`keepDisplayOn`
adds `ES_DISPLAY_REQUIRED`, otherwise only `ES_SYSTEM_REQUIRED | ES_CONTINUOUS`) and
`Awake/Core/Manager.cs` (applies via `SetThreadExecutionState`; reset is plain `ES_CONTINUOUS`).
Also: https://learn.microsoft.com/en-us/windows/powertoys/awake.

- Awake owns execution states; never call `SetThreadExecutionState`, `PowerCreateRequest` or `PowerSetRequest`, not even to save, restore or clear anything; the only outward action is the single `WM_SYSCOMMAND` send.
- Target configuration is Awake `keepDisplayOn: false`: Awake holds only `ES_SYSTEM_REQUIRED | ES_CONTINUOUS`, so the machine stays awake while the request turns displays off.
- With Keep screen on (`keepDisplayOn: true`), Awake's `ES_DISPLAY_REQUIRED` overrides the request; displays stay on and the wording stays honest.
- Confirm via elevated `powercfg /requests` that Awake's SYSTEM request survives the send; verified live for the native send path, re-confirm after registration or manifest changes.
