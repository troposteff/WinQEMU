using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using WinQEMU.Core.Models;
using WinQEMU.Core.Qemu;

namespace WinQEMU.Core.Tests;

/// <summary>A program or a property of this PC that some tests cannot do without.</summary>
public enum Prerequisite
{
    QemuImg,
    QemuIo,
    QemuSystemX64,
    QemuSystemAarch64,
    Perl,
    Python,
    PosixShell
}

/// <summary>Raised by <see cref="Prerequisites.Require"/>: the test fails and says what is missing and why.</summary>
public sealed class PrerequisiteMissingException : Exception
{
    public PrerequisiteMissingException(string message) : base(message) { }
}

/// <summary>
/// The one place that finds and checks what the tests need from this PC. A test never looks for QEMU or a tool itself,
/// and a missing prerequisite never makes it pass: until 12/12/2026 about ninety tests began with
/// <c>if (!Available) return;</c>, which xUnit reports as passed, and the CI ran without QEMU from 02/12 with every test
/// green (its QEMU was installed, but no longer answered <c>--version</c>).
/// <para>
/// A prerequisite is available once its program has answered, not because its file exists. A missing one fails the test
/// (<see cref="Require"/>), with where it was looked for and why each candidate was turned down. On a developer's PC
/// without QEMU, <c>WINQEMU_TESTS_OPTIONAL=qemu</c> (or <c>perl</c>, <c>python</c>, <c>sh</c>, comma separated) turns
/// those tests into skipped ones, counted and shown as such (<see cref="RequiresFactAttribute"/>); the CI refuses that
/// variable and any skipped test.
/// </para>
/// </summary>
public static class Prerequisites
{
    /// <summary>The only folder searched for QEMU when set, as the folder chosen in the settings is for the application.</summary>
    public const string QemuDirectoryVariable = "WINQEMU_TEST_QEMU_DIR";

    /// <summary>Groups of prerequisites a developer declares optional on this PC: qemu, perl, python, sh.</summary>
    public const string OptionalVariable = "WINQEMU_TESTS_OPTIONAL";

    /// <summary>Where each prerequisite asked for, and its outcome, is written as JSON (read by tools/Assert-TestRun.ps1).</summary>
    public const string LogVariable = "WINQEMU_TEST_PREREQUISITES_LOG";

    private static readonly TimeSpan ProbeTimeout = TimeSpan.FromSeconds(30);
    private const string GitTools = @"C:\Program Files\Git\usr\bin";

    private static readonly Lazy<QemuDetectionResult> Qemu = new(() =>
        QemuLocator.DetectAsync(Environment.GetEnvironmentVariable(QemuDirectoryVariable)).GetAwaiter().GetResult());

    private static readonly ConcurrentDictionary<Prerequisite, Lazy<PrerequisiteStatus>> Statuses = new();
    private static readonly ConcurrentDictionary<Prerequisite, int> Demands = new();
    private static readonly object LogLock = new();

    /// <summary>The group a prerequisite belongs to in <see cref="OptionalVariable"/>.</summary>
    public static string GroupOf(Prerequisite prerequisite) => prerequisite switch
    {
        Prerequisite.Perl => "perl",
        Prerequisite.Python => "python",
        Prerequisite.PosixShell => "sh",
        _ => "qemu"
    };

