<#
.SYNOPSIS
    Fails unless every test ran and passed, as many as expected, with every prerequisite they asked for available.

.DESCRIPTION
    "dotnet test" succeeds when no test failed. That is not the same as every test having run: a skipped test, a test
    that was never executed, or a suite that lost half its tests all leave it green. Read after the tests by the CI
    (ci.yml, release-check.yml), from:

    - the TRX report: every result Passed (a skipped test is reported NotExecuted), and at least the number of tests
      in WinQEMU.Core.Tests/minimum-test-count.txt;
    - the prerequisites log written by the tests (WINQEMU_TEST_PREREQUISITES_LOG,
      WinQEMU.Core.Tests/Infrastructure/Prerequisites.cs): every prerequisite asked for was available, and each one the
      suite knows was asked for at least once (a prerequisite nothing asks for any more means its tests were lost).

.PARAMETER Trx
    The TRX report of the run.

.PARAMETER Prerequisites
    The prerequisites log of the same run.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $Trx,
    [Parameter(Mandatory)] [string] $Prerequisites,
    [string] $MinimumFile = (Join-Path $PSScriptRoot '..\WinQEMU.Core.Tests\minimum-test-count.txt')
)

$ErrorActionPreference = 'Stop'
$problems = [System.Collections.Generic.List[string]]::new()

# --- The TRX report -------------------------------------------------------------------------------------------------
if (-not (Test-Path -LiteralPath $Trx)) { throw "No test report at ${Trx}: the tests did not run." }
[xml] $report = Get-Content -LiteralPath $Trx -Raw
$results = @($report.TestRun.Results.UnitTestResult)
$minimum = [int] (Get-Content -LiteralPath $MinimumFile | Where-Object { $_ -match '^\s*\d+\s*$' } | Select-Object -First 1)

$byOutcome = $results | Group-Object outcome
Write-Host "Test results: $($results.Count) ($(($byOutcome | ForEach-Object { "$($_.Name) $($_.Count)" }) -join ', ')); at least $minimum expected."

if ($results.Count -lt $minimum) {
    $problems.Add("Only $($results.Count) tests ran, fewer than the $minimum of ${MinimumFile}: tests were lost. If removing them was meant, lower the number in that file in the same change.")
}
foreach ($result in $results | Where-Object outcome -ne 'Passed') {
    $reason = "$($result.Output.ErrorInfo.Message)$($result.Output.StdOut)".Trim() -split "`n" | Select-Object -First 1
    $problems.Add("$($result.testName): $($result.outcome). $reason")
}

# --- The prerequisites log ------------------------------------------------------------------------------------------
$known = 'QemuImg', 'QemuIo', 'QemuSystemX64', 'QemuSystemAarch64', 'Perl', 'Python', 'PosixShell'
if (-not (Test-Path -LiteralPath $Prerequisites)) {
    $problems.Add("No prerequisites log at ${Prerequisites}: no test asked for QEMU or a tool, so none of those tests ran.")
}
else {
    $entries = @(Get-Content -LiteralPath $Prerequisites -Raw | ConvertFrom-Json)
    foreach ($entry in $entries) {
        $state = if ($entry.available) { "ok   $($entry.version)" } else { "MISSING $($entry.problem)" }
        Write-Host ("  {0,-18} asked {1,4} times  {2}" -f $entry.prerequisite, $entry.demands, $state)
        if (-not $entry.available) { $problems.Add("Prerequisite $($entry.prerequisite) was missing: $($entry.problem)") }
    }
    foreach ($name in $known | Where-Object { $_ -notin $entries.prerequisite }) {
        $problems.Add("No test asked for the prerequisite ${name}: the tests that need it are gone or no longer say so.")
    }
}

if ($problems.Count) {
    $problems | ForEach-Object { Write-Host "::error::$_" }
    throw "The test run is not complete: $($problems.Count) problem(s), listed above."
}
Write-Host "Every test ran and passed; every prerequisite was there."
