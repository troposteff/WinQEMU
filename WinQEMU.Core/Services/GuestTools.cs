using System.Text;
using WinQEMU.Core.Models;
using WinQEMU.Core.Qemu;
using WinQEMU.Core.Text;

namespace WinQEMU.Core.Services
{
    public enum GuestToolsState
    {
        /// <summary>Not looked at yet, or the machine is not running.</summary>
        Unknown,
        /// <summary>Waiting for the guest agent, which may still be booting.</summary>
        Checking,
        /// <summary>No agent answered: nothing works that goes through the guest.</summary>
        AgentMissing,
        /// <summary>
        /// The agent answers, but its distribution holds it back (guest-exec blocked, or what it runs confined by
        /// SELinux): nothing can be fixed through it, and the command typed in the guest lifts both.
        /// </summary>
        Restricted,
        /// <summary>The agent answers, but the rest of the tools are not there (clipboard, display drivers).</summary>
        Incomplete,
        Complete
    }

    /// <param name="Missing">What is missing, in English, for the machine's log; null when nothing is.</param>
    public sealed record GuestToolsReport(GuestToolsState State, string Text, string? Missing = null);

    /// <summary>
    /// The guest's side of WinQEMU, as VMware Tools are VMware's: qemu-guest-agent, on which shared folders,
    /// file drops, the display size and the network chart depend, and spice-vdagent for the clipboard; on
    /// Windows, virtio-win's guest tools (drivers, spice agent) and the agent, a separate installer on the same
    /// ISO. Found missing, they are installed in a click (see the shell's install flow).
    /// </summary>
    /// <remarks>
    /// Without an agent nothing can be run in the guest. On Linux the first step is typed at its keyboard
    /// (Input.KeyboardText): the package manager's command in a terminal the user opened, with sudo's password.
    /// On Windows, WinQEMU puts virtio-win's ISO in the drive and the user starts its two installers (the guest
    /// tools, then guest-agent\qemu-ga-x86_64.msi); the tools must come first, as the agent talks through the
    /// virtio-serial driver they bring (uninstalling the tools silenced an agent that had worked).
    /// Typing that in the Run box was tried and dropped: a PowerShell command typed there, started elevated, is
    /// exactly the "ClickFix" attack, and Microsoft Defender stopped it (Behavior:Win32/SuspClickFix, severity 5)
    /// and killed the virtio installer it had started. A protection is not to be worked around.
    /// Everything else goes through the agent, as SYSTEM or root, without a question: on Windows, Red Hat's
    /// publisher is trusted first, or each virtio driver would ask "Installer ce logiciel de périphérique ?".
    /// </remarks>
    public static class GuestTools
    {
        /// <summary>How long an agent may take to answer after a start before it is said missing.</summary>
        public static readonly TimeSpan AgentWait = TimeSpan.FromMinutes(3);

        /// <summary>
        /// The same for an emulated machine (TCG): Windows 11 on ARM, cold-booted after a guest reboot, had its agent
        /// answer after about 6 min, and was said to have no agent at 3 min (08/12/2026). Seen once a guest reboot
        /// started a new QEMU process, and with it a new check, under TCG as under WHPX.
        /// </summary>
        public static readonly TimeSpan EmulatedAgentWait = TimeSpan.FromMinutes(10);

        /// <summary>How long the agent of <paramref name="session"/> may take to answer after a start.</summary>
        public static TimeSpan AgentWaitFor(Qemu.VmSession session) => session.IsEmulated ? EmulatedAgentWait : AgentWait;

        /// <summary>
        /// Whether Windows runs on ARM64, in a PowerShell condition. Not $env:PROCESSOR_ARCHITECTURE: the guest agent
        /// exists for x64 only and runs emulated, and what it starts reads "AMD64" there; the machine's own value is in
        /// the registry.
        /// </summary>
        public const string WindowsArm64Condition =
            @"(Get-ItemProperty 'HKLM:\SYSTEM\CurrentControlSet\Control\Session Manager\Environment').PROCESSOR_ARCHITECTURE -eq 'ARM64'";

