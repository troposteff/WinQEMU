# Security policy

WinQEMU runs virtual machines, talks to them through integration channels and opens files that come from elsewhere.
A weakness in any of these can expose the host, a guest or the user's data. This page says how to report one
privately, and how it is then handled. It applies the vulnerability section of the
[threat model](docs/THREAT-MODEL.md#7-vulnerability-management-and-disclosure) and the principles
[P-SEC-010](docs/PRINCIPLES.md#p-sec-010--handling-of-vulnerabilities) and
[P-SEC-011](docs/PRINCIPLES.md#p-sec-011--proportionality-and-durability-of-protections).

## Reporting a vulnerability

**Do not report a vulnerability in a public issue, pull request, discussion or commit.**

Report it privately through GitHub: open the repository's **Security** tab, then **Report a vulnerability**
([direct link](https://github.com/troposteff/WinQEMU/security/advisories/new)). Only the maintainers see the report.
You can write in English or in French.

Please include, as far as you can:

- the WinQEMU, Windows and QEMU versions (shown in Settings; **Copy diagnostics** under a machine's QEMU log copies
  them, with user and PC names removed);
- the part of WinQEMU concerned and the configuration needed (guest system, enabled features);
- what an attacker needs beforehand (another Windows account, a user account in a guest, a file the user opens…) and
  what they gain;
- the steps to reproduce it, or a proof of concept;
- whether, and when, you intend to publish your findings.

## What is in scope

The [threat model](docs/THREAT-MODEL.md) defines what WinQEMU protects and against whom, in particular:

- another Windows account or a local process reaching WinQEMU's or QEMU's channels, a VM's files or secrets (TM-01,
  TM-02);
- a non-privileged guest user gaining privileges through WinQEMU's guest components (TM-03);
- a compromised guest reaching the host or other guests through an integration feature (TM-04);
- a malicious or malformed imported file (`.wqvm`, `.vmx`, `.vbox`, `.ovf`, `.ova`, disk or ISO image) (TM-05);
- network exposure beyond the configuration the user chose (TM-06);
- the build and distribution chain (TM-07, TM-08).

Out of scope, as the threat model states: protection against a malicious host administrator, an attacker with SYSTEM
privileges or a compromised Windows kernel, and the intrinsic security of guest systems. A vulnerability in QEMU,
Windows, WHPX or a driver belongs to its own project; tell us too if WinQEMU's use of it makes it worse or if WinQEMU
should warn its users.

## Supported versions

WinQEMU is distributed through the Microsoft Store (the same package is attached to the GitHub releases). Fixes go into
the next version. Only the latest published version is supported: please check that the problem still exists there.

## How a report is handled

1. The report is acknowledged, then assessed: severity, exploitability, consequences, versions and features concerned,
   possible protection or workaround.
2. A critical vulnerability is handled before functional work, and blocks the release of any version that would remain
   affected (P-SEC-010, P-TEST-011).
3. The fix comes with a non-regression test whenever technically possible.
4. The fix is prepared confidentially (see below) and published as a new version.

### Confidential handling of fixes

Until the coordinated disclosure, nothing public may reveal the vulnerability. This covers what describes it (issues,
pull request descriptions, commit messages, release notes, the gap register) and also what would let a reader infer
it: **the code change itself, its tests and its comments**.

- The fix and its tests are developed privately, in the temporary private fork that GitHub attaches to the security
  advisory, or locally without being pushed. They are not pushed to a public branch or opened as a public pull request
  before the disclosure.
- Public commit messages, release notes and Store listings do not describe the vulnerability before the disclosure.
- The fix, its tests and the advisory are published together, once the fixed version is available to users or on the
  date agreed with the reporter.
- If a change that must be public would reveal the vulnerability, it waits for the disclosure; the maintainer decides
  any exception, weighing the risk for users.

WinQEMU is maintained by volunteers: delays are best effort. You will be kept informed of the progress.

## Coordinated disclosure

WinQEMU follows a responsible, coordinated disclosure policy. The publication date is agreed with the reporter, taking
into account the availability of the fix, protective measures and the risk for users.

Once the fix is available, a security advisory is published on GitHub. It states the versions concerned, the potential
consequences and the corrective measures. The project does not conceal vulnerabilities that affect its users.

With your consent, you are credited in the advisory.

## Audits and the gap register

Audit reports that contain details of unfixed vulnerabilities stay private. The public
[gap register](docs/GAP-REGISTER.md) lists only the non-confidential gaps between the project's requirements and its
implementation; a vulnerability appears there, if at all, once it is fixed and disclosed.
