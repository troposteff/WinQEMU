using System.Runtime.InteropServices;
using WinQEMU.Core.Models;
using WinQEMU.Core.Qemu;

namespace WinQEMU.Core.Tests;

/// <summary>
/// Accelerator, machine type, CPU and the USB controller — the flags that decide whether the guest
/// executes at all. Every assertion here corresponds to a way a VM was once silently unbootable.
/// </summary>
public class PlatformTests
{
    [Fact]
    public void Whpx_leaves_the_interrupt_controller_to_the_hypervisor()
    {
        // kernel-irqchip=off froze Windows guests with more than one vCPU on their boot spinner.
        var args = Fixtures.Build(Fixtures.Vm());

        Assert.Equal("whpx", Fixtures.Value(args, "-accel"));
    }

    [Fact]
    public void Whpx_turns_a_reboot_into_a_shutdown()
    {
        // An in-place reset never comes back from UEFI firmware under WHPX: QEMU stops the VM with
        // "Unexpected VP exit code 4". The session restarts the process instead.
        var args = Fixtures.Build(Fixtures.Vm());

        Assert.Equal("reboot=shutdown", Fixtures.Value(args, "-action"));
    }

    [Theory]
    [InlineData(GuestArchitecture.X86_64)]
    [InlineData(GuestArchitecture.Aarch64)]
    public void Tcg_turns_a_reboot_into_a_shutdown_too(GuestArchitecture architecture)
    {
        // Reset in place, the guest kept the same QEMU process, and the shell's once-per-process work (guest tools
        // check, shared folders, display) was never done again: a Windows on ARM guest rebooted without its agent
        // was never offered the guest tools.
        var vm = Fixtures.Vm();
        vm.Accelerator = AcceleratorType.Tcg;
        vm.Architecture = architecture;

        Assert.Equal("reboot=shutdown", Fixtures.Value(Fixtures.Build(vm), "-action"));
    }

    [Fact]
    public void Falls_back_to_tcg_when_whpx_is_unavailable()
    {
        var args = Fixtures.Build(Fixtures.Vm(), Fixtures.Installation(supportsWhpx: false));

        Assert.Equal("tcg,thread=multi", Fixtures.Value(args, "-accel"));
    }

    [Fact]
    public void Explicit_tcg_is_honoured_even_when_whpx_is_available()
    {
        var vm = Fixtures.Vm();
        vm.Accelerator = AcceleratorType.Tcg;

        Assert.Equal("tcg,thread=multi", Fixtures.Value(Fixtures.Build(vm), "-accel"));
    }

    [Fact]
    public void Explicit_whpx_survives_a_negative_probe()
    {
        // A false negative in detection must not lock the user out of acceleration.
        var vm = Fixtures.Vm();
        vm.Accelerator = AcceleratorType.Whpx;

        var args = Fixtures.Build(vm, Fixtures.Installation(supportsWhpx: false));

        Assert.Equal("whpx", Fixtures.Value(args, "-accel"));
    }

    [Fact]
    public void A_foreign_guest_architecture_forces_emulation()
    {
        // The other PC's processor, whichever this one is: on an ARM64 host aarch64 is native and x86-64 is the foreign
        // one (the test used to return there, and passed without checking anything).
        var vm = Fixtures.Vm();
        vm.Architecture = RuntimeInformation.OSArchitecture == Architecture.Arm64 ? GuestArchitecture.X86_64 : GuestArchitecture.Aarch64;

        Assert.Equal("tcg,thread=multi", Fixtures.Value(Fixtures.Build(vm), "-accel"));
    }

    [Fact]
    public void Cpu_model_is_passed_through_verbatim_under_tcg()
    {
        // Never rewritten to "max": under WHPX that model leaves the guest completely mute.
        var vm = Fixtures.Vm();
        vm.Accelerator = AcceleratorType.Tcg;
        vm.CpuModel = "qemu64,+sse4.1,+aes";

        Assert.Equal("qemu64,+sse4.1,+aes", Fixtures.Value(Fixtures.Build(vm), "-cpu"));
    }

    [Fact]
    public void Whpx_declares_the_xsave_state_that_carries_cet()
    {
        // WHPX passes the host's shadow-stack bit through regardless of the model. Without XSAVES and the
        // CET components, Linux guests never save the shadow-stack pointer, and processes on the same CPU
        // kill each other until systemd dies with "Attempted to kill init! exitcode=0x0000000b".
        var vm = Fixtures.Vm();
        vm.CpuModel = "qemu64,+sse4.1,+aes";

        Assert.Equal(
            "qemu64,+sse4.1,+aes,+xsave,+xsavec,+xsaves,+cet-ss,+cet-ibt",
            Fixtures.Value(Fixtures.Build(vm), "-cpu"));
    }