        /// <summary>
        /// PowerShell for Windows on ARM, with $root the virtio-win drive: what virtio-win-guest-tools.exe would install,
        /// for ARM64. Sets $code: msiexec's, or 32 when the installer holds no clipboard agent.
        /// </summary>
        /// <remarks>
        /// The installer is x64 and would put x64 drivers on an ARM64 Windows: the ARM64 drivers are added one by one by
        /// pnputil. The clipboard agent (spice-vdagent) exists for x64 only, which Windows on ARM runs emulated, like the
        /// guest agent; it is taken out of the installer, a WiX Burn bundle. Not by its "/layout", which only copied the
        /// bundle itself (virtio-win 0.1.302): its packages are a cabinet appended to the program, whose place the
        /// ".wixburn" section gives (the program's size, then each container's: the interface's, then the packages').
        /// The cabinet names them a0, a1…: the clipboard agent is found by its product name and platform. Seen running on
        /// Windows 11 ARM64, 0.10.0-5.
        /// </remarks>
        public const string WindowsArm64Tools = """
            Get-ChildItem $root -Recurse -Filter *.inf | Where-Object { $_.FullName -match '\\w11\\ARM64\\' } |
                ForEach-Object { pnputil.exe /add-driver $_.FullName /install | Out-Null }
            $code = 32
            $layout = Join-Path ([IO.Path]::GetTempPath()) ('winqemu-' + [guid]::NewGuid())
            New-Item $layout -ItemType Directory -Force | Out-Null
            $bundle = [IO.File]::OpenRead((Join-Path $root 'virtio-win-guest-tools.exe'))
            try {
                $reader = New-Object IO.BinaryReader($bundle)
                $bundle.Position = 0x3C; $pe = $reader.ReadInt32()
                $bundle.Position = $pe + 6; $sections = $reader.ReadUInt16()
                $bundle.Position = $pe + 20; $table = $pe + 24 + $reader.ReadUInt16()
                for ($i = 0; $i -lt $sections; $i++) {
                    $bundle.Position = $table + 40 * $i
                    if ([Text.Encoding]::ASCII.GetString($reader.ReadBytes(8)).TrimEnd([char]0) -ne '.wixburn') { continue }
                    $bundle.Position = $table + 40 * $i + 20; $bundle.Position = $reader.ReadUInt32()
                    if ($reader.ReadUInt32() -ne 0x00f14300) { break }
                    $null = $reader.ReadBytes(20); $stub = $reader.ReadUInt32(); $null = $reader.ReadBytes(16)
                    if ($reader.ReadUInt32() -lt 2) { break }
                    $interface = $reader.ReadUInt32(); $left = [long]$reader.ReadUInt32()
                    $bundle.Position = $stub + $interface
                    $cabinet = [IO.File]::Create((Join-Path $layout 'packages.cab'))
                    $buffer = New-Object byte[] 1048576
                    while ($left -gt 0) {
                        $read = $bundle.Read($buffer, 0, [Math]::Min($buffer.Length, $left))
                        if ($read -le 0) { break }
                        $cabinet.Write($buffer, 0, $read); $left -= $read
                    }
                    $cabinet.Close()
                    expand.exe (Join-Path $layout 'packages.cab') -F:* $layout | Out-Null
                    break
                }
            } catch {
            } finally { $bundle.Close() }
            $installer = New-Object -ComObject WindowsInstaller.Installer
            foreach ($package in Get-ChildItem $layout -File -ErrorAction SilentlyContinue) {
                try {
                    $database = $installer.GetType().InvokeMember('OpenDatabase', 'InvokeMethod', $null, $installer, @($package.FullName, 0))
                    $summary = $database.GetType().InvokeMember('SummaryInformation', 'GetProperty', $null, $database, $null)
                    $platform = $summary.GetType().InvokeMember('Property', 'GetProperty', $null, $summary, @(7))
                    $view = $database.GetType().InvokeMember('OpenView', 'InvokeMethod', $null, $database, @("SELECT Value FROM Property WHERE Property='ProductName'"))
                    $view.GetType().InvokeMember('Execute', 'InvokeMethod', $null, $view, $null)
                    $record = $view.GetType().InvokeMember('Fetch', 'InvokeMethod', $null, $view, $null)
                    $name = $record.GetType().InvokeMember('StringData', 'GetProperty', $null, $record, @(1))
                    $view.GetType().InvokeMember('Close', 'InvokeMethod', $null, $view, $null)
                    $database = $view = $record = $summary = $null
                    [GC]::Collect(); [GC]::WaitForPendingFinalizers()
                } catch { continue }
                if ($name -like 'Spice Agent*' -and $platform -like 'x64;*') {
                    $code = (Start-Process msiexec.exe -ArgumentList '/i', "`"$($package.FullName)`"", '/qn', '/norestart' -Wait -PassThru).ExitCode
                    break
                }
            }
            Remove-Item $layout -Recurse -Force -ErrorAction SilentlyContinue
            """;

