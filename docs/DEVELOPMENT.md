# Development

Repo-specific development notes. Shared prerequisites, daily loop, troubleshooting,
and packaging: [`../../../docs/cmdpal-dev.md`](../../../docs/cmdpal-dev.md).
Dependency rules: [`../../../docs/dependency-rules.md`](../../../docs/dependency-rules.md).
Boundaries: [`../CLAUDE.md`](../CLAUDE.md). Product contract: [PRODUCT.md](PRODUCT.md).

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

- The monitor mark is the repo's own artwork: root `icon.svg` mirrors the geometry in `scripts/Generate-Assets.ps1`, which renders the package tiles and `Assets/AppIcon.png` (the provider and command icon).
- Never commit or ship Microsoft/PowerToys/CmdPal logo artwork; the MIT license covers code, not trademarks.
- `AppListEntry="none"` in `Package.appxmanifest` keeps the COM host package out of the Start/CmdPal app list so it never ranks above the command in search; re-run `just register` after manifest changes.
- Read upstream source via the farm's `upstreams/powertoys/` sparse checkout.
