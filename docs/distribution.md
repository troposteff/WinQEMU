# Distributing WinQEMU

How WinQEMU is packaged, signed, released and updated, and what moving to a trusted signature, the Microsoft Store or
WinGet would take. For users, the README covers installing, updating and uninstalling.

The [validation strategy](TESTING.md) (§8) sets the milestones and the order of a release, standard and confidential,
and this document must stay consistent with it. Where the procedures below do not meet it yet, the gap is tracked in the
[gap register](GAP-REGISTER.md): pre-release checks before the Store submission (GAP-013), Store submission with
deferred manual publication (GAP-035), match between a certified package and the published sources (GAP-036), and
response to a regression after a release (GAP-037).

## Channels

- **Microsoft Store** (product `9NTWD738Z396`): where WinQEMU is built for, signed and updated. See
  [Microsoft Store](#microsoft-store).
- **GitHub releases of the Store's package** (from 2026.1.4): the `.msix` the Store signed and its offline licence,
  as [NanaZip](https://github.com/M2Team/NanaZip/releases) does. See
  [GitHub releases of the Store package](#github-releases-of-the-store-package).
- **The self-signed GitHub channel is retired.** The three betas published there (`2026.0.1_beta` to `2026.0.3_beta`)
  were deleted on 2026-11-07, and their Git tags with them. Its tooling is kept, unused: `tools/Build-Package.ps1`,
  `Install-WinQEMU.ps1`, the `.appinstaller`. The sections that describe it (Self-signed releases, Signing outside the
  Store) say how it worked.

## Releasing a version

The steps below are the standard path as practised today ([validation strategy](TESTING.md) §8.2). A fix for a
vulnerability that is not disclosed yet follows the confidential path of §8.3 and [`SECURITY.md`](../SECURITY.md).

All from the author's PC, in this order:

1. **Prepare.** Raise `Version` in `WinQEMU/Package.appxmanifest` (Windows only updates to a higher version), write the
   "What's new" sections of `packaging/store/listing.en.md` and `listing.fr.md`, in a pull request merged into `main`
   (`main` is protected: no direct push).
2. **Submit to the Store.** `pwsh ./tools/Publish-Store.ps1`: builds the Store package, uploads a draft, sends it to
   certification on "yes" ([Store updates](#store-updates-toolspublish-storeps1)).
3. **Wait for certification.** Partner Center sends an email; meanwhile `msstore submission status 9NTWD738Z396`, or
   `-Wait` on the script. Certification can take hours, publication a few more.
4. **Release on GitHub.** Once the Store serves the new version: `pwsh ./tools/New-GitHubRelease.ps1`, check
   `notes.md`, then run the `gh release create` command it prints
   ([GitHub releases of the Store package](#github-releases-of-the-store-package)).

The GitHub release is tagged on the commit checked out when it is prepared: keep it the one the Store package was built
from, or a later one that only changes documentation or scripts. `New-GitHubRelease.ps1` refuses a checkout whose
application sources differ from the commit that set the version.

## Packaging

- **One MSIX for x64**, built by `tools/Build-Package.ps1` (`dotnet publish -c Release` with
  `GenerateAppxPackageOnBuild`). The Windows App SDK is inside the package (`WindowsAppSDKSelfContained`): a PC needs
  nothing else but QEMU. Never trimmed (`PublishTrimmed` false): bindings and the JSON settings use reflection.
- **QEMU is never in the package**, nor downloaded: WinQEMU finds an installed QEMU and says how to install one (the
  readiness assistant). The TAP-Windows installer (OpenVPN, GPLv2) is bundled for internal virtual networks; its source and
  hash are in `WinQEMU/Assets/Drivers/README.txt`.
- **Identity**: `Name` `cfde84db-a7f2-4241-ae31-4fd9bc34967b`, `Publisher` `CN=troposteff`. Windows keys everything on
  the identity: settings (`%LOCALAPPDATA%\Packages\<family name>\LocalCache\Local\WinQEMU\settings.json`), the startup task,
  the `winqemu` alias. Changing either part makes **another application** (see Changing the identity).
- **Capabilities**: `runFullTrust` (a WinUI 3 desktop app runs at medium integrity; needed for QEMU, the named pipes, the
  console's window reparenting) and `microphone` (QEMU runs in the package's name; asked for only for machines given the
  microphone). `systemAIModels`, left over from the project template and never used, was removed in 2026.0.3.

## Versions

`2026.0.1_beta`, `2026.0.2_beta`… while features are developed, then `2026.1.0` for the release. MSIX takes four numbers
and nothing else, so the manifest says `2026.0.1.0`; the suffix exists only in what people read: the settings
(`WinQEMU.Core.AppVersion`), the file name, the Git tag and the release title. A minor version of 0 is a beta.
`tools/Get-WinQemuVersion.ps1` applies the same rule for the scripts and the release workflow.

Raise `Version` in `WinQEMU/Package.appxmanifest` for each release: Windows only updates to a higher version, and refuses to
register a changed manifest under the same one.

## GitHub releases of the Store package

For each version the Store has published, once certified:

1. `pwsh ./tools/New-GitHubRelease.ps1` downloads the package and its licence from the Store (`winget download`), checks
   that the Store serves the manifest's version and that the package is signed by the Store, and writes
   `artifacts\github\v<version>\`: `WinQEMU_<version>_x64.msix`, `WinQEMU_<version>_License.xml`, `SHA256SUMS.txt`
   and `notes.md` (the "What's new" of `listing.en.md`, how to install, the hashes).
2. It publishes nothing: it prints the `gh release create` command, tag on the current commit (pushed first), marked
   latest. Pushing the tag runs Release check.

It stops before downloading if the application's sources (`WinQEMU`, `WinQEMU.Core`, `WinQEMU.Cli`) have changed since
the commit that set the manifest's version, or if the current commit is not pushed: the tag would name sources the
Store package was not built from.

- **Offline licensing** must be on in Partner Center (Pricing and availability), and the licence needs an Entra account
  that is Global, User or License Administrator of the author's tenant: winget asks for the sign-in if needed.
- **The licence is what makes the package start without the Store.** Checked in Windows Sandbox (which has no Store):
  `Add-AppxPackage` of the package alone installs it, but WinQEMU does not start ("This app can't open", `0x87E10BC6`);
  `Add-AppxProvisionedPackage -PackagePath … -LicensePath …` (administrator) installs it and WinQEMU starts.
  **A PC with the Store does not need it**, as NanaZip says: checked on 09/12/2026 in a Windows 11 virtual machine (Store
  present, local account without a Microsoft account, WinQEMU never installed), the 2026.1.7 release's package installed
  by `Add-AppxPackage` without its licence starts. The READMEs and release notes give both ways.
- **Same identity as the Store's**: one application, whichever way it came; its settings are shared.
- The licence carries the requesting tenant's identifier (`RequestorID`). NanaZip publishes its own the same way.
- The App Developer Agreement (8.11) is non-exclusive and leaves the customer licence to the developer (GPL-3.0 here);
  it says nothing about republishing the Store's package or its offline licence.

## Self-signed releases (retired)

The channel used for the 2026.0.x betas, kept for reference:

1. Raise the version in the manifest; commit it on `main`.
2. `pwsh ./tools/Build-Package.ps1`: builds and signs the package with the certificate in the author's store, and writes
   `artifacts\v<version>\`: the `.msix`, `WinQEMU.cer`, `Install-WinQEMU.ps1`, `SHA256SUMS.txt`, and for a release (not a
   beta) `WinQEMU.appinstaller`. It prints the `gh release create` command.
3. Tag and publish: betas with `--prerelease`, a release with `--latest`. Pushing the tag runs **Release check**
   (`.github/workflows/release-check.yml`): the tag must be the manifest's version, the tests must pass, and the tagged
   sources must build into a package, kept 30 days as an unsigned artifact.
4. Install the published package on a clean machine (Windows Sandbox works: it starts without QEMU and without the
   certificate) and on a PC with the previous version, to check the update keeps the settings and the machines.

The workflow signs and publishes nothing, with a read-only token: a tag pushed by anyone with write access cannot produce a
signed build. Signing stays where the key is.

### Betas and releases

| | Beta (`2026.0.x_beta`) | Release (from `2026.1.0`) |
|---|---|---|
| GitHub | Pre-release | Release, marked latest |
| `.appinstaller` | none | at `releases/latest/download/WinQEMU.appinstaller` |
| Updates | by hand, from each `.msix` | Windows checks at each start and updates in the background |

GitHub's `latest` never points at a pre-release, which is why betas have no App Installer file: it would name a package
that `latest` does not serve. A PC installed from the `.appinstaller` keeps that address and follows each release; one
installed from a `.msix` updates when a newer `.msix` is installed. Either way an update is in place: settings and machines
are kept.

**Withdrawing a release**: deleting it makes `latest` the previous release again, whose `.appinstaller` names an older
version; App Installer never downgrades, so PCs that took the withdrawn one keep it. Fix forward: publish a higher version.
Never reuse a version number for different contents.

## Signing outside the Store, and the trust it asks for

The Store signs its own package, the one GitHub releases now carry. The retired self-signed package was signed by a self-signed certificate, `CN=troposteff` (5 years, in the author's personal store; public part in
`packaging/WinQEMU.cer`). Windows installs it only once the certificate is trusted, so `Install-WinQEMU.ps1`, run as
administrator:

1. checks the package against `SHA256SUMS.txt` when present, and that the package is signed by the very `WinQEMU.cer` it is
   about to trust;
2. imports the certificate into the PC's **Trusted People** store, not as a root authority: it lets Windows install
   packages it signed, it does not make it trusted for anything else (TLS, drivers, other code);
3. installs the package.

Administrator rights are needed for step 2 only. The private key never leaves the author's PC and is in no repository and
no CI secret.

### Smart App Control

On a PC where Smart App Control is on (enforcement mode), the package installs but **WinQEMU does not start**: seen on a
test PC. Smart App Control runs only code that Microsoft's cloud service knows, or that is signed by a certificate
authority of Microsoft's Trusted Root Program; a self-signed certificate in Trusted People does not count. Nothing on
WinQEMU's side can change that short of a trusted signature (below); the user's only other way is to turn Smart App
Control off, their decision.

QEMU may be refused there too, whatever WinQEMU's signature: the qemu.weilnetz.de build checked here (11.1) has its `.exe`
files signed by a certificate that expired in December 2023, without a valid timestamp, and its DLLs unsigned. Not
verified on a Smart App Control PC yet.

### GitHub secrets

None are needed today. If signing is ever moved into GitHub Actions (with a CI-friendly signing service, below, or a
certificate file), the safe shape is:

- a dedicated workflow on tags only, with `permissions: contents: write` for that job alone;
- the secrets in a GitHub **environment** (`release`) with **required reviewers**, so a pushed tag waits for the author's
  approval before any secret is readable;
- a repository rule protecting `v*` tags, so only maintainers can create them.

These are repository settings: the author's to make.

## Towards a trusted signature

A signature from a public authority removes the certificate import entirely, and lets WinQEMU start under Smart App
Control. Options, as of October 2026:

| Option | Cost | Notes |
|---|---|---|
| Microsoft Store | free for individuals | The Store re-signs the package with its own identity. Separate application (see below). |
| SignPath Foundation | free for open source | OSI licence (GPL-3.0 qualifies), public repository, automated builds through their CI integration, a published signing policy. **The certificate is in SignPath Foundation's name**: the manifest's `Publisher` must change to it. |
| Azure Artifact Signing (formerly Trusted Signing) | about 10 USD a month | Individuals must be in the United States or Canada: not available to this project's author. |
| A commercial OV certificate | about 200–500 USD a year | Publisher in the author's name; key on a hardware token or a cloud HSM. |

Any of them changes the `Publisher`, so the identity, so it is a migration, not an update.

### Changing the identity

Windows treats a package with another `Name` or `Publisher` as another application: it installs side by side, with empty
settings, its own startup task, and its own `winqemu` alias (the newest registered wins). It happened once, when the
publisher became `CN=troposteff` (version 1.1). What it takes:

1. Install the new package; do not remove the old one yet.
2. Copy `settings.json` from the old family's `LocalCache\Local\WinQEMU` to the new one's (the library folder, the virtual
   networks, the folders of the library, the preferences). The machines themselves stay where they are: their folders are
   not in the package and are not touched.
3. Turn « start at sign-in » on again in the new one if it was.
4. Remove the old package (`Remove-AppxPackage`), which deletes its own settings copy only.

Done by hand once. Step 2 is now automatic towards any other identity (the Store's): at its first start, a WinQEMU that has
no settings yet copies the GitHub installation's (`WinQEMU.Core.Services.SettingsImport`, by its family name
`cfde84db-…_6swaqgnpzyjaw`), then says so and asks for the GitHub installation to be uninstalled, so that a single WinQEMU
drives the machines. The source is copied, never moved. Checked with a package of a test identity: library, folders and
virtual networks taken over, the GitHub installation's file unchanged.

## Microsoft Store

Published (product `9NTWD738Z396`); the first submission was made by hand. The Store signs the package, so WinQEMU then starts under Smart
App Control, needs no certificate on users' PCs, and is updated by the Store. What is ready, in `packaging/store/`:

- **The package**: `pwsh ./tools/Build-StorePackage.ps1` writes an unsigned `.msix` with the Store identity, read from
  `packaging/store/identity.json` (`Name`, `Publisher`, `PublisherDisplayName`, from Partner Center, Product identity,
  once the name is reserved). `Package.appxmanifest` keeps the GitHub identity; the build is given a copy
  (`WinQemuStoreManifest`). Built and run with a test identity: it installs beside the GitHub package, takes its settings
  over, and carries no driver installer.
- **No bundled driver**: Store policy 10.2.4 generally refuses a dependency on a non-Microsoft driver. The Store build
  leaves the TAP-Windows installer out (`WinQemuStore`); creating an internal network then points the user at OpenVPN's
  installer, as an external network points at Npcap's (`TapDriver.IsBundled`). Both drivers serve optional features and
  are declared in the certification notes.
- **The listing**, English and French (`listing.en.md`, `listing.fr.md`): the QEMU dependency stated at the beginning of
  the description (policy 10.2.4), **without a download link or command** (policy 10.1.5: the metadata must not promote
  acquiring software outside the Store; 2026.1.8 was refused for the link to QEMU), and no word on the drivers of the
  optional networks (10.1.5 excludes non-Microsoft drivers from what an app may lead users to acquire). Guest drivers are
  called "guest tools": "with its drivers" in the 2026.1.8 release notes read as drivers on the host.
- **The certification notes** (`certification-notes.md`): why `runFullTrust`, what runs elevated and when, the optional
  drivers, the microphone, how to test. **Not part of the submission**: the notes go on a page of the product,
  Additional Testing Info (linked from Submission options), pasted there by the author; the runFullTrust justification
  goes in Submission options, and was empty in the submission `Publish-Store.ps1` made for 2026.1.8. The script sets
  neither, and lists both to check before it asks to submit.
- **The privacy policy** ([`PRIVACY.md`](../PRIVACY.md)), required by the microphone capability: WinQEMU collects nothing.

Done by the author in Partner Center: the account, the name reservation, `identity.json`, age rating, markets, price
(free), screenshots (`docs/images`). Betas, if any again, would go to a package flight (a private audience) rather than
to GitHub.

### Offline licensing (download for organizations)

"Allow organization-managed (offline) licensing and distribution for organizations", in the submission's Pricing and
availability, was turned on in November 2026 (2026.1.4 resubmitted with it). Without it, `winget download --id
9NTWD738Z396 -s msstore` answers that the package does not support download. With it, an organization's administrator
(Entra role Global, User or License Administrator) can download the Store-signed `.msix` and an offline licence, to
install WinQEMU on its PCs without the Store.

That package carries the **Store identity**, not the GitHub one: it is the Store application, not a way to restore a
GitHub channel. Whether it may be republished publicly (on GitHub, say) has not been checked; the option is described
as distribution for organizations.

Not needed for the Store: `WinQEMU.appinstaller`, `Install-WinQEMU.ps1`, the certificate, `SHA256SUMS.txt`.

### Store updates (`tools/Publish-Store.ps1`)

Published as product `9NTWD738Z396`. Each new version, from the author's PC: raise `Version` in `Package.appxmanifest`,
write the "What's new" sections of `listing.en.md` and `listing.fr.md`, then `pwsh ./tools/Publish-Store.ps1`. It checks that
nothing is pending and that the version is higher than the Store's, builds the package, uploads it into a **draft**
(`msstore publish --noCommit`), sets the release notes, description and features from the listings, marks the previous
package for removal, shows the draft, and sends it to certification only on "yes". `-RolloutPercentage` for a gradual rollout, `-Wait` to follow certification.

- **The Microsoft Store Developer CLI** (`winget install "Microsoft Store Developer CLI"`, preview) signs in as an Entra
  application of the author's tenant, created in Partner Center (Account settings, User management, Microsoft Entra
  applications), role Developer. Configured once with `msstore reconfigure --tenantId … --sellerId … --clientId …
  --clientSecret …`, the secret read into a variable rather than typed on the command line: `msstore` keeps it in the
  Credential Manager. Run without arguments, `reconfigure` asks for a user sign-in instead, which refuses personal
  Microsoft accounts.
- **Not in GitHub Actions**, on purpose: the key stays on the author's PC, as the signing key does.
- The rest of the listing (short description, search terms, screenshots) is carried over from the published submission;
  change it in Partner Center.
- **First run for 2026.1.4**: the role Developer was enough to submit, and `msstore publish` took the `.msix` path as it
  was. The draft keeps the uploaded package as "PendingUpload", without a version, until the Store has processed it: the
  script recognises it by its file name. A run stopped after the upload takes that draft up again without uploading, **only
  with `-Resume`**: without it the script refuses, since a package rebuilt meanwhile (a fix without a new version) would
  have been left out and the old one submitted.
- **Built from the version commit only** (`tools/Assert-SourcesAtVersion.ps1`, used by `Build-StorePackage.ps1` and
  `New-GitHubRelease.ps1`): the application's sources (WinQEMU, WinQEMU.Core, WinQEMU.Cli) must be committed and unchanged
  since the commit that set the version, or the Store would certify code no commit holds and the GitHub release would tag
  other sources. The built commit is written to `artifacts\store\v<version>\build.json`; `Publish-Store.ps1 -SkipBuild`
  refuses a package whose application has changed since.
- **Published sources = certified sources** (`tools/Assert-PackageSources.ps1`, GAP-036): `New-GitHubRelease.ps1` takes the
  built commit from `build.json` (or `-BuiltCommit` on a PC without it) and refuses unless the current commit holds the
  same application sources, compared file by file in the Git trees (WinQEMU, WinQEMU.Core, WinQEMU.Cli, `.gitattributes`
  and root build files). Identifiers may differ, as after a squash merge or for a branch prepared elsewhere
  ([validation strategy](TESTING.md) §8.4); the built commit must be fetched into the clone.
- **Built, submitted and certified package** (GAP-036): `build.json` also records the .NET SDK, the packages NuGet restored
  for the application (by their SHA-512, listed in `build-inputs.txt`) and the package's SHA-256; `Publish-Store.ps1`
  uploads only that package and records it in `submitted.json`; `New-GitHubRelease.ps1` requires the package the Store
  serves to be that one, apart from what the Store's signing adds (`tools/Compare-CertifiedPackage.ps1`: signature,
  catalog, block map, content types, the manifest's `PhoneIdentity`; every other file identical). On another PC, give the
  submitted package with `-SubmittedPackage`.
- `New-GitHubRelease.ps1` reads the downloaded package's own manifest (name, publisher, version against `identity.json`),
  requires the signer to be that publisher, and refuses when the tag already exists on GitHub at another commit (`gh release
  create` would ignore `--target` and attach the release there).

## WinGet

Not submitted. The community repository installs each new package in a validation sandbox; a self-signed MSIX does not
install there, nor on any PC without the certificate. Two ways, once one exists:

- **From the Store**: `winget install` by the Store product id (the `msstore` source); nothing to maintain in winget-pkgs.
- **From GitHub Releases with a trusted signature**: a manifest in `microsoft/winget-pkgs`, `manifests/t/troposteff/WinQEMU/<version>/`,
  pointing at the release's `.msix`, with its SHA-256 (from `SHA256SUMS.txt`) and its `PackageFamilyName`, for each stable
  release (`wingetcreate update` produces it). Betas would stay out of it.

## Manual checks

What the tests cannot run, before a release:

- **Fresh install**: Windows Sandbox, no QEMU: install the package (from the Store once published, or `Install-WinQEMU.ps1`
  as administrator for a self-signed one); WinQEMU starts, opens the readiness assistant (QEMU missing), `winqemu help`
  answers.
- **Update**: on a PC with the previous version and some machines: install the new package; the library, the settings and
  the machines are all there, the version in the settings is the new one.
- **Without acceleration**: on a PC (or a VM with nested virtualisation) where Windows Hypervisor Platform is off: the
  assistant says so and offers to enable it (one UAC prompt, then a restart); a machine on "Automatic" starts in emulation
  instead of failing.
- **Altered download** (GitHub package only): change a byte of the `.msix`: `Install-WinQEMU.ps1` refuses it before
  trusting anything.
