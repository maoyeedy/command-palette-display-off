# Display Off for Command Palette

A [PowerToys Command Palette](https://github.com/microsoft/PowerToys) extension
that turns off all displays on demand. One top-level command: **Turn off displays**.

Windows and apps keep running; mouse or keyboard input wakes the displays again.
There is no stateful toggle and no "turn on" action.

## Honest state

The success toast says `Display-off requested`: a request was sent to the
Windows shell, never a verified hardware state. Another app holding a
display-required power request, input activity, RDP or a driver can override
the request. See [docs/PRODUCT.md](docs/PRODUCT.md) for the full contract,
including the [wording table](docs/PRODUCT.md#wording-contract).

## Quickstart (development)

```
just build   # Debug x64 build
just test    # unit tests (all native I/O mocked)
just check   # formatting + pre-commit checks
```

Prerequisites and the daily loop: [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md).

## Documentation

- [docs/PRODUCT.md](docs/PRODUCT.md) - scope and user contract
- [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md) - prerequisites, dev loop, project map
- [docs/DEPENDENCIES.md](docs/DEPENDENCIES.md) - package versions and pinning rules
- [docs/TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md) - common problems
- [docs/PUBLISHING.md](docs/PUBLISHING.md) - packaging and release identity
- [PRIVACY.md](PRIVACY.md) - what the extension reads and writes

License: MIT, see [LICENSE.md](LICENSE.md). The COM/MSIX/build skeleton derives
from [command-palette-unity](https://github.com/maoyeedy/command-palette-unity)
(MIT, (c) 2025 Yidi Mao); the notice is preserved in [LICENSE.md](LICENSE.md).