        /// <summary>
        /// Run by the agent as SYSTEM: trusts Red Hat's publisher (from a driver catalog's signature, as the
        /// unattended installation does), then installs virtio-win's guest tools without a question (on ARM64,
        /// <see cref="WindowsArm64Tools"/>). Exit 30: no virtio-win drive; 32: no clipboard agent for ARM64.
        /// </summary>
        public static readonly string WindowsToolsScript = """
            $ProgressPreference = 'SilentlyContinue'
            # A drive of the virtual machine (QEMU's DVD drive, where WinQEMU inserted the ISO), never any drive: a user of
            # the guest could letter a USB stick or a mounted ISO ("Microsoft Virtual DVD-ROM") first, and have SYSTEM run
            # its program and trust its certificate.
            $letters = Get-CimInstance Win32_CDROMDrive | Where-Object { $_.PNPDeviceID -like '*VEN_QEMU*' -and $_.Drive } | ForEach-Object { $_.Drive + '\' }
            $root = $letters | Where-Object { Test-Path (Join-Path $_ 'virtio-win-guest-tools.exe') } | Select-Object -First 1
            if (-not $root) { exit 30 }
            # Red Hat's own certificate only, from a valid signature: whatever signed the first catalog went into the
            # machine's trusted publishers.
            foreach ($catalog in Get-ChildItem (Join-Path $root 'Balloon') -Recurse -Filter *.cat -ErrorAction SilentlyContinue) {
              $signature = Get-AuthenticodeSignature $catalog.FullName
              if ($signature.Status -eq 'Valid' -and $signature.SignerCertificate.Subject -match '(^|, )O="?Red Hat, Inc\.?"?(,|$)') {
                $store = New-Object Security.Cryptography.X509Certificates.X509Store('TrustedPublisher', 'LocalMachine')
                $store.Open('ReadWrite'); $store.Add($signature.SignerCertificate); $store.Close()
                break
              }
            }
            if ({ARM64}) {
                {ARM64_TOOLS}
                exit $code
            }
            $process = Start-Process (Join-Path $root 'virtio-win-guest-tools.exe') -ArgumentList '/install', '/quiet', '/norestart' -Wait -PassThru
            exit $process.ExitCode
            """.Replace("{ARM64}", WindowsArm64Condition, StringComparison.Ordinal)
            .Replace("{ARM64_TOOLS}", WindowsArm64Tools, StringComparison.Ordinal);

        /// <summary>
        /// Typed in a terminal of the guest: the agent and the clipboard agent from whichever package manager
        /// the distribution has, the agent freed of what its distribution holds it back with
        /// (<see cref="LinuxReleaseAgent"/>), then started again (its unit waits for the virtio port, which is there).
        /// </summary>
        public const string LinuxInstallCommand =
            "sudo sh -c 'if command -v apt-get >/dev/null; then apt-get install -y qemu-guest-agent spice-vdagent; " +
            "elif command -v dnf >/dev/null; then dnf install -y qemu-guest-agent spice-vdagent " + FedoraPerl + "; " +
            "elif command -v zypper >/dev/null; then zypper -n in qemu-guest-agent spice-vdagent; " +
            "elif command -v pacman >/dev/null; then pacman -S --noconfirm qemu-guest-agent spice-vdagent; fi; " +
            LinuxReleaseAgent + "'";