    [Fact]
    public void Whpx_keeps_cet_flags_the_user_already_set()
    {
        // An explicit choice, either way, is not second-guessed — and not duplicated.
        var vm = Fixtures.Vm();
        vm.CpuModel = "qemu64,+xsave,-cet-ss";

        Assert.Equal(
            "qemu64,+xsave,-cet-ss,+xsavec,+xsaves,+cet-ibt",
            Fixtures.Value(Fixtures.Build(vm), "-cpu"));
    }

    [Fact]
    public void Default_cpu_model_gets_consistent_cet_state_under_whpx()
    {
        // The default model already carries +xsave; only what is missing is appended.
        var cpu = Fixtures.Value(Fixtures.Build(Fixtures.Vm()), "-cpu");

        Assert.Equal("qemu64,+sse4.1,+sse4.2,+popcnt,+aes,+ssse3,+xsave,+avx,+avx2,+bmi1,+bmi2,+fma,+f16c,+movbe,+abm"
            + ",+xsavec,+xsaves,+cet-ss,+cet-ibt", cpu);
    }

    [Fact]
    public void Default_cpu_model_reaches_x86_64_v3()
    {
        // Rocky Linux 10.3 on the old v2 default: "Fatal glibc error: CPU does not support x86-64-v3".
        // LZCNT is "abm" in QEMU's names.
        var flags = CpuModelSpec.EnabledFlags(VmConfig.DefaultCpuModel);

        foreach (var flag in new[] { "avx", "avx2", "bmi1", "bmi2", "fma", "f16c", "movbe", "abm", "xsave", "sse4.2", "popcnt", "ssse3" })
            Assert.Contains(flag, flags);
    }

    [Theory]
    [InlineData("freebsd")]
    [InlineData("pfsense")]
    [InlineData("opnsense")]
    public void Bsd_guests_get_the_v2_model_with_the_hypervisor_hidden(string guestOs)
    {
        // FreeBSD 15.1 under WHPX: "Microsoft Hv" seen, hung on vmbus0; then, Hyper-V hidden, the v3 model panicked
        // ("bad pte") 3 boots out of 5.
        var model = VmConfig.DefaultCpuModelFor(guestOs);

        Assert.Contains("-hypervisor", CpuModelSpec.Options(model));
        Assert.DoesNotContain("avx2", CpuModelSpec.EnabledFlags(model));
        Assert.Contains("sse4.2", CpuModelSpec.EnabledFlags(model));
    }

    [Theory]
    [InlineData("rhel")]
    [InlineData("windows-11")]
    [InlineData("unknown-system")]
    [InlineData(null)]
    public void Other_guests_get_the_default_model(string? guestOs) =>
        Assert.Equal(VmConfig.DefaultCpuModel, VmConfig.DefaultCpuModelFor(guestOs));

    [Fact]
    public void Machine_type_is_q35_on_x86_and_virt_on_arm()
    {
        var x86 = Fixtures.Vm();
        Assert.Equal("q35,vmport=off", Fixtures.Value(Fixtures.Build(x86), "-machine"));

        var arm = Fixtures.Vm();
        arm.Architecture = GuestArchitecture.Aarch64;
        // q35 is meaningless on ARM, so the stored default is replaced rather than passed on.
        Assert.Equal("virt", Fixtures.Value(Fixtures.Build(arm), "-machine"));
    }

    [Theory]
    [InlineData(GuestArchitecture.Arm, "cortex-a15", "edk2-arm-code.fd")]
    [InlineData(GuestArchitecture.Riscv64, "rv64", "edk2-riscv-code.fd")]
    [InlineData(GuestArchitecture.Loongarch64, "la464", "edk2-loongarch64-code.fd")]
    [InlineData(GuestArchitecture.Aarch64, "cortex-a72", "edk2-aarch64-code.fd")]
    public void Each_virt_board_gets_its_processor_firmware_and_devices(GuestArchitecture architecture, string cpu, string firmware)
    {
        var vm = Fixtures.Vm();
        vm.Architecture = architecture;
        vm.CpuModel = VmConfig.DefaultCpuModel;
        var args = Fixtures.Build(vm);

        Assert.Equal("virt", Fixtures.Value(args, "-machine"));
        Assert.Equal("tcg,thread=multi", Fixtures.Value(args, "-accel"));
        Assert.Equal(cpu, Fixtures.Value(args, "-cpu"));
        Assert.Contains(Fixtures.Values(args, "-drive"), d => d.StartsWith("if=pflash") && d.EndsWith(firmware));
        Assert.Equal("none", Fixtures.Value(args, "-vga"));
        Assert.Contains("usb-kbd", Fixtures.Values(args, "-device"));
    }

