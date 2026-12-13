# WinQEMU — Gap register

This register lists the known gaps between the project's requirements ([vision](VISION.md),
[principles](PRINCIPLES.md), [threat model](THREAT-MODEL.md), specifications) and what WinQEMU actually does. The
principles describe the expected guarantees, not the current state of the software: a gap is identified here, assessed,
then addressed progressively (preamble of the principles, P-ARCH-003).

**Confidentiality.** Security weaknesses that are not fixed and disclosed are tracked privately, as
[`SECURITY.md`](../SECURITY.md) describes, and are **never** listed here. An entry never gives a detail that would
help exploit a weakness.

**Sources.** The entries below come from the assessment of 11 December 2026 (private report, commit `4f9b3a7`) for
its non-confidential findings, and from the review of the founding documents. Where that assessment marked an effect as
a hypothesis, the entry says so.

**Entries taken from the audit are not re-verified** unless the entry says so, and their priorities, derived from its
severity ratings, are provisional. The audit is a starting point, not an indisputable truth: **before working on a
gap**, check that it is present in the current code, that it can be reproduced, its real impact and criticality, and
the requirements concerned, then update the entry.

## How to use it

- **Identifier**: `GAP-NNN`, stable, never reused, even once the gap is closed.
- **Requirements**: the principles (`P-…`), threats (`TM-…`), specification requirements or ADRs concerned.
- **Priority**: P1 critical (blocks a release, P-TEST-011), P2 high, P3 medium, P4 low. Provisional until confirmed
  by the maintainer; a provisional priority does not block a release by itself.
- **Status**: Open, In progress, Fixed, Accepted (a documented, validated limitation), Rejected (not a gap, with the
  reason).
- **Pull request**: the change that closes or addresses the gap.
- **Validation**: how the fix is, or will be, shown to work: a test that fails without it, a CI check, a documented
  manual check.
- A gap is closed by the pull request that fixes it, which updates its entry. A new non-confidential gap is added with
  the next free identifier; a security weakness that is not fixed and disclosed is reported as `SECURITY.md` says, not
  added here.

## Summary