    /// <summary>Declared optional on this PC by <see cref="OptionalVariable"/>.</summary>
    public static bool IsDeclaredOptional(Prerequisite prerequisite) =>
        (Environment.GetEnvironmentVariable(OptionalVariable) ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Contains(GroupOf(prerequisite), StringComparer.OrdinalIgnoreCase);

    /// <summary>Whether the prerequisite is there, found and checked once per test run.</summary>
    public static PrerequisiteStatus Status(Prerequisite prerequisite) =>
        Statuses.GetOrAdd(prerequisite, p => new Lazy<PrerequisiteStatus>(() => Probe(p))).Value;

    /// <summary>The path of the prerequisite's program; a missing one fails the test, saying why.</summary>
    public static string Require(Prerequisite prerequisite)
    {
        Note(prerequisite);
        return Check(prerequisite);
    }

    /// <summary>The QEMU installation, after requiring every QEMU program the test names (qemu-img at least).</summary>
    public static QemuInstallation RequireQemu(params Prerequisite[] programs)
    {
        // All noted before the first is checked: with QEMU missing, qemu-io must still show as asked for in the log, or
        // the CI's check would read its tests as gone.
        var all = programs.Prepend(Prerequisite.QemuImg).Distinct().ToList();
        all.ForEach(Note);
        all.ForEach(prerequisite => Check(prerequisite));
        return Qemu.Value.Installation!;
    }

    private static void Note(Prerequisite prerequisite)
    {
        Demands.AddOrUpdate(prerequisite, 1, (_, count) => count + 1);
        WriteLog();
    }

    private static string Check(Prerequisite prerequisite)
    {
        var status = Status(prerequisite);
        if (status.Path is { } path)
            return path;

        throw new PrerequisiteMissingException(
            $"Required test prerequisite {prerequisite} is not available: {status.Problem}" + Environment.NewLine +
            (IsDeclaredOptional(prerequisite)
                ? $"{OptionalVariable} declares '{GroupOf(prerequisite)}' optional, but this test does not name {prerequisite} in its [RequiresFact]/[RequiresTheory] attribute, so it cannot be skipped."
                : $"Install it, or point {QemuDirectoryVariable} at a QEMU folder. On a PC meant to run without it, " +
                  $"{OptionalVariable}={GroupOf(prerequisite)} reports these tests as skipped instead (refused by the CI)."));
    }

    /// <summary>
    /// The QEMU folder for a VmManager under test (<c>AppSettings.QemuDirectory</c>): the one the tests found, or the one
    /// they were pointed at. Left empty, the manager would search on its own and could use a QEMU the tests were told
    /// to do without.
    /// </summary>
    public static string QemuDirectoryForSettings =>
        Status(Prerequisite.QemuImg).Path is not null
            ? Qemu.Value.Installation!.InstallDirectory
            : Environment.GetEnvironmentVariable(QemuDirectoryVariable) ?? string.Empty;

    private static PrerequisiteStatus Probe(Prerequisite prerequisite)
    {
        try
        {
            return prerequisite switch
            {
                Prerequisite.QemuImg => FromQemu(prerequisite, installation => installation.QemuImgPath, "--version"),
                Prerequisite.QemuIo => FromQemu(prerequisite,
                    installation => Path.Combine(Path.GetDirectoryName(installation.QemuImgPath)!, "qemu-io.exe"), "--version"),
                Prerequisite.QemuSystemX64 => FromQemu(prerequisite,
                    installation => installation.SystemBinaries.GetValueOrDefault(GuestArchitecture.X86_64), "--version"),
                Prerequisite.QemuSystemAarch64 => FromQemu(prerequisite,
                    installation => installation.SystemBinaries.GetValueOrDefault(GuestArchitecture.Aarch64), "--version"),
                Prerequisite.Perl => FromTool(prerequisite, "perl.exe", "This is perl", "-v"),
                Prerequisite.Python => FromTool(prerequisite, "python.exe", "Python 3", "--version"),
                Prerequisite.PosixShell => FromTool(prerequisite, "sh.exe", "winqemu-sh-ok", "-c", "echo winqemu-sh-ok"),
                _ => throw new ArgumentOutOfRangeException(nameof(prerequisite))
            };
        }
        catch (Exception ex)
        {
            // A probe that throws is a missing prerequisite, said with its cause: never a pass.
            return new PrerequisiteStatus(prerequisite, null, null, $"checking it failed: {ex.GetType().Name}: {ex.Message}");
        }
    }

    private static PrerequisiteStatus FromQemu(Prerequisite prerequisite, Func<QemuInstallation, string?> program, params string[] arguments)
    {
        var detection = Qemu.Value;
        if (detection.Installation is not { } installation)
            return new PrerequisiteStatus(prerequisite, null, null, DescribeQemuSearch(detection));

        var path = program(installation);
        if (path is null || !File.Exists(path))
            return new PrerequisiteStatus(prerequisite, null, null,
                $"the QEMU found in {installation.InstallDirectory} (version {installation.Version}) has no {Describe(prerequisite)}.");
        return Run(prerequisite, path, expected: null, arguments);
    }

    private static PrerequisiteStatus FromTool(Prerequisite prerequisite, string fileName, string expected, params string[] arguments)
    {
        // Git for Windows' tools first, as the guest scripts are checked against them; then PATH, without the Store's
        // python.exe alias, which only opens the Store.
        var candidates = new[] { Path.Combine(GitTools, fileName) }
            .Concat((Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Select(folder => Path.Combine(folder.Trim().Trim('"'), fileName)))
            .Where(path => !path.Contains("WindowsApps", StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var path = candidates.FirstOrDefault(File.Exists);
        if (path is null)
            return new PrerequisiteStatus(prerequisite, null, null,
                $"{fileName} was found neither in {GitTools} nor on PATH.");
        return Run(prerequisite, path, expected, arguments);
    }

    private static PrerequisiteStatus Run(Prerequisite prerequisite, string path, string? expected, string[] arguments)
    {
        using var timeout = new CancellationTokenSource(ProbeTimeout);
        ProcessResult result;
        try
        {
            result = ProcessRunner.RunAsync(path, arguments, timeout.Token).GetAwaiter().GetResult();
        }
        catch (OperationCanceledException)
        {
            return new PrerequisiteStatus(prerequisite, null, null,
                $"{path} {string.Join(' ', arguments)} did not answer within {ProbeTimeout.TotalSeconds:0} s.");
        }

        var output = (result.StandardOutput + result.StandardError).Trim();
        var firstLine = output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault() ?? string.Empty;
        if (result.ExitCode != 0)
            return new PrerequisiteStatus(prerequisite, null, null,
                $"{path} {string.Join(' ', arguments)} exited with 0x{result.ExitCode:X8}: {Shorten(output)}");
        if (expected is not null ? !output.Contains(expected, StringComparison.Ordinal) : !output.Contains("version", StringComparison.OrdinalIgnoreCase))
            return new PrerequisiteStatus(prerequisite, null, null,
                $"{path} {string.Join(' ', arguments)} answered something unexpected: {Shorten(output)}");
        return new PrerequisiteStatus(prerequisite, path, firstLine, null);
    }

    private static string DescribeQemuSearch(QemuDetectionResult detection)
    {
        var folder = Environment.GetEnvironmentVariable(QemuDirectoryVariable);
        var text = new StringBuilder(string.IsNullOrWhiteSpace(folder)
            ? $"no usable QEMU was found where WinQEMU looks for it ({QemuDirectoryVariable} is not set)."
            : $"no usable QEMU in {folder} ({QemuDirectoryVariable}).");
        foreach (var rejected in detection.Rejected)
            text.Append($" Turned down: {rejected.Directory}: {rejected.Reason}");
        if (detection.Rejected.Count == 0)
            text.Append(" No folder looked like QEMU.");
        return text.ToString();
    }

    private static string Describe(Prerequisite prerequisite) => prerequisite switch
    {
        Prerequisite.QemuIo => "qemu-io.exe",
        Prerequisite.QemuSystemX64 => "qemu-system-x86_64.exe",
        Prerequisite.QemuSystemAarch64 => "qemu-system-aarch64.exe",
        _ => "qemu-img.exe"
    };

    private static string Shorten(string text) => text.Length <= 400 ? text : text[..400] + "…";

    private static void WriteLog()
    {
        var file = Environment.GetEnvironmentVariable(LogVariable);
        if (string.IsNullOrWhiteSpace(file))
            return;
        lock (LogLock)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file))!);
            var entries = Demands.OrderBy(pair => pair.Key).Select(pair =>
            {
                var status = Status(pair.Key);
                return new
                {
                    prerequisite = pair.Key.ToString(),
                    available = status.Path is not null,
                    path = status.Path,
                    version = status.Version,
                    problem = status.Problem,
                    demands = pair.Value
                };
            });
            File.WriteAllText(file, JsonSerializer.Serialize(entries, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}

/// <summary>What was found for one prerequisite: its program and first line of its version, or why it is missing.</summary>
public sealed record PrerequisiteStatus(Prerequisite Prerequisite, string? Path, string? Version, string? Problem);

/// <summary>
/// A fact that needs prerequisites. Runs like any fact: a missing prerequisite fails it, through
/// <see cref="Prerequisites.Require"/>. Only when one is missing <em>and</em> declared optional on this PC
/// (<see cref="Prerequisites.OptionalVariable"/>) is the test skipped, and reported as skipped, never as passed.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RequiresFactAttribute : FactAttribute
{
    public RequiresFactAttribute(params Prerequisite[] prerequisites) =>
        Skip = PrerequisiteSkip.Reason(prerequisites);
}

/// <summary>The theory counterpart of <see cref="RequiresFactAttribute"/>.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RequiresTheoryAttribute : TheoryAttribute
{
    public RequiresTheoryAttribute(params Prerequisite[] prerequisites) =>
        Skip = PrerequisiteSkip.Reason(prerequisites);
}

internal static class PrerequisiteSkip
{
    public static string? Reason(Prerequisite[] prerequisites)
    {
        if (prerequisites.Length == 0)
            throw new ArgumentException("Name the prerequisites: a test that needs none is a plain [Fact] or [Theory].");
        // Probed here only when declared optional: otherwise the test runs and Require decides, failing it if missing.
        foreach (var prerequisite in prerequisites.Where(Prerequisites.IsDeclaredOptional))
        {
            var status = Prerequisites.Status(prerequisite);
            if (status.Path is null)
                return $"{prerequisite} is missing and declared optional on this PC ({Prerequisites.OptionalVariable}): {status.Problem}";
        }
        return null;
    }
}
