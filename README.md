# Display Off

![icon](icon.svg)

Turn off all displays from [PowerToys Command Palette](https://github.com/microsoft/PowerToys). Windows and apps keep running; move the mouse or press a key to wake them.

One command: **Turn off displays**. No toggle, no "turn on", no state.

## Install

No Store build. Clone, then:

```
just register
```

Requires [PowerToys](https://learn.microsoft.com/en-us/windows/powertoys/) with Command Palette enabled, the .NET SDK, and Developer Mode. See [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md) for the full setup.

## Docs

- [docs/PRODUCT.md](docs/PRODUCT.md) - what it does and does not do
- [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md) - build, test, project map
- [PRIVACY.md](PRIVACY.md) - what it reads and writes

License: MIT. Skeleton derives from [command-palette-unity](https://github.com/maoyeedy/command-palette-unity) (MIT, (c) 2025 Yidi Mao).
