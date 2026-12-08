using WinQEMU.Core.Text;

namespace WinQEMU.Core.Models
{
    /// <summary>
    /// Sensible defaults for a guest operating system, plus the caveats that come with it.
    /// </summary>
    /// <param name="Key">Stable identifier stored in <see cref="VmConfig.GuestOs"/>.</param>
    /// <param name="DisplayName">Name shown in the creation wizard.</param>
    /// <param name="Family">Grouping header, e.g. "Windows" or "Linux".</param>
    /// <param name="DiskBus">
    /// Chosen for what the installer can actually see. Windows has no inbox virtio-blk driver, so a
    /// virtio system disk makes setup report "no drive found" unless the driver ISO is supplied —
    /// these profiles default to SATA and mention virtio as an opt-in.
    /// </param>
    /// <param name="RtcLocalTime">Windows expects the hardware clock in local time; Unix expects UTC.</param>
    /// <param name="SuggestsVirtioDrivers">
    /// True when the guest would benefit from the virtio-win driver ISO in a second optical drive.
    /// </param>
    /// <param name="Caveats">
    /// Things that will bite the user during installation. Shown in the wizard rather than discovered
    /// halfway through a failed setup.
    /// </param>
    /// <param name="CpuModel">The <c>-cpu</c> value a new machine gets, when <see cref="VmConfig.DefaultCpuModel"/> does not suit.</param>
    /// <param name="Support">Whether this system has been seen working on this processor in WinQEMU, or only might.</param>
    public sealed record GuestOsProfile(
        string Key,
        string DisplayName,
        string Family,
        GuestArchitecture Architecture,
        FirmwareType Firmware,
        int CpuCount,
        int MemoryMb,
        long DiskCapacityBytes,
        DiskBus DiskBus,
        NicModel NicModel,
        bool RtcLocalTime,
        bool SuggestsVirtioDrivers,
        string Caveats = "",
        string? DownloadPage = null,
        string? CpuModel = null,
        GuestOsSupport Support = GuestOsSupport.Validated)
    {
        public double DiskCapacityGb => DiskCapacityBytes / 1024d / 1024d / 1024d;
    }

    /// <summary>
    /// How far a system is known to work on a processor. There is no "incompatible": a pair that cannot work is simply not
    /// in the catalog, so nothing offers it.
    /// </summary>
    public enum GuestOsSupport
    {
        /// <summary>Installed and started in WinQEMU on this processor.</summary>
        Validated,

        /// <summary>The system publishes an installer for this processor, and WinQEMU can build the machine, but no one has tried it here.</summary>
        Experimental,
    }

    /// <summary>
    /// The guest systems and the processors each runs on. One <see cref="GuestOsProfile"/> per system and processor: the
    /// system's first one (x86-64 for all of them) is in <see cref="Systems"/>, the others in <see cref="Variants"/>, made
    /// from it with only what differs. <see cref="VmConfig.GuestOs"/> holds the system's key and
    /// <see cref="VmConfig.Architecture"/> the processor, so <see cref="Find(string, GuestArchitecture)"/> gives a machine's profile.
    /// </summary>
    public static class GuestOsCatalog
    {
        private const long Gb = 1024L * 1024 * 1024;

        /// <summary>
        /// Windows 11 refuses to install without a TPM 2.0 and Secure Boot. QEMU can provide Secure
        /// Boot through the edk2 firmware, but a virtual TPM needs an external swtpm daemon that the
        /// Windows QEMU builds do not ship, so this is stated up front rather than left to fail.
        /// </summary>
        private static string Windows11Caveat => CoreText.GuestOsWindows11Caveat;

        private static string VirtioCaveat => CoreText.GuestOsVirtioCaveat;

