<#
.SYNOPSIS
    Checks, before the tests, that every program the tests need is there and answers. Fails with what is missing.

.DESCRIPTION
    The tests themselves fail on a missing prerequisite (WinQEMU.Core.Tests/Infrastructure/Prerequisites.cs). This
    script says it first and plainly, so a broken install is read as such and not as a hundred failing tests. It exists
    because from 02/12/2026 the CI installed a QEMU that no longer answered --version, and nothing said so: the tests
    that need QEMU returned early and passed.

    Run by the CI (ci.yml, release-check.yml); runs the same on a developer's PC.

.PARAMETER QemuDirectory
    The QEMU folder to check. Defaults to WINQEMU_TEST_QEMU_DIR, then C:\Program Files\qemu.
#>
[CmdletBinding()]
param(
    [string] $QemuDirectory = $(if ($env:WINQEMU_TEST_QEMU_DIR) { $env:WINQEMU_TEST_QEMU_DIR } else { 'C:\Program Files\qemu' })
)

$ErrorActionPreference = 'Stop'

if ($env:CI -and $env:WINQEMU_TESTS_OPTIONAL) {
    throw "WINQEMU_TESTS_OPTIONAL is set ('$env:WINQEMU_TESTS_OPTIONAL'): the CI runs every test, it may not declare a prerequisite optional."
}

# The first match of a program in Git for Windows' tools or on PATH, as Prerequisites.cs looks for it (never the
# Store's python.exe alias, which only opens the Store).
function Find-Tool([string] $name) {
    $candidates = @(Join-Path 'C:\Program Files\Git\usr\bin' $name) +
        @(($env:PATH -split ';') | Where-Object { $_ } | ForEach-Object { Join-Path $_.Trim('"') $name })
    $candidates | Where-Object { $_ -notmatch 'WindowsApps' -and (Test-Path -LiteralPath $_ -PathType Leaf) } | Select-Object -First 1
}

# Runs a program and waits at most 30 s: a QEMU that shows a dialog box waits for a click that never comes on a runner.
function Invoke-Probe([string] $path, [string[]] $arguments, [string] $expected) {
    if (-not $path -or -not (Test-Path -LiteralPath $path -PathType Leaf)) { return "not found" }
    $start = [System.Diagnostics.ProcessStartInfo]::new($path)
    foreach ($argument in $arguments) { $start.ArgumentList.Add($argument) }
    $start.UseShellExecute = $false
    $start.RedirectStandardOutput = $true
    $start.RedirectStandardError = $true
    $start.CreateNoWindow = $true
    $process = [System.Diagnostics.Process]::Start($start)
    $stdout = $process.StandardOutput.ReadToEndAsync()
    $stderr = $process.StandardError.ReadToEndAsync()
    if (-not $process.WaitForExit(30000)) {
        $process.Kill($true)
        return "did not answer within 30 s"
    }
    $output = ($stdout.Result + $stderr.Result).Trim()
    if ($process.ExitCode -ne 0) { return ("exited with 0x{0:X8}: {1}" -f $process.ExitCode, $output) }
    if ($output -notmatch $expected) { return "answered something unexpected: $output" }
    Write-Host ("  ok   {0,-26} {1}" -f (Split-Path $path -Leaf), ($output -split "`n")[0].Trim())
    return $null
}

$checks = @(
    @{ Name = 'qemu-img';            Path = Join-Path $QemuDirectory 'qemu-img.exe';            Args = @('--version'); Expect = 'version' }
    @{ Name = 'qemu-io';             Path = Join-Path $QemuDirectory 'qemu-io.exe';             Args = @('--version'); Expect = 'version' }
    @{ Name = 'qemu-system-x86_64';  Path = Join-Path $QemuDirectory 'qemu-system-x86_64.exe';  Args = @('--version'); Expect = 'version' }
    @{ Name = 'qemu-system-aarch64'; Path = Join-Path $QemuDirectory 'qemu-system-aarch64.exe'; Args = @('--version'); Expect = 'version' }
    @{ Name = 'perl';                Path = Find-Tool 'perl.exe';                                Args = @('-v');        Expect = 'This is perl' }
    @{ Name = 'python';              Path = Find-Tool 'python.exe';                              Args = @('--version'); Expect = 'Python 3' }
    @{ Name = 'sh';                  Path = Find-Tool 'sh.exe';                                  Args = @('-c', 'echo winqemu-sh-ok'); Expect = 'winqemu-sh-ok' }
)

Write-Host "Test prerequisites (QEMU folder: $QemuDirectory)"
$missing = @()
foreach ($check in $checks) {
    $problem = Invoke-Probe $check.Path $check.Args $check.Expect
    if ($problem) {
        Write-Host ("  FAIL {0,-26} {1}: {2}" -f $check.Name, $check.Path, $problem)
        $missing += $check.Name
    }
}

if ($missing) {
    throw "Missing or unusable test prerequisites: $($missing -join ', '). The tests that need them would fail; fix the install first."
}