    [Fact]
    public void A_32_bit_pc_is_a_q35_with_ia32_firmware_always_emulated()
    {
        // This build of qemu-system-i386 has no WHPX: asked for it, the machine would not start.
        var vm = Fixtures.Vm();
        vm.Architecture = GuestArchitecture.I386;
        vm.CpuModel = "";
        var args = Fixtures.Build(vm);

        Assert.Equal("q35,vmport=off", Fixtures.Value(args, "-machine"));
        Assert.Equal("tcg,thread=multi", Fixtures.Value(args, "-accel"));
        Assert.Equal("qemu32", Fixtures.Value(args, "-cpu"));
        Assert.Contains(Fixtures.Values(args, "-drive"), d => d.StartsWith("if=pflash") && d.EndsWith("edk2-i386-code.fd"));
        Assert.DoesNotContain("usb-kbd", Fixtures.Values(args, "-device"));
    }

    [Fact]
    public void Every_architecture_has_its_own_emulator_and_firmware() =>
        Assert.All(GuestArchitectures.All, info =>
        {
            Assert.Equal(info.Architecture, GuestArchitectures.Of(info.Architecture).Architecture);
            Assert.StartsWith("qemu-system-", info.BinaryName);
            Assert.NotEmpty(info.UefiCode);
            Assert.NotEmpty(info.UefiVars);
            Assert.NotEmpty(info.CpuModel);
        });

    [Theory]
    [InlineData("linux-armv7", GuestArchitecture.Arm, "cortex-a15")]
    [InlineData("linux-riscv64", GuestArchitecture.Riscv64, "rv64")]
    [InlineData("linux-loongarch64", GuestArchitecture.Loongarch64, "la464")]
    [InlineData("linux-i386", GuestArchitecture.I386, "qemu32")]
    public void The_profile_of_each_processor_gives_its_model(string guestOs, GuestArchitecture architecture, string cpu)
    {
        Assert.Equal(architecture, GuestOsCatalog.Find(guestOs)!.Architecture);
        Assert.Equal(cpu, VmConfig.DefaultCpuModelFor(guestOs));
    }

    [Fact]
    public void A_profile_model_is_not_given_to_another_processor() =>
        // FreeBSD's PC model, asked for an ARM64 machine (the hardware page's "Defaults"): ARM64's instead.
        Assert.Equal("cortex-a72", VmConfig.DefaultCpuModelFor("freebsd", GuestArchitecture.Aarch64));

    [Theory]
    [InlineData(VmConfig.DefaultCpuModel)]
    [InlineData("")]
    [InlineData("qemu64,+sse4.1,+aes")]
    [InlineData("x86-64-v2")]
    public void An_arm_machine_never_gets_a_pc_processor(string stored)
    {
        // qemu-system-aarch64 stopped on "unable to find CPU model 'qemu64'": no ARM64 machine had ever started.
        var vm = Fixtures.Vm();
        vm.Architecture = GuestArchitecture.Aarch64;
        vm.CpuModel = stored;

        Assert.Equal(GuestArchitectures.Of(GuestArchitecture.Aarch64).CpuModel, Fixtures.Value(Fixtures.Build(vm), "-cpu"));
    }

    [Fact]
    public void An_arm_machine_keeps_an_arm_processor_it_was_given()
    {
        var vm = Fixtures.Vm();
        vm.Architecture = GuestArchitecture.Aarch64;
        vm.CpuModel = "neoverse-n1";

        Assert.Equal("neoverse-n1", Fixtures.Value(Fixtures.Build(vm), "-cpu"));
    }

    [Fact]
    public void The_arm64_profile_gives_an_arm_processor() =>
        Assert.Equal(GuestArchitectures.Of(GuestArchitecture.Aarch64).CpuModel, VmConfig.DefaultCpuModelFor("linux-arm64"));

    [Theory]
    [InlineData(GraphicsAdapter.VirtioVga, "virtio-gpu-pci")]
    [InlineData(GraphicsAdapter.Qxl, "virtio-gpu-pci")]
    [InlineData(GraphicsAdapter.Std, "ramfb")]
    public void An_arm_machine_gets_a_display_arm_has(GraphicsAdapter graphics, string device)
    {
        // "-vga virtio" stopped qemu-system-aarch64 on "Virtio VGA not available".
        var vm = Fixtures.Vm();
        vm.Architecture = GuestArchitecture.Aarch64;
        vm.Graphics = graphics;
        var args = Fixtures.Build(vm);

        Assert.Equal("none", Fixtures.Value(args, "-vga"));
        Assert.Contains(device, Fixtures.Values(args, "-device"));
    }