        /// <summary>One entry per system, on its first processor, in the wizard's order.</summary>
        public static IReadOnlyList<GuestOsProfile> Systems { get; } = new[]
        {
            new GuestOsProfile("windows-11", "Windows 11", "Windows",
                GuestArchitecture.X86_64, FirmwareType.Uefi,
                4, 8192, 64 * Gb, DiskBus.Sata, NicModel.E1000e, true, true,
                Windows11Caveat + " " + VirtioCaveat, "https://www.microsoft.com/software-download/windows11"),

            new GuestOsProfile("windows-10", "Windows 10", "Windows",
                GuestArchitecture.X86_64, FirmwareType.Uefi,
                2, 4096, 64 * Gb, DiskBus.Sata, NicModel.E1000e, true, true,
                VirtioCaveat, "https://www.microsoft.com/software-download/windows10"),

            new GuestOsProfile("windows-server", "Windows Server 2019 / 2022 / 2025", "Windows",
                GuestArchitecture.X86_64, FirmwareType.Uefi,
                4, 8192, 80 * Gb, DiskBus.Sata, NicModel.E1000e, true, true,
                VirtioCaveat, "https://www.microsoft.com/evalcenter"),

            new GuestOsProfile("windows-7", "Windows 7 / 8.1", "Windows",
                GuestArchitecture.X86_64, FirmwareType.Bios,
                2, 2048, 40 * Gb, DiskBus.Ide, NicModel.Rtl8139, true, true,
                CoreText.GuestOsWindows7Caveat),

            Linux("ubuntu", "Ubuntu", 2, 4096, 32, "https://ubuntu.com/download/desktop"),
            Linux("debian", "Debian", 2, 4096, 32, "https://www.debian.org/download"),

            Linux("linux-mint", "Linux Mint", 2, 4096, 32, "https://www.linuxmint.com/download.php"),
            Linux("pop-os", "Pop!_OS", 2, 4096, 32, "https://system76.com/pop/download/"),
            Linux("zorin", "Zorin OS", 2, 4096, 32, "https://zorin.com/os/download/"),
            Linux("kali", "Kali Linux", 2, 4096, 40, "https://www.kali.org/get-kali/"),

            // Fedora was "Fedora / RHEL / Rocky": the enterprise family has a profile of its own, and machines created
            // under the old one keep it (the key did not change).
            Linux("fedora", "Fedora", 2, 4096, 32, "https://fedoraproject.org/"),
            Linux("rhel", "RHEL / Rocky Linux / AlmaLinux / CentOS Stream", 2, 4096, 32, "https://rockylinux.org/download"),
            Linux("opensuse", "openSUSE / SUSE Linux Enterprise", 2, 4096, 32, "https://get.opensuse.org/"),
            Linux("arch", "Arch Linux", 2, 2048, 20, "https://archlinux.org/download/"),
            Linux("manjaro", "Manjaro", 2, 4096, 32, "https://manjaro.org/products/download/x86"),
            Linux("nixos", "NixOS", 2, 4096, 32, "https://nixos.org/download/"),
            Linux("alpine", "Alpine Linux", 1, 1024, 8, "https://alpinelinux.org/downloads/"),

            new GuestOsProfile("linux", CoreText.GuestOsLinuxGeneric, "Linux",
                GuestArchitecture.X86_64, FirmwareType.Uefi,
                2, 4096, 32 * Gb, DiskBus.VirtioBlk, NicModel.VirtioNet, false, false),

            // FreeBSD and the firewalls built on it have virtio drivers in their kernel (vtblk, vtnet). "BSD" rather
            // than "Linux": the guest tools, shared folders and unattended installation are Linux and Windows only.
            Bsd("freebsd", "FreeBSD", 2, 2048, 20, "https://www.freebsd.org/where/"),
            Bsd("pfsense", "pfSense", 2, 2048, 16, "https://www.pfsense.org/download/", CoreText.GuestOsFirewallCaveat),
            Bsd("opnsense", "OPNsense", 2, 4096, 20, "https://opnsense.org/download/", CoreText.GuestOsFirewallCaveat),

            new GuestOsProfile("other", CoreText.GuestOsOther, "Other",
                GuestArchitecture.X86_64, FirmwareType.Bios,
                2, 2048, 20 * Gb, DiskBus.Sata, NicModel.E1000, false, false,
                CoreText.GuestOsOtherCaveat),
        };

        /// <summary>A 64-bit PC Linux: UEFI, virtio disk and card, UTC clock — what every current distribution boots.</summary>
        private static GuestOsProfile Linux(string key, string name, int cpus, int memoryMb, int diskGb, string page) =>
            new(key, name, "Linux", GuestArchitecture.X86_64, FirmwareType.Uefi, cpus, memoryMb, diskGb * Gb,
                DiskBus.VirtioBlk, NicModel.VirtioNet, false, false, DownloadPage: page);

        /// <summary>
        /// FreeBSD under WHPX (15.1, 04/12/2026). It sees "Microsoft Hv", attaches vmbus0 and hangs at "random: unblocking
        /// device", whatever the model: the hypervisor bit is hidden, and it then boots on QEMU's emulated devices. On the
        /// x86-64-v3 default it then panicked 3 boots out of 5 ("bad pte", "page fault" in pmap_remove_pages, after a
        /// process took a signal); on the v2 model it used to be, 9 out of 9 reached the installer.
        /// </summary>
        public const string BsdCpuModel = "qemu64,+sse4.1,+sse4.2,+popcnt,+aes,+ssse3,+xsave,-hypervisor";

