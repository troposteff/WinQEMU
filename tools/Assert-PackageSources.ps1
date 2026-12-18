#Requires -Version 7
<#
.SYNOPSIS
    Refuses unless two commits hold exactly the same application sources: the commit a package was built from and the
    commit its release is published from. Returns nothing on success.

.DESCRIPTION
    A package is certified for the sources it was built from. When those sources reach main through a pull request
    merged by squash, or are prepared on another branch, the published commit has another identifier than the built
    one: the identifiers cannot be compared, the sources can (docs/TESTING.md §8.4). Compares the Git trees, entry by
    entry (mode and content), of what the build reads: WinQEMU, WinQEMU.Core, WinQEMU.Cli, and the files at the root
    that change how they are checked out or built. Documentation, tools and tests may differ. Used by
    New-GitHubRelease.ps1; can be run on its own.

.EXAMPLE
    pwsh ./tools/Assert-PackageSources.ps1 -BuiltCommit 1a2b3c4 -PublishedCommit origin/main
#>
param(
    [Parameter(Mandatory)][string]$BuiltCommit,
    [string]$PublishedCommit = 'HEAD',
    [string]$Root = (Split-Path $PSScriptRoot -Parent)
)

$ErrorActionPreference = 'Stop'
# .gitattributes changes the line endings the build reads; the Directory.* and global.json files change the build itself,
# should the repository ever have them.
$application = 'WinQEMU', 'WinQEMU.Core', 'WinQEMU.Cli', '.gitattributes', 'Directory.Build.props', 'Directory.Build.targets',
    'Directory.Packages.props', 'global.json', 'NuGet.config'

function Resolve-Commit([string]$ref, [string]$role) {
    $id = "$(git -C $Root rev-parse --verify --quiet "$ref^{commit}")".Trim()
    if (-not $id) { throw "The $role commit '$ref' is not in this clone: fetch it from the remote that holds it." }
    $id
}

$built = Resolve-Commit $BuiltCommit 'built'
$published = Resolve-Commit $PublishedCommit 'published'

# ls-tree -r: one line per file, its mode, type, object and path. Identical lists = identical sources, whatever the commits.
$builtTree = @(git -C $Root ls-tree -r --full-tree $built -- @application)
$publishedTree = @(git -C $Root ls-tree -r --full-tree $published -- @application)
if (-not $builtTree) { throw "The built commit $($built.Substring(0, 7)) holds none of the application sources." }
if (($builtTree -join "`n") -ne ($publishedTree -join "`n")) {
    $changed = @(git -C $Root diff --name-status $built $published -- @application)
    $listed = ($changed | Select-Object -First 10) -join "`n  "
    throw "The application sources of $($published.Substring(0, 7)) differ from those the package was built from ($($built.Substring(0, 7))), $($changed.Count) files:`n  $listed"
}
"Same application sources: built $($built.Substring(0, 7)), published $($published.Substring(0, 7)) ($($builtTree.Count) files)."