    [Fact]
    public void Windows_on_arm_gets_ramfb_whatever_the_adapter()
    {
        // Windows has no virtio-gpu driver: its basic display kept drawing into a framebuffer virtio-gpu never showed.
        var vm = Fixtures.Vm();
        vm.GuestOs = "windows-11-arm64";
        vm.Architecture = GuestArchitecture.Aarch64;
        vm.Graphics = GraphicsAdapter.VirtioVga;
        var devices = Fixtures.Values(Fixtures.Build(vm), "-device");

        Assert.Contains("ramfb", devices);
        Assert.DoesNotContain("virtio-gpu-pci", devices);
    }

    [Fact]
    public void The_windows_arm_profile_gives_a_processor_with_the_atomics_windows_needs() =>
        Assert.Equal("neoverse-n1", VmConfig.DefaultCpuModelFor("windows-11-arm64"));

    [Fact]
    public void An_arm_machine_has_a_usb_keyboard_on_its_controller()
    {
        // 'virt' has no PS/2 keyboard: the console's keys, sent by QMP, reached nothing.
        var vm = Fixtures.Vm();
        vm.Architecture = GuestArchitecture.Aarch64;
        vm.EnableUsbTablet = false;
        var devices = Fixtures.Values(Fixtures.Build(vm), "-device").ToList();

        Assert.Contains("usb-kbd", devices);
        Assert.True(devices.IndexOf("qemu-xhci,id=xhci") < devices.IndexOf("usb-kbd"));
    }

    [Fact]
    public void A_pc_keeps_its_vga_and_ps2_keyboard()
    {
        var args = Fixtures.Build(Fixtures.Vm());

        Assert.NotEqual("none", Fixtures.Value(args, "-vga"));
        Assert.DoesNotContain("usb-kbd", Fixtures.Values(args, "-device"));
    }

    [Fact]
    public void Secure_boot_asks_the_machine_for_smm()
    {
        var vm = Fixtures.Vm();
        vm.Firmware = FirmwareType.UefiSecureBoot;
        vm.Accelerator = AcceleratorType.Tcg;

        Assert.Equal("q35,smm=on,vmport=off", Fixtures.Value(Fixtures.Build(vm), "-machine"));
    }

    [Theory]
    [InlineData("q35", "q35,vmport=off")]
    [InlineData("pc", "pc,vmport=off")]
    [InlineData("pc-q35-9.0", "pc-q35-9.0,vmport=off")]
    [InlineData("pc-i440fx-9.0", "pc-i440fx-9.0,vmport=off")]
    [InlineData("isapc", "isapc,vmport=off")]
    // Only PC machines have the property: QEMU refuses an unknown one.
    [InlineData("microvm", "microvm")]
    // A choice already written into the machine type is the user's.
    [InlineData("q35,vmport=on", "q35,vmport=on")]
    public void Pc_machines_have_no_vmport(string machineType, string expected)
    {
        // vmmouse, behind vmport, froze QEMU's SDL window under a USB tablet: see QemuArgumentBuilder.
        var vm = Fixtures.Vm();
        vm.MachineType = machineType;

        Assert.Equal(expected, Fixtures.Value(Fixtures.Build(vm), "-machine"));
    }

    [Theory]
    [InlineData("q35", "ICH9-LPC.disable_s3=1")]
    [InlineData("pc-q35-9.0", "ICH9-LPC.disable_s3=1")]
    [InlineData("pc", "PIIX4_PM.disable_s3=1")]
    [InlineData("pc-i440fx-9.0", "PIIX4_PM.disable_s3=1")]
    // Neither device: QEMU would refuse a -global for it.
    [InlineData("isapc", null)]
    [InlineData("microvm", null)]
    public void Pc_machines_offer_the_guest_no_sleep(string machineType, string? expected)
    {
        // A Windows guest that slept on its own never woke under WHPX: see QemuArgumentBuilder.
        var vm = Fixtures.Vm();
        vm.MachineType = machineType;

        var sleep = Fixtures.Values(Fixtures.Build(vm), "-global").Where(v => v.Contains("disable_s3")).ToList();
        Assert.Equal(expected is null ? Array.Empty<string>() : new[] { expected }, sleep);
    }

    [Fact]
    public void Arm_machines_get_no_sleep_setting()
    {
        var vm = Fixtures.Vm();
        vm.Architecture = GuestArchitecture.Aarch64;

        Assert.DoesNotContain(Fixtures.Values(Fixtures.Build(vm), "-global"), v => v.Contains("disable_s3"));
    }

