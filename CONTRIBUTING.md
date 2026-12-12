# Contributing to WinQEMU

Thanks for your interest. Bug reports, ideas and pull requests are all welcome, whatever your experience.

## Reporting a problem

Open an issue with the bug report form: what you did, what you expected, what happened, and the guest system. Under the
machine's **QEMU log**, **Copy diagnostics** copies the versions, the acceleration, the exact QEMU command line and the
log, with your user and PC names removed: paste it in the form. It often tells a WinQEMU bug from a QEMU or WHPX limit
(see the README, *Known limits under WHPX*).

## Building and running

See *Building from source* in the [README](README.md#building-from-source). In short:

```powershell
dotnet test WinQEMU.Core.Tests
dotnet build WinQEMU\WinQEMU.csproj -c Debug -p:Platform=x64 -p:RuntimeIdentifier=win-x64
Add-AppxPackage -Register WinQEMU\bin\x64\Debug\net8.0-windows10.0.19041.0\win-x64\AppxManifest.xml
```

- Registering a package from the build folder needs Windows' **Developer Mode** (Settings, System, For developers).
- `WinQEMU.exe` started directly crashes: start WinQEMU from the Start menu.
- A running WinQEMU locks its files: close it (including from the notification area) before building again.
- The build you register is a different application from the Microsoft Store one, with its own settings. Both can be
  installed side by side; don't run both at once on the same library, as neither sees the machines the other started.
- **Do not use `Remove-AppxPackage` to refresh the build**: it deletes the package's settings (library path, networks,
  folders), and all machines disappear from the app. A rebuild is picked up without registering again.

## Making a change

- **Core or shell.** Everything that does not need the interface goes in `WinQEMU.Core` (models, QEMU command line,
  `qemu-img`, QMP, sessions) and can be tested there. `WinQEMU` is the WinUI 3 shell; it has no tests.
- **Tests.** `WinQEMU.Core.Tests` (xUnit). A change to the QEMU command line comes with a test (`Fixtures.Build`,
  `Fixtures.Value`). Some tests drive the real QEMU (`qemu-img`, `qemu-io`, `qemu-system-x86_64`,
  `qemu-system-aarch64`) or check guest scripts with Perl, Python and `sh` (Git for Windows has Perl and `sh`). They
  **fail** when what they need is missing, saying what and why: install it, or point `WINQEMU_TEST_QEMU_DIR` at a QEMU
  folder. On a PC meant to run without QEMU, `WINQEMU_TESTS_OPTIONAL=qemu` (or `perl`, `python`, `sh`, comma separated)
  reports those tests as skipped instead. CI refuses that variable and any skipped test. A test needing one of these
  declares it (`[RequiresFact(Prerequisite.QemuImg)]`) and gets it from `Prerequisites`, never by looking for it itself
  and never by returning early: `TestHygieneTests` fails on that.
- **Interface text.** Never hard-coded: every visible string is an entry in `Text\*.resx` (English) and `Text\*.fr.resx`
  (French), with the same `{0}` placeholders. `python tools/add-text.py <file>.resx entries.json` writes both
  (`[{"key": "...", "en": "...", "fr": "..."}]`). If you don't speak French, write the English and say so in the pull
  request.
- **Code, comments and the machine log in English.** Comments explain *why*, and name the symptom when a choice comes
  from a bug ("the shell then shows it as paused"). That detail is what keeps a fix from being undone later.
- **Check it in the app.** For anything the tests cannot reach, say in the pull request what you tried, on which guest.

## Why things are the way they are

[`CLAUDE.md`](CLAUDE.md) records every design decision and every pitfall met so far (WHPX, QEMU on Windows, WinUI 3,
guest agents). It is written in French. Before changing something that looks odd, search it for the class or feature
name: it usually explains the bug the odd part avoids. If a change goes against it, open an issue or ask in the pull
request first.

A few decisions that are settled: the console is QEMU's SDL window embedded in WinQEMU (not VNC or SPICE), the keyboard
goes through QMP, and WinQEMU never bundles or downloads QEMU.

## Pull requests

- One subject per pull request, based on `main`.
- CI builds the shell and runs the core tests on each pull request. `main` is protected: a pull request is merged only
  once CI passes on it, brought up to date with `main` (the **Update branch** button). The maintainer works the same way,
  through pull requests.
- By contributing, you agree that your contribution is distributed under the project's license, the
  [GPL-3.0](LICENSE).