        /// <summary>
        /// What an unattended installation by WinQEMU does to the agent (LinuxUnattendedSetup.UnconfinedAgent and
        /// OpenSuseAgentCommands), for a guest installed by hand: the agent's SELinux domain made permissive (Fedora,
        /// openSUSE: what it ran could not list /home nor load 9pnet_fd), and openSUSE's unit without its
        /// "--block-rpcs=guest-exec,…" ("Command guest-exec has been disabled"). Without them shared folders, file
        /// copies and drags failed on such a guest with the agent answering, and nothing said why.
        /// </summary>
        /// <remarks>
        /// Typed, not run by the agent: a blocked guest-exec runs nothing, and a confined one may not load a policy
        /// module. Inside the single quotes of "sh -c": double quotes only. The agent is started (not restarted: on
        /// Debian the package has started it already, and a restart killed what WinQEMU had just begun through it) and
        /// its command line read: openSUSE's unit says only "${FILTER_RPC_ARGS}", set in /usr/etc/sysconfig/qemu-ga, so
        /// the unit's text does not show the block. Where the running agent blocks guest-exec (a block list naming it,
        /// or an allow list without it, as the Red Hat family's), the filter is emptied in /etc/sysconfig/qemu-ga, the
        /// administrator's file that openSUSE's unit and Red Hat's both read last, and the agent restarted; a
        /// distribution that does not block it is left alone. BLACKLIST_RPC is the variable's older name. Fedora's unit
        /// reads QEMU_GA_ARGS instead ("QEMU_GA_ARGS=--block-rpcs=…"), emptied too (other options there go with it):
        /// FILTER_RPC_ARGS did nothing there, and a block was lifted only because the unit turns a BLACKLIST_RPC line
        /// into "QEMU_GA_ARGS=--block-rpcs=" (a rewrite for upgrades from QEMU before 9.1, seen on Fedora 45), which
        /// qemu-ga accepts as an empty list.
        /// </remarks>
        public const string LinuxReleaseAgent =
            "if command -v semodule >/dev/null; then echo \"(typepermissive virt_qemu_ga_t)\" >/tmp/winqemu_qemu_ga.cil; " +
            "semodule -i /tmp/winqemu_qemu_ga.cil; rm -f /tmp/winqemu_qemu_ga.cil; fi; " +
            "systemctl start qemu-guest-agent; sleep 2; " +
            "case \"$(ps -C qemu-ga -o args=)\" in *allow-rpcs*guest-exec*) ;; " +
            "*block-rpcs*guest-exec*|*blacklist*guest-exec*|*allow-rpcs*) " +
            "printf \"FILTER_RPC_ARGS=\\nQEMU_GA_ARGS=\\nBLACKLIST_RPC=\\n\" >>/etc/sysconfig/qemu-ga; systemctl restart qemu-guest-agent;; esac";

        /// <summary>
        /// Perl as WinQEMU's guest programs need it, in Fedora's packages: the interpreter and the core modules they use
        /// (IO::Handle, Socket, %! for Errno), which Fedora ships apart.
        /// </summary>
        /// <remarks>
        /// The file drop's receiver, the pull's sender and the shared folders' pump are Perl, there on Debian and Ubuntu
        /// (perl-base is essential) and on openSUSE, but not on a Fedora installed with Xfce: a drag out of the guest
        /// read its list, then failed on "Failed to execute child process "perl" (No such file or directory)".
        /// </remarks>
        public const string FedoraPerl = "perl-interpreter perl-IO perl-Socket perl-Errno";

        /// <summary>
        /// Run by the agent as root: what is missing, without a question. The clipboard agent for a guest with a desktop
        /// only, and Perl (see <see cref="FedoraPerl"/>). Exit 31: no known package manager.
        /// </summary>
        public static readonly string LinuxToolsScript = """
            export DEBIAN_FRONTEND=noninteractive
            packages=
            desktop=
            for f in /usr/share/xsessions/*.desktop /usr/share/wayland-sessions/*.desktop; do [ -e "$f" ] && desktop=1; done
            if [ -n "$desktop" ] && ! command -v spice-vdagent >/dev/null; then packages=spice-vdagent; fi
            if command -v apt-get >/dev/null; then apt-get install -y $packages perl-base
            elif command -v dnf >/dev/null; then dnf install -y $packages {FEDORA_PERL}
            elif command -v zypper >/dev/null; then zypper -n in $packages perl
            elif command -v pacman >/dev/null; then pacman -S --noconfirm --needed $packages perl
            else exit 31; fi
            """.Replace("{FEDORA_PERL}", FedoraPerl, StringComparison.Ordinal).ReplaceLineEndings("\n");

        /// <summary>Whether the machine's profile is one WinQEMU has tools for.</summary>
        public static bool Applies(VmConfig config) =>
            GuestOsCatalog.Find(config.GuestOs)?.Family is "Windows" or "Linux";