        private static GuestOsProfile Bsd(string key, string name, int cpus, int memoryMb, int diskGb, string page,
            string caveats = "") =>
            new(key, name, "BSD", GuestArchitecture.X86_64, FirmwareType.Uefi, cpus, memoryMb, diskGb * Gb,
                DiskBus.VirtioBlk, NicModel.VirtioNet, false, false, caveats, page, BsdCpuModel);

        /// <summary>
        /// The systems on their other processors, emulated on a PC. Validated: installed and started in WinQEMU
        /// (Alpine 3.25 on each, Windows 11 ARM64 unattended, FreeBSD ARM64). Experimental: the system publishes an installer for that
        /// processor and the machine is built as for a validated one, untried. A system on a processor it does not list is
        /// not offered at all.
        /// </summary>
        public static IReadOnlyList<GuestOsProfile> Variants { get; } = new[]
        {
            // Windows on ARM. NVMe: its driver is inbox, where virtio-blk's would have to be loaded from the virtio-win
            // disc. neoverse-n1: Windows 11 wants ARMv8.1 atomics, which cortex-a72 lacks. 4 GB: emulated, more is wasted.
            On("windows-11", GuestArchitecture.Aarch64, GuestOsSupport.Validated) with
            {
                MemoryMb = 4096, DiskBus = DiskBus.Nvme, NicModel = NicModel.VirtioNet, CpuModel = "neoverse-n1",
                Caveats = Windows11Caveat,
                DownloadPage = "https://www.microsoft.com/software-download/windows11arm64",
            },

            On("ubuntu", GuestArchitecture.Aarch64) with { DownloadPage = "https://ubuntu.com/download/server/arm" },
            On("ubuntu", GuestArchitecture.Riscv64) with { DownloadPage = "https://ubuntu.com/download/risc-v" },
            On("debian", GuestArchitecture.Aarch64) with { DownloadPage = "https://www.debian.org/distrib/netinst" },
            On("debian", GuestArchitecture.Arm) with { DownloadPage = "https://www.debian.org/distrib/netinst" },
            On("debian", GuestArchitecture.Riscv64) with { DownloadPage = "https://www.debian.org/distrib/netinst" },
            On("fedora", GuestArchitecture.Aarch64),
            On("opensuse", GuestArchitecture.Aarch64),

            // Alpine has an ISO for every processor WinQEMU runs, and is what each was tried with.
            On("alpine", GuestArchitecture.Aarch64, GuestOsSupport.Validated),
            On("alpine", GuestArchitecture.Arm, GuestOsSupport.Validated),
            On("alpine", GuestArchitecture.Riscv64, GuestOsSupport.Validated),
            On("alpine", GuestArchitecture.Loongarch64, GuestOsSupport.Validated),
            On("alpine", GuestArchitecture.I386, GuestOsSupport.Validated),

            // The sizes and download pages of the "Linux ARM64"… profiles these replace.
            On("linux", GuestArchitecture.Aarch64) with { DownloadPage = "https://ubuntu.com/download/server/arm" },
            Small(On("linux", GuestArchitecture.Arm)),
            Small(On("linux", GuestArchitecture.Riscv64)),
            Small(On("linux", GuestArchitecture.Loongarch64)),
            Small(On("linux", GuestArchitecture.I386)),

            // On a PC the BSD model hides the hypervisor from FreeBSD; elsewhere, On gives the processor's own model.
            // ARM64: seen booting by Netris89 (pull request 7, 07/12/2026), once ARM64 machines got their own model.
            On("freebsd", GuestArchitecture.Aarch64, GuestOsSupport.Validated),
            On("freebsd", GuestArchitecture.Riscv64),

            // Not "BIOS and SATA, which almost any system can boot from": on a virt board it is UEFI and virtio. Without
            // the PC caveat (which systems to expect, and BIOS), true of none of them.
            On("other", GuestArchitecture.Aarch64) with { Caveats = string.Empty },
            On("other", GuestArchitecture.Arm) with { Caveats = string.Empty },
            On("other", GuestArchitecture.Riscv64) with { Caveats = string.Empty },
            On("other", GuestArchitecture.Loongarch64) with { Caveats = string.Empty },
            On("other", GuestArchitecture.I386) with { Caveats = string.Empty },
        };

