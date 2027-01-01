# Publishing

## Building the package

`just bundle` produces an unsigned x64+arm64 MSIX bundle in `AppPackages/`
(same build as the CI bundle job). The bundle is intentionally unsigned; see
signing below.

## Package identity

The package identity is the real Partner Center one (name reserved
2026-12-20, one word because "Display Off" with a space is taken on the
Store):

- Name: `YidiMao.DisplayOff`
- Publisher: `CN=14082027-D5E5-4961-AD08-D8C58587DB71` (account-level; the
  same signing cert signs the unity product too)
- PublisherDisplayName: `Yidi Mao`
- Store ID: `9NR0JTCL82BF` (repo variable `STORE_PRODUCT_ID` is set)
- Version: `0.1.0` (manifest `0.1.0.0`; keep them in agreement - `just versions`)

Debug builds append `.Debug` to the package name and ` (Dev)` to the display
name. The reservation must be submitted to the Store within 3 months of
2026-12-20 or the name is lost.

Never reuse another account's identity, PFX, Store ID, publisher certificate
or gallery metadata; sharing the account-level publisher cert with the unity
product is by design (same publisher CN).

## Signing

Debug/dev registration uses a temporary certificate generated at build
(`GenerateTemporaryStoreCertificate`). Release and Store packages must be
signed with the publisher certificate from Partner Center; the bundle from
`just bundle` is unsigned (`AppxPackageSigningEnabled=false`).

## Automated release pipeline

`.github/workflows/release-msix.yml` is a thin caller for the shared
reusable workflow in the public `maoyeedy/cmdpal-workflows` repo
(`.github/workflows/release-msix.yml@main`; public callers cannot call
workflows in private repos, hence the dedicated public repo; per-product
values are caller inputs). It runs on
`v*` tags, and as a dry run on manual dispatch and on PRs that change
`ci.yml` or `release-msix.yml` (not from forks or Dependabot): it runs the CI
gate, validates versions, checks the PowerToys pins, builds the x64+arm64
bundle, signs it, verifies the signature and uploads the artifact; only a tag
push creates the GitHub Release. A `store-publish` job
publishes to the Store via the msstore CLI, but only when the repo variable
`STORE_PUBLISH` is `true`, on tags, behind the `microsoft-store` environment
(put required reviewers on it to gate each submission). That job is for
UPDATE submissions only: Microsoft requires the FIRST publication of an app
to go through the Partner Center web UI (the CLI cannot complete a first
publication or upload packages to a web-created draft), so `STORE_PUBLISH`
stays unset until the app is live and updates are approved.

Required repo configuration before the first tag:

- Secrets `MSIX_PFX_BASE64` + `MSIX_PFX_PASSWORD`: this product's own signing
  PFX (base64) and its password. The certificate subject must equal the
  manifest `Publisher`; never copy another product's PFX.
- Secrets `PARTNER_CENTER_TENANT_ID`, `PARTNER_CENTER_SELLER_ID`,
  `PARTNER_CENTER_CLIENT_ID`, `PARTNER_CENTER_CLIENT_SECRET`: the Partner
  Center account / AAD app registration values (account-level, same values as
  the unity repo; GitHub secrets are write-only, so re-enter them here).
- Variable `STORE_PRODUCT_ID`: set to `9NR0JTCL82BF` (the reserved product ID).
- Variable `STORE_PUBLISH`: leave unset; the first submission went through
  the Partner Center web UI (see below) and the CLI store-publish job is
  only for post-launch updates.

## Store submission record

- 2026-12-20: name DisplayOff reserved (Store ID `9NR0JTCL82BF`); identity
  written into csproj/manifest (PR #9).
- 2026-12-21: first submission (submission id 1152921505702778110) filled
  and submitted via the Partner Center web UI - Store listing, Properties
  (privacy policy URL = this repo's PRIVACY.md on GitHub), Pricing (Free,
  worldwide), IARC age ratings (ESRB Everyone / PEGI 3), and the signed
  0.1.0.0 x64+arm64 bundle uploaded through the Packages page. Submitted for
  certification; status tracked with `msstore submission status
  9NR0JTCL82BF` (PreProcessing -> Certification -> Publishing, then live at
  https://apps.microsoft.com/detail/9NR0JTCL82BF).
- Post-launch updates (v0.1.1+): msstore CLI or the CI store-publish job
  (free products only) - no web UI needed. The reusable agent-facing
  runbook lives in the farm repo at `submissions/README.md`; per-product
  status at `submissions/display-off/NOTES.md`.

## Approval gates

Tagging, Store submission and gallery submission require explicit user
approval for that phase. Package installs and live display-off
verification also require approval. `just register` is routine after
code changes so CmdPal picks up the latest build. See
[TROUBLESHOOTING.md](TROUBLESHOOTING.md#live-verification) for the pending
live-verification checklist and [PRODUCT.md](PRODUCT.md) for the product
contract.
