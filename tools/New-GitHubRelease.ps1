#Requires -Version 7
<#
.SYNOPSIS
    Prepares the GitHub release of the version published on the Microsoft Store: the Store-signed package, its offline
    licence, their SHA-256 and the release notes. Publishes nothing: it prints the gh command to run once checked.

.DESCRIPTION
    Same shape as NanaZip's releases: the package the Store signed (so no certificate to trust, and Smart App Control lets
    it start) and the licence that lets it start without the Store (Add-AppxProvisionedPackage -LicensePath). Both come
    from the Store itself, by winget download, which needs offline licensing turned on in Partner Center (it is) and, for
    the licence, a Microsoft Entra account that is Global, User or License Administrator of the author's tenant: winget
    asks for the sign-in if needed.

    The last step of a release (docs/distribution.md, Releasing a version): run it once the Store has published the
    manifest's version (tools/Publish-Store.ps1, then certification), from the commit the Store package was built from or
    a later one that changes only documentation or scripts; it refuses otherwise. The built commit is the one
    Build-StorePackage.ps1 recorded in artifacts\store\v<version>\build.json, or -BuiltCommit: its application sources
    must be those of the current commit (tools/Assert-PackageSources.ps1), even when its identifier differs, as after a
    squash merge. The package the Store serves must be the one submitted to it (tools/Compare-CertifiedPackage.ps1:
    identical apart from what the Store's signing adds): the one in artifacts\store\v<version>\, whose SHA-256 is the one
    recorded at build (build.json) and at upload (submitted.json), or -SubmittedPackage. Writes
    artifacts\github\v<version>\:
      WinQEMU_<version>_x64.msix          the package, as the Store serves it
      WinQEMU_<version>_License.xml       its offline licence
      SHA256SUMS.txt                      the SHA-256 of both
      notes.md                            the release notes: "What's new" of listing.en.md, how to install, the hashes

.EXAMPLE
    pwsh ./tools/New-GitHubRelease.ps1
.EXAMPLE
    pwsh ./tools/New-GitHubRelease.ps1 -BuiltCommit 1a2b3c4
#>
param(
    [string]$Root = (Split-Path $PSScriptRoot -Parent),
    # The commit the Store package was built from, when artifacts\store\v<version>\build.json is not on this PC.
    [string]$BuiltCommit,
    # The .msix submitted to the Store, when artifacts\store\v<version>\ is not on this PC.
    [string]$SubmittedPackage
)

$ErrorActionPreference = 'Stop'
$productId = '9NTWD738Z396'
$info = & (Join-Path $PSScriptRoot 'Get-WinQemuVersion.ps1') -Root $Root
if ($info.Beta) { throw "$($info.Display) is a beta: only versions published on the Store get a GitHub release." }

# The tag goes on the current commit: it must hold the sources the Store package was built from. Documentation and scripts
# may have moved on since the version was raised, the application must not.
$null = & (Join-Path $PSScriptRoot 'Assert-SourcesAtVersion.ps1') -Root $Root -PackageVersion $info.Package
# The version commit above is the one in this branch's history; the package may have been built from another commit with
# the same sources (a squash merge, a branch prepared elsewhere). What counts is the commit it was built from.
if (-not $BuiltCommit) {
    $record = Join-Path $Root "artifacts\store\v$($info.Display)\build.json"
    if (-not (Test-Path $record)) {
        throw "No record of the commit the Store package was built from ($record): give it with -BuiltCommit."
    }
    $build = Get-Content $record -Raw | ConvertFrom-Json
    if ([string]$build.Version -ne $info.Package) { throw "$record is for version $($build.Version), not $($info.Package)." }
    $BuiltCommit = [string]$build.Commit
}
& (Join-Path $PSScriptRoot 'Assert-PackageSources.ps1') -Root $Root -BuiltCommit $BuiltCommit -PublishedCommit HEAD
$commit = (git -C $Root rev-parse HEAD).Trim()
git -C $Root fetch -q origin
if (-not (git -C $Root branch -r --contains HEAD)) { throw 'The current commit is not pushed: push it first, the tag is created on GitHub.' }
# gh release create ignores --target when the tag already exists on GitHub (a release deleted, its tag kept): the release
# would land on that older commit while this script names HEAD.
$remoteTag = git -C $Root ls-remote --tags origin "refs/tags/$($info.Tag)"
if ($remoteTag -and -not $remoteTag.StartsWith($commit)) {
    throw "The tag $($info.Tag) already exists on GitHub at $($remoteTag.Substring(0, 7)), not at HEAD: delete it there first (git push origin :refs/tags/$($info.Tag))."
}

$out = Join-Path $Root "artifacts\github\$($info.Tag)"
$download = Join-Path $out 'download'
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force $download | Out-Null

# 1. The package and its licence, from the Store.
winget download --id $productId --source msstore --architecture x64 --download-directory $download `
    --accept-source-agreements --accept-package-agreements
if ($LASTEXITCODE -ne 0) { throw "winget download failed ($LASTEXITCODE)." }
$package = @(Get-ChildItem $download -Filter '*.msix')
$license = @(Get-ChildItem $download -Filter '*_License.xml')
if ($package.Count -ne 1) { throw "Expected one .msix from the Store, got $($package.Count)." }
if ($license.Count -ne 1) { throw 'The Store gave no licence: sign in with an administrator of the tenant (Global, User or License Administrator).' }

# 2. WinQEMU as the Store publishes it, at the manifest's version: read in the package's own manifest (the file name could
# say anything), and signed for the Store's publisher, not merely by the Marketplace.
$identityExpected = Get-Content (Join-Path $Root 'packaging\store\identity.json') -Raw | ConvertFrom-Json
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [System.IO.Compression.ZipFile]::OpenRead($package[0].FullName)
try {
    $identity = ([xml]([System.IO.StreamReader]::new(($zip.Entries | Where-Object FullName -eq 'AppxManifest.xml').Open()).ReadToEnd())).Package.Identity
} finally {
    $zip.Dispose()
}
if ($identity.Name -ne $identityExpected.Name -or $identity.Publisher -ne $identityExpected.Publisher) {
    throw "The package is $($identity.Name), $($identity.Publisher): not WinQEMU of the Store (identity.json)."
}
if ($identity.Version -ne $info.Package) {
    throw "The Store serves $($identity.Version), the manifest says $($info.Package): wait for the Store to publish it, or check out the matching commit."
}
$signature = Get-AuthenticodeSignature $package[0].FullName
if ($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -ne $identityExpected.Publisher -or $signature.SignerCertificate.Issuer -notmatch 'Microsoft Marketplace') {
    throw "The package is not signed by the Store for WinQEMU ($($signature.Status), $($signature.SignerCertificate.Subject), $($signature.SignerCertificate.Issuer))."
}

# 3. The package submitted, and the Store's the same apart from its signing (GAP-036).
$storeDir = Join-Path $Root "artifacts\store\v$($info.Display)"
if (-not $SubmittedPackage) { $SubmittedPackage = Join-Path $storeDir "WinQEMU_$($info.Display)_x64.msix" }
if (-not (Test-Path $SubmittedPackage)) { throw "The package submitted to the Store is not on this PC ($SubmittedPackage): give it with -SubmittedPackage." }
$submittedHash = (Get-FileHash $SubmittedPackage -Algorithm SHA256).Hash.ToLowerInvariant()
foreach ($recordName in 'build.json', 'submitted.json') {
    $recorded = Get-Content (Join-Path $storeDir $recordName) -Raw -ErrorAction SilentlyContinue | ConvertFrom-Json
    if ($recorded.Sha256 -and $recorded.Sha256 -ne $submittedHash) {
        throw "$SubmittedPackage is not the package of $recordName ($($recorded.Sha256))."
    }
}
& (Join-Path $PSScriptRoot 'Compare-CertifiedPackage.ps1') -Submitted $SubmittedPackage -Certified $package[0].FullName

$msixName = "WinQEMU_$($info.Display)_x64.msix"
$licenseName = "WinQEMU_$($info.Display)_License.xml"
Move-Item $package[0].FullName (Join-Path $out $msixName)
Move-Item $license[0].FullName (Join-Path $out $licenseName)
Remove-Item $download -Recurse -Force

$hashes = foreach ($name in $msixName, $licenseName) {
    [pscustomobject]@{ Name = $name; Hash = (Get-FileHash (Join-Path $out $name) -Algorithm SHA256).Hash.ToLowerInvariant() }
}
($hashes | ForEach-Object { "$($_.Hash)  $($_.Name)" }) -join "`n" | Set-Content (Join-Path $out 'SHA256SUMS.txt') -Encoding utf8NoBOM -NoNewline

# 4. The notes.
$lines = Get-Content (Join-Path $Root 'packaging\store\listing.en.md') -Encoding utf8
$start = [array]::IndexOf($lines, "## What's new in this version")
if ($start -lt 0) { throw "listing.en.md has no '## What's new in this version' section." }
$whatsNew = (($lines[($start + 1)..($lines.Count - 1)] | ForEach-Object -Begin { $stop = $false } -Process {
            if ($_ -match '^## ') { $stop = $true }
            if (-not $stop) { $_ }
        }) -join "`n").Trim()

$notes = @"
## What's new

$whatsNew

## Installing

The recommended way is the [Microsoft Store](https://apps.microsoft.com/detail/$productId), which also keeps WinQEMU up
to date. Without the Store, use these two files: the package, signed by the Microsoft Store, and its offline licence. In
PowerShell **as administrator**, from the folder where they are:

``````powershell
Add-AppxProvisionedPackage -Online -PackagePath .\$msixName -LicensePath .\$licenseName
``````

WinQEMU then appears in the Start menu of every account of this PC. It is the same application as the Store's: the settings,
the library and the virtual machines are shared. QEMU is installed separately (see the README).

The licence file is only needed on a Windows without the Store (Windows Sandbox, LTSC editions). On a PC that has the Store
and is online, the package alone is enough, without administrator rights, for your own account:

``````powershell
Add-AppxPackage .\$msixName
``````

## Files

- ``$msixName``
  SHA-256: ``$($hashes[0].Hash)``
- ``$licenseName``
  SHA-256: ``$($hashes[1].Hash)``
"@
$notes | Set-Content (Join-Path $out 'notes.md') -Encoding utf8NoBOM

''
"Prepared in ${out}:"
Get-ChildItem $out | ForEach-Object { "  $($_.Name)" }
''
'Check the notes, then publish (the tag is created on the current commit, which must be pushed):'
"  gh release create $($info.Tag) `"$out\$msixName`" `"$out\$licenseName`" `"$out\SHA256SUMS.txt`" --repo troposteff/WinQEMU --target $commit --title `"WinQEMU $($info.Display)`" --notes-file `"$out\notes.md`" --latest"
