using WinQEMU.Core.Models;
using WinQEMU.Core.Qemu;
using Xunit;

namespace WinQEMU.Core.Tests;

public class GuestOsCatalogTests
{
    [Fact]
    public void Download_pages_are_https_pages_not_files()
    {
        foreach (var profile in GuestOsCatalog.Profiles.Where(p => p.DownloadPage is not null))
        {
            Assert.True(Uri.TryCreate(profile.DownloadPage, UriKind.Absolute, out var page), profile.Key);
            Assert.Equal(Uri.UriSchemeHttps, page!.Scheme);
            // A page that lists the current releases, never an ISO address that goes stale with the next one.
            Assert.False(page.AbsolutePath.EndsWith(".iso", StringComparison.OrdinalIgnoreCase), profile.Key);
        }
    }

    [Fact]
    public void Families_come_in_catalog_order() =>
        Assert.Equal(new[] { "Windows", "Linux", "BSD", "Other" }, GuestOsCatalog.Families);

    [Fact]
    public void Keys_are_unique() =>
        Assert.Equal(GuestOsCatalog.Profiles.Count, GuestOsCatalog.Profiles.Select(p => p.Key).Distinct().Count());

    [Theory]
    // A description as an OVF from elsewhere gives it: the derivative wins over what it is based on.
    [InlineData("Linux Mint 22 (Ubuntu based)", "linux-mint")]
    [InlineData("Kali GNU/Linux Rolling (Debian based)", "kali")]
    [InlineData("Rocky Linux 9", "rhel")]
    [InlineData("pfSense 2.8 (FreeBSD 15)", "pfsense")]
    [InlineData("Other 64-bit architecture", "other")]
    public void Descriptions_map_to_the_most_precise_profile(string description, string expected) =>
        Assert.Equal(expected, WinQEMU.Core.Import.GuestOsMapping.FromOvf(null, null, null, description));

    [Fact]
    public void Every_mapped_key_is_a_profile()
    {
        foreach (var id in new[] { "linux-mint", "pop-os", "zorin", "kali", "manjaro", "ubuntu", "debian", "fedora", "rhel",
                     "opensuse", "arch", "nixos", "alpine", "freebsd", "pfsense", "opnsense", "linux", "other" })
            Assert.NotNull(GuestOsCatalog.Find(id));
    }

    [Theory]
    [InlineData("windows-11")]
    [InlineData("ubuntu")]
    [InlineData("debian")]
    [InlineData("fedora")]
    [InlineData("opensuse")]
    public void Main_systems_have_a_download_page(string key) =>
        Assert.NotNull(GuestOsCatalog.Find(key)?.DownloadPage);

    /// <summary>Every profile the catalog can give a new machine: each system on each of its processors, and the former keys.</summary>
    public static TheoryData<string, GuestArchitecture> EveryPair()
    {
        var data = new TheoryData<string, GuestArchitecture>();
        foreach (var profile in GuestOsCatalog.Systems.Concat(GuestOsCatalog.Variants).Concat(GuestOsCatalog.Profiles).Distinct())
            data.Add(profile.Key, profile.Architecture);
        return data;
    }

