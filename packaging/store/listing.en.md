# Microsoft Store listing — English

Fields of Partner Center, Store listings, English (United States): imported by New-ListingImport.ps1, or pasted block by block. Plain text: the Store shows no Markdown.

## Product name

WinQEMU

## Description

Requires QEMU for Windows, installed separately and free: https://qemu.weilnetz.de/w64/ or the command "winget install SoftwareFreedomConservancy.QEMU". WinQEMU finds it by itself and guides you through installing it. WinQEMU is an independent, unofficial interface: it is neither affiliated with nor endorsed by the QEMU project. QEMU is a trademark of Fabrice Bellard.

WinQEMU is a Windows interface over QEMU, aiming at the comfort of VMware Workstation or Hyper-V. Create, run and manage virtual machines without typing a command line, with hardware acceleration through the Windows Hypervisor Platform.

At first start, WinQEMU checks that this PC is ready: QEMU found, hardware acceleration enabled, and what to do if not.

Virtual machines: a library in nested folders, a creation wizard, unattended installation of Windows 10/11, Ubuntu, Debian, Fedora and openSUSE, import from VMware, VirtualBox, Hyper-V and OVA, export to OVA, full and linked clones, templates, automatic start, machines left running in the background.

Console: integrated or full screen, the guest's resolution following the window, a shared clipboard, typing the clipboard into the guest, screen capture, files dropped onto the guest's desktop, dragged out of it onto this PC or copied back from it, sound with per-machine volume.

Snapshots: offline, live on the disks, or with memory under emulation; a snapshot tree; automatic snapshots.

Disks: create, grow, convert, compact, and encrypt (LUKS, AES-256), the password remembered in the Windows Credential Manager if you want.

Network: NAT with port forwarding, private, internal and external virtual networks, access from the local network in one click, shared folders, USB devices of this PC.

Command line: the winqemu command drives the running WinQEMU from any terminal.

In English and in French. Free software under the GNU GPL version 3: https://github.com/troposteff/WinQEMU

Optional: internal virtual networks use OpenVPN's TAP-Windows driver and external ones Npcap, both free and installed by you when you create such a network; WinQEMU shows where to get them.

## Short description

A Windows interface over QEMU: create, run and manage virtual machines with hardware acceleration, as with VMware Workstation or Hyper-V. Requires QEMU for Windows, installed separately.

## What's new in this version

More guest processors. Besides x86-64, machines can now run i386, ARM64, ARMv7, RISC-V 64 and LoongArch64 guests, emulated on a PC. The creation wizard asks for the system, then its processor. Windows 11 on ARM64 installs unattended, with its drivers and guest tools.

New machines get a processor at the x86-64-v3 level, which Rocky Linux, AlmaLinux and CentOS Stream 10 require; FreeBSD, pfSense and OPNsense get a model that suits them. A guest can no longer put itself to sleep and never wake up. When Windows shuts down, the guests are now shut down properly before it goes on.

Also: a QEMU blocked by Smart App Control is reported at once; a QEMU missing SDL3.dll is detected without an error box; an embedded console no longer turns black after switching to Remote Desktop; a machine started in the background opens at the console's size; the guest tools command can be typed again; dragging files out of a guest works with swapped mouse buttons; the machine name is selected when the creation wizard opens.

## Product features

- Virtual machine library in nested folders
- Creation wizard, with unattended installation of Windows 10/11, Ubuntu, Debian, Fedora and openSUSE
- Hardware acceleration through the Windows Hypervisor Platform
- Import from VMware, VirtualBox, Hyper-V and OVA; export to OVA
- Full and linked clones, templates
- Integrated or full-screen console, guest resolution following the window
- Shared clipboard, files dragged into and out of the guest
- Snapshot tree, live and automatic snapshots
- Disk encryption (LUKS, AES-256)
- Private, internal and external virtual networks
- Shared folders and USB devices
- The winqemu command line
- English and French, light and dark themes

## Search terms

QEMU, virtual machine, virtualization, VM, hypervisor, WHPX, emulator

## Copyright and trademark info

Copyright © 2026 troposteff. QEMU is a trademark of Fabrice Bellard; WinQEMU is not affiliated with the QEMU project.

## Additional license terms

GNU General Public License, version 3: https://www.gnu.org/licenses/gpl-3.0.html. Source code: https://github.com/troposteff/WinQEMU

## Website, support, privacy

- Website: https://github.com/troposteff/WinQEMU
- Support contact info: https://github.com/troposteff/WinQEMU/issues
- Privacy policy URL: https://github.com/troposteff/WinQEMU/blob/main/PRIVACY.md

## Screenshots

`docs/images/summary-en.png`, `docs/images/console-en.png`, `docs/images/wizard-en.png`, `docs/images/snapshots-en.png`.

## Category

Developer tools (subcategory: none), or Utilities & tools.