    [Fact]
    public void Secure_boot_turns_sleep_off_once()
    {
        var vm = Fixtures.Vm();
        vm.Firmware = FirmwareType.UefiSecureBoot;
        vm.Accelerator = AcceleratorType.Tcg;

        Assert.Single(Fixtures.Values(Fixtures.Build(vm), "-global"), v => v == "ICH9-LPC.disable_s3=1");
    }

    [Fact]
    public void Smp_stays_a_bare_count_until_a_topology_is_requested()
    {
        var vm = Fixtures.Vm();
        vm.CpuCount = 4;
        Assert.Equal("4", Fixtures.Value(Fixtures.Build(vm), "-smp"));

        vm.CoresPerSocket = 2;
        Assert.Equal("cpus=4,cores=2,sockets=2,threads=1", Fixtures.Value(Fixtures.Build(vm), "-smp"));
    }

    [Fact]
    public void Rtc_follows_the_guest_convention()
    {
        var vm = Fixtures.Vm();
        vm.RtcLocalTime = true;
        Assert.Equal("base=localtime", Fixtures.Value(Fixtures.Build(vm), "-rtc"));

        vm.RtcLocalTime = false;
        Assert.Equal("base=utc", Fixtures.Value(Fixtures.Build(vm), "-rtc"));
    }

    [Fact]
    public void Usb_controller_is_declared_before_anything_plugged_into_it()
    {
        // Order matters: a device whose bus does not exist yet is rejected by QEMU.
        var vm = Fixtures.Vm();
        vm.EnableUsbTablet = true;

        var args = Fixtures.Build(vm);
        var controller = Fixtures.IndexOf(args, "-usb");
        var tablet = Fixtures.IndexOf(args, "usb-tablet");

        Assert.True(controller >= 0, "the -usb controller is missing");
        Assert.True(tablet >= 0, "the usb-tablet device is missing");
        Assert.True(controller < tablet, $"-usb at {controller} must precede usb-tablet at {tablet}");
    }

    [Fact]
    public void Arm_gets_an_xhci_controller_because_virt_has_no_built_in_usb()
    {
        var vm = Fixtures.Vm();
        vm.Architecture = GuestArchitecture.Aarch64;
        vm.EnableUsbTablet = true;

        var args = Fixtures.Build(vm);

        Assert.DoesNotContain("-usb", args);
        Assert.Equal("qemu-xhci,id=xhci", Fixtures.Device(args, "qemu-xhci"));
    }

    [Fact]
    public void An_arm_optical_drive_brings_the_controller_even_without_a_tablet()
    {
        var vm = Fixtures.Vm();
        vm.Architecture = GuestArchitecture.Aarch64;
        vm.EnableUsbTablet = false;
        vm.IsoPath = @"C:\iso\linux.iso";

        var args = Fixtures.Build(vm);
        var controller = Fixtures.IndexOfContaining(args, "qemu-xhci");
        var storage = Fixtures.IndexOfContaining(args, "usb-storage");

        Assert.True(controller >= 0 && storage >= 0);
        Assert.True(controller < storage);
    }

    [Fact]
    public void Uefi_emits_a_read_only_code_bank_and_a_private_variable_store()
    {
        var vm = Fixtures.Vm();
        var args = Fixtures.Build(vm);
        var pflash = Fixtures.Values(args, "-drive").Where(d => d.StartsWith("if=pflash", StringComparison.Ordinal)).ToList();

        Assert.Equal(2, pflash.Count);
        Assert.Contains("unit=0", pflash[0]);
        Assert.Contains("readonly=on", pflash[0]);
        Assert.Contains("unit=1", pflash[1]);
        // The variable store must be the VM's own copy, or boot entries leak between machines.
        Assert.Contains(@"C:\qemu\Test\firmware-vars.fd", pflash[1]);
        Assert.DoesNotContain("readonly=on", pflash[1]);
    }

    [Fact]
    public void Bios_emits_no_pflash_at_all()
    {
        var vm = Fixtures.Vm();
        vm.Firmware = FirmwareType.Bios;

        Assert.DoesNotContain(Fixtures.Values(Fixtures.Build(vm), "-drive"), d => d.StartsWith("if=pflash", StringComparison.Ordinal));
    }

    [Fact]
    public void Qmp_listens_on_loopback_without_waiting_for_a_client()
    {
        var args = Fixtures.Build(Fixtures.Vm(), qmpPort: 5555);

        Assert.Equal("tcp:127.87.81.1:5555,server=on,wait=off", Fixtures.Value(args, "-qmp"));
    }
}
