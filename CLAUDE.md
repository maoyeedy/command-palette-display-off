# Command Palette Display Off

Read `HANDOFF.md` before any work. It is the scope, design and implementation
contract; this file only records the non-negotiable boundaries.

- Scaffold only at handoff. No extension code, build, test or installation has
  happened yet.
- Template reference: `E:/Repos/command-palette-unity` (MIT). Read its repo
  instructions before copying. After copying, this repo's checks must be
  self-contained.
- Target: ROG S3, laptop plus external monitor in Extend mode. No RDP or
  Modern Standby claims without separate verification.
- The command only requests display-off. Never call `SetThreadExecutionState`,
  `PowerCreateRequest` or `PowerSetRequest`; never change sleep, power plans,
  registry, lid actions or another app's requests.
- Do not install or copy `tanchekwei.turn-off-monitor`. Do not use Start >
  Sleep as display-off.
- Never copy PFX files, signing secrets, the Unity Store ID, publisher
  certificate, gallery metadata or Unity domain code.
- No `just register`, package install, tag, Store publish or gallery submission
  without explicit user approval for that phase.
- Conventional Commits, ASCII source and docs, LF line endings. Test changed
  behavior only; mock native I/O and never claim mocked tests prove physical
  display state.
