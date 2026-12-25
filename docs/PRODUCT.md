# Product

Scope and user contract of the DisplayOff Command Palette extension.
The non-negotiable boundaries are also recorded in [CLAUDE.md](../CLAUDE.md).

## What it does

One top-level command in PowerToys Command Palette (CmdPal): **DisplayOff**.
No subtitle; the title carries the meaning on its own.

- Enter keeps the palette open with an inline status `Turning off displays...`
  while a starting delay runs (default 500 ms; setting `delayMs`, parsed and
  clamped to 0-5000 ms; empty or unparseable values fall back to 500) so the
  activating keystroke finishes.
- The delay runs inside the active command invocation on a host background
  thread; the palette stays responsive. Dismissing the palette (Escape or
  focus loss) during the delay cancels the request before anything is sent.
- After the delay the extension sends exactly one `WM_SYSCOMMAND` /
  `SC_MONITORPOWER` (lParam 2 = power off) to the shell window found via
  `FindWindowW("Progman", "Program Manager")`, using `SendMessageTimeoutW`
  with `SMTO_ABORTIFHUNG` and a 2000 ms timeout. The command then returns and
  the palette closes with a toast.

Displays wake on mouse or keyboard input. There is no "turn on" action and
no stateful toggle.

## Wording contract

Success wording is exactly `Display-off requested`: a request was sent, never
a verified hardware state. Failure toasts state the actual failure. Error 0
is never presented as a cause.

| Situation | Toast |
| --- | --- |
| Request sent | `Display-off requested` |
| Shell window (Progman) not found | `Could not find the Windows shell window (Progman); display-off was not requested.` |
| Shell did not respond (timeout; Win32 error 0 or 1460) | `The shell did not respond to the display-off request (timed out); displays were not turned off.` |
| Other nonzero Win32 error | `The display-off request failed with Win32 error <code> (0x<code in hex>); displays were not turned off.` |

## Settings

The extension settings page in CmdPal exposes only the delay text setting
(`delayMs`). It is stored in `settings.json` under the CmdPal extension
settings directory. See [PRIVACY.md](../PRIVACY.md).

## Non-goals and limits

- No toggle, no "turn on", no display-state query (Windows has no reliable
  supported one; `GetDevicePowerState` cannot query a display).
- No interaction with power requests: the extension never calls
  `SetThreadExecutionState`, `PowerCreateRequest` or `PowerSetRequest`, and
  never changes sleep, power plans, registry, lid actions or another app's
  requests. Another app holding `ES_DISPLAY_REQUIRED`, mouse activity, RDP or
  a driver can override the request.
- No network, telemetry, elevation or unrelated file access.
- No DDC/CI: we never probe or write monitor capabilities over DDC/CI.
  PowerToys Power Display
  (https://learn.microsoft.com/en-us/windows/powertoys/power-display) controls
  per-monitor power state over DDC/CI (standby/wake per display, plus a CLI)
  and documents a Windows kernel BSOD risk when probing malformed capability
  strings. Its per-monitor DDC standby is a different mechanism that coexists
  with our shell-wide request; we deliberately stay away from that channel.
- Awake interop: Awake owns execution states via `SetThreadExecutionState`
  (see `Awake/Core/Manager.cs` and `Awake/Core/AwakeStateCalculator.cs` under
  https://github.com/microsoft/PowerToys/tree/main/src/modules/awake). We never
  call it, not even to save or restore state. With Awake `keepDisplayOn: false`
  it holds only `ES_SYSTEM_REQUIRED | ES_CONTINUOUS`, so the machine stays awake
  while our request turns the displays off. With Keep screen on, Awake's
  `ES_DISPLAY_REQUIRED` overrides our request and the displays stay on; the
  wording stays honest either way. Awake holds these requests only while it
  is enabled, so the normal sleep timeout stays in place and is overridden
  while Awake is active; setting sleep to never is unnecessary. Mode and
  Keep screen on reference:
  https://learn.microsoft.com/en-us/windows/powertoys/awake.
- Target: any Windows laptop/desktop in an interactive session, single or
  multi-monitor, Extend or duplicate. Verified live on an ROG S3 laptop plus
  external monitor in Extend mode; the send is OS-level and shell-wide (not
  driver- or vendor-specific), so it is expected to work on other setups, but
  only the ROG configuration is verified. RDP and Modern Standby are not
  claimed without separate verification.

## Related

- [Development](DEVELOPMENT.md)
- [Troubleshooting](TROUBLESHOOTING.md)
- [Publishing](PUBLISHING.md)
