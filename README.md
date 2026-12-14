**English** · [Français](README.fr.md)

# WinQEMU

A Windows interface (WinUI 3) over [QEMU](https://www.qemu.org/), aiming at the comfort of VMware Workstation or
Hyper-V. You create, run and manage virtual machines without typing a command line, with hardware acceleration
through the Windows Hypervisor Platform (WHPX).

![A machine's summary, with its resource charts](docs/images/summary-en.png)

![The integrated console](docs/images/console-en.png)

> WinQEMU is an independent, unofficial interface: it is neither affiliated with nor endorsed by the QEMU project.
> QEMU is a trademark of Fabrice Bellard. This project is unrelated to the old port of QEMU to Visual C++ also named
> WinQEMU (SourceForge, 2009), abandoned since.

## Features

### Virtual machines

- **Library**:
  - each machine is a self-contained folder (`.wqvm` descriptor, disks, UEFI NVRAM) that can be moved as is;
  - the machines are arranged in nested folders, sorted, and searched;
  - a whole folder starts, shuts down, pauses or resumes in one click, as VMware's teams do: its machines start one after
    the other, each after its own delay.
- **Creation wizard**:
  - guest system profiles;
  - memory, processors, disks, ISO, BIOS or UEFI firmware.
- **Unattended installation** of Windows 10/11, Ubuntu, Debian, Fedora and openSUSE:
  - user account, language, keyboard and time zone taken from this PC, computer name of your choice;
  - Debian, Fedora and openSUSE with the desktop of your choice (GNOME, KDE Plasma, Xfce, Cinnamon, MATE, LXQt), or as a
    console with SSH;
  - guest tools installed automatically.

  ![The creation wizard: an unattended installation, with the choice of desktop](docs/images/wizard-en.png)
- **Windows 11 guests**: the TPM and Secure Boot checks, impossible under WHPX, are lifted at installation.
- **Import** from VMware (`.vmx`), VirtualBox (`.vbox`), Hyper-V (`.vhdx`/`.vhd`) and OVF/OVA:
  - the disks are converted to qcow2;
  - the source machine is only read.
- **Export** to OVA, readable by VMware and VirtualBox.
- **Clones**, as full copies or as linked clones that share the original's disks.
- **Templates**: a machine kept to be deployed as new linked clones in seconds.
- **Automatic start** with WinQEMU, at Windows logon if you want, each machine after its own delay.
- **Running in the background**:
  - closing the window leaves the machines running, behind an icon in the notification area;
  - Windows shutdown or sign-out waits for the guests to shut down.

### Console

- **Integrated console**, or full screen with a floating bar.
- **Display scaling**: fit to the window or actual size. The guest's resolution follows the window, Windows guests included.
- **Keyboard** sent as scancodes, AltGr included: the guest uses its own keyboard layout.
- **Pointer**: accurate even when the image is scaled.
- **Shared clipboard** (text) with guests that run `spice-vdagent`.
- **Type the clipboard** into guests without a shared clipboard: a text console, an installer, a firmware screen.
- **Screen capture** to PNG, at the guest's resolution, also copied to the clipboard.
- **Files**:
  - files and folders dropped on the console are copied to the guest's desktop;
  - files are copied back from the guest through a browser of its folders;
  - files dragged out of the console are dropped on this PC, in Explorer or any other window that takes files (Windows guests, and Linux guests with a desktop, Wayland or X11).
- **Sound**:
  - per-machine volume and mute;
  - optional microphone;
  - a choice of output device.
- Ctrl+Alt+Del, and swapping the ISO while the machine runs.

### Snapshots

- **Three kinds**, offered only when the machine's state allows them:
  - offline (machine stopped);
  - live on the disks (machine running);
  - live with memory (under TCG emulation only).
- **Snapshot tree**, drawn downwards like a file tree, with deployed linked clones.

  ![The snapshot tree](docs/images/snapshots-en.png)

- **Automatic snapshots** at start, at an interval, keeping only the latest ones.

### Disks

- **Disk operations**: create, attach, grow and convert disks; set the boot order.
- **Compaction** gives back the space of files deleted in the guest, after a TRIM sent through the guest agent.
- **Encryption** (LUKS, AES-256):
  - the password is asked at each start, or remembered in the Windows Credential Manager;
  - it is never passed on a command line.

### Network and devices

- **NAT**, with port forwarding.
- **Virtual networks**, as in VMware and Hyper-V:
  - **private** (machines only);
  - **internal** (machines and this PC, through a TAP-Windows adapter);
  - **external** (the physical network, through Npcap, Wi-Fi included).
- **Access from the network**: SSH, Remote Desktop, HTTP… opened in one click, with the address to type from another device.
- **Network cable** plugged in or out while the machine runs.
- **Shared folders**:
  - served by WinQEMU itself, added and removed while the machine runs;
  - mounted in `~/Shares` in a Linux guest (9P) and as a drive in a Windows guest (WebDAV).
- **USB devices** of this PC connected to a guest, now or at each start, for devices on the WinUSB driver.
- **Guest tools** (QEMU guest agent, spice-vdagent, virtio-win drivers) checked at each start, and installed from WinQEMU.
- **Resource charts**: processor, memory, disk and network over the last two minutes.

### Command line

The `winqemu` command drives the running WinQEMU, starting it in the notification area if needed: a machine started
from a terminal is the one the window shows.

```text
winqemu list [--folder <folder>] [--json]
winqemu status <machine>
winqemu start <machine> [--wait] [--password-stdin]
winqemu stop <machine> [--wait] [--timeout <seconds>]
winqemu poweroff <machine>
winqemu pause <machine> | resume <machine>
winqemu start|stop|pause|resume --folder <folder>
winqemu snapshot list|create|restore|delete <machine> [<name>]
winqemu show [<machine>]
```

### Interface

- **Language**: English or French, Windows' language by default, switched at once.
- **Theme**: light, dark, or Windows' own.
- **Layout**: adapts down to an 800-pixel-wide window.

## Requirements

- Windows 10 1809 or later (Windows 11 recommended), x64.
- **QEMU for Windows**, installed separately: WinQEMU neither bundles nor downloads it.
  - It finds the usual installations by itself: the [qemu.weilnetz.de](https://qemu.weilnetz.de/w64/) installer, `winget install SoftwareFreedomConservancy.QEMU`, Chocolatey, Scoop, MSYS2, `PATH`.
  - Otherwise, you point it at the folder.
  - Developed with QEMU 11.1.
- For acceleration, the **Windows Hypervisor Platform** feature. WinQEMU checks it and offers to enable it (one
  administrator prompt, then a restart); by hand, as administrator:

  ```powershell
  Enable-WindowsOptionalFeature -Online -FeatureName HypervisorPlatform
  ```

  Without it, machines still run, in emulation, about ten times slower.

- Optional, depending on what you use:
  - [Npcap](https://npcap.com/) for external virtual networks;
  - the WinUSB driver (for example through [Zadig](https://zadig.akeo.ie/)) for USB devices;
  - the [virtio-win](https://github.com/virtio-win/virtio-win-pkg-scripts) ISO for Windows guests' drivers.

## Installation

### From the Microsoft Store (recommended)

[**Get WinQEMU from the Microsoft Store**](https://apps.microsoft.com/detail/9NTWD738Z396), or in a terminal:

```powershell
winget install WinQEMU
```

(or, naming the Store's package exactly: `winget install 9NTWD738Z396 --source msstore`)

The Store installs and updates WinQEMU by itself, signed by Microsoft: no certificate to trust, and it starts on PCs where
Smart App Control is on. A PC that had a GitHub beta of WinQEMU keeps everything: at its first start, the Store version
takes over the settings (library, folders, virtual networks) and asks for the GitHub version to be uninstalled.

At first start, WinQEMU says whether this PC is ready to run machines (QEMU, hardware acceleration) and what to do if not.
That check stays available in the settings (**Check this PC…**).

### From GitHub

Each [GitHub release](https://github.com/troposteff/WinQEMU/releases) holds the Store's own package, signed by the
Microsoft Store, and its offline licence: `WinQEMU_<version>_x64.msix` and `WinQEMU_<version>_License.xml`, with their
SHA-256 in `SHA256SUMS.txt`. In PowerShell **as administrator**, from the folder where they are:

```powershell
Add-AppxProvisionedPackage -Online -PackagePath .\WinQEMU_<version>_x64.msix -LicensePath .\WinQEMU_<version>_License.xml
```

It is the same application as the Store's (no certificate to trust, it starts under Smart App Control), installed for every
account of this PC.

The licence file is only needed on a Windows without the Microsoft Store (Windows Sandbox, LTSC editions). On a PC that
has the Store and is online, the package alone is enough, without administrator rights, for your own account: Windows gets
the licence from the Store at first start.

```powershell
Add-AppxPackage .\WinQEMU_<version>_x64.msix
```

To check a download: `Get-FileHash .\WinQEMU_<version>_x64.msix`, whose value must be the one in
`SHA256SUMS.txt`.

### Updating

From the Store: nothing to do, the Store updates WinQEMU by itself. From GitHub: run the same command with the newer
release's files. Either way the update is in place: the settings, the library and the virtual machines are kept.

### Uninstalling

Uninstall WinQEMU from Settings, Apps (or `Get-AppxPackage troposteff.WinQEMU | Remove-AppxPackage` for the Store version,
`Get-AppxPackage *cfde84db* | Remove-AppxPackage` for a GitHub beta). This removes the application and its settings;
**the virtual machines stay** in their folder (`Documents\WinQEMU VMs` by default, or the one chosen in the settings), and
a new installation finds them once that folder is given again. A GitHub beta's certificate can be removed from
`certlm.msc`, Trusted People.

Installed from a GitHub release, WinQEMU is also provisioned for the PC's future accounts; to remove that too, as
administrator:

```powershell
Get-AppxProvisionedPackage -Online | Where-Object DisplayName -eq troposteff.WinQEMU | Remove-AppxProvisionedPackage -Online
```

## Building from source

You need the .NET 8 SDK.

```powershell
dotnet test WinQEMU.Core.Tests
dotnet build WinQEMU\WinQEMU.csproj -c Debug -p:Platform=x64 -p:RuntimeIdentifier=win-x64
```

The tests need QEMU, Perl, Python and `sh`, and fail without them; [CONTRIBUTING.md](CONTRIBUTING.md) says how to
run without some of them.

The application is an MSIX package: `WinQEMU.exe` run directly does not start. Register the package on the build folder
once (later builds are picked up without registering again), then start it from the Start menu:

```powershell
Add-AppxPackage -Register WinQEMU\bin\x64\Debug\net8.0-windows10.0.19041.0\win-x64\AppxManifest.xml
```

A running WinQEMU locks its files: close it before building again. `tools/Build-Package.ps1` builds the signed,
installable package; [`docs/distribution.md`](docs/distribution.md) describes packaging, signing and releases.

## Known limits under WHPX

They come from the hypervisor, not from QEMU or WinQEMU:

- **No memory snapshot** of an accelerated machine: only the disks are captured. Memory snapshots need TCG emulation.
- **No Secure Boot, no TPM**: Windows 11 guests are installed with the hardware check lifted.
- A guest reboot under UEFI restarts QEMU from cold (no warm reset).

## Project layout

| Project | Role |
|---|---|
| `WinQEMU.Core` | Models, QEMU command line, VM lifecycle, QMP, `qemu-img`, QEMU detection, import and export, networks, sharing. |
| `WinQEMU` | The WinUI 3 application: main window, dialogs, integrated console. |
| `WinQEMU.Cli` | The `winqemu` command. |
| `WinQEMU.Core.Tests` | xUnit tests of the core. Those that drive the real QEMU, Perl, Python or `sh` fail when it is missing, unless told to skip it ([CONTRIBUTING.md](CONTRIBUTING.md)). |

Architecture decisions and the platform pitfalls met along the way are described, in French, in
[`CLAUDE.md`](CLAUDE.md).

## Vision, principles and threat model

WinQEMU follows a Spec-Driven Development approach: a new feature or a change of behaviour is first described and
validated, then implemented, and the code and its tests are checked against that description. Three founding documents
frame every change, whether made by a person or with an AI agent:

- [Vision](docs/VISION.md): why WinQEMU exists, who it is for, its values, its scope and what it deliberately leaves
  out.
- [Fundamental principles](docs/PRINCIPLES.md): 105 principles on data integrity, security, user experience,
  compatibility, tests, architecture, the development process, specifications, the use of AI agents and governance,
  each with an identifier such as `P-DATA-001`.
- [Threat model](docs/THREAT-MODEL.md): the trust boundaries, the assets to protect, the threats taken into account and
  the limits of what WinQEMU can guarantee.

They come first in the project's documents, in this order, before the specifications ([`docs/specs/`](docs/specs/)),
the architecture decisions ([`docs/adr/`](docs/adr/)) and the code (P-SPEC-002). They describe the guarantees the
project aims for, not a claim that the current version already meets them all: the known gaps are listed in the
[gap register](docs/GAP-REGISTER.md). They were written in French (`docs/*.fr.md`), which prevails in case of
divergence (P-SPEC-012).

How changes are validated (automated tests, continuous integration, checks in the application, independent review,
security fixes, steps before a release) is set out in the [validation strategy](docs/TESTING.md), which applies these
documents without replacing them. It too describes the expected guarantees, put in place progressively. The
[target architecture](docs/ARCHITECTURE.md) describes how the code is meant to be organised, and is reached the same
way: progressively, without a rewrite.

To report a vulnerability, do not open a public issue: see [`SECURITY.md`](SECURITY.md). AI agents working on the
code start from [`AGENTS.md`](AGENTS.md).

## How WinQEMU is developed

WinQEMU is written with an AI coding agent, [Claude Code](https://claude.com/claude-code), which writes nearly all of
the code. This section says plainly who is behind it and how the code is checked.

**The author.** I have been working in IT and system administration for almost nine years, with hypervisors (VMware,
Hyper-V, QEMU) as part of my daily work. I am not a professional developer: before WinQEMU I had some theoretical
knowledge of C# and .NET, but no practice, and none of WinUI 3. I started WinQEMU out of conviction: Windows deserves
an open source virtualization application as comfortable as the commercial ones, and QEMU deserves to be better known
there. Nothing I had found so far satisfied me.

**Who decides what.** I decide what WinQEMU does and how it behaves: the features, their limits, the architecture
choices (the integrated console, the clipboard channel, the Store as the distribution channel…) and what is not done
(QEMU is never bundled or downloaded, no driver in the Store version). The agent proposes, explains its reasons and
implements; the choices are recorded in [`CLAUDE.md`](CLAUDE.md) with the reason for each.

**How the code is checked.** I do not review the code line by line. It is judged by its behaviour, which is checked
in several ways (the [validation strategy](docs/TESTING.md) sets out what is expected, and the
[gap register](docs/GAP-REGISTER.md) what is not in place yet):

- **Automated tests**: over 900 xUnit test cases of the core (`WinQEMU.Core.Tests`), some of them against the real
  `qemu-img` and `qemu-io` (snapshot chains, linked clones, encryption, import safety). CI installs QEMU and runs them
  all: a run in which a test is skipped, or fewer tests run, fails. Every fix to the QEMU command line comes with a
  test.
- **Checks in the real application, on real guests**: every feature is tried in WinQEMU itself on Ubuntu, Debian,
  Fedora, openSUSE and Windows 11 guests before it is considered done. Copies are compared by SHA-256, unattended
  installations are run from start to finish, keyboard and mouse state is read back inside the guest. What could not
  be verified is written down as such.
- **Whole-code reviews**: the code base is reviewed periodically as a whole, looking for security problems (what a
  guest or an imported file can reach on the host), data loss (power cuts, interrupted operations, concurrent
  changes) and concurrency bugs. The reviews of November 2026, for example, moved every channel between WinQEMU and
  QEMU off the address a guest can reach and made descriptor and settings writes safe against power loss.
- **Release checks**: a GitHub workflow builds and tests every version tag; Microsoft certifies every Store version;
  the published package is tried in Windows Sandbox before its GitHub release.

**Maintainability.** Every design decision, and every pitfall met along the way (with the symptom that revealed it),
is recorded in [`CLAUDE.md`](CLAUDE.md), so that a fix is not undone later, by a person or by an agent. The code
comments explain *why* rather than *what*. WinQEMU is free software under the GPL: reviews, bug reports and
contributions are very welcome, and are the best way to make it last. [`CONTRIBUTING.md`](CONTRIBUTING.md) explains how
to build, test and send a change.

## License

Copyright © 2026 troposteff.

WinQEMU is free software, distributed under the [GNU General Public License, version 3](LICENSE) (GPL-3.0). You may
redistribute it and modify it under its terms. It comes with no warranty.

The bundled TAP-Windows driver ([`WinQEMU/Assets/Drivers`](WinQEMU/Assets/Drivers/README.txt)) is the work of
OpenVPN Inc. and stays under its own license, the GPL version 2.
