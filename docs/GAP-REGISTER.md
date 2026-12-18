# WinQEMU — Gap register

This register lists the known gaps between the project's requirements ([vision](VISION.md),
[principles](PRINCIPLES.md), [threat model](THREAT-MODEL.md), specifications) and what WinQEMU actually does. The
principles describe the expected guarantees, not the current state of the software: a gap is identified here, assessed,
then addressed progressively (preamble of the principles, P-ARCH-003).

**Confidentiality.** Security weaknesses that are not fixed and disclosed are tracked privately, as
[`SECURITY.md`](../SECURITY.md) describes, and are **never** listed here. An entry never gives a detail that would
help exploit a weakness.

**Sources.** The entries below come from the assessment of 11 December 2026 (private report, commit `4f9b3a7`) for
its non-confidential findings, from the review of the founding documents, from GAP-028 on, from the comparison of
the [validation strategy](TESTING.md) with the mechanisms in place (14 December 2026, checked against the repository
at that date), and, from GAP-040 on, from the comparison of the [target architecture](ARCHITECTURE.md) with the code of
commit `623f1e1` (14 December 2026; findings checked in the code, behaviours not run unless the entry says so). The
priorities of GAP-040 to GAP-049 were proposed by the maintainer on 14 December 2026; after an independent review, the
maintainer kept those of GAP-040 to GAP-043 and GAP-049 and raised GAP-006 and GAP-008 to P2. All remain re-assessable
once the actual impacts are verified, and an impact the entry calls not demonstrated is not to be read as shown. Where that assessment marked an effect as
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
| [GAP-006](#gap-006) | A starting machine is treated as stopped | P2 | Open |
| [GAP-007](#gap-007) | Merging a snapshot across several disks is not atomic | P3 | Open |
| [GAP-008](#gap-008) | A session's state is changed from several threads without synchronization | P2 | Open |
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
| [GAP-028](#gap-028) | Code coverage is not measured | P3 | Open |
| [GAP-029](#gap-029) | Documentation-only changes to `main` do not run CI | P4 | Open |
| [GAP-030](#gap-030) | The validation mechanisms are only partly tested themselves | P3 | Open |
| [GAP-031](#gap-031) | No single script reproduces the CI campaign locally | P4 | Open |
| [GAP-032](#gap-032) | Validation results are only partly traceable | P3 | Open |
| [GAP-033](#gap-033) | No manual test scenarios | P3 | Open |
| [GAP-034](#gap-034) | No compatibility matrix or environment classification | P4 | Open |
| [GAP-035](#gap-035) | The release tooling cannot submit to the Store with deferred manual publication | P3 | Open |
| [GAP-036](#gap-036) | The match between a certified package and the published sources is not demonstrated | P2 | In progress |
| [GAP-037](#gap-037) | No procedure for a regression found after a release | P4 | Open |
| [GAP-038](#gap-038) | Reviews and their findings are not recorded systematically | P4 | Open |
| [GAP-039](#gap-039) | No procedure for intermittent test failures | P4 | Open |
| [GAP-040](#gap-040) | Persisted formats carry no version and are migrated silently | P2 | Open |
| [GAP-041](#gap-041) | Library data kept in the package's storage is lost when WinQEMU is uninstalled | P2 | Open |
| [GAP-042](#gap-042) | The virtual machine lifecycle is not specified and some transitions are inconsistent | P2 | Open |
| [GAP-043](#gap-043) | A QEMU execution has no identity of its own | P3 | Open |
| [GAP-044](#gap-044) | Business rules and multi-file operations live in the presentation layer | P3 | Open |
| [GAP-045](#gap-045) | QEMU capabilities are mostly assumed rather than detected | P3 | Open |
| [GAP-046](#gap-046) | Several long operations cannot be cancelled and show no progress | P4 | Open |
| [GAP-047](#gap-047) | Diagnostics have no levels, persistence or correlation | P3 | Open |
| [GAP-048](#gap-048) | Structural decisions are not recorded as ADRs and no architecture rule is checked automatically | P4 | Open |
| [GAP-049](#gap-049) | Falling back from DirectSound to SDL sound output is neither logged nor shown | P4 | Open |
| [GAP-050](#gap-050) | A shared-folder download of a file held open on this PC ends without an error | P4 | Open |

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
- **Priority**: P2 (maintainer's decision, 14 December 2026, after an independent review: with GAP-042 and GAP-043, one work item that makes the lifecycle reliable, based on the virtual machine specification SPEC-VIRTUAL-MACHINES-001, to be added by its own pull request; re-assessable once the actual impacts are verified). **Status**: Open.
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
- **Priority**: P2 (maintainer's decision, 14 December 2026, after an independent review: with GAP-042 and GAP-043, one work item that makes the lifecycle reliable, based on the virtual machine specification SPEC-VIRTUAL-MACHINES-001, to be added by its own pull request; re-assessable once the actual impacts are verified). **Status**: Open.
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

- **Requirements**: P-TEST-007, P-TEST-011, [TESTING](TESTING.md) §8.1 (J4), §8.2.
- **Gap**: the release check workflow builds the GitHub-identity variant of the package (with the TAP driver), not the
  Store package, which is the only one distributed. It runs on the version tag, after the Store submission, where the
  validation strategy wants the pre-release checks run on the reference commit before it (§8.2, step 4); it can be
  started by hand before, but nothing requires it.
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
- **Validation**: as the [validation strategy](TESTING.md) sets out: manual scenarios for the shell (§4, GAP-033)
  until automated tests exist (§2).

### GAP-027

- **Requirements**: P-ARCH-001, P-ARCH-002, P-ARCH-003, P-UX-010.
- **Gap**: very large classes split into files but not into responsibilities (`MainViewModel`, `MainWindow`,
  `VmSession`, `QemuArgumentBuilder`, `VmManager`); dead or dormant code, including a console focus method the
  technical notes forbid using; duplicated logic; thousands of lines of guest scripts kept in C# strings, checked only by
  the tests that run them; a few user-facing messages hard-coded in English.
- **Impact**: maintenance and review are harder, and some pitfalls stay reachable.
- **Priority**: P4. **Status**: Open.
- **Validation**: addressed progressively by targeted refactorings (P-ARCH-007), each with its tests run before and after.

### GAP-028

- **Requirements**: P-TEST-009, [TESTING](TESTING.md) §2.3, §2.4, §6.1.
- **Gap**: no line or branch coverage is measured: the test project has no coverage collector and CI produces no
  coverage report. The strategy makes the measurement a mandatory CI check (without a threshold). A one-off local
  measurement (14 December 2026, commit `623f1e1`, `dotnet test --collect "Code Coverage"`, which needs no added
  package) gives 70% of lines and 60% of branches for `WinQEMU.Core`; the session lifecycle (`VmSession`) is at 38%,
  and the console window, TAP, Npcap and the clipboard client at 0%. The shell and the command line are not measured
  (no tests, GAP-026).
- **Impact**: a drop in coverage, or a critical component left without tests, goes unnoticed.
- **Priority**: P3. **Status**: Open.
- **Validation**: CI measures line and branch coverage of the core on every pull request, keeps the report with the
  results, and the figures can be compared from one run to the next.

### GAP-029

- **Requirements**: P-DEV-004, [TESTING](TESTING.md) §1.4, §6.2.
- **Gap**: on a push to `main`, the CI workflow skips changes limited to documentation, release tooling and issue forms
  (`paths-ignore`), where the strategy runs the mandatory checks on every change to `main`, documentation included.
  Pull requests do always run it.
- **Impact**: the state of `main` after merging such a change is not checked as such (the pull request was).
- **Priority**: P4. **Status**: Open.
- **Validation**: every push to `main` runs the mandatory checks. The maintainer kept the CI1 requirement as written
  (14 December 2026): the run on the pull request does not replace it.

### GAP-030

- **Requirements**: P-TEST-012, [TESTING](TESTING.md) §6.3.
- **Gap**: in place: `TestHygieneTests` rejects tests that could pass without running (and checks that its own rules
  catch what they target), and `tools/Assert-TestRun.ps1`
  fails a run with a skipped or missing test, fewer tests than expected, or a missing prerequisite; this was shown by
  hand (QEMU masked, Windows Sandbox). Missing: an automated, repeatable check that these mechanisms still fail when
  they should (a deliberately failing assertion, a skipped test, missing or truncated results, a failed build).
- **Impact**: a later change to the workflow or the scripts could silently make a failed validation look green.
- **Priority**: P3. **Status**: Open.
- **Validation**: a check, run regularly, that feeds each of these cases to the validation scripts and requires an
  explicit failure.

### GAP-031

- **Requirements**: P-TEST-007, [TESTING](TESTING.md) §6.5, §7.5.
- **Gap**: the steps of the CI campaign are project scripts (`tools/Test-Prerequisites.ps1`, `tools/Assert-TestRun.ps1`)
  plus commands written in the workflow file; there is no single project script that runs the whole campaign the same
  way on a developer's PC or with another CI provider.
- **Impact**: a local or alternative run can differ from CI without anyone noticing.
- **Priority**: P4. **Status**: Open.
- **Validation**: one script runs prerequisites, tests, run check and shell build, used by the workflow itself and
  usable locally with the same results.

### GAP-032

- **Requirements**: P-TEST-003, P-TEST-007, [TESTING](TESTING.md) §4.3, §4.4, §6.1, §6.6.
- **Gap**: CI keeps its test results as a run artifact for 90 days (the repository's maximum), then they are lost; the
  .NET SDK version is not pinned (see GAP-014). Checks made in the application are recorded in the technical notes with
  their date and guest, but not consistently with the commit, the QEMU version or whether a person or an AI agent made
  them.
- **Impact**: an old result cannot always be tied back to what exactly was tested, or by whom.
- **Priority**: P3. **Status**: Open.
- **Validation**: each CI result names its commit and the versions used, and is kept beyond 90 days for releases;
  each manual check is recorded with commit, environment, executor and outcome.

### GAP-033

- **Requirements**: P-TEST-008, [TESTING](TESTING.md) §4.1, §4.2, §4.6.
- **Gap**: there is no `docs/testing/` folder, no scenario template and no documented manual scenario. The manual checks
  are described in the technical notes, feature by feature, in a form only their author can replay reliably.
- **Impact**: manual validation depends on the knowledge of one person and one agent.
- **Priority**: P3. **Status**: Open.
- **Validation**: a scenario template, then scenarios for the most exposed features (snapshots, clones, encryption,
  guest integration, the shell's main flows), each with its identifier.

### GAP-034

- **Requirements**: P-TEST-007, [TESTING](TESTING.md) §3.1, §3.3, §3.4.
- **Gap**: there is no `docs/COMPATIBILITY.md` and no classification of reference, complementary and experimental
  environments. What was tried on which host, QEMU and guest is spread over the technical notes and the README.
- **Impact**: users and contributors cannot tell what is validated, partly validated or untested.
- **Priority**: P4. **Status**: Open.
- **Validation**: a public matrix with versions and dates, and the reference environments named.

### GAP-035

- **Requirements**: [TESTING](TESTING.md) §8.3.
- **Gap**: `tools/Publish-Store.ps1` does not set the publication mode of a submission, so it cannot submit with
  deferred manual publication; the delay between a manual publication and the version's actual availability has not
  been measured.
- **Impact**: the confidential release path of the strategy cannot be followed as written yet.
- **Priority**: P3. **Status**: Open.
- **Validation**: a submission made with deferred manual publication, certified, then published by hand, with the
  delay until availability measured.

### GAP-036

- **Requirements**: P-TEST-011, [TESTING](TESTING.md) §8.4.
- **Gap**: `tools/New-GitHubRelease.ps1` checks that the application sources of the current checkout are those of the
  commit that set the version, and the Store build records the commit it was built from; nothing compares a certified
  package's sources with the sources published in `main` when the commits differ after merging (squash).
- **Impact**: for a fix prepared privately, the published sources could not be shown to match the certified package.
- **Priority**: P2 (raised from P3 by the maintainer on 14 December 2026, for conformity with [TESTING](TESTING.md)
  §8.3 and §8.4 and a more reliable release process). **Status**: In progress.
- **Pull request**: [#31](https://github.com/troposteff/WinQEMU/pull/31). The proof has five parts, of which the comparison of Git trees is one:
  - *Sources*: `tools/Assert-PackageSources.ps1` compares, file by file (mode and content), the application sources of
    the built commit with those of the published one; `New-GitHubRelease.ps1` runs it. Checked on real and constructed
    commits (same tree under another identifier, documentation-only change: accepted; one byte or one file mode changed
    in the application: refused).
  - *Build inputs*: `Build-StorePackage.ps1` records in `build.json` the commit, the .NET SDK version and the packages
    NuGet restored for the application, by NuGet's SHA-512 (list in `build-inputs.txt`). Not recorded: the Windows and
    Visual Studio build tools outside those packages, and the build machine itself.
  - *Package built*: its SHA-256, in `build.json`.
  - *Package submitted*: `Publish-Store.ps1` refuses to upload a package whose SHA-256 is not the built one, and records it
    in `submitted.json`.
  - *Package certified*: `tools/Compare-CertifiedPackage.ps1`, run by `New-GitHubRelease.ps1`, requires the package the
    Store serves to be the submitted one, file by file, apart from what the Store's signing adds (signature, catalog,
    block map, content types, the manifest's `PhoneIdentity`). Checked on the submitted and certified packages of
    2026.1.6 and 2026.1.7 (accepted) and on mismatched versions (refused).

  None of it has been used for a release yet; the build record and the submission record will first be written by the
  next Store version.
- **Validation**: a release whose published sources, build inputs, built, submitted and certified packages are shown
  to correspond by these checks, and a refusal when any of them differs.

### GAP-037

- **Requirements**: [TESTING](TESTING.md) §8.4.
- **Gap**: there is no documented procedure for a regression found after a release (fix release, or return to a safe
  version as far as the Store and GitHub allow).
- **Impact**: the response to a bad release would be improvised.
- **Priority**: P4. **Status**: Open.
- **Validation**: the procedure documented in [`distribution.md`](distribution.md), with what each channel allows.

### GAP-038

- **Requirements**: P-DEV-006, [TESTING](TESTING.md) §5.
- **Gap**: reviews happen (whole-code reviews, independent reviews of some pull requests by a separate agent), but their
  level, findings, classification and responses are not recorded in a consistent place.
- **Impact**: what a review covered, and what it left open, cannot be found later.
- **Priority**: P4. **Status**: Open.
- **Validation**: each review records its level (R1 to R3), its findings by category and their outcome, in the pull
  request or, for confidential findings, privately.

### GAP-039

- **Requirements**: P-TEST-001, [TESTING](TESTING.md) §6.4.
- **Gap**: there is no documented handling of intermittent test failures (analysis, record, rule that a successful rerun
  does not erase a failure).
- **Impact**: a flaky test could be rerun until green, hiding a real problem.
- **Priority**: P4. **Status**: Open.
- **Validation**: the procedure documented with the CI, and intermittent failures recorded when they occur.

### GAP-040

- **Requirements**: P-COMPAT-002, P-COMPAT-003, [ARCHITECTURE](ARCHITECTURE.md) §6.5.
- **Gap**: neither the `.wqvm` descriptor nor `settings.json` carries a format version. Migrations are implicit: absent
  fields read as their default, old keys are aliased, and a multicast segment is moved to a virtual network by
  rewriting descriptors and settings on loading (`VmManager.MoveMulticastSegmentsToNetworks`), without saying so or
  keeping the original. Nothing keeps fields a version does not know (hypothesis from the serializer's default
  behaviour, not run: an older WinQEMU, installed from a GitHub release, would rewrite a newer file without them).
- **Impact**: a return to an older version would drop fields of a newer one, including those that record dependencies
  between disks (not demonstrated: deduced from the serializer's documented behaviour); a migration cannot be
  identified, tested or undone as such.
- **Priority**: P2 (maintainer's decision, 14 December 2026, after an independent review; re-assessable once the actual impacts are verified). **Status**: Open.
- **Validation**: a version in each persisted format, migrations as tested steps that keep the original, and a newer
  file refused or kept intact by an older version.

### GAP-041

- **Requirements**: P-COMPAT-004, P-COMPAT-007, [ARCHITECTURE](ARCHITECTURE.md) §6.1.
- **Gap**: the library folder tree, the virtual networks (which the machines' network cards name by identifier) and the
  location of the library are kept in `settings.json`, in the storage of the MSIX package. Uninstalling WinQEMU, or
  moving to another package identity other than the one import covered (GitHub to Store), deletes them; the machines
  themselves and their disks stay. The virtual network configuration and the library organisation are user data
  (maintainer's decision, 14 December 2026).
- **Impact**: after a reinstallation, the library has to be found again, its folders are lost and network cards point
  to networks that no longer exist (deduced from where these data are stored, which the package's removal deletes; not
  checked by an uninstallation).
- **Priority**: P2 (maintainer's decision, 14 December 2026, after an independent review; re-assessable once the actual impacts are verified). **Status**: Open.
- **Validation**: as [ARCHITECTURE](ARCHITECTURE.md) §6.1 sets the scope (maintainer's decision, 14 December 2026):
  the library organisation, the virtual networks and the operating policies survive an uninstallation and
  reinstallation, either kept directly or through a reliable backup and restore mechanism; user preferences can be
  exported and restored; rebuildable caches and temporary files are excluded. Checked on an installed package.

### GAP-042

- **Requirements**: P-DATA-003, P-DATA-006, [ARCHITECTURE](ARCHITECTURE.md) §5.2, §5.4.
- **Gap**: the session states (`VmState`) have no specified transition table, and some transitions do not depend on the
  current state: a `SHUTDOWN` event from QEMU sets "stopping" even while starting; a QEMU process that ends with an
  error while paused or stopping is shown as stopped, without the error; the loss of the QMP connection while QEMU still
  runs is not noticed (`QmpClient.Disconnected` has no subscriber: the machine would stay "running" with every command
  failing, as read in the code, not run);
  "error" counts as stopped for starting but not for cloning or export. Related to GAP-006 and GAP-008, which cover the
  starting state and thread safety.
- **Impact**: the state shown can be wrong, a crash can go unreported, and the operations allowed depend on which
  check the caller uses.
- **Priority**: P2 (maintainer's decision, 14 December 2026, after an independent review; re-assessable once the actual impacts are verified). **Status**: Open.
- **Validation**: the states and transitions specified (SPEC-VIRTUAL-MACHINES-001, to be added), one place that applies
  them, and tests of each transition, including events received in an unexpected state.

### GAP-043

- **Requirements**: P-DATA-004, [ARCHITECTURE](ARCHITECTURE.md) §5.5, §7.6.
- **Gap**: one session object serves every QEMU process of a machine (QEMU is relaunched when the guest restarts).
  The shell tells executions apart by the guest agent's port or the process number, and background tasks
  (shared-folder serving, boot key) stop on the machine's state rather than on the end of their execution.
- **Impact**: work started for one execution could act on the next one. Not demonstrated.
- **Priority**: P3 (maintainer's decision, 14 December 2026, after an independent review, in particular as a prerequisite of the lifecycle work; re-assessable once the actual impacts are verified). **Status**: Open.
- **Validation**: an identifier per execution, carried by the tasks and events that belong to it, and a test in which
  QEMU is relaunched while such a task runs.

### GAP-044

- **Requirements**: P-ARCH-002, P-ARCH-010, [ARCHITECTURE](ARCHITECTURE.md) §2.3, §5.1, §9.2.
- **Gap**: rules and operations that belong to the application layer are in the view-models or the window's
  code-behind: starting a machine (template refusal, double-start guard, refusal while everything stops, password,
  interrupted installation, automatic snapshot: `MainViewModel.StartMachineAsync`), the end of an unattended
  installation and its answer files, disk conversion and overlay merge (`VmHardwareViewModel.ConvertDiskAsync`,
  `CommitOverlayAsync`), encryption and shutting everything down on closing (`MainWindow`). The command line reaches
  them through `MainViewModel.RunCommandAsync`. A narrower case of GAP-027.
- **Impact**: these rules cannot be tested without the interface (GAP-026), and a path that bypasses the view-model
  (relaunch after a guest restart) skips some of them.
- **Priority**: P3 (proposed by the maintainer, 14 December 2026; to be confirmed from actual impacts and evidence). **Status**: Open.
- **Validation**: each rule in an application service shared by the window and the command line, with core tests;
  moved one at a time (P-ARCH-007).

### GAP-045

- **Requirements**: P-COMPAT-008, P-UX-006, [ARCHITECTURE](ARCHITECTURE.md) §4.3, §4.4.
- **Gap**: detection runs QEMU (`--version`), lists its accelerators and finds the firmware files; machine types and
  processor models are probed only by the hardware editor. The other options WinQEMU relies on (actions on reset,
  clipboard and stream back-ends, USB passthrough, audio back-ends) are assumed. A missing one is known only when QEMU
  exits, from its last line; some fallbacks are written only to the machine's log.
- **Impact**: a QEMU build without one of these features fails late, with a message the user may not understand.
- **Priority**: P3 (proposed by the maintainer, 14 December 2026; to be confirmed from actual impacts and evidence). **Status**: Open.
- **Validation**: the capabilities a machine needs are checked before it starts, and a missing one is refused with an
  explanation, tested with a QEMU that lacks it.

### GAP-046

- **Requirements**: P-UX-006, [ARCHITECTURE](ARCHITECTURE.md) §7.4, §7.5.
- **Gap**: cloning, export, import, typing and file copies can be cancelled and show progress; starting a machine
  (which repairs disk chains and opens encrypted images under the session's lock), snapshots, compaction and encryption
  cannot be cancelled, and snapshots show no progress. Powering off a machine waits for the end of its start.
- **Impact**: a long operation can only be waited for.
- **Priority**: P4 (proposed by the maintainer, 14 December 2026; to be confirmed from actual impacts and evidence). **Status**: Open.
- **Validation**: these operations cancellable at safe points, with their progress, and a test that cancels each one
  without loss.

### GAP-047

- **Requirements**: P-DATA-006, [ARCHITECTURE](ARCHITECTURE.md) §11.1 to §11.6.
- **Gap**: a machine's log is free text in memory (2,000 lines, time without date), lost when WinQEMU closes; there are
  no levels, components or operation identifiers; `crash.log` is deleted as a whole beyond 512 KiB rather than rotated;
  the failure of a QMP event handler is written only to the debugger output.
- **Impact**: an incident cannot be investigated after the fact, nor followed across components.
- **Priority**: P3 (proposed by the maintainer, 14 December 2026; to be confirmed from actual impacts and evidence). **Status**: Open.
- **Validation**: a specified log format with levels, persisted with a size limit and a rotation, and the diagnostic
  report built from it.

### GAP-048

- **Requirements**: P-SPEC-009, P-DEV-008, [ARCHITECTURE](ARCHITECTURE.md) §12.5, §12.6.
- **Gap**: `docs/adr/` holds only its template; the structural decisions taken so far (console, keyboard by QMP,
  clipboard channel, private channels, shared folders, bundled driver) are recorded in `CLAUDE.md`. Apart from the text
  checks (`TextTests`) and test hygiene (`TestHygieneTests`), no architecture rule (dependencies between projects or
  layers) is checked automatically.
- **Impact**: a decision can be undone without anyone seeing what it rested on, and a dependency between layers can
  creep in unnoticed.
- **Priority**: P4 (proposed by the maintainer, 14 December 2026; to be confirmed from actual impacts and evidence). **Status**: Open.
- **Validation**: the structural decisions written progressively as **retroactive ADRs** (P-ARCH-012), marked as such,
  each keeping apart the historical facts, the justifications actually known, the missing information and the current
  assessment, without inventing a justification or attributing a validation that did not take place (maintainer's
  decision, 14 December 2026); and the architecture rules the maintainer chooses checked by tests run in CI.

### GAP-049

- **Requirements**: P-UX-006, [ARCHITECTURE](ARCHITECTURE.md) §4.4, §11.4.
- **Gap**: when Windows refuses sound capture to WinQEMU, a machine with sound uses QEMU's SDL output instead of
  DirectSound (`QemuArgumentBuilder`, `HostAudio.CanCapture`), so that QEMU does not exit. The choice is made silently:
  nothing is written to the machine's log and the user is not told. SDL keeps an audio session open from the start,
  where DirectSound opens one only when the guest first plays. The maintainer decided (14 December 2026) that this
  fallback is acceptable if it keeps the expected behaviour and the security guarantees, and that it must be logged
  and reported to the user without blocking; no prior confirmation is needed.
- **Impact**: a user who sees WinQEMU's audio session open while the guest is silent, or hears a difference, has no
  way of knowing why.
- **Priority**: P4 (maintainer's decision, 14 December 2026). **Status**: Open.
- **Validation**: the fallback written to the machine's log and shown in a non-blocking notice, checked on a PC where
  capture is refused; the expected behaviour and security guarantees of the SDL output reviewed.

### GAP-050

- **Requirements**: P-DATA-006, P-UX-006.
- **Gap**: for a Windows guest, a download from a shared folder (WebDAV `GET`) of a file that a program on this PC holds
  open without sharing writes the success status and the length, then fails to open the file: the connection is closed
  part-way, without an HTTP error, and nothing is written to the machine's log (`WebDavServer.WriteResponseAsync`
  opens the file after the response headers are sent). Uploading or deleting such a file is answered with an error.
  Found on 14 December 2026 and reproduced with the server alone,
  outside a guest; checked not to be a security matter: only the guest's own request is affected.
- **Impact**: the copy fails in the guest with an unclear message, and the cause is not visible on this PC.
- **Priority**: P4 (proposed). **Status**: Open.
- **Validation**: a server test in which the file is held open: an HTTP error status before any content, and a line
  in the machine's log.
