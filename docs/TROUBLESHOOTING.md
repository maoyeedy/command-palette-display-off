# Troubleshooting

## Extension not visible in Command Palette

- The extension must be registered for the current user: `just register`
  (Debug build + `Add-AppxPackage -Register` + CmdPal reload). This recipe
  requires explicit approval; never run it unasked.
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

## Live verification

Not yet performed; requires explicit approval of a Debug registration.
After approval, verify on the ROG S3 (Awake mode, `keepDisplayOn: false`,
OpenCode active):

- The extension survives until the send; no fire-and-forget timer is lost.
- Closing the palette after the send does not immediately wake the displays.
- Both displays turn off while Awake, OpenCode and a test download keep running.
- Mouse and keyboard input wake both displays.
- Escape cancels a pending delay.
- A separate display-holding request can override the command; the wording
  stays honest.
- Missing Progman, timeout and Win32 failure produce distinct useful text.
- Elevated `powercfg /requests` still shows Awake's SYSTEM request after our
  send: the machine stays awake, only the displays turn off.
- With Awake Keep screen on (`keepDisplayOn: true`), the displays stay on
  (`ES_DISPLAY_REQUIRED` overrides the request) and the wording stays honest.
- RDP and Modern Standby remain unclaimed unless separately tested.

## Related

- [Development](DEVELOPMENT.md)
- [Product contract](PRODUCT.md)
- [Publishing](PUBLISHING.md)
