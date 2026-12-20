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

## Automated release pipeline

`.github/workflows/release-msix.yml` (ported from the unity extension) runs on
`v*` tags and on manual dispatch (dry run): it validates versions, checks the
PowerToys pins, builds the x64+arm64 bundle, signs it, verifies the signature,
uploads the artifact and creates the GitHub Release. A `store-publish` job
publishes to the Store via the msstore CLI, but only when the repo variable
`STORE_PUBLISH` is `true`, on tags, behind the `microsoft-store` environment
(put required reviewers on it to gate each submission).

Required repo configuration before the first tag:

- Secrets `MSIX_PFX_BASE64` + `MSIX_PFX_PASSWORD`: this product's own signing
  PFX (base64) and its password. The certificate subject must equal the
  manifest `Publisher`; never copy another product's PFX.
- Secrets `PARTNER_CENTER_TENANT_ID`, `PARTNER_CENTER_SELLER_ID`,
  `PARTNER_CENTER_CLIENT_ID`, `PARTNER_CENTER_CLIENT_SECRET`: the Partner
  Center account / AAD app registration values (account-level, same values as
  the unity repo; GitHub secrets are write-only, so re-enter them here).
- Variable `STORE_PRODUCT_ID`: the product ID from the Partner Center name
  reservation (do not invent one).
- Variable `STORE_PUBLISH`: leave unset until the Store submission is approved.

## Approval gates

Tagging, Store submission and gallery submission require explicit user
approval for that phase. `just register`, package installs and live
display-off verification also require approval. See
[TROUBLESHOOTING.md](TROUBLESHOOTING.md#live-verification) for the pending
live-verification checklist and [PRODUCT.md](PRODUCT.md) for the product
contract.
