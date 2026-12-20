# Privacy

Short version: the extension reads nothing personal and sends nothing anywhere.

## Data the extension handles

- Reads: only its own settings file, `settings.json` (the `delayMs` value),
  under the Command Palette extension settings directory. No other files, no
  registry, no credentials.
- Writes: only that same `settings.json`, when the delay setting changes.
- Network: none. No telemetry, no accounts, no analytics, no update checks.

## The display-off request

The only outward action is a local Windows message: one `WM_SYSCOMMAND` /
`SC_MONITORPOWER` sent to the local shell window (Progman) so the displays
power off. Nothing leaves the machine; no data is collected or transmitted.

## Scope

See [docs/PRODUCT.md](docs/PRODUCT.md) for the full user contract and
[README.md](README.md) for the quickstart.