        /// <summary>
        /// Whether a machine runs its installed system: during an installation (unattended or from an ISO) no
        /// agent can be there yet, and saying it is missing would only alarm.
        /// </summary>
        /// <remarks>
        /// "Boot from the ISO" counts only with an ISO in the drive, as for QEMU's boot order (QemuArgumentBuilder): the
        /// user's openSUSE, installed by hand, had its ISO taken out but the box left ticked, and booted its disk; it was
        /// taken for one still installing, never checked, and "Install guest tools" was never offered for its agent,
        /// which openSUSE holds back (04/12/2026).
        /// </remarks>
        public static bool ShouldCheck(VmConfig config) =>
            Applies(config)
            && !(config.BootFromIso && !string.IsNullOrWhiteSpace(config.IsoPath))
            && config.UnattendedSetup == UnattendedSetupState.None;

        public static bool IsWindows(VmConfig config) => GuestOsCatalog.Find(config.GuestOs)?.Family == "Windows";

        /// <summary>
        /// Asked of a Linux guest: whether spice-vdagent is there, and whether it has a desktop at all. Without
        /// one (a server, like the user's Debian), the clipboard agent has nothing to do, and calling the tools
        /// incomplete only nagged. A desktop is known by the sessions it declares to its display manager;
        /// "systemctl get-default" said graphical.target on that Debian too. And whether Perl is there with the modules
        /// WinQEMU's guest programs use (see <see cref="FedoraPerl"/>).
        /// </summary>
        public const string LinuxCheckScript =
            "command -v spice-vdagent >/dev/null && echo present; " +
            // One by one: "ls a b" fails as soon as one of the two folders is missing, and a guest with X11 sessions only
            // (Fedora with Xfce) or Wayland ones only (Ubuntu) was said to have no desktop.
            "desktop=; for f in /usr/share/xsessions/*.desktop /usr/share/wayland-sessions/*.desktop; do [ -e \"$f\" ] && desktop=1; done; " +
            "[ -n \"$desktop\" ] || echo headless; " +
            "perl -MIO::Handle -MSocket -e 'my $e = $!{EBUSY}' 2>/dev/null && echo perl; " +
            // What SELinux denies a confined agent's commands (Fedora or openSUSE installed by hand), and what file copies
            // need: writing in a user's folder. Not "ls /home", which Fedora 45 allows (so does listing the folder; reading
            // a file in it is denied), nor /sys/fs/selinux/enforce, which a confined agent may not even see. Only for a
            // command running in the agent's own SELinux domain: a home that root cannot write for another reason (NFS,
            // read-only) is not something the typed command lifts, and the offer would come back for ever.
            "if grep -q virt_qemu_ga_t /proc/self/attr/current 2>/dev/null; then for d in /home/*/; do [ -d \"$d\" ] || continue; " +
            "t=$(mktemp -p \"$d\" .winqemu-XXXXXX 2>/dev/null) && rm -f \"$t\" || echo confined; break; done; fi";

        /// <summary>
        /// Whether the agent refused to run anything: openSUSE starts it with guest-exec blocked, and QEMU's agent
        /// answers "Command guest-exec has been disabled".
        /// </summary>
        public static bool IsExecDisabled(string agentError) =>
            agentError.Contains("guest-exec", StringComparison.OrdinalIgnoreCase)
            && agentError.Contains("disabled", StringComparison.OrdinalIgnoreCase);

        /// <summary>What the guest has, asked of its agent.</summary>
        public static async Task<GuestToolsReport> CheckAsync(GuestAgentClient agent, bool windowsGuest, CancellationToken cancellationToken = default)
        {
            GuestExecResult result;
            if (windowsGuest)
            {
                // spice-agent is the service virtio-win's guest tools install (seen on Windows 11 with 0.1.262). Five
                // minutes: Windows 11 ARM64 under TCG, which runs the agent's x64 PowerShell emulated, was still starting
                // it after 60 s (08/12/2026), and the tools stayed "unknown", with no button to install them.
                var script = "if (Get-Service spice-agent -ErrorAction SilentlyContinue) { 'present' }";
                result = await agent.RunAsync("powershell.exe",
                    new[] { "-NoProfile", "-NonInteractive", "-EncodedCommand", Convert.ToBase64String(Encoding.Unicode.GetBytes(script)) },
                    null, TimeSpan.FromMinutes(5), cancellationToken).ConfigureAwait(false);
            }
            else
            {
                try
                {
                    result = await agent.RunAsync("/bin/sh", new[] { "-c", LinuxCheckScript },
                        null, TimeSpan.FromSeconds(30), cancellationToken).ConfigureAwait(false);
                }
                catch (GuestAgentException ex) when (IsExecDisabled(ex.Message))
                {
                    // Before: "could not be checked", state unknown, and no way offered to fix it.
                    return new GuestToolsReport(GuestToolsState.Restricted, CoreText.GuestToolsRestricted, "guest-exec is blocked");
                }
            }

            return Report(result.Output, windowsGuest);
        }

