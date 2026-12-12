using System.Text.RegularExpressions;

namespace WinQEMU.Core.Tests;

/// <summary>
/// Keeps the ways a test could pass without running out of the test sources. Until 12/12/2026 about ninety tests began
/// with <c>if (!Available) return;</c>: xUnit reported them passed, and for ten days the CI ran without a working QEMU
/// with every test green. What a test needs from this PC goes through <see cref="Prerequisites"/>, which fails it when
/// that is missing; these rules stop the old patterns from coming back.
/// </summary>
public sealed class TestHygieneTests
{
    private sealed record Rule(string Name, Regex Pattern, string Instead);

    private static readonly Rule[] Rules =
    {
        new("early exit on a condition",
            new Regex(@"\bif\s*\((?:[^()]|\((?:[^()]|\([^()]*\))*\))*\)\s*return\s*;", RegexOptions.Compiled),
            "a test runs to its assertions: require what it needs (Prerequisites.Require, [RequiresFact]), or assert the other case."),
        new("QEMU looked for by the test itself",
            new Regex(@"QemuLocator\s*\.\s*DetectAsync\s*\(", RegexOptions.Compiled),
            "Prerequisites.RequireQemu, and Prerequisites.QemuDirectoryForSettings for a VmManager."),
        new("tool looked for on PATH by the test itself",
            new Regex(@"GetEnvironmentVariable\s*\(\s*""PATH""\s*\)|Program Files\\+Git", RegexOptions.Compiled),
            "Prerequisites.Require(Prerequisite.Perl / Python / PosixShell)."),
        new("test skipped in the source",
            new Regex(@"\bSkip\s*=", RegexOptions.Compiled),
            "a prerequisite declared in [RequiresFact]/[RequiresTheory], skipped only where a developer declares it optional."),
    };

    /// <summary>The test sources, without the prerequisites themselves and this file, which name the patterns.</summary>
    private static IReadOnlyList<string> TestSources()
    {
        var root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "CLAUDE.md")))
            root = Path.GetDirectoryName(root) ?? throw new DirectoryNotFoundException("repository root (CLAUDE.md) above " + AppContext.BaseDirectory);
        var tests = Path.Combine(root, "WinQEMU.Core.Tests");
        return Directory.GetFiles(tests, "*.cs", SearchOption.AllDirectories)
            .Where(file => !file.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                           && !file.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                           && !file.Contains(Path.DirectorySeparatorChar + "Infrastructure" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                           && Path.GetFileName(file) != nameof(TestHygieneTests) + ".cs")
            .ToList();
    }

    private static IEnumerable<string> Violations(string file, string source)
    {
        foreach (var rule in Rules)
            foreach (Match match in rule.Pattern.Matches(source))
            {
                var line = source.AsSpan(0, match.Index).Count('\n') + 1;
                yield return $"{file}:{line}: {rule.Name}: '{Regex.Replace(match.Value, @"\s+", " ")}'. Instead: {rule.Instead}";
            }
    }

    [Fact]
    public void No_test_can_pass_without_running()
    {
        var sources = TestSources();
        // The scan itself must have something to scan: an empty list would make this test pass on nothing.
        Assert.True(sources.Count >= 50, $"only {sources.Count} test sources found");

        var violations = sources.SelectMany(file => Violations(Path.GetFileName(file), File.ReadAllText(file))).ToList();

        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    /// <summary>The rules catch what they are meant to: without this, a broken pattern would let everything through.</summary>
    [Theory]
    [InlineData("        if (!Available) return;")]
    [InlineData("        if (_images is null)\r\n            return;")]
    [InlineData("        if (Tool(\"sh.exe\") is not { } shell)\n            return;")]
    [InlineData("        if (RuntimeInformation.OSArchitecture == Architecture.Arm64) return;")]
    [InlineData("        var installation = (await QemuLocator.DetectAsync()).Installation;")]
    [InlineData("        foreach (var folder in (Environment.GetEnvironmentVariable(\"PATH\") ?? string.Empty).Split(';'))")]
    [InlineData("        var perl = @\"C:\\Program Files\\Git\\usr\\bin\\perl.exe\";")]
    [InlineData("    [Fact(Skip = \"needs QEMU\")]")]
    public void The_rules_catch_each_way_round(string source)
    {
        Assert.NotEmpty(Violations("sample.cs", source));
    }

    [Theory]
    [InlineData("        RequireQemu(Prerequisite.QemuIo);")]
    [InlineData("        if (attempt > 3) throw new IOException();")]
    [InlineData("        return values;")]
    [InlineData("            try { Directory.Delete(_folder, true); return; } catch (IOException) when (attempt < 20) { }")]
    public void Ordinary_code_is_not_caught(string source)
    {
        Assert.Empty(Violations("sample.cs", source));
    }
}