        /// <summary>The sizes of the profiles each emulated processor once had as "Linux ARMv7"…: 2 GB, 16 GB.</summary>
        private static GuestOsProfile Small(GuestOsProfile profile) =>
            profile with { MemoryMb = 2048, DiskCapacityBytes = 16 * Gb, DownloadPage = "https://alpinelinux.org/downloads/" };

        /// <summary>
        /// <paramref name="key"/> on another processor. What a <c>virt</c> board lacks is replaced: UEFI (QEMU has no BIOS
        /// for it), virtio disk and card (no SATA, IDE or PC cards), the processor's own model (a PC model is unknown to its
        /// emulator). Whether it is emulated is not the profile's to say: that depends on this PC (the wizard asks
        /// QemuArgumentBuilder.ResolveAccelerator), and an ARM64 PC runs ARM64 natively.
        /// </summary>
        private static GuestOsProfile On(string key, GuestArchitecture architecture,
            GuestOsSupport support = GuestOsSupport.Experimental)
        {
            var system = Systems.First(p => p.Key == key);
            var pc = GuestArchitectures.Of(architecture).IsPc;
            return system with
            {
                Architecture = architecture,
                Support = support,
                Firmware = pc ? system.Firmware : FirmwareType.Uefi,
                DiskBus = pc ? system.DiskBus : DiskBus.VirtioBlk,
                NicModel = pc ? system.NicModel : NicModel.VirtioNet,
                CpuModel = null,
            };
        }

        /// <summary>
        /// The keys of the profiles that were one processor of a system, before a system could have several. Machines
        /// created under them keep their key, which finds the same settings under the name it had.
        /// </summary>
        private static readonly (string Key, string Name, string System, GuestArchitecture Architecture)[] FormerKeys =
        {
            ("windows-11-arm64", "Windows 11 ARM64", "windows-11", GuestArchitecture.Aarch64),
            ("linux-arm64", "Linux ARM64", "linux", GuestArchitecture.Aarch64),
            ("linux-armv7", "Linux ARMv7", "linux", GuestArchitecture.Arm),
            ("linux-riscv64", "Linux RISC-V 64", "linux", GuestArchitecture.Riscv64),
            ("linux-loongarch64", "Linux LoongArch64", "linux", GuestArchitecture.Loongarch64),
            ("linux-i386", "Linux x86 (i386)", "linux", GuestArchitecture.I386),
        };

        /// <summary>
        /// Each system, followed by the former per-processor profiles made from it, which carry their processor: what a
        /// key alone finds (<see cref="Find(string)"/>). The creation wizard lists <see cref="Systems"/>, and the processors
        /// of the one chosen (<see cref="ArchitecturesOf"/>).
        /// </summary>
        public static IReadOnlyList<GuestOsProfile> Profiles { get; } = Systems
            .SelectMany(system => FormerKeys.Where(f => f.System == system.Key)
                .Select(f => Variants.First(v => v.Key == f.System && v.Architecture == f.Architecture)
                    with { Key = f.Key, DisplayName = f.Name })
                .Prepend(system))
            .ToList();

        public static GuestOsProfile Default => Systems.First(p => p.Key == "linux");

        /// <summary>The families in catalog order (Windows, Linux, BSD, Other): the wizard's first choice, as in VMware's.</summary>
        public static IReadOnlyList<string> Families { get; } = Systems.Select(p => p.Family).Distinct().ToList();

        /// <summary>The system <paramref name="key"/> names, on its first processor (or the one a former key carries).</summary>
        public static GuestOsProfile? Find(string key) =>
            Profiles.FirstOrDefault(p => string.Equals(p.Key, key, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// The system <paramref name="key"/> names on <paramref name="architecture"/>: a machine's profile. A pair the
        /// catalog does not list (a descriptor written by hand) gives the system on its first processor, which still
        /// tells its family.
        /// </summary>
        public static GuestOsProfile? Find(string key, GuestArchitecture architecture)
        {
            var named = Find(key);
            if (named is null || named.Architecture == architecture)
                return named;
            var former = FormerKeys.FirstOrDefault(f => string.Equals(f.Key, key, StringComparison.OrdinalIgnoreCase));
            return ArchitecturesOf(former.System ?? named.Key).FirstOrDefault(p => p.Architecture == architecture) ?? named;
        }

        /// <summary>The processors a system runs on, its first one first: what the wizard's processor list offers.</summary>
        public static IReadOnlyList<GuestOsProfile> ArchitecturesOf(string key) =>
            Systems.Concat(Variants)
                .Where(p => string.Equals(p.Key, key, StringComparison.OrdinalIgnoreCase))
                .ToList();
    }
}