    [Theory]
    [MemberData(nameof(EveryPair))]
    public void Every_system_on_every_processor_it_lists_makes_a_machine_qemu_accepts(string key, GuestArchitecture architecture)
    {
        // The guard on the catalog: a pair that could not start (BIOS or SATA on a virt board, a PC processor model for
        // another emulator) never reaches the wizard.
        var folder = Path.Combine(Path.GetTempPath(), "winqemu-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            File.WriteAllText(Path.Combine(folder, "disk0.qcow2"), "");
            File.WriteAllText(Path.Combine(folder, "setup.iso"), "");
            var profile = GuestOsCatalog.Find(key, architecture)!;
            var vm = Fixtures.Vm();
            vm.FolderPath = folder;
            vm.GuestOs = key;
            vm.Architecture = architecture;
            vm.Firmware = profile.Firmware;
            vm.CpuModel = VmConfig.DefaultCpuModelFor(key, architecture);
            vm.Disks[0].Bus = profile.DiskBus;
            vm.NetworkAdapters.Add(new NetworkAdapterConfig { Model = profile.NicModel });
            vm.IsoPath = "setup.iso";
            vm.BootFromIso = true;

            Assert.Equal(architecture, profile.Architecture);
            Assert.Empty(QemuArgumentBuilder.Validate(vm, Fixtures.Installation()));
            Assert.NotEmpty(Fixtures.Build(vm));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void Every_system_lists_a_pc_first_and_each_processor_once()
    {
        foreach (var system in GuestOsCatalog.Systems)
        {
            var processors = GuestOsCatalog.ArchitecturesOf(system.Key).Select(p => p.Architecture).ToList();
            Assert.Equal(GuestArchitecture.X86_64, processors[0]);
            Assert.Equal(processors.Count, processors.Distinct().Count());
        }
    }

    [Fact]
    public void Only_what_was_tried_is_validated_off_the_pc()
    {
        var validated = GuestOsCatalog.Variants.Where(p => p.Support == GuestOsSupport.Validated)
            .Select(p => p.Key).Distinct().Order();
        Assert.Equal(new[] { "alpine", "freebsd", "windows-11" }, validated);
    }

    [Fact]
    public void Freebsd_is_validated_on_arm64_only_off_the_pc()
    {
        // Seen booting on ARM64 by Netris89 (pull request 7); RISC-V untried.
        Assert.Equal(GuestOsSupport.Experimental, GuestOsCatalog.Find("freebsd", GuestArchitecture.Riscv64)!.Support);
        Assert.Equal(GuestOsSupport.Validated, GuestOsCatalog.Find("freebsd", GuestArchitecture.Aarch64)!.Support);
    }

    [Fact]
    public void A_profile_never_says_it_is_emulated()
    {
        // Whether a processor is emulated depends on the PC (ARM64 runs natively on an ARM64 one): the wizard says it,
        // so a variant keeps its system's caveats, and the "other" variants have none (the PC one speaks of BIOS).
        foreach (var variant in GuestOsCatalog.Variants.Where(v => v.Key != "other" && v.Key != "windows-11"))
            Assert.Equal(GuestOsCatalog.Find(variant.Key)!.Caveats, variant.Caveats);
        Assert.All(GuestOsCatalog.Variants.Where(v => v.Key == "other"), v => Assert.Empty(v.Caveats));
    }

    [Theory]
    [InlineData("windows-11-arm64", "windows-11", GuestArchitecture.Aarch64)]
    [InlineData("linux-arm64", "linux", GuestArchitecture.Aarch64)]
    [InlineData("linux-armv7", "linux", GuestArchitecture.Arm)]
    [InlineData("linux-riscv64", "linux", GuestArchitecture.Riscv64)]
    [InlineData("linux-loongarch64", "linux", GuestArchitecture.Loongarch64)]
    [InlineData("linux-i386", "linux", GuestArchitecture.I386)]
    public void A_former_key_finds_its_system_on_its_processor(string former, string system, GuestArchitecture architecture)
    {
        // Machines created under the former per-processor profiles keep their key in their descriptor.
        var found = GuestOsCatalog.Find(former)!;
        var pair = GuestOsCatalog.Find(system, architecture)!;

        Assert.Equal(architecture, found.Architecture);
        Assert.Equal(pair with { Key = former, DisplayName = found.DisplayName }, found);
        Assert.Same(found, GuestOsCatalog.Find(former, architecture));
    }

    [Fact]
    public void Windows_11_on_arm_keeps_what_its_installation_was_validated_with()
    {
        var arm = GuestOsCatalog.Find("windows-11", GuestArchitecture.Aarch64)!;

        Assert.Equal(("windows-11", "Windows", DiskBus.Nvme, NicModel.VirtioNet, FirmwareType.Uefi, 4096),
            (arm.Key, arm.Family, arm.DiskBus, arm.NicModel, arm.Firmware, arm.MemoryMb));
        Assert.Equal("neoverse-n1", VmConfig.DefaultCpuModelFor("windows-11", GuestArchitecture.Aarch64));
        Assert.Equal("neoverse-n1", VmConfig.DefaultCpuModelFor("windows-11-arm64"));
        Assert.Equal(VmConfig.DefaultCpuModel, VmConfig.DefaultCpuModelFor("windows-11"));
    }

    [Fact]
    public void Freebsd_hides_the_hypervisor_on_a_pc_only()
    {
        Assert.Equal(GuestOsCatalog.BsdCpuModel, VmConfig.DefaultCpuModelFor("freebsd"));
        Assert.Equal(GuestArchitectures.Of(GuestArchitecture.Aarch64).CpuModel,
            VmConfig.DefaultCpuModelFor("freebsd", GuestArchitecture.Aarch64));
    }

    [Fact]
    public void A_pair_the_catalog_does_not_list_still_tells_the_family()
    {
        // A descriptor edited by hand: Debian on LoongArch is not offered, but the machine is still a Linux one.
        var found = GuestOsCatalog.Find("debian", GuestArchitecture.Loongarch64)!;

        Assert.Equal(("debian", "Linux"), (found.Key, found.Family));
    }
}