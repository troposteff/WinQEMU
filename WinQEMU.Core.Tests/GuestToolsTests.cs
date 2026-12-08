using System.Runtime.InteropServices;
using WinQEMU.Core.Input;
using WinQEMU.Core.Models;
using WinQEMU.Core.Services;

namespace WinQEMU.Core.Tests;

// Never beside another class that loads keyboard layouts: one unloading a layout under the other failed it.
[Collection("Keyboard layouts")]
public sealed class GuestToolsTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "winqemu-tools-" + Guid.NewGuid().ToString("N"));

    public GuestToolsTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, true);

    [Theory]
    [InlineData("0000040C")] // French AZERTY, this PC's
    [InlineData("00000409")] // US
    public void The_typed_command_has_a_key_for_every_character(string layoutId)
    {
        var before = Layouts();
        var layout = LoadKeyboardLayout(layoutId, 0x80);
        try
        {
            Assert.NotEmpty(KeyboardText.ToKeystrokes(GuestTools.LinuxInstallCommand, layout));
        }
        finally
        {
            if (!before.Contains(layout))
                UnloadKeyboardLayout(layout);
        }
    }

    [Theory]
    // The user's openSUSE: ISO taken out, box left ticked, booting its disk.
    [InlineData(true, null, true)]
    [InlineData(true, @"E:\ISO\openSUSE.iso", false)]
    [InlineData(false, @"E:\ISO\openSUSE.iso", true)]
    [InlineData(false, null, true)]
    public void Tools_are_checked_unless_the_machine_boots_an_iso(bool bootFromIso, string? iso, bool checks)
    {
        var config = new VmConfig { Name = "t", GuestOs = "linux", BootFromIso = bootFromIso, IsoPath = iso };

        Assert.Equal(checks, GuestTools.ShouldCheck(config));
    }

    // What the Linux check prints: "present" (spice-vdagent), "headless" (no desktop), "perl".
    [Theory]
    [InlineData("present\nperl\n", GuestToolsState.Complete, null)]
    [InlineData("headless\nperl\n", GuestToolsState.Complete, null)]
    [InlineData("perl\n", GuestToolsState.Incomplete, "spice-vdagent")]
    // A Fedora installed with Xfce had no Perl: nothing could be copied, whatever else was there.
    [InlineData("present\n", GuestToolsState.Incomplete, "Perl")]
    [InlineData("headless\n", GuestToolsState.Incomplete, "Perl")]
    [InlineData("", GuestToolsState.Incomplete, "Perl")]
    public void A_Linux_guest_needs_Perl_and_with_a_desktop_the_clipboard_agent(string output, GuestToolsState state, string? missing)
    {
        var report = GuestTools.Report(output, windowsGuest: false);

        Assert.Equal(state, report.State);
        Assert.Equal(missing, report.Missing);
    }

    // Fedora and openSUSE installed by hand: the agent answered, shared folders and copies failed, and nothing said why.
    [Fact]
    public void An_agent_its_distribution_holds_back_is_said_so_whatever_else_is_there()
    {
        var report = GuestTools.Report("present\nperl\nconfined\n", windowsGuest: false);

        Assert.Equal(GuestToolsState.Restricted, report.State);
        // Writing in a user's folder, which is what a copy does: Fedora's policy lets a confined agent list /home.
        Assert.Contains("mktemp -p \"$d\" .winqemu-XXXXXX 2>/dev/null) && rm -f \"$t\" || echo confined", GuestTools.LinuxCheckScript);
        Assert.DoesNotContain("ls /home", GuestTools.LinuxCheckScript);
        // Only in the agent's own SELinux domain: a home root cannot write for another reason is not "held back".
        Assert.Contains("if grep -q virt_qemu_ga_t /proc/self/attr/current 2>/dev/null; then", GuestTools.LinuxCheckScript);
        Assert.True(GuestTools.IsExecDisabled("Command guest-exec has been disabled"));
        Assert.True(GuestTools.IsExecDisabled("Command 'guest-exec' has been disabled"));
        Assert.False(GuestTools.IsExecDisabled("The guest agent did not answer guest-exec in time."));
    }

    [Fact]
    public void The_typed_command_frees_the_agent_as_an_unattended_installation_does()
    {
        var command = GuestTools.LinuxInstallCommand;

        Assert.Contains("(typepermissive virt_qemu_ga_t)", command);
        // Read from the running agent: openSUSE's unit only says ${FILTER_RPC_ARGS}, set in a file of its own. A block
        // list naming guest-exec, or an allow list without it; an allow list with it is left alone.
        Assert.Contains("case \"$(ps -C qemu-ga -o args=)\" in *allow-rpcs*guest-exec*) ;; *block-rpcs*guest-exec*|*blacklist*guest-exec*|*allow-rpcs*) ", command);
        Assert.Contains("printf \"FILTER_RPC_ARGS=\\nQEMU_GA_ARGS=\\nBLACKLIST_RPC=\\n\" >>/etc/sysconfig/qemu-ga", command);
        // Started, and restarted only where it was blocked: on Debian a restart killed what had begun through the agent.
        Assert.Contains("systemctl start qemu-guest-agent; sleep 2; ", command);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(command, "systemctl restart"));
        Assert.EndsWith("systemctl restart qemu-guest-agent;; esac'", command);
        // One "sh -c '…'": a single quote inside would end it.
        Assert.Equal(2, command.Count(c => c == '\''));
    }

    [Fact]
    public void A_Windows_guest_is_not_asked_for_Perl()
    {
        Assert.Equal(GuestToolsState.Complete, GuestTools.Report("present", windowsGuest: true).State);
        Assert.Equal(GuestToolsState.Incomplete, GuestTools.Report("", windowsGuest: true).State);
    }

    [Fact]
    public void Perl_is_checked_and_installed_with_the_modules_the_guest_programs_use()
    {
        Assert.Contains("perl -MIO::Handle -MSocket -e 'my $e = $!{EBUSY}'", GuestTools.LinuxCheckScript);
        Assert.Contains("dnf install -y $packages perl-interpreter perl-IO perl-Socket perl-Errno\n", GuestTools.LinuxToolsScript);
        Assert.Contains("apt-get install -y $packages perl-base\n", GuestTools.LinuxToolsScript);
        // The clipboard agent only where there is a desktop to use it.
        Assert.Contains("packages=spice-vdagent", GuestTools.LinuxToolsScript);
        // Each sessions folder on its own: "ls a b" failed when one was missing, and Xfce on X11 read as no desktop.
        Assert.DoesNotContain("ls /usr/share/xsessions", GuestTools.LinuxToolsScript + GuestTools.LinuxCheckScript);
        Assert.Contains("spice-vdagent perl-interpreter perl-IO perl-Socket perl-Errno;", GuestTools.LinuxInstallCommand);
    }

    [Fact]
    public void Tools_are_looked_at_only_in_an_installed_system()
    {
        Assert.True(GuestTools.ShouldCheck(new VmConfig { GuestOs = "ubuntu" }));
        Assert.False(GuestTools.ShouldCheck(new VmConfig { GuestOs = "ubuntu", BootFromIso = true, IsoPath = @"E:\ISO\ubuntu.iso" }));
        Assert.False(GuestTools.ShouldCheck(new VmConfig { GuestOs = "windows-11", UnattendedSetup = UnattendedSetupState.Installing }));
        Assert.False(GuestTools.ShouldCheck(new VmConfig { GuestOs = "other" }));
    }

    [Fact]
    public void The_ISO_a_machine_already_uses_is_found()
    {
        var iso = Path.Combine(_folder, "virtio-win-0.1.262.iso");
        File.WriteAllText(iso, "iso");
        var library = new[]
        {
            new VmConfig { IsoPath = Path.Combine(_folder, "ubuntu.iso") },
            new VmConfig { SecondaryIsoPath = iso }
        };

        Assert.Equal(iso, GuestTools.FindVirtioWinIso(null, library, Path.Combine(_folder, "absent")));
    }

    [Fact]
    public void The_one_chosen_before_comes_first_then_the_newest_downloaded()
    {
        var downloads = Directory.CreateDirectory(Path.Combine(_folder, "Downloads")).FullName;
        var older = Path.Combine(downloads, "virtio-win-0.1.240.iso");
        var newer = Path.Combine(downloads, "virtio-win-0.1.262.iso");
        File.WriteAllText(older, "old");
        File.WriteAllText(newer, "new");
        File.SetLastWriteTimeUtc(older, DateTime.UtcNow.AddDays(-30));

        Assert.Equal(newer, GuestTools.FindVirtioWinIso(null, Array.Empty<VmConfig>(), downloads));
        Assert.Equal(older, GuestTools.FindVirtioWinIso(older, Array.Empty<VmConfig>(), downloads));
        Assert.Equal(newer, GuestTools.FindVirtioWinIso(Path.Combine(_folder, "gone.iso"), Array.Empty<VmConfig>(), downloads));
    }

    [Fact]
    public void Windows_on_ARM_is_known_by_the_registry_not_by_what_the_emulated_agent_starts()
    {
        // The agent is x64, emulated on ARM: a PowerShell it started read PROCESSOR_ARCHITECTURE=AMD64, and virtio-win's
        // x64 installer would have put x64 drivers.
        foreach (var script in new[] { GuestTools.WindowsToolsScript, WindowsUnattendedSetup.FirstLogonScript })
        {
            Assert.Contains(GuestTools.WindowsArm64Condition, script);
            Assert.DoesNotContain("$env:PROCESSOR_ARCHITECTURE", script);
            Assert.Contains("pnputil.exe /add-driver", script);
            Assert.Contains("'Spice Agent*'", script);
        }

        // This PC is x64: the condition must read false here, as it reads true on an ARM64 Windows.
        Assert.Equal("pc", RunPowerShell($"if ({GuestTools.WindowsArm64Condition}) {{ 'arm' }} else {{ 'pc' }}"));
    }

    [Fact]
    public void The_Windows_scripts_parse_with_ARM64s_part_put_in()
    {
        foreach (var script in new[] { GuestTools.WindowsToolsScript, WindowsUnattendedSetup.FirstLogonScript })
        {
            var file = Path.Combine(_folder, "script.ps1");
            File.WriteAllText(file, script, new System.Text.UTF8Encoding(true));
            var check = $"$errors = $null; [Management.Automation.Language.Parser]::ParseFile('{file}', [ref]$null, [ref]$errors) | Out-Null; " +
                "$errors | ForEach-Object { $_.Message }; $errors.Count";
            Assert.Equal("0", RunPowerShell(check));
        }
    }

    private static string RunPowerShell(string script)
    {
        var start = new System.Diagnostics.ProcessStartInfo("powershell.exe",
            "-NoProfile -NonInteractive -EncodedCommand " + Convert.ToBase64String(System.Text.Encoding.Unicode.GetBytes(script)))
        {
            RedirectStandardOutput = true,
            UseShellExecute = false
        };
        using var process = System.Diagnostics.Process.Start(start)!;
        var output = process.StandardOutput.ReadToEnd().Trim();
        process.WaitForExit();
        return output;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr LoadKeyboardLayout(string id, uint flags);

    [DllImport("user32.dll")]
    private static extern bool UnloadKeyboardLayout(IntPtr layout);

    [DllImport("user32.dll")]
    private static extern int GetKeyboardLayoutList(int count, IntPtr[]? layouts);

    private static HashSet<IntPtr> Layouts()
    {
        var count = GetKeyboardLayoutList(0, null);
        var layouts = new IntPtr[count];
        GetKeyboardLayoutList(count, layouts);
        return layouts.ToHashSet();
    }
}