| ID | Gap | Priority | Status |
|---|---|---|---|
| [GAP-001](#gap-001) | Mandatory QEMU tests passed in CI without running | P1 | Fixed |
| [GAP-002](#gap-002) | Unattended Linux installation cannot read the installer from the ISO | P1 | Open |
| [GAP-003](#gap-003) | Saving a machine deletes the other descriptors in its folder | P2 | Open |
| [GAP-004](#gap-004) | A WebDAV upload destroys the host file before receiving the new one | P2 | Open |
| [GAP-005](#gap-005) | Some operations act on the machine selected later, not the one they started on | P3 | Open |
| [GAP-006](#gap-006) | A starting machine is treated as stopped | P3 | Open |
| [GAP-007](#gap-007) | Merging a snapshot across several disks is not atomic | P3 | Open |
| [GAP-008](#gap-008) | A session's state is changed from several threads without synchronization | P3 | Open |
| [GAP-009](#gap-009) | A machine deleted while starting or stopping is not powered off | P3 | Open |
| [GAP-010](#gap-010) | Settings can stop being saved without telling the user | P3 | Open |
| [GAP-011](#gap-011) | The command line and the window can act on the same machine at once | P3 | Open |
| [GAP-012](#gap-012) | Some processor counts produce a command line QEMU refuses | P3 | Open |
| [GAP-013](#gap-013) | The release check does not build the package that is distributed | P3 | Open |
| [GAP-014](#gap-014) | Build toolchain not pinned or checked | P3 | Open |
| [GAP-015](#gap-015) | "Video memory" setting has no effect | P4 | Open |
| [GAP-016](#gap-016) | A deletion safeguard can never trigger | P4 | Open |
| [GAP-017](#gap-017) | An encryption password is not fully checked | P4 | Open |
| [GAP-018](#gap-018) | Refresh repeats the warnings for unreadable descriptors | P4 | Open |
| [GAP-019](#gap-019) | Restart of a Windows guest differs from the documentation | P4 | Open |
| [GAP-020](#gap-020) | No ARM64 build of WinQEMU | P4 | Open |
| [GAP-021](#gap-021) | Old packaging script does not check its sources | P4 | Open |
| [GAP-022](#gap-022) | Technical notes contradict the code | P4 | Open |
| [GAP-023](#gap-023) | README gave outdated facts about the tests | P4 | Fixed |
| [GAP-024](#gap-024) | No reinforced isolation profile | To decide | Open |
| [GAP-025](#gap-025) | The `.wqvm` format is not publicly documented | To decide | Open |
| [GAP-026](#gap-026) | The application shell has no automated tests | To decide | Open |
| [GAP-027](#gap-027) | Structural technical debt | P4 | Open |

## Entries

### GAP-001

- **Requirements**: P-TEST-001, P-TEST-002, P-TEST-003, P-TEST-012.
- **Gap**: from 2 to 12 December 2026, the tests that need QEMU ended early and were reported as passed, because the
  QEMU installed in CI was no longer detected. Releases and pull requests in that period were validated without them.
- **Impact**: changes to snapshots, clones, encryption, disks and import were not really tested.
- **Priority**: P1. **Status**: Fixed.
- **Pull request**: [#25](https://github.com/troposteff/WinQEMU/pull/25).
- **Validation**: a missing prerequisite now fails its tests; CI pins QEMU, checks the prerequisites before the tests and
  rejects any run with a skipped or missing test (`tools/Assert-TestRun.ps1`). Shown with QEMU masked (88 explicit
  failures) and in Windows Sandbox without QEMU, Perl, Python or `sh`.

### GAP-002

- **Requirements**: P-UX-009, P-DATA-006, P-TEST-004.
- **Gap**: the ISO reader refuses any single read over 16 MiB. The installer kernel and initrd of Fedora 45 and
  openSUSE cannot be extracted, so creating the machine stops on "ISO without an installer", while the wizard offers
  the unattended installation. Ubuntu is probably affected too (not verified). Introduced on 13 November 2026, after the
  end-to-end checks recorded in the technical notes.
- **Impact**: unattended installation of these Linux distributions does not work.
- **Priority**: P1. **Status**: Open.
- **Validation**: a test that reads a file larger than 16 MiB from an ISO; an unattended installation of Fedora and
  openSUSE run to the end.

### GAP-003

- **Requirements**: P-DATA-001, P-DATA-005.
- **Gap**: saving a machine (or "Remove from list") deletes every other `.wqvm` descriptor in the machine's folder.
- **Impact**: with two descriptors in one folder, the other machine disappears from the library and its disks are left
  orphaned.
- **Priority**: P2. **Status**: Open.
- **Validation**: a test with two descriptors in one folder, both still present after a save.

### GAP-004

- **Requirements**: P-DATA-001, P-DATA-003.
- **Gap**: for Windows guests, a file uploaded to a shared folder replaces the host file's content before the new data
  has arrived.
- **Impact**: an interrupted upload loses the original file on the host.
- **Priority**: P2. **Status**: Open.
- **Validation**: a test in which an upload is cut off and the original file is still intact.

### GAP-005

- **Requirements**: P-DATA-004.
- **Gap**: changing the disc, plugging or unplugging a network cable and choosing the second ISO save the machine
  selected when they finish, not the one they started on; the guest resolution is sent to the session selected 800 ms
  later.
- **Impact**: switching machines during these operations can change the wrong machine.
- **Priority**: P3. **Status**: Open.
- **Validation**: each operation keeps its machine from start to end; checked by changing the selection mid-operation.

### GAP-006

- **Requirements**: P-DATA-003, P-DATA-004, P-UX-009.
- **Gap**: while a machine is starting, the interface treats it as stopped: hardware, snapshots, cloning, encryption and
  conversion to a template remain available. The actual consequence has not been demonstrated.
- **Impact**: an operation meant for a stopped machine may run on one being started.
- **Priority**: P3. **Status**: Open.
- **Validation**: these operations refused while starting, checked in the interface and by the command line.

### GAP-007

- **Requirements**: P-DATA-003, P-DATA-006.
- **Gap**: merging a snapshot on a machine with several disks is not atomic, and a disk without the overlay is skipped
  without saying so.
- **Impact**: a merge interrupted part-way can leave the disks inconsistent with one another.
- **Priority**: P3. **Status**: Open.
- **Validation**: a test with two disks where the second step fails, and nothing changed.

### GAP-008

- **Requirements**: P-ARCH-001, P-DATA-003.
- **Gap**: a VM session's state is written from several threads without synchronization; pause and resume do not take
  the session's lock; disposal releases the lock while unawaited tasks may still wait on it.
- **Impact**: rare inconsistent states, hard to reproduce.
- **Priority**: P3. **Status**: Open.
- **Validation**: review of the session's state handling, with tests of concurrent transitions.

### GAP-009

- **Requirements**: P-DATA-003.
- **Gap**: a machine deleted while starting or stopping is not explicitly powered off. The consequence has not been
  demonstrated.
- **Impact**: a QEMU process may keep running for a deleted machine.
- **Priority**: P3. **Status**: Open.
- **Validation**: deletion during start and stop, then no QEMU process left.

### GAP-010

- **Requirements**: P-DATA-006, P-UX-006.
- **Gap**: if an unreadable settings file cannot be set aside, later saves silently do nothing for the rest of the
  session; falling back on the backup copy is not reported.
- **Impact**: settings changes can be lost without warning.
- **Priority**: P3. **Status**: Open.
- **Validation**: a test with a settings file that cannot be moved, and the failure reported.

### GAP-011

- **Requirements**: P-DATA-002, P-DATA-004.
- **Gap**: only `winqemu show` waits for a dialog open in the window. `start`, `stop`, `poweroff`, `snapshot restore`
  and `snapshot delete` act during a confirmation or an operation of the window on the same machine; `start --wait` has no
  time limit, and Ctrl+C only stops the client.
- **Impact**: a confirmed action can apply to a machine whose state changed in between.
- **Priority**: P3. **Status**: Open.
- **Validation**: commands refused, with a message, while the window holds the machine.

### GAP-012

- **Requirements**: P-UX-004, P-UX-006.
- **Gap**: when the processor count is not a multiple of the cores per socket, the `-smp` option is invalid and QEMU
  refuses to start.
- **Impact**: the machine does not start, without an understandable explanation.
- **Priority**: P3. **Status**: Open.
- **Validation**: a command-line test (`Fixtures.Build`) for such a count, and the setting validated or explained.

### GAP-013

- **Requirements**: P-TEST-007, P-TEST-011.
- **Gap**: the release check workflow builds the GitHub-identity variant of the package (with the TAP driver), not the
  Store package, which is the only one distributed. It also runs after the Store submission (see the open decisions in
  [`AGENTS.md`](../AGENTS.md)).
- **Impact**: the package that users install is not the one the release check builds.
- **Priority**: P3. **Status**: Open.
- **Validation**: the release check builds the Store variant.

### GAP-014

- **Requirements**: P-TEST-007, P-COMPAT-008, THREAT-MODEL §6.
- **Gap**: the build relies on .NET 8 (its support status is to be confirmed) with no `global.json`, no analyzers, no
  `TreatWarningsAsErrors` and no NuGet lock file; the GitHub Actions used are not pinned to a commit.
- **Impact**: builds are less reproducible, and the delivery chain depends on moving references.
- **Priority**: P3. **Status**: Open.
- **Validation**: pinned SDK, locked packages and actions, checked in CI.

### GAP-015

- **Requirements**: P-UX-009.
- **Gap**: "Video memory" can be set in the hardware settings and is saved, but is never passed to QEMU.
- **Impact**: a setting that does nothing.
- **Priority**: P4. **Status**: Open.
- **Validation**: the setting removed, or passed to QEMU with a command-line test.

### GAP-016

- **Requirements**: P-DATA-002.
- **Gap**: the "root of a drive" safeguard of "Delete with files" compares two differently written paths and can never
  be true. The library folder stays protected by its own check.
- **Impact**: one of the deletion safeguards is inactive.
- **Priority**: P4. **Status**: Open.
- **Validation**: a test with a descriptor at the root of a drive, deletion refused.

### GAP-017

- **Requirements**: P-DATA-006, P-UX-006.
- **Gap**: an encryption password is accepted without any check when the machine has no qcow2 disk; with several disks,
  only the first is checked.
- **Impact**: a wrong password is detected later than it could be.
- **Priority**: P4. **Status**: Open.
- **Validation**: tests with no qcow2 disk and with several disks.

### GAP-018

- **Requirements**: P-UX-005.
- **Gap**: each "Refresh" adds the warnings for unreadable descriptors again.
- **Impact**: repeated messages.
- **Priority**: P4. **Status**: Open.
- **Validation**: a test that refreshes twice and gets each warning once.

### GAP-019

- **Requirements**: P-SPEC-008.
- **Gap**: "Restart" goes through the guest agent for Windows guests too, while the technical notes say Windows keeps the
  power button (for shutdown). Either the documentation is incomplete, or the decision was never written down.
- **Impact**: documentation and behaviour disagree.
- **Priority**: P4. **Status**: Open.
- **Validation**: the decision written down, and the behaviour aligned with it.

### GAP-020

- **Requirements**: P-UX-002, P-TEST-007.
- **Gap**: the solution declares only x64 and x86 platforms, while the projects declare ARM64; no ARM64 build of WinQEMU
  is produced.
- **Impact**: no native WinQEMU for Windows on ARM PCs.
- **Priority**: P4. **Status**: Open.
- **Validation**: an ARM64 build in CI.

### GAP-021

- **Requirements**: P-TEST-011, THREAT-MODEL §6.
- **Gap**: `tools/Build-Package.ps1`, the script of the abandoned self-signed channel, does not check that the sources
  match the version's commit, unlike the Store script.
- **Impact**: limited while that channel stays unused.
- **Priority**: P4. **Status**: Open.
- **Validation**: the same check as the Store script, or the script retired.

### GAP-022

- **Requirements**: P-SPEC-008, P-AI-010.
- **Gap**: the technical notes (`CLAUDE.md`) give `C:\qemu` as the default library, where the code uses
  `Documents\WinQEMU VMs`; they describe the 9P mount of shared folders over file descriptors, where the code relays it
  through a Unix socket.
- **Impact**: a reader, human or agent, is misled.
- **Priority**: P4. **Status**: Open.
- **Validation**: notes corrected against the code.

### GAP-023

- **Requirements**: P-SPEC-008.
- **Gap**: the READMEs said that the tests needing QEMU are skipped without it, and that there were over 750 tests.
- **Impact**: contributors misinformed about what the tests prove.
- **Priority**: P4. **Status**: Fixed.
- **Pull request**: [#27](https://github.com/troposteff/WinQEMU/pull/27).
- **Validation**: figures taken from the CI run of [#25](https://github.com/troposteff/WinQEMU/pull/25) (917 tests run, 917 passed, none skipped).

### GAP-024

- **Requirements**: THREAT-MODEL §1 (reinforced isolation profile), P-SEC-003, P-SEC-009.
- **Gap**: there is no reinforced isolation profile, and the interface offers no way to turn off a machine's
  integration features.
- **Impact**: a user cannot easily reduce the attack surface of a machine they do not trust.
- **Priority**: to decide. **Status**: Open.
- **Validation**: a functional specification of the profile (required by the threat model), then its acceptance
  criteria.

### GAP-025

- **Requirements**: P-COMPAT-005, P-COMPAT-007.
- **Gap**: the `.wqvm` descriptor, a format specific to WinQEMU, is not publicly documented.
- **Impact**: a machine's configuration cannot be read reliably without WinQEMU.
- **Priority**: to decide. **Status**: Open.
- **Validation**: a published description of the format, kept in step with the code.

### GAP-026

- **Requirements**: P-ARCH-010, P-TEST-004.
- **Gap**: the WinUI shell (`WinQEMU`) has no automated tests; only the core does.
- **Impact**: interface regressions are caught only by manual checks.
- **Priority**: to decide. **Status**: Open.
- **Validation**: to be defined with the future testing document.

### GAP-027

- **Requirements**: P-ARCH-001, P-ARCH-002, P-ARCH-003, P-UX-010.
- **Gap**: very large classes split into files but not into responsibilities (`MainViewModel`, `MainWindow`,
  `VmSession`, `QemuArgumentBuilder`, `VmManager`); dead or dormant code, including a console focus method the
  technical notes forbid using; duplicated logic; thousands of lines of guest scripts kept in C# strings, checked only by
  the tests that run them; a few user-facing messages hard-coded in English.
- **Impact**: maintenance and review are harder, and some pitfalls stay reachable.
- **Priority**: P4. **Status**: Open.
- **Validation**: addressed progressively by targeted refactorings (P-ARCH-007), each with its tests run before and after.
