# Troubleshooting

## Extension not visible in Command Palette

- The extension must be registered for the current user: `just register`
  (Debug build + `Add-AppxPackage -Register` + CmdPal reload). Run it
  after code changes so CmdPal picks up the latest build.
- Command Palette must be running with "Enable external command links" on;
  `just register` sends `x-cmdpal://reload` when it is running.
- After a remove/re-register, the old provider can linger in CmdPal's list
  until it reloads; wait a few seconds and reload again.

## Changes not showing up

- `just register` rebuilds and reloads the extension.
- `MSB3021` / `MSB3027`: bin/ is locked by the running extension process.
  Build into another directory with `just build <dir>`; never kill the
  process to free the lock.

## NETSDK1094 after identity or publish-profile changes

Stale bin/obj state. Run `just clean` (removes bin, obj and AppPackages),
then rebuild.

## APPX0101 signing errors

The dev identity is a placeholder (`CN=CommandPaletteDisplayOff-Dev`) and
debug builds use a temporary certificate. A real signing failure usually
means the publisher does not match the manifest; see
[PUBLISHING.md](PUBLISHING.md).

## Known trim warnings

`IL2081` / `IL2104` from CsWinRT are known and kept out of errors
(`WarningsNotAsErrors` in the csproj). `just trim` passes
`-p:SuppressSdkNoise=false` to surface them.

## Registered appx appears above the command in CmdPal search

Fixed by `AppListEntry="none"` on `uap:VisualElements` in `Package.appxmanifest`
(the package is a COM host, not a launchable app). Re-run `just register`
after manifest changes; until then the old registration still shows the app row.

## Displays never turn off while Awake is on

Expected when Awake "Keep screen on" is enabled: Awake then also holds
`ES_DISPLAY_REQUIRED`, which overrides both the display timeout and our
request. Check PowerToys > Settings > Awake > Keep screen on and the tray
toggle. To see what Windows sees, run `powercfg /requests` from an elevated
prompt: `DISPLAY:` should list no requests, while `SYSTEM:` may list
`PowerToys.Awake.exe` plus driver requests such as an active audio stream.

Two caveats seen live:

- Awake launched from the command line defaults `--display-on` to true
  regardless of the settings file (PowerToys issue #41738). Launch it through
  PowerToys (`--use-pt-config`) or pass the display-off flag so
  `keepDisplayOn: false` applies.
- The PC sleeping is the opposite failure: it means Awake is off or exited.
  Its SYSTEM request only exists while Awake is active. The normal sleep
  timeout can stay enabled - Awake overrides it while running, so there is
  no need to set sleep to never.

## Live verification

Partly performed on the ROG (native send path, no registration): two probes
invoked the built extension's real `DisplayOffRequest.Send` via reflection on
the Debug assembly. Both returned `Success` / `Display-off requested`; both
displays turned off (laptop panel first, then the external monitor) and woke on
a synthetic 1px cursor nudge. Elevated `powercfg /requests` before and after
were identical: the send adds no power requests and removes none, and Awake's
and opencode-desktop's SYSTEM requests survived - the machine and the agent
session stayed awake throughout. Dev registration (`just register`) has since
been completed on the ROG: the command lists in CmdPal with the correct title,
subtitle and icon, and invoking it works.

Still pending joint verification in the palette (registration is done):

- The inline `Turning off displays...` status and the starting delay inside
  the active invocation; no fire-and-forget timer is lost.
- Escape cancels a pending delay.
- Closing the palette after the send does not immediately wake the displays.
- Toast wording in CmdPal; exactly one send per invocation (host invoke lock).
- Both displays turn off while Awake, OpenCode and a test download keep running.
- Missing Progman, timeout and Win32 failure produce distinct useful text
  (unit-tested with mocks only so far).
- A separate display-holding request (for example Firefox playing audio)
  overrides the command and the wording stays honest (not yet observed live).
- With Awake Keep screen on (`keepDisplayOn: true`), the displays stay on
  (`ES_DISPLAY_REQUIRED` overrides the request) and the wording stays honest.
- RDP and Modern Standby remain unclaimed unless separately tested.

## Related

- [Development](DEVELOPMENT.md)
- [Product contract](PRODUCT.md)
- [Publishing](PUBLISHING.md)