        /// <summary>What the check's output means (<see cref="LinuxCheckScript"/>, or the Windows service found).</summary>
        public static GuestToolsReport Report(string output, bool windowsGuest)
        {
            bool Has(string word) => output.Contains(word, StringComparison.Ordinal);
            // First: whatever else is there, nothing WinQEMU runs in this guest reaches the user's files.
            if (!windowsGuest && Has("confined"))
                return new GuestToolsReport(GuestToolsState.Restricted, CoreText.GuestToolsRestricted, "SELinux confines the agent");
            // Before the clipboard: without Perl nothing is copied and no shared folder is mounted, desktop or not.
            if (!windowsGuest && !Has("perl"))
                return new GuestToolsReport(GuestToolsState.Incomplete, CoreText.GuestToolsNoPerl, "Perl");
            if (Has("present"))
                return new GuestToolsReport(GuestToolsState.Complete, CoreText.GuestToolsInstalled);
            if (Has("headless"))
                return new GuestToolsReport(GuestToolsState.Complete, CoreText.GuestToolsHeadless);
            return windowsGuest
                ? new GuestToolsReport(GuestToolsState.Incomplete, CoreText.GuestToolsIncompleteWindows, "virtio-win's guest tools")
                : new GuestToolsReport(GuestToolsState.Incomplete, CoreText.GuestToolsIncompleteLinux, "spice-vdagent");
        }

        /// <summary>Installs what the agent alone does not bring. Windows needs virtio-win's ISO in a drive.</summary>
        public static async Task<GuestExecResult> CompleteAsync(GuestAgentClient agent, bool windowsGuest, CancellationToken cancellationToken = default)
        {
            return windowsGuest
                ? await agent.RunAsync("powershell.exe",
                    new[] { "-NoProfile", "-NonInteractive", "-EncodedCommand", Convert.ToBase64String(Encoding.Unicode.GetBytes(WindowsToolsScript)) },
                    null, TimeSpan.FromMinutes(10), cancellationToken).ConfigureAwait(false)
                : await agent.RunAsync("/bin/sh", new[] { "-c", LinuxToolsScript }, null, TimeSpan.FromMinutes(10), cancellationToken)
                    .ConfigureAwait(false);
        }

        public static string Explain(GuestExecResult result) => result.ExitCode switch
        {
            30 => CoreText.GuestToolsNoVirtioDrive,
            32 => CoreText.GuestToolsNoArm64Clipboard,
            31 => CoreText.GuestToolsNoPackageManager,
            3010 => CoreText.GuestToolsRestartNeeded,
            _ => $"code {result.ExitCode} {result.Error.Trim()}".Trim()
        };

        /// <summary>
        /// virtio-win's ISO, without downloading anything: the one chosen before, else one a machine of the
        /// library uses (by its file name), else the newest in the user's Downloads folder. Null: the user is
        /// asked for it.
        /// </summary>
        public static string? FindVirtioWinIso(string? remembered, IEnumerable<VmConfig> library, string? downloads = null)
        {
            if (!string.IsNullOrWhiteSpace(remembered) && File.Exists(remembered))
                return remembered;

            foreach (var config in library)
            {
                foreach (var iso in new[] { config.IsoPath, config.SecondaryIsoPath })
                {
                    if (string.IsNullOrWhiteSpace(iso))
                        continue;
                    var path = config.ResolvePath(iso);
                    if (IsVirtioWinIso(path) && File.Exists(path))
                        return path;
                }
            }

            downloads ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            if (!Directory.Exists(downloads))
                return null;
            return new DirectoryInfo(downloads).EnumerateFiles("virtio-win*.iso")
                .OrderByDescending(f => f.LastWriteTimeUtc)
                .Select(f => f.FullName)
                .FirstOrDefault();
        }

        public static bool IsVirtioWinIso(string path) =>
            Path.GetFileName(path).StartsWith("virtio-win", StringComparison.OrdinalIgnoreCase)
            && path.EndsWith(".iso", StringComparison.OrdinalIgnoreCase);
    }
}
