using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using WinQEMU.Core.Models;
using WinQEMU.Core.Text;

namespace WinQEMU.Core.Qemu
{
    /// <summary>
    /// Translates a <see cref="VmConfig"/> into a QEMU command line. This is the only place in the
    /// application allowed to emit QEMU flags, so the generated command can be shown to the user
    /// verbatim and reproduced by hand.
    /// </summary>
    public static class QemuArgumentBuilder
    {
        /// <summary>
        /// Chooses the accelerator that will actually be used. A foreign guest ISA always falls back
        /// to TCG: WHPX virtualises the host CPU, it cannot emulate a different architecture.
        /// </summary>
        public static AcceleratorType ResolveAccelerator(VmConfig config, QemuInstallation installation)
        {
            if (config.Accelerator == AcceleratorType.Tcg)
                return AcceleratorType.Tcg;

            var guestMatchesHost = GuestArchitectures.Of(config.Architecture).Host == RuntimeInformation.OSArchitecture;

            if (!guestMatchesHost)
                return AcceleratorType.Tcg;

            // An explicit WHPX request is honoured even when the probe came back negative, so a
            // false negative in detection never locks the user out of acceleration.
            if (config.Accelerator == AcceleratorType.Whpx)
                return AcceleratorType.Whpx;

            return installation.SupportsWhpx ? AcceleratorType.Whpx : AcceleratorType.Tcg;
        }

        /// <summary>Per-VM writable copy of the UEFI variable store, holding boot entries and Secure Boot keys.</summary>
        public static string GetUefiVarsPath(VmConfig config) =>
            Path.Combine(config.FolderPath, "firmware-vars.fd");

        /// <summary>
        /// Problems that would make the VM fail to start, phrased for display. An empty list means
        /// the configuration is launchable.
        /// </summary>
        public static IReadOnlyList<string> Validate(VmConfig config, QemuInstallation installation)
        {
            var problems = new List<string>();

            if (!installation.SupportsArchitecture(config.Architecture))
                problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidateNoEmulator, config.Architecture,
                    QemuLocator.SystemBinaryName(config.Architecture)));

            if (config.CpuCount < 1)
                problems.Add(PlatformText.ValidateCpuCount);

            if (config.MemoryMb < 128)
                problems.Add(PlatformText.ValidateMemory);

