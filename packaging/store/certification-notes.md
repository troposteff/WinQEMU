# Notes for certification

## Restricted capabilities: runFullTrust

Partner Center, Submission, Submission options, Restricted capabilities. The field is short: paste this alone.

```text
WinQEMU is a WinUI 3 desktop app that manages QEMU virtual machines. It needs full trust to start and stop QEMU processes, talk to them over local named pipes and sockets, and embed their windows. It never runs elevated itself; admin actions are user-initiated through UAC. Source: github.com/troposteff/WinQEMU
```


## Notes for certification

Partner Center, Submission, Submission options, Notes for certification. `tools/Publish-Store.ps1` puts the text below the
line in the draft it prepares (the field takes 2000 characters, which the script checks): edit it here, not in Partner
Center. Plain text, no Markdown.

---

WinQEMU is a graphical interface over QEMU, the open source machine emulator. It does not include QEMU: the user installs QEMU for Windows separately (free), as the first line of the description says. Without QEMU, WinQEMU only shows an assistant explaining how to install it.

How to test: winget install SoftwareFreedomConservancy.QEMU, then start WinQEMU: "Prepare this PC" shows QEMU found. Create a machine with the + button (any Linux ISO, Ubuntu for example) and start it: it runs in the integrated console.

Drivers (policy 10.2.4): the package contains no driver, and WinQEMU installs none on the PC. The "guest tools" of the description (virtio-win drivers and agents) are installed inside a virtual machine, in the guest system, never on the host. Two optional features depend on third-party drivers that users install themselves: internal virtual networks (OpenVPN's TAP-Windows) and external virtual networks (Npcap). Both drivers are signed by Microsoft Windows Hardware Compatibility Publisher. Without them, only these two buttons are disabled.

runFullTrust: WinQEMU starts and stops QEMU processes, talks to them over local sockets and pipes, and embeds their windows; none of this is possible in an app container.

Administrator rights: WinQEMU never runs elevated. Three actions, each started by the user and confirmed by UAC, run a Windows tool elevated: enabling the Windows Hypervisor Platform feature (dism.exe); allowing access to a virtual machine from the local network (netsh firewall rule, private and domain profiles); adding a TAP-Windows adapter (that driver's own tapinstall.exe, only if the user installed it, after checking its OpenVPN Inc. signature).

Microphone: a virtual machine gets it only if the user ticks "Microphone" in its settings (off by default).

Startup task: off by default, turned on only from WinQEMU's settings.

No telemetry. Source code (GPL-3.0): https://github.com/troposteff/WinQEMU