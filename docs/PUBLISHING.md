# Publishing

## Building the package

`just bundle` produces an unsigned x64+arm64 MSIX bundle in `AppPackages/`
(same build as the CI bundle job). The bundle is intentionally unsigned; see
signing below.

## Dev identity vs release identity

The current package identity is a dev placeholder:

- Name: `CommandPalette.DisplayOff`
- Publisher: `CN=CommandPaletteDisplayOff-Dev`
- Version: `0.1.0` (manifest `0.1.0.0`; keep them in agreement - `just versions`)

Debug builds append `.Debug` to the package name and ` (Dev)` to the display
name. No Store ID exists yet; do not invent one.

A Store submission needs a real Partner Center identity: a reserved package
name, a publisher certificate matching the manifest `Publisher`, and the
Partner Center values written into the csproj and `Package.appxmanifest`.
Never reuse another product's identity, PFX, Store ID, publisher certificate
or gallery metadata.

## Signing

Debug/dev registration uses a temporary certificate generated at build
(`GenerateTemporaryStoreCertificate`). Release and Store packages must be
signed with the publisher certificate from Partner Center; the bundle from
`just bundle` is unsigned (`AppxPackageSigningEnabled=false`).

## Approval gates

Tagging, Store submission and gallery submission require explicit user
approval for that phase. `just register`, package installs and live
display-off verification also require approval. See
[TROUBLESHOOTING.md](TROUBLESHOOTING.md#live-verification) for the pending
live-verification checklist and [PRODUCT.md](PRODUCT.md) for the product
contract.
