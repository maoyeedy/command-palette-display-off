# Command Palette Display Off

Read `docs/PRODUCT.md` (scope, UX contract) and `docs/DEVELOPMENT.md` (dev loop)
before acting. This file only records the non-negotiable boundaries.

Template reference: `E:/Repos/command-palette-unity` (MIT). The COM/MSIX/build
skeleton derives from it; this repo's checks are self-contained.

- Target: ROG S3, laptop plus external monitor in Extend mode. No RDP or
  Modern Standby claims without separate verification.
- The command only requests display-off. Never call `SetThreadExecutionState`,
  `PowerCreateRequest` or `PowerSetRequest`; never change sleep, power plans,
  registry, lid actions or another app's requests.
- Do not install or copy `tanchekwei.turn-off-monitor`. Do not use Start >
  Sleep as display-off.
- Never copy PFX files, signing secrets, another product's Store ID, publisher
  certificate, gallery metadata or domain code. The package identity
  (`CommandPalette.DisplayOff` / `CN=CommandPaletteDisplayOff-Dev`) is a dev
  placeholder; release identity is a separate later decision.
- No `just register`, package install, tag, Store publish or gallery submission
  without explicit user approval for that phase.
- Conventional Commits, ASCII source and docs, LF line endings. Test changed
  behavior only; mock native I/O and never claim mocked tests prove physical
  display state.

## Invariants

- CLSID `b2c6d032-d05c-4d77-a492-35cc937794e0`: `[Guid]` in
  `DisplayOffExtension.cs` == both `ClassId` entries in `Package.appxmanifest`.
- `just versions` passes (csproj and manifest versions agree); `just pins`
  passes (runtime-shared packages <= the latest PowerToys release).
- Trim/AOT-safe code, no reflection; keep `sealed partial` where generators
  need it. Package versions only in `Directory.Packages.props`.
- Success wording is exactly `Display-off requested`: a request was sent, never
  a verified hardware state. Failure wording states the actual failure; error 0
  is never presented as a cause.
- The starting delay is parsed and clamped to 0-5000 ms (`DelaySettings`);
  default 500 ms. The delay runs inside the active command invocation, never a
  fire-and-forget timer; dismissing the palette cancels before the send.
- Exactly one `WM_SYSCOMMAND` / `SC_MONITORPOWER` send per invocation, via
  `SendMessageTimeoutW` with `SMTO_ABORTIFHUNG` to the Progman shell window.
- No DDC/CI: we never probe or write monitor capabilities over DDC/CI.
  PowerToys Power Display documents a Windows kernel BSOD risk when probing
  malformed capability strings
  (https://learn.microsoft.com/en-us/windows/powertoys/power-display).

## Awake interop

References (read before touching anything power-related):

- https://github.com/microsoft/PowerToys/tree/main/src/modules/awake
- `src/modules/awake/Awake/Core/AwakeStateCalculator.cs` - computes the execution
  state: `keepDisplayOn` adds `ES_DISPLAY_REQUIRED`; otherwise only
  `ES_SYSTEM_REQUIRED | ES_CONTINUOUS`.
- `src/modules/awake/Awake/Core/Manager.cs` - applies it via
  `SetThreadExecutionState` (`SetAwakeState`); reset is a plain `ES_CONTINUOUS`.
- https://learn.microsoft.com/en-us/windows/powertoys/awake - modes (0 passive,
  1 indefinite, 2 timed, 3 expirable), Keep screen on, lock-screen behavior.

Rules:

- Awake owns execution states. We never call `SetThreadExecutionState`,
  `PowerCreateRequest` or `PowerSetRequest` - not even to save, restore or
  clear anything. Our only outward action is the single `WM_SYSCOMMAND` send.
- Target configuration is Awake `keepDisplayOn: false`: Awake holds only
  `ES_SYSTEM_REQUIRED | ES_CONTINUOUS`, so the machine stays awake (downloads
  keep running) while our request turns the displays off.
- With Keep screen on (`keepDisplayOn: true`), Awake's `ES_DISPLAY_REQUIRED`
  overrides our request; displays stay on and the wording stays honest
  (`Display-off requested` claims a sent request, not hardware state).
- Live verification must confirm via elevated `powercfg /requests` that Awake's
  SYSTEM request is still held after our send.
