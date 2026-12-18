#Requires -Version 7
<#
.SYNOPSIS
    Checks that the package the Store certified is the package submitted to it, apart from what the Store adds.
.DESCRIPTION
    The Store signs the submitted .msix and changes a few things on the way; anything else differing means the certified
    package is not the one built and submitted (GAP-036). Compared entry by entry (SHA-256 of each file in the package):

      AppxSignature.p7x, AppxMetadata\CodeIntegrity.cat   added by the Store's signing: allowed, only in the certified one
      AppxManifest.xml                                    must be identical once the PhoneIdentity element is removed
                                                          (the Store sets its PhoneProductId and PhonePublisherId)
      AppxBlockMap.xml                                    every file's block hashes identical, the manifest's excepted
      [Content_Types].xml                                 the same content types, plus the two the signature adds
      every other file                                    byte for byte identical, none added or missing

    Seen on 2026.1.7 (submitted package against the one winget download gave): 577 files, all identical but the
    manifest's PhoneIdentity, besides the signature, the catalog, the block map and the content types.
.EXAMPLE
    pwsh ./tools/Compare-CertifiedPackage.ps1 -Submitted artifacts\store\v2026.1.8\WinQEMU_2026.1.8_x64.msix -Certified WinQEMU_2026.1.8_x64.msix
#>
param(
    [Parameter(Mandatory)] [string]$Submitted,
    [Parameter(Mandatory)] [string]$Certified
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem

$addedBySigning = 'AppxSignature.p7x', 'AppxMetadata/CodeIntegrity.cat'
$compared = 'AppxManifest.xml', 'AppxBlockMap.xml', '[Content_Types].xml'

function Read-Package([string]$path) {
    $zip = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path $path).Path)
    try {
        $hashes = @{}
        $texts = @{}
        foreach ($entry in $zip.Entries) {
            $stream = $entry.Open()
            try {
                if ($entry.FullName -in $compared) {
                    $reader = [System.IO.StreamReader]::new($stream)
                    $texts[$entry.FullName] = $reader.ReadToEnd()
                } else {
                    $hashes[$entry.FullName] = [Convert]::ToHexString([System.Security.Cryptography.SHA256]::HashData($stream))
                }
            } finally {
                $stream.Dispose()
            }
        }
        [pscustomobject]@{ Hashes = $hashes; Texts = $texts }
    } finally {
        $zip.Dispose()
    }
}

function Remove-PhoneIdentity([string]$text) {
    $xml = [xml]$text
    $ns = [System.Xml.XmlNamespaceManager]::new($xml.NameTable)
    $ns.AddNamespace('mp', 'http://schemas.microsoft.com/appx/2014/phone/manifest')
    foreach ($node in @($xml.SelectNodes('//mp:PhoneIdentity', $ns))) { $null = $node.ParentNode.RemoveChild($node) }
    $xml.OuterXml
}

function Read-BlockMap([string]$text) {
    $map = @{}
    foreach ($file in ([xml]$text).BlockMap.File) {
        $map[$file.Name] = "$($file.Size):" + (@($file.Block | ForEach-Object { $_.Hash }) -join ',')
    }
    $map
}

function Read-ContentTypes([string]$text) {
    $types = ([xml]$text).Types
    @(@($types.Default | ForEach-Object { "default $($_.Extension.ToLowerInvariant()) $($_.ContentType)" }) +
      @($types.Override | ForEach-Object { "override $($_.PartName) $($_.ContentType)" })) | Sort-Object
}

$a = Read-Package $Submitted
$b = Read-Package $Certified
$problems = [System.Collections.Generic.List[string]]::new()

foreach ($name in $a.Hashes.Keys) {
    if (-not $b.Hashes.ContainsKey($name)) { $problems.Add("missing from the certified package: $name") }
    elseif ($a.Hashes[$name] -ne $b.Hashes[$name]) { $problems.Add("different: $name") }
}
foreach ($name in $b.Hashes.Keys) {
    if (-not $a.Hashes.ContainsKey($name) -and $name -notin $addedBySigning) { $problems.Add("only in the certified package: $name") }
}
foreach ($name in $addedBySigning) {
    if ($a.Hashes.ContainsKey($name)) { $problems.Add("the submitted package is already signed ($name)") }
    if (-not $b.Hashes.ContainsKey($name)) { $problems.Add("the certified package has no $name") }
}
foreach ($name in $compared) {
    if (-not $a.Texts.ContainsKey($name) -or -not $b.Texts.ContainsKey($name)) { $problems.Add("$name missing") }
}

if (-not $problems.Count) {
    if ((Remove-PhoneIdentity $a.Texts['AppxManifest.xml']) -ne (Remove-PhoneIdentity $b.Texts['AppxManifest.xml'])) {
        $problems.Add('AppxManifest.xml differs beyond its PhoneIdentity')
    }
    $mapA = Read-BlockMap $a.Texts['AppxBlockMap.xml']
    $mapB = Read-BlockMap $b.Texts['AppxBlockMap.xml']
    foreach ($name in @($mapA.Keys) + @($mapB.Keys) | Sort-Object -Unique) {
        if ($name -eq 'AppxManifest.xml') { continue }
        if ($mapA[$name] -ne $mapB[$name]) { $problems.Add("block map differs for $name") }
    }
    $typesA = Read-ContentTypes $a.Texts['[Content_Types].xml']
    $typesB = Read-ContentTypes $b.Texts['[Content_Types].xml']
    $expected = @($typesA) + @(
        'override /AppxSignature.p7x application/vnd.ms-appx.signature',
        'override /AppxMetadata/CodeIntegrity.cat application/vnd.ms-pkiseccat') | Sort-Object
    if (($expected -join "`n") -ne ($typesB -join "`n")) { $problems.Add('[Content_Types].xml differs beyond the signature''s two entries') }
}

if ($problems.Count) {
    $shown = ($problems | Select-Object -First 10) -join "`n  "
    throw "The certified package is not the submitted one ($($problems.Count) difference(s)):`n  $shown"
}
"Same package: $($a.Hashes.Count + $compared.Count) files of the submitted package found unchanged in the certified one, apart from what the Store's signing adds."
