# Handoff: Command Palette Display Off

## Status

Scaffold only. No extension code has been copied or written, no build or test
has run, and no manual display-off command is installed.

The earlier design draft in `E:/adol/windows` was removed. This file is now the
implementation contract and the first document the next session must read.

Target: the ROG's S3 Windows session, laptop panel plus external monitor in
Extend mode. Do not claim RDP or Modern Standby support without separate
verification.

## Final decision

Build an owned CmdPal extension named `command-palette-display-off` with one
top-level command, **Turn off displays**.

Do not install or copy `tanchekwei.turn-off-monitor`. Its core request is
conventional, but review found no verifiable signed release, CI or tests, and
an unbounded blocking delay that can stall CmdPal.

Do not use Start > Sleep, the power button, hibernate, Power Display or a
`SetThreadExecutionState` call as the display-off mechanism.

Until implementation and explicit approval of a Debug registration, Awake plus
the normal Windows display timer remains the only active behavior.

## Source material

- Reusable template: `E:/Repos/command-palette-unity` (MIT). Read its
  `CLAUDE.md`, `docs/PRODUCT.md`, `docs/DEVELOPMENT.md`,
  `docs/DEPENDENCIES.md`, `docs/PUBLISHING.md`,
  `docs/TROUBLESHOOTING.md` and `.claude/rules/cmdpal-extension.md` before
  copying anything.
- Power mechanics: `E:/adol/windows/power-sleep.md`. Reference only; this
  repo's checks must become self-contained and must not depend on another
  repo's gates or working tree.
- Rejected extension review:
  https://github.com/tanchekwei/TurnOffMonitorForCommandPalette
- Microsoft API references:
  - https://learn.microsoft.com/en-us/windows/win32/menurc/wm-syscommand
  - https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-sendmessagetimeoutw
  - https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-findwindoww
  - https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-getdevicepowerstate
  - https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-setthreadexecutionstate
  - https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-powersetrequest

## Phase 1: copy and rename the skeleton

Copy only the stable COM/MSIX/build skeleton from the Unity template. Preserve
applicable MIT notices. Use tracked source files, never its ignored `bin/`,
`obj/`, `.vs/`, `AppPackages/`, `artifacts/`, `vendor/` or local state.

Reuse the COM host, extension/provider pattern, publish profiles, pinned
package structure, test style, hooks and release-gate ideas. Drop all Unity Hub,
project, editor, registry, database, scanner and settings-domain code.

Rename `UnityExtension` and `UnityExtension.Tests` consistently in the
solution, projects, `justfile`, workflows, scripts, manifest and docs. Generate
a fresh CLSID and update every required manifest/class registration location.

Use a new package identity. Never copy the Unity Store ID, publisher
certificate, PFX, signing secrets, gallery metadata or owner-specific release
values. Debug identity and release/Partner Center identity are separate
decisions; do not invent production credentials.

After copying, remove every unused Unity recipe, script, workflow input,
dependency, document and test. A green build with dead Unity code is not done.

## Phase 2: implement the command

Design direction: **native, single-action, honest state**. Use CmdPal's native
command row, icon, subtitle, keyboard activation and settings surface. No
custom visual theme or motion is needed.

User contract:

- Command: **Turn off displays**.
- Subtitle: `Turn off all displays. Windows and apps keep running.`
- Enter keeps the palette open with `Turning off displays...` and starts one
  asynchronous, cancellable delay inside the active out-of-process command
  invocation. Never use a fire-and-forget timer after returning; CmdPal can
  tear down the extension.
- Starting delay: 500 ms solely to let the activating keystroke finish. This is
  a compatibility starting point, not a verified optimum. Parse and clamp the
  setting to 0-5000 ms. Escape cancels before the send.
- After the delay, send exactly one request, then let the command return and
  close the palette.
- Success wording: `Display-off requested`. Failure wording must state the
  actual failure. Mouse or keyboard input wakes the displays.
- This is off-until-input, not a stateful on/off toggle. Do not add a guessed
  `Turn on displays` action.

Native contract:

- Find the shell with `FindWindowW("Progman", "Program Manager")`; a missing
  handle is a visible error.
- Send `WM_SYSCOMMAND` / `SC_MONITORPOWER`, lParam `2`, with
  `SendMessageTimeoutW` and `SMTO_ABORTIFHUNG`. Do not use blocking
  `SendMessage` or `Thread.Sleep`.
- On a zero return, distinguish timeout/no response from a meaningful nonzero
  Win32 error. Never present error `0` as the cause.
- Make no `SetThreadExecutionState`, `PowerCreateRequest` or `PowerSetRequest`
  call. Do not hold, clear or replace Awake, OpenCode or any other application's
  power requests.
- No sleep, hibernate, lock, logoff, power-plan, registry or lid-action changes.
  No network, telemetry, account data, unrelated file access or elevation.

Windows has no reliable supported display-state query;
`GetDevicePowerState` cannot query a display device. Another app holding
`ES_DISPLAY_REQUIRED`, mouse activity, RDP or a driver can override the
request. Never claim verified hardware state.

## Phase 3: tests and checks

- Table-driven tests for delay parsing and the 0-5000 ms clamp.
- Mock only native I/O. Cover missing Progman, timeout/no response, meaningful
  Win32 failure and successful request. Break each guarded line once to prove
  the new test fails.
- Do not write tests of getters, constructors or library features. Do not claim
  mocked tests prove a physical display turned off.
- After the skeleton exists, run the narrowest relevant checks, then `just
  build`, `just test`, `just check`, `just trim`, `just bundle`, `just versions`
  and `just pins` as applicable. Report every check not run.

## Phase 4: live verification, only with explicit approval

Do not run `just register`, install a package, tag, publish to Store or submit
gallery metadata during scaffolding or implementation without the user's
explicit approval for that phase.

After approval of Debug registration, verify on the ROG with Awake in
`keepDisplayOn: false` mode and OpenCode active:

- The extension survives until the send; no fire-and-forget timer is lost.
- Closing the palette after the send does not immediately wake the displays.
- Both displays turn off while Awake, OpenCode and a test download keep running.
- Mouse and keyboard input wake both displays.
- Escape cancels a pending delay.
- A separate display-holding request can override the command; wording stays
  honest.
- Missing Progman, timeout and Win32 failure produce distinct useful text.
- RDP and Modern Standby remain unclaimed unless separately tested.

## Definition of done

A small self-contained extension with no Unity remnants, fresh identity,
honest request/failure wording, no power-request calls, passing relevant
checks, and an explicitly approved live ROG verification. Publishing is a
separate later decision.
