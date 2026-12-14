# Contributing to WinQEMU

Thanks for your interest. Bug reports, ideas and pull requests are all welcome, whatever your experience.

## The project's framework

WinQEMU follows a Spec-Driven Development approach: a new feature or a change of behaviour is first described and
validated, then implemented, and checked against that description. Three founding documents frame every contribution,
by a person or with an AI agent, and come, in this order, before the specifications, the architecture decisions and
the code (P-SPEC-002):

- [Vision](docs/VISION.md) ([français](docs/VISION.fr.md)): why WinQEMU exists, who it is for, its values and its
  scope, including what it deliberately leaves out.
- [Fundamental principles](docs/PRINCIPLES.md) ([français](docs/PRINCIPLES.fr.md)): 105 principles with identifiers
  (`P-DATA-001`, `P-SEC-004`, `P-TEST-010`…) on data integrity, security, user experience, compatibility, tests,
  architecture, the development process, specifications, AI agents and governance.
- [Threat model](docs/THREAT-MODEL.md) ([français](docs/THREAT-MODEL.fr.md)): trust boundaries, assets, threats
  (`TM-01` to `TM-09`) and the limits of what WinQEMU guarantees.

How a contribution is validated is set out in the [validation strategy](docs/TESTING.md)
([français](docs/TESTING.fr.md)), a cross-cutting document that applies these principles to specifications,
architecture decisions and code alike, and stays subordinate to them: validation proportionate to
the change (§1.3), mandatory checks that are never bypassed (§1.4), results that say what was and was not verified
(§1.5), and reviews (§5).

The [target architecture](docs/ARCHITECTURE.md) ([français](docs/ARCHITECTURE.fr.md)) says where the code is going:
business rules out of the interface, QEMU behind a dedicated integration layer, one lifecycle shared by the window and
the command line, and progressive, reversible refactorings rather than rewrites (§12). It describes the target, not the
current code: a change does not have to reach it in one go, but should not move away from it.

They describe what the project aims for, not the state of the current code: a gap you find is worth reporting, and
the known ones are in the [gap register](docs/GAP-REGISTER.md). They were written in French, which prevails in case
of divergence; a change to them is made in both languages at once (P-SPEC-012). You can contribute in English or in
French.

- **Specifications** live in [`docs/specs/`](docs/specs/), one folder per domain, from
  [`docs/specs/TEMPLATE.md`](docs/specs/TEMPLATE.md); **architecture decisions** in [`docs/adr/`](docs/adr/), from
  [`docs/adr/TEMPLATE.md`](docs/adr/TEMPLATE.md).
- If you work with an AI agent, point it at [`AGENTS.md`](AGENTS.md).

## Reporting a vulnerability

Do not open a public issue for a security problem: follow [`SECURITY.md`](SECURITY.md).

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
- **Code, comments and the machine log preferably in English** (P-SPEC-012; not a condition for accepting a
  contribution). Comments explain *why*, and name the symptom when a choice comes
  from a bug ("the shell then shows it as paused"). That detail is what keeps a fix from being undone later.
- **Check it in the app.** For anything the tests cannot reach, say in the pull request what you tried, on which guest
  and Windows, with which QEMU, and on which commit; keep apart what you checked yourself and what an AI agent checked
  ([validation strategy](docs/TESTING.md) §4.3, §4.4).

## Why things are the way they are

[`CLAUDE.md`](CLAUDE.md) records every design decision and every pitfall met so far (WHPX, QEMU on Windows, WinUI 3,
guest agents). It is written in French. Before changing something that looks odd, search it for the class or feature
name: it usually explains the bug the odd part avoids. If a change goes against it, open an issue or ask in the pull
request first.

A few decisions that are settled: the console is QEMU's SDL window embedded in WinQEMU (not VNC or SPICE), the keyboard
goes through QMP, and WinQEMU never bundles or downloads QEMU.

## Pull requests

- One subject per pull request, based on `main`.
- Say what the change is for and why, what it touches, its risks, the tests you ran and their results, and what is
  still uncertain; name the specifications and architecture decisions concerned
  ([P-DEV-005](docs/PRINCIPLES.md#p-dev-005--transparency-of-changes)) and, where relevant, the principles (`P-…`).
  A new feature or a change of functional behaviour is described first, as a specification in `docs/specs/` (it may be
  short for a simple change), and agreed with the maintainer before it is implemented (P-SPEC-004).
- CI builds the shell and runs the core tests on each pull request. `main` is protected: a pull request is merged only
  once CI passes on it, brought up to date with `main` (the **Update branch** button). The maintainer works the same way,
  through pull requests.
- By contributing, you agree that your contribution is distributed under the project's license, the
  [GPL-3.0](LICENSE).