            // QEMU only says "Invalid host forwarding rule ... (Bad guest port)" and exits; a port of 0
            // is what an untouched or half-typed field holds.
            foreach (var adapter in config.NetworkAdapters.Where(a => a.Mode == NetworkMode.Nat))
            {
                foreach (var forward in adapter.PortForwards)
                {
                    if (forward.HostPort is < 1 or > 65535 || forward.GuestPort is < 1 or > 65535)
                    {
                        problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidatePortForwardRange,
                            forward.HostPort, forward.GuestPort));
                    }
                    // Goes into -netdev as typed: a comma there would start another option.
                    if (!Services.LanAccess.IsValidListenAddress(forward.HostAddress))
                        problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidatePortForwardAddress, forward.HostAddress));
                }
            }

            if (config.Firmware != FirmwareType.Bios
                && !installation.SupportsUefi(config.Architecture, config.Firmware == FirmwareType.UefiSecureBoot))
            {
                problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidateUefiMissing, config.Architecture, installation.InstallDirectory));
            }

            // The 'virt' machine has no BIOS and no IDE/AHCI controller: on ARM64 the BIOS showed "Display output is not
            // active" and nothing else; a SATA or IDE disk stopped QEMU on a missing ide.N bus.
            if (IsVirtBoard(config))
            {
                var processor = GuestArchitectures.Of(config.Architecture).Name;
                if (config.Firmware == FirmwareType.Bios)
                    problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidateAarch64NeedsUefi, processor));
                foreach (var disk in config.Disks.Where(d => d.Bus is DiskBus.Sata or DiskBus.Ide))
                    problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidateAarch64NoSata, disk.Id, processor));
            }

            if (config.Firmware == FirmwareType.UefiSecureBoot
                && ResolveAccelerator(config, installation) == AcceleratorType.Whpx)
            {
                // Secure Boot needs SMM to keep the guest out of the variable store, and WHPX refuses
                // with "System Management Mode not supported by this hypervisor" — QEMU then exits
                // immediately. Caught here so the VM cannot be launched into that dead end.
                problems.Add(PlatformText.ValidateSecureBootWhpx);
            }

            foreach (var disk in config.Disks)
            {
                var path = config.ResolvePath(disk.FileName);
                if (string.IsNullOrWhiteSpace(path))
                    problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidateDiskNoPath, disk.Id));
                else if (!File.Exists(path))
                    problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidateDiskNotFound, path));
            }

            if (!string.IsNullOrWhiteSpace(config.IsoPath) && !File.Exists(config.ResolvePath(config.IsoPath)))
                problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidateIsoNotFound, config.ResolvePath(config.IsoPath)));

            if (!string.IsNullOrWhiteSpace(config.SecondaryIsoPath) && !File.Exists(config.ResolvePath(config.SecondaryIsoPath)))
                problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidateSecondaryIsoNotFound, config.ResolvePath(config.SecondaryIsoPath)));

            if (config.Disks.Count == 0 && string.IsNullOrWhiteSpace(config.IsoPath))
                problems.Add(PlatformText.ValidateNothingToBoot);

            if (config.Disks.Select(d => d.Id).Distinct(StringComparer.Ordinal).Count() != config.Disks.Count)
                problems.Add(PlatformText.ValidateDuplicateDiskIds);

            if (ResolveAccelerator(config, installation) == AcceleratorType.Whpx
                && config.CpuModel.Split(',')[0].Trim() is "max" or "host")
            {
                // Observed with QEMU 11 on WHPX: the guest never executes a single instruction, so not
                // even the firmware appears — the console just reads "Display output is not active"
                // and nothing is logged. Refused up front rather than left as a blank screen.
                problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidateCpuModelWhpx, config.CpuModel));
            }

            if (!IsVirtBoard(config))
            {
                // q35's ICH9 AHCI controller exposes six ports; SATA/IDE disks and optical drives share them.
                var ahciPorts = config.Disks.Count(d => d.Bus is DiskBus.Sata or DiskBus.Ide)
                                // The primary optical drive is always attached, empty or not, so it
                                // always occupies a port.
                                + 1
                                + (string.IsNullOrWhiteSpace(config.SecondaryIsoPath) ? 0 : 1);
                if (ahciPorts > 6)
                {
                    problems.Add(string.Format(CultureInfo.CurrentCulture, PlatformText.ValidateTooManySataPorts, ahciPorts));
                }
            }

            return problems;
        }

        /// <param name="clipboardVncPort">
        /// Loopback port for the clipboard channel, or null to leave the clipboard unshared.
        /// </param>
        public static IReadOnlyList<string> Build(
            VmConfig config, QemuInstallation installation, int qmpPort, int? clipboardVncPort = null,
            int? guestAgentPort = null, int? sharedFoldersPort = null, Func<string, int?>? networkPorts = null,
            int? fileDropPort = null, DiskKeyArguments? diskKey = null)
        {
            var args = new List<string>();

            AppendPlatform(args, config, installation);
            AppendFirmware(args, config, installation);
            AppendInstallerKernel(args, config);
            AppendDiskKey(args, diskKey);
            AppendStorage(args, config, diskKey);
            AppendNetworking(args, config, networkPorts);
            AppendDisplayAndInput(args, config);
            AppendClipboard(args, clipboardVncPort);
            AppendUsbPassthrough(args, config);
            AppendGuestChannels(args, guestAgentPort, sharedFoldersPort, fileDropPort);
            AppendManagement(args, qmpPort);

            foreach (var token in TokenizeExtraArguments(config.ExtraArguments))
                args.Add(token);

            return args;
        }

        private static void AppendPlatform(List<string> args, VmConfig config, QemuInstallation installation)
        {
            args.Add("-name");
            // -name takes sub-options (process=, debug-threads=), so a comma in the VM name would
            // otherwise be parsed as the start of one.
            args.Add(EscapeOptionValue(config.Name));

            var machine = new StringBuilder(ResolveMachineType(config));
            if (config.Firmware == FirmwareType.UefiSecureBoot)
            {
                // Secure Boot needs System Management Mode so the firmware can protect the
                // variable store from the guest.
                machine.Append(",smm=on");
            }

            if (DisablesVmport(machine.ToString()))
            {
                // No VMware backdoor port, hence no vmmouse. A guest driver enabling vmmouse makes QEMU register it as
                // the current mouse, relative at first, from the vCPU thread that holds QEMU's global lock. With a USB
                // tablet already active, SDL leaves absolute mode there and retitles its window: SendMessage to the
                // main thread, which is itself waiting for that lock. QEMU froze for good, and WinQEMU with it, its
                // window containing QEMU's (openSUSE Tumbleweed reaching its desktop, on a Ryzen 9 5900XT; thread
                // stacks of the frozen process). Nothing here needs vmmouse: the USB tablet is the absolute pointer.
                machine.Append(",vmport=off");
            }

            args.Add("-machine");
            args.Add(machine.ToString());

            if (SleepStatePowerManagement(machine.ToString()) is { } powerManagement)
            {
                // No S3 (sleep) offered to the guest: woken, it never came back. A Windows 11 guest left idle went to
                // sleep on its own after an hour (its log: "System Idle"), WinQEMU showed it paused, and from then on its
                // screen was off and its agent silent; only Power off got it out (02/12/2026). Reproduced by
                // guest-suspend-ram: the guest froze on OVMF's boot screen, QEMU idle. Resuming from S3 goes through a
                // reset, which UEFI firmware never survives under WHPX (see -action reboot=shutdown). The guest then only
                // turns its screen off when idle. S4 (hibernate) stays: it ends like a shutdown.
                args.Add("-global");
                args.Add($"{powerManagement}.disable_s3=1");
            }

            var accelerator = ResolveAccelerator(config, installation);
            args.Add("-accel");
            args.Add(accelerator == AcceleratorType.Whpx
                // kernel-irqchip left at its default: the hypervisor's own APIC when the host has one,
                // QEMU's otherwise. Forced off (QEMU's APIC), a Windows guest with more than one vCPU
                // froze for good on its boot spinner, Windows 11 Setup included; one vCPU booted, and so
                // did every vCPU count with the hypervisor's APIC. Linux guests boot either way.
                ? "whpx"
                : "tcg,thread=multi");

            // A reboot, from the guest or from the reset button, ends the process, and the session starts it
            // again from cold (VmSession.OnQmpEvent). Under WHPX a reset never comes back from UEFI firmware:
            // the vCPU hits an unrecoverable exception ("WHPX: Unexpected VP exit code 4") as soon as OVMF
            // restarts, and QEMU stops the VM — the shell then shows it as paused. This happens with one vCPU
            // or four, with or without XSAVE, even when the reset arrives while the firmware itself is still
            // running. Under TCG too, every accelerator alike: the shell does its once-per-process work (guest
            // tools check, shared folders, display, drag-out) for each QEMU process. Reset in place, a Windows
            // on ARM guest rebooted without its agent was never checked again, and its shares never mounted
            // (08/12/2026).
            args.Add("-action");
            args.Add("reboot=shutdown");

            // Empty is the default model, never "max": under WHPX the guest then stalls. Seen with a field
            // the editable CPU box had emptied: a Windows 11 guest hung after "Press any key to boot".
            var processor = GuestArchitectures.Of(config.Architecture);
            var cpuModel = string.IsNullOrWhiteSpace(config.CpuModel) ? processor.CpuModel : config.CpuModel;
            if (!processor.IsPc && IsPcCpuModel(cpuModel))
            {
                // Every machine got the PC default, ARM64 ones included, and qemu-system-aarch64 stopped on "unable to
                // find CPU model 'qemu64'": no ARM64 machine ever started. Those already made keep their descriptor.
                cpuModel = processor.CpuModel;
            }

            args.Add("-cpu");
            args.Add(accelerator == AcceleratorType.Whpx && config.Architecture == GuestArchitecture.X86_64
                ? WithConsistentCetState(cpuModel)
                : cpuModel);

            args.Add("-smp");
            args.Add(config.CoresPerSocket > 1
                ? string.Create(CultureInfo.InvariantCulture,
                    $"cpus={config.CpuCount},cores={config.CoresPerSocket},sockets={Math.Max(1, config.CpuCount / config.CoresPerSocket)},threads=1")
                : config.CpuCount.ToString(CultureInfo.InvariantCulture));

            args.Add("-m");
            args.Add($"{config.MemoryMb.ToString(CultureInfo.InvariantCulture)}M");

            args.Add("-rtc");
            args.Add(config.RtcLocalTime ? "base=localtime" : "base=utc");

            if (config.EnableBalloon)
            {
                args.Add("-device");
                args.Add("virtio-balloon");
            }

            // The USB controller is declared here, before any device that plugs into it: on aarch64
            // the optical drive is USB mass storage, and it needs its bus to already exist. So is the keyboard there.
            if (config.EnableUsbTablet || NeedsUsbOpticalDrive(config) || IsVirtBoard(config))
            {
                if (IsVirtBoard(config))
                {
                    // 'virt' has no built-in USB; -usb would silently give us nothing.
                    args.Add("-device");
                    args.Add("qemu-xhci,id=xhci");
                }
                else
                {
                    args.Add("-usb");
                }
            }
        }

        /// <summary>A model of the PC's processors (the default, its older forms, or one picked from qemu-system-x86_64's list).</summary>
        private static bool IsPcCpuModel(string cpuModel)
        {
            var name = cpuModel.Split(',')[0].Trim();
            return name is "qemu64" or "qemu32" or "kvm64" or "kvm32"
                   || name.StartsWith("x86-64", StringComparison.Ordinal);
        }

        /// <summary>QEMU's generic 'virt' board rather than a PC: no VGA, PS/2, IDE or AHCI there (ARM, RISC-V, LoongArch).</summary>
        private static bool IsVirtBoard(VmConfig config) => !GuestArchitectures.Of(config.Architecture).IsPc;

        /// <summary>True when this guest's optical drives have to be USB rather than IDE.</summary>
        private static bool NeedsUsbOpticalDrive(VmConfig config) =>
            IsVirtBoard(config)
            && (!string.IsNullOrWhiteSpace(config.IsoPath) || !string.IsNullOrWhiteSpace(config.SecondaryIsoPath));

        /// <summary>
        /// Flags that keep the guest's view of CET (shadow stacks, IBT) consistent with the XSAVE
        /// state the guest is told it can save.
        /// </summary>
        private static readonly string[] CetStateFlags = { "xsave", "xsavec", "xsaves", "cet-ss", "cet-ibt" };

        /// <summary>
        /// Appends the CPUID flags WHPX needs for a guest to context-switch CET state, unless the model
        /// already mentions them either way.
        /// </summary>
        /// <remarks>
        /// Under WHPX, QEMU only answers some CPUID leaves itself; leaf 7 comes straight from the host,
        /// and with it the shadow-stack and IBT bits. The named model, meanwhile, declares no XSAVES and no
        /// CET component in leaf 0xD. A Linux guest then advertises user_shstk while saving only x87/SSE
        /// state, so a process's shadow-stack pointer is never saved or restored: once one process turns
        /// shadow stacks on, every process scheduled after it on that CPU inherits its pointer and dies on
        /// its first <c>ret</c> — "segfault ... error 44" in several unrelated processes at the same
        /// address, then systemd, then "Attempted to kill init! exitcode=0x0000000b".
        ///
        /// Masking leaf 7 (<c>-cet-ss</c>) is not an option: WHPX ignores it. Declaring the matching XSAVE
        /// state instead makes the guest enable the CET user/supervisor components (xstate 0x1803 instead
        /// of 0x3), which carries the pointer across context switches. On a host without CET or XSAVES,
        /// QEMU filters these flags out as it does any unsupported feature, and the guest stays consistent.
        ///
        /// A flag the model already names — with + or - — is left as the user wrote it.
        /// </remarks>
        private static string WithConsistentCetState(string cpuModel)
        {
            var parts = cpuModel.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var named = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var part in parts.Skip(1))
            {
                var name = part.TrimStart('+', '-');
                var equals = name.IndexOf('=');
                named.Add(equals >= 0 ? name[..equals] : name);
            }

            var missing = CetStateFlags.Where(flag => !named.Contains(flag)).Select(flag => "+" + flag);
            return string.Join(',', parts.Concat(missing));
        }

        /// <summary>
        /// True for the x86 PC machines, which alone have the vmport property, unless the machine string
        /// already sets it either way.
        /// </summary>
        private static bool DisablesVmport(string machine)
        {
            var parts = machine.Split(',', StringSplitOptions.TrimEntries);
            var name = parts[0];
            var isPc = name is "q35" or "pc" or "isapc" || name.StartsWith("pc-", StringComparison.Ordinal);
            return isPc && !parts.Skip(1).Any(part => part.StartsWith("vmport=", StringComparison.Ordinal));
        }

        /// <summary>
        /// The device that offers the guest its ACPI sleep states: ICH9's on q35, PIIX4's on i440fx; null on a machine
        /// with neither (isapc, microvm, ARM's virt), where a -global for it would make QEMU refuse to start.
        /// </summary>
        private static string? SleepStatePowerManagement(string machine)
        {
            var name = machine.Split(',', 2)[0];
            if (name == "q35" || name.StartsWith("pc-q35-", StringComparison.Ordinal))
                return "ICH9-LPC";
            if (name == "pc" || name.StartsWith("pc-i440fx-", StringComparison.Ordinal))
                return "PIIX4_PM";
            return null;
        }

        private static string ResolveMachineType(VmConfig config)
        {
            if (IsVirtBoard(config))
            {
                // There is no q35 off the PC; 'virt' is the only generally useful machine (ARM, RISC-V, LoongArch).
                return string.IsNullOrWhiteSpace(config.MachineType) || config.MachineType is "q35" or "pc"
                    ? "virt"
                    : config.MachineType;
            }

            return string.IsNullOrWhiteSpace(config.MachineType) ? "q35" : config.MachineType;
        }

        private static void AppendFirmware(List<string> args, VmConfig config, QemuInstallation installation)
        {
            if (config.Firmware == FirmwareType.Bios)
                return;

            var secureBoot = config.Firmware == FirmwareType.UefiSecureBoot;
            var code = installation.UefiCodeFor(config.Architecture, secureBoot);

            if (code is null)
                throw new QemuNotAvailableException(string.Format(CultureInfo.CurrentCulture, PlatformText.FirmwareNoUefiImage, config.Architecture));

            // Firmware is split in two flash banks: read-only code, and a writable variable store
            // that must be private to this VM or boot entries would leak between machines.
            args.Add("-drive");
            args.Add($"if=pflash,format=raw,unit=0,readonly=on,file={FileOption(code)}");

            args.Add("-drive");
            args.Add($"if=pflash,format=raw,unit=1,file={FileOption(GetUefiVarsPath(config))}");

            if (secureBoot)
            {
                args.Add("-global");
                args.Add("driver=cfi.pflash01,property=secure,value=on");
                // S3 is turned off for every PC machine (AppendPlatform), Secure Boot's need included.
            }
        }

        /// <summary>Primary and secondary optical drive block-node ids.</summary>
        public const string PrimaryCdId = "cd0";
        public const string SecondaryCdId = "cd1";

        /// <summary>
        /// The qdev id of the device a block node is attached to. QMP addresses a medium change by the
        /// device, not the node, and this is the single place that decides how the two are named — the
        /// live medium change used to target the legacy "ide1-cd0" and could never have worked against
        /// the explicit devices emitted here.
        /// </summary>
        public static string DeviceIdFor(string blockNodeId) => blockNodeId + "-dev";

        /// <summary>
        /// Every device that can be booted, in the order the fallback rules would try them. The shell
        /// uses this to present a boot list without duplicating the naming rules for optical drives.
        /// </summary>
        public static IReadOnlyList<string> EnumerateBootableIds(VmConfig config)
        {
            var ids = new List<string>();

            if (!string.IsNullOrWhiteSpace(config.IsoPath))
                ids.Add(PrimaryCdId);

            ids.AddRange(config.Disks.Select(d => d.Id));

            if (!string.IsNullOrWhiteSpace(config.SecondaryIsoPath))
                ids.Add(SecondaryCdId);

            return ids;
        }

        /// <summary>
        /// Assigns each bootable device its position in the boot order.
        /// </summary>
        /// <remarks>
        /// UEFI firmware ignores <c>-boot order=</c> entirely; the only ordering signal it honours is
        /// a <c>bootindex</c> on each device. Without one on the optical drive, a VM configured to
        /// boot from an ISO would try the empty disk and drop into the UEFI shell instead.
        /// </remarks>
        private static Dictionary<string, int> BuildBootOrder(VmConfig config)
        {
            var available = EnumerateBootableIds(config);

            if (config.BootOrder.Count > 0)
            {
                // Chosen order first, restricted to devices that still exist — a disk can be detached
                // after the order was set. Anything the user never ranked is appended rather than
                // dropped: a device with no bootindex at all is invisible to the UEFI boot manager,
                // which is exactly how an ISO used to end up unbootable.
                var ranked = config.BootOrder
                    .Where(id => available.Contains(id, StringComparer.Ordinal))
                    .Distinct(StringComparer.Ordinal)
                    .ToList();

                ranked.AddRange(available.Where(id => !ranked.Contains(id, StringComparer.Ordinal)));
                return ToBootIndexMap(ranked, FirstBootIndex(config));
            }

            var order = new List<string>();
            var hasIso = !string.IsNullOrWhiteSpace(config.IsoPath);

            if (config.BootFromIso && hasIso)
                order.Add(PrimaryCdId);

            foreach (var disk in config.Disks.Where(d => d.BootIndex >= 0).OrderBy(d => d.BootIndex))
                order.Add(disk.Id);

            if (!config.BootFromIso && hasIso)
                order.Add(PrimaryCdId);

            // The secondary drive carries drivers, never the installer, so it comes last.
            if (!string.IsNullOrWhiteSpace(config.SecondaryIsoPath))
                order.Add(SecondaryCdId);

            return ToBootIndexMap(order, FirstBootIndex(config));
        }

        /// <summary>
        /// 1 while QEMU boots the installer's kernel itself: -kernel takes boot index 0, and a device given it
        /// too stops QEMU ("The bootindex 0 has already been used").
        /// </summary>
        private static int FirstBootIndex(VmConfig config) => NeedsLinuxInstallerBoot(config) ? 1 : 0;

        private static Dictionary<string, int> ToBootIndexMap(IEnumerable<string> order, int first) =>
            order
                .Select((id, index) => (id, index: index + first))
                .ToDictionary(entry => entry.id, entry => entry.index, StringComparer.Ordinal);

        /// <summary>QEMU device of each SCSI controller and the id its disks attach to, by bus.</summary>
        private static readonly Dictionary<DiskBus, (string Device, string Id)> ScsiControllers = new()
        {
            [DiskBus.LsiSas] = ("mptsas1068", "lsisas"),
            [DiskBus.Pvscsi] = ("pvscsi", "pvscsi")
        };

        private static void AppendStorage(List<string> args, VmConfig config, DiskKeyArguments? diskKey = null)
        {
            var ideUnit = 0;
            var bootOrder = BuildBootOrder(config);

            // One controller per kind in use, created before the disks that sit on it. Both are what VMware
            // emulates, kept for imported guests whose boot driver is for that controller and no other.
            var scsiTargets = new Dictionary<DiskBus, int>();
            foreach (var bus in config.Disks.Select(d => d.Bus).Distinct().Where(ScsiControllers.ContainsKey))
            {
                args.Add("-device");
                args.Add($"{ScsiControllers[bus].Device},id={ScsiControllers[bus].Id}");
                scsiTargets[bus] = 0;
            }

            foreach (var disk in config.Disks)
            {
                var path = config.ResolvePath(disk.FileName);
                var drive = new StringBuilder($"if=none,id={disk.Id},file={FileOption(path)}");
                drive.Append($",format={FormatName(disk.Format)}");
                if (diskKey is not null && diskKey.EncryptedLevels.TryGetValue(disk.Id, out var encryptedLevels))
                    drive.Append(DiskKeyArguments.KeyOptions(encryptedLevels, DiskKeySecretId));
                drive.Append($",cache={CacheName(disk.Cache)}");
                if (disk.Discard)
                    drive.Append(",discard=unmap");
                if (disk.ReadOnly)
                    drive.Append(",readonly=on");

                args.Add("-drive");
                args.Add(drive.ToString());

                var device = new StringBuilder();
                switch (disk.Bus)
                {
                    case DiskBus.VirtioBlk:
                        device.Append($"virtio-blk-pci,drive={disk.Id}");
                        break;
                    case DiskBus.Nvme:
                        device.Append($"nvme,drive={disk.Id},serial={disk.Id}");
                        break;
                    case DiskBus.LsiSas or DiskBus.Pvscsi:
                        var target = scsiTargets[disk.Bus]++;
                        device.Append($"scsi-hd,drive={disk.Id},bus={ScsiControllers[disk.Bus].Id}.0," +
                                      $"scsi-id={target.ToString(CultureInfo.InvariantCulture)}");
                        break;
                    default:
                        // q35 exposes its AHCI controller as the 'ide' bus; SATA and IDE both land here.
                        device.Append($"ide-hd,drive={disk.Id},bus=ide.{ideUnit.ToString(CultureInfo.InvariantCulture)}");
                        ideUnit++;
                        break;
                }

                device.Append($",id={DeviceIdFor(disk.Id)}");
                if (bootOrder.TryGetValue(disk.Id, out var diskBootIndex))
                    device.Append($",bootindex={diskBootIndex.ToString(CultureInfo.InvariantCulture)}");

                args.Add("-device");
                args.Add(device.ToString());
            }

            AppendOpticalDrive(args, config, config.IsoPath, PrimaryCdId, bootOrder, ref ideUnit);
            AppendOpticalDrive(args, config, config.SecondaryIsoPath, SecondaryCdId, bootOrder, ref ideUnit);

            // menu=on only. The order is expressed through bootindex above, which both SeaBIOS and
            // UEFI honour, whereas order= is silently ignored by UEFI.
            args.Add("-boot");
            args.Add("menu=on");
        }

        /// <summary>
        /// Attaches an ISO as a real optical device.
        /// </summary>
        /// <remarks>
        /// The legacy <c>-drive media=cdrom,index=N</c> form was used here before and produced nothing
        /// usable on q35: that machine has no legacy IDE controller, so the drive never appeared in the
        /// firmware's device map and no ISO could ever be booted. An explicit device also gives us
        /// somewhere to put the bootindex.
        /// </remarks>
        private static void AppendOpticalDrive(
            List<string> args,
            VmConfig config,
            string isoPath,
            string driveId,
            Dictionary<string, int> bootOrder,
            ref int ideUnit)
        {
            var hasMedium = !string.IsNullOrWhiteSpace(isoPath);

            // The primary drive is present even with nothing in it, on x86. An absent device cannot be
            // filled later: swapping the medium of a running machine addresses a drive by its qdev id,
            // so a machine started without an ISO could never be handed one — which is exactly when a
            // driver disc is needed. An empty tray costs one AHCI port and is invisible to the boot
            // manager, since only a drive holding something is given a bootindex.
            // Not on aarch64: there the drive is usb-storage, which refuses to start without media.
            var alwaysPresent = driveId == PrimaryCdId && !IsVirtBoard(config);

            if (!hasMedium && !alwaysPresent)
                return;

            args.Add("-drive");
            var drive = new StringBuilder($"if=none,id={driveId},media=cdrom,readonly=on");
            if (hasMedium)
                drive.Append($",file={FileOption(config.ResolvePath(isoPath))}");
            args.Add(drive.ToString());

            var device = new StringBuilder();
            if (IsVirtBoard(config))
            {
                // The 'virt' machine has no IDE/AHCI controller at all; USB mass storage is the
                // portable way to present removable media there.
                device.Append($"usb-storage,drive={driveId},id={DeviceIdFor(driveId)}");
            }
            else
            {
                device.Append($"ide-cd,drive={driveId},bus=ide.{ideUnit.ToString(CultureInfo.InvariantCulture)},id={DeviceIdFor(driveId)}");
                ideUnit++;
            }

            if (bootOrder.TryGetValue(driveId, out var bootIndex))
                device.Append($",bootindex={bootIndex.ToString(CultureInfo.InvariantCulture)}");

            args.Add("-device");
            args.Add(device.ToString());
        }

        private static void AppendNetworking(List<string> args, VmConfig config, Func<string, int?>? networkPorts)
        {
            var active = config.NetworkAdapters.Where(a => a.Mode != NetworkMode.None).ToList();
            if (active.Count == 0)
            {
                args.Add("-nic");
                args.Add("none");
                return;
            }

            foreach (var adapter in active)
            {
                var netdev = new StringBuilder();
                switch (adapter.Mode)
                {
                    case NetworkMode.Nat:
                        netdev.Append($"user,id={adapter.Id}");
                        foreach (var forward in adapter.PortForwards)
                        {
                            var protocol = forward.Protocol == PortForwardProtocol.Udp ? "udp" : "tcp";
                            var host = Services.LanAccess.ListenAddressOf(forward);
                            netdev.Append($",hostfwd={protocol}:{host}:{forward.HostPort.ToString(CultureInfo.InvariantCulture)}-:{forward.GuestPort.ToString(CultureInfo.InvariantCulture)}");
                        }
                        break;

                    case NetworkMode.Bridged:
                        netdev.Append($"tap,id={adapter.Id}");
                        if (!string.IsNullOrWhiteSpace(adapter.BridgeInterface))
                            netdev.Append($",ifname={EscapeOptionValue(adapter.BridgeInterface)}");
                        break;

                    case NetworkMode.Network:
                        // A TCP client of WinQEMU's switch for that network. reconnect-ms: the card comes
                        // back by itself when the switch does, after WinQEMU restarted for instance.
                        var switchPort = networkPorts?.Invoke(adapter.NetworkId) ?? throw new InvalidOperationException(
                            string.Format(CultureInfo.CurrentCulture, PlatformText.ArgumentsAdapterWithoutNetwork, adapter.Id));
                        netdev.Append($"stream,id={adapter.Id},server=off,addr.type=inet,addr.host={PrivateLoopback.Host}," +
                                      $"addr.port={switchPort.ToString(CultureInfo.InvariantCulture)},reconnect-ms=1000");
                        break;

                    case NetworkMode.Internal:
                        // A multicast socket backend gives VMs a shared segment with no host route,
                        // which is what an isolated internal network means.
                        netdev.Append($"socket,id={adapter.Id},mcast=230.0.0.{Math.Clamp(adapter.InternalSegment, 1, 254).ToString(CultureInfo.InvariantCulture)}:1234");
                        break;
                }

                args.Add("-netdev");
                args.Add(netdev.ToString());

                var device = new StringBuilder($"{NicDeviceName(adapter.Model)},netdev={adapter.Id}");
                if (!string.IsNullOrWhiteSpace(adapter.MacAddress))
                    device.Append($",mac={adapter.MacAddress}");

                args.Add("-device");
                args.Add(device.ToString());
            }
        }

        private static void AppendDisplayAndInput(List<string> args, VmConfig config)
        {
            args.Add("-display");
            // SDL is what the shell reparents into a tab; disabling host GL avoids driver-dependent
            // failures on machines without a usable OpenGL context.
            // The window stays closable on purpose. window-close=off was tried to stop Alt+F4 from
            // killing the VM behind the application's back, but whenever embedding does not happen
            // the user is left with a QEMU window that cannot be dismissed at all — a far worse
            // outcome. Closing the console powers the VM off, and the session reports that normally.
            args.Add(config.Graphics == GraphicsAdapter.None ? "none" : "sdl,gl=off");

            if (IsVirtBoard(config))
            {
                // ARM has no VGA: "-vga virtio" stopped qemu-system-aarch64 on "Virtio VGA not available", and std, qxl
                // and vmware are PC cards. virtio-gpu is what ARM64 firmware and guests drive; ramfb, a plain framebuffer
                // the firmware knows, stands for "standard".
                args.Add("-vga");
                args.Add("none");
                if (config.Graphics != GraphicsAdapter.None)
                {
                    args.Add("-device");
                    // Windows has no virtio-gpu driver: its basic display driver keeps drawing into the firmware's
                    // framebuffer, which virtio-gpu only shows when told to, so the screen froze at the boot logo.
                    // ramfb is memory QEMU reads by itself.
                    var windows = GuestOsCatalog.Find(config.GuestOs)?.Family == "Windows";
                    args.Add(config.Graphics == GraphicsAdapter.Std || windows ? "ramfb" : "virtio-gpu-pci");
                }
            }
            else
            {
                args.Add("-vga");
                args.Add(config.Graphics switch
                {
                    GraphicsAdapter.VirtioVga => "virtio",
                    GraphicsAdapter.Std => "std",
                    GraphicsAdapter.Qxl => "qxl",
                    GraphicsAdapter.Vmware => "vmware",
                    _ => "none"
                });
            }

            if (IsVirtBoard(config))
            {
                // 'virt' has no PS/2 keyboard, and the console types through QMP into whatever keyboard the machine has:
                // without this one, keys went nowhere. The controller was declared with the platform.
                args.Add("-device");
                args.Add("usb-kbd");
            }

            if (config.EnableUsbTablet)
            {
                // The controller itself was declared with the platform, ahead of anything using it.
                args.Add("-device");
                args.Add("usb-tablet");
            }

            if (config.EnableAudio)
            {
                // DirectSound: this build's other output on Windows, SDL, opens an audio session as QEMU starts
                // and keeps it active, guest silent or not; DirectSound opens one when the guest first plays.
                // QEMU 11's DirectSound backend also opens capture as it starts, and exits when Windows refuses it
                // ("Could not initialize DirectSoundCapture", code 1): a PC without a microphone, or microphone access
                // denied to WinQEMU's package. SDL then, which opens no capture for an output-only card.
                args.Add("-audiodev");
                args.Add(HostCanCapture() ? "dsound,id=snd0" : "sdl,id=snd0");
                args.Add("-device");
                args.Add("intel-hda");
                // Output only unless the microphone is asked for: hda-duplex gives the guest a line-in fed by
                // this PC's microphone, which every machine with sound used to get.
                args.Add("-device");
                args.Add(config.EnableMicrophone ? "hda-duplex,audiodev=snd0" : "hda-output,audiodev=snd0");
            }
        }

        /// <summary>Whether Windows lets this package capture sound (HostAudio.CanCapture); replaced by the tests.</summary>
        public static Func<bool> HostCanCapture { get; set; } = () => Interop.HostAudio.CanCapture;

        /// <summary>The xHCI controller host USB devices plug into, at start or while the machine runs.</summary>
        public const string UsbPassthroughControllerId = "wq-usb";

        /// <summary>
        /// qdev id of the usb-host device for a vendor and product. Derived from them rather than numbered,
        /// so the running machine's menu finds a device connected at start under the same id.
        /// </summary>
        public static string UsbHostDeviceId(int vendorId, int productId) =>
            $"wq-usb-{vendorId.ToString("x4", CultureInfo.InvariantCulture)}-{productId.ToString("x4", CultureInfo.InvariantCulture)}";

        /// <summary>
        /// Always present, so any running machine can take a device without a restart. USB 3: the
        /// controller -usb gives on q35 is USB 2, which a USB 3 device would fall back to.
        /// </summary>
        /// <remarks>
        /// Declared after every other PCI device so that adding it to an existing machine takes the next
        /// free slot instead of shifting the others: a Linux guest names its network card after its slot
        /// (enp0s3), and a renamed card loses its configuration.
        ///
        /// A device that cannot be opened (unplugged, or not on WinUSB) is no error to QEMU: it waits and
        /// takes the device whenever it becomes available, which is also what makes a device recorded
        /// for every start connect itself when plugged in later.
        /// </remarks>
        private static void AppendUsbPassthrough(List<string> args, VmConfig config)
        {
            args.Add("-device");
            args.Add($"qemu-xhci,id={UsbPassthroughControllerId}");

            foreach (var device in config.UsbDevices.DistinctBy(d => (d.VendorId, d.ProductId)))
            {
                args.Add("-device");
                args.Add(UsbHostDeviceArguments(device.VendorId, device.ProductId));
            }

            if (NeedsWindowsSetupStick(config))
            {
                // vvfat shows a host folder as a FAT disk, read-only here. A USB stick, not a CD: the
                // installation ISO already is one, and a removable drive is where Setup looks first.
                args.Add("-blockdev");
                args.Add($"driver=vvfat,node-name=wq-setup-fat,dir={FileOption(GetWindowsSetupFolder(config))},label=WINQEMU,read-only=on");
                args.Add("-blockdev");
                args.Add("driver=raw,node-name=wq-setup,file=wq-setup-fat,read-only=on");
                args.Add("-device");
                args.Add($"usb-storage,id=wq-setup-stick,bus={UsbPassthroughControllerId}.0,drive=wq-setup,removable=on");
            }

            if (NeedsLinuxInstallerBoot(config) && config.GuestOs != "debian")
            {
                // Labelled CIDATA, where cloud-init's NoCloud source, and so Ubuntu's installer, looks; OEMDRV for
                // Fedora's kickstart and openSUSE's AutoYaST. Debian's answers are in its initrd: no stick.
                var oem = Services.LinuxUnattendedSetup.UsesOemDrive(config.GuestOs);
                var stick = Path.Combine(GetWindowsSetupFolder(config),
                    oem ? Services.LinuxUnattendedSetup.OemDriveFolder : Services.UbuntuUnattendedSetup.CidataFolder);
                var label = oem ? Services.LinuxUnattendedSetup.OemDriveLabel : "CIDATA";
                args.Add("-blockdev");
                args.Add($"driver=vvfat,node-name=wq-cidata-fat,dir={FileOption(stick)},label={label},read-only=on");
                args.Add("-blockdev");
                args.Add("driver=raw,node-name=wq-cidata,file=wq-cidata-fat,read-only=on");
                args.Add("-device");
                args.Add($"usb-storage,id=wq-cidata-stick,bus={UsbPassthroughControllerId}.0,drive=wq-cidata,removable=on");
            }
        }

        /// <summary>
        /// Whether the machine gets the stick carrying Windows 11 Setup's answer file
        /// (Services.WindowsSetupAnswer): a Windows 11 machine starting from its installation ISO. It does
        /// no harm once Windows is installed, which never looks for the file again.
        /// </summary>
        public static bool NeedsWindowsSetupStick(VmConfig config) =>
            (config.GuestOs is "windows-11" or "windows-11-arm64" || config.UnattendedSetup != UnattendedSetupState.None)
            && config.BootFromIso && !string.IsNullOrWhiteSpace(config.IsoPath)
            && (config.Architecture == GuestArchitecture.X86_64
                || (config.Architecture == GuestArchitecture.Aarch64 && GuestOsCatalog.Find(config.GuestOs)?.Family == "Windows"));

        /// <summary>
        /// Whether the first start of an unattended Linux installation is due: QEMU then boots the ISO's own
        /// kernel with "autoinstall" (Services.UbuntuUnattendedSetup), and the answers ride on a CIDATA stick.
        /// Only that start: the installer reboots into the installed system.
        /// </summary>
        public static bool NeedsLinuxInstallerBoot(VmConfig config) =>
            config.UnattendedSetup == UnattendedSetupState.Pending
            && GuestOsCatalog.Find(config.GuestOs)?.Family == "Linux"
            && config.Architecture == GuestArchitecture.X86_64;

        private static void AppendInstallerKernel(List<string> args, VmConfig config)
        {
            if (!NeedsLinuxInstallerBoot(config))
                return;
            var folder = GetWindowsSetupFolder(config);
            args.Add("-kernel");
            args.Add(QemuReadablePath(Path.Combine(folder, Services.UbuntuUnattendedSetup.KernelFile)));
            args.Add("-initrd");
            args.Add(QemuReadablePath(Path.Combine(folder, Services.UbuntuUnattendedSetup.InitrdFile)));
            args.Add("-append");
            args.Add(Services.LinuxUnattendedSetup.CommandLine(folder));
        }

        /// <summary>The machine's folder the setup stick shows.</summary>
        public static string GetWindowsSetupFolder(VmConfig config) => Path.Combine(config.FolderPath, "winqemu-setup");

        /// <summary>The usb-host device for -device, and for device_add on a running machine.</summary>
        public static string UsbHostDeviceArguments(int vendorId, int productId) =>
            $"usb-host,id={UsbHostDeviceId(vendorId, productId)},bus={UsbPassthroughControllerId}.0," +
            $"vendorid=0x{vendorId.ToString("x4", CultureInfo.InvariantCulture)}," +
            $"productid=0x{productId.ToString("x4", CultureInfo.InvariantCulture)}";

        /// <summary>Device id of the virtio-serial port spice-vdagent opens inside the guest.</summary>
        public const string ClipboardAgentPortId = "wq-vdagent-port";

        /// <summary>Lowest port a VNC display can use: QEMU listens on 5900 + display number.</summary>
        public const int VncBasePort = 5900;

        /// <summary>
        /// The clipboard channel: qemu-vdagent towards the guest, a VNC server towards the host.
        /// </summary>
        /// <remarks>
        /// QEMU's SDL display has no clipboard support, so the shell cannot get it from the console
        /// window. In the guest, spice-vdagent finds the agent on the virtio-serial port named
        /// com.redhat.spice.0 — the name is fixed by the agent. On the host, the VNC server is the only
        /// clipboard peer QEMU's Windows build offers; the session connects to it with
        /// <see cref="VncClipboardClient"/> and never requests a single pixel. It listens on loopback
        /// only, and with password=on nobody can connect until the session has set a random password
        /// over QMP.
        /// </remarks>
        private static void AppendClipboard(List<string> args, int? vncPort)
        {
            if (vncPort is not { } port || port < VncBasePort)
                return;

            args.Add("-device");
            args.Add("virtio-serial-pci,id=wq-agent-bus");
            args.Add("-chardev");
            // mouse=off: the clipboard only. With its default mouse=on, the agent takes the pointer as soon
            // as spice-vdagent runs in the guest, and pointer events sent over QMP (the shell points for
            // QEMU in a scaled image) carry no display, so it passed them on with none: a Windows guest
            // with virtio-win's tools ignored every one. The USB tablet points for both SDL and QMP.
            args.Add("qemu-vdagent,id=wq-vdagent,name=vdagent,clipboard=on,mouse=off");
            args.Add("-device");
            // The id is what makes QEMU report the agent connecting (VSERPORT_CHANGE); see VmSession.
            args.Add($"virtserialport,bus=wq-agent-bus.0,chardev=wq-vdagent,name=com.redhat.spice.0,id={ClipboardAgentPortId}");

            args.Add("-vnc");
            args.Add(string.Create(CultureInfo.InvariantCulture, $"{PrivateLoopback.Host}:{port - VncBasePort},password=on"));
        }

        /// <summary>Name of the virtio-serial port shared folders are served on (see Sharing.NinePServer).</summary>
        public const string SharedFoldersPortName = "org.winqemu.shares.0";

        /// <summary>Name of the virtio-serial port files dropped on the console travel on (see Sharing.GuestFileDrop).</summary>
        public const string FileDropPortName = "org.winqemu.drop.0";

        /// <summary>
        /// The qemu-guest-agent port, which mounts shared folders, and the private port they are served
        /// on. Their own virtio-serial controller, declared last for the same reason as the USB one: an
        /// existing machine keeps the PCI slots it had. The clipboard's controller is not reused because
        /// it only exists while the clipboard is shared. Both ports are always there, so folders can be
        /// shared while the machine runs. The file drop port joins them on the same controller: a port
        /// takes no PCI slot.
        /// </summary>
        private static void AppendGuestChannels(List<string> args, int? agentPort, int? sharesPort, int? dropPort)
        {
            if (agentPort is null && sharesPort is null && dropPort is null)
                return;

            args.Add("-device");
            args.Add("virtio-serial-pci,id=wq-qga-bus");
            if (agentPort is { } agent)
            {
                args.Add("-chardev");
                args.Add($"socket,id=wq-qga,host={PrivateLoopback.Host},port={agent.ToString(CultureInfo.InvariantCulture)},server=on,wait=off");
                args.Add("-device");
                args.Add("virtserialport,bus=wq-qga-bus.0,chardev=wq-qga,name=org.qemu.guest_agent.0");
            }
            if (sharesPort is { } shares)
            {
                args.Add("-chardev");
                args.Add($"socket,id=wq-shares,host={PrivateLoopback.Host},port={shares.ToString(CultureInfo.InvariantCulture)},server=on,wait=off");
                args.Add("-device");
                args.Add($"virtserialport,bus=wq-qga-bus.0,chardev=wq-shares,name={SharedFoldersPortName}");
            }
            if (dropPort is { } drop)
            {
                args.Add("-chardev");
                args.Add($"socket,id=wq-drop,host={PrivateLoopback.Host},port={drop.ToString(CultureInfo.InvariantCulture)},server=on,wait=off");
                args.Add("-device");
                args.Add($"virtserialport,bus=wq-qga-bus.0,chardev=wq-drop,name={FileDropPortName}");
            }
        }

        private static void AppendManagement(List<string> args, int qmpPort)
        {
            // QMP on loopback TCP. The 'pipe' chardev is not reliably full-duplex on Windows,
            // which QMP requires; 'server=on,wait=off' lets QEMU boot without waiting for us.
            args.Add("-qmp");
            args.Add($"tcp:{PrivateLoopback.Host}:{qmpPort.ToString(CultureInfo.InvariantCulture)},server=on,wait=off");
        }

        private static string FormatName(DiskFormat format) => format switch
        {
            DiskFormat.Qcow2 => "qcow2",
            DiskFormat.Raw => "raw",
            DiskFormat.Vhdx => "vhdx",
            DiskFormat.Vmdk => "vmdk",
            DiskFormat.Vdi => "vdi",
            _ => "qcow2"
        };

        private static string CacheName(DiskCacheMode cache) => cache switch
        {
            DiskCacheMode.Writeback => "writeback",
            DiskCacheMode.WriteThrough => "writethrough",
            DiskCacheMode.None => "none",
            DiskCacheMode.Unsafe => "unsafe",
            _ => "writeback"
        };

        private static string NicDeviceName(NicModel model) => model switch
        {
            NicModel.VirtioNet => "virtio-net-pci",
            NicModel.E1000 => "e1000",
            NicModel.E1000e => "e1000e",
            NicModel.Rtl8139 => "rtl8139",
            NicModel.Vmxnet3 => "vmxnet3",
            _ => "virtio-net-pci"
        };

        /// <summary>
        /// QEMU's option parser treats a comma as a field separator, so a literal comma in a value
        /// (common in Windows paths under "Program Files, Inc"-style folders) must be doubled.
        /// </summary>
        public static string EscapeOptionValue(string value) => value.Replace(",", ",,");

        /// <summary>A file or folder as a QEMU option value: readable by QEMU, commas doubled.</summary>
        /// <summary>The secret object holding an encrypted machine's password in its QEMU process (see DiskKey).</summary>
        public const string DiskKeySecretId = "wq-disk-key";

        /// <summary>
        /// Declares the password of an encrypted machine's disks: a secret object reading the pipe WinQEMU serves once
        /// (SecretPipe), so the command line shown in the log names the pipe, never the password. It stays in the
        /// process, which is what lets a live snapshot open its encrypted overlay with the same key.
        /// </summary>
        private static void AppendDiskKey(List<string> args, DiskKeyArguments? diskKey)
        {
            if (diskKey is null)
                return;
            args.Add("-object");
            args.Add($"secret,id={DiskKeySecretId},file={EscapeOptionValue(diskKey.SecretFile)}");
        }

        private static string FileOption(string path) => EscapeOptionValue(QemuReadablePath(path));

        /// <summary>
        /// A path qemu-system can open. It turns its command line into UTF-8 but opens files with the ANSI
        /// API, so any non-ASCII character breaks the path: a machine imported as "Debian (importée)" stopped
        /// with "Could not open 'C:\qemu\Debian (importÃ©e)\firmware-vars.fd': Le chemin d'accès spécifié
        /// est introuvable" (qemu-img is not affected). Such a path is given as its 8.3 short name, which is
        /// ASCII; on a volume that does not make short names it is left as it is, and QEMU says so. A file QEMU
        /// is about to create (a snapshot overlay, a screen dump) has no short name yet: its nearest existing
        /// folder is shortened instead.
        /// </summary>
        public static string QemuReadablePath(string path)
        {
            if (path.All(char.IsAscii) || !OperatingSystem.IsWindows())
                return path;

            string existing, rest = string.Empty;
            try
            {
                existing = Path.GetFullPath(path);
                while (!File.Exists(existing) && !Directory.Exists(existing))
                {
                    rest = rest.Length == 0 ? Path.GetFileName(existing) : Path.Combine(Path.GetFileName(existing), rest);
                    if (Path.GetDirectoryName(existing) is not { } parent)
                        return path;
                    existing = parent;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return path;
            }

            var buffer = new StringBuilder(1024);
            var length = GetShortPathName(existing, buffer, buffer.Capacity);
            if (length <= 0 || length >= buffer.Capacity)
                return path;
            var readable = rest.Length == 0 ? buffer.ToString() : Path.Combine(buffer.ToString(), rest);
            return readable.All(char.IsAscii) ? readable : path;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetShortPathNameW")]
        private static extern int GetShortPathName(string longPath, StringBuilder shortPath, int bufferLength);

        /// <summary>Splits user-supplied extra arguments on whitespace, honouring double quotes.</summary>
        public static IReadOnlyList<string> TokenizeExtraArguments(string raw)
        {
            var tokens = new List<string>();
            if (string.IsNullOrWhiteSpace(raw))
                return tokens;

            var current = new StringBuilder();
            var inQuotes = false;

            foreach (var c in raw)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (char.IsWhiteSpace(c) && !inQuotes)
                {
                    if (current.Length > 0)
                    {
                        tokens.Add(current.ToString());
                        current.Clear();
                    }
                }
                else
                {
                    current.Append(c);
                }
            }

            if (current.Length > 0)
                tokens.Add(current.ToString());

            return tokens;
        }

        /// <summary>Renders a copy-pasteable command line for the log and the settings UI.</summary>
        public static string ToDisplayString(string executable, IEnumerable<string> arguments)
        {
            var builder = new StringBuilder(Quote(executable));
            foreach (var argument in arguments)
            {
                builder.Append(' ');
                builder.Append(Quote(argument));
            }
            return builder.ToString();

            static string Quote(string value) =>
                value.Contains(' ') || value.Contains('"') ? $"\"{value.Replace("\"", "\\\"")}\"" : value;
        }
    }
}
