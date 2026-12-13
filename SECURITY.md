# Security policy

WinQEMU runs virtual machines, talks to them through integration channels and opens files that come from elsewhere.
A weakness in any of these can expose the host, a guest or the user's data. This page says how to report one
privately, and how it is then handled. It applies the vulnerability section of the
[threat model](docs/THREAT-MODEL.md#7-vulnerability-management-and-disclosure) and the principles
[P-SEC-010](docs/PRINCIPLES.md#p-sec-010--handling-of-vulnerabilities) and
[P-SEC-011](docs/PRINCIPLES.md#p-sec-011--proportionality-and-durability-of-protections).

## Reporting a vulnerability

**Do not report a vulnerability in a public issue, pull request, discussion or commit.**

The private channel is GitHub's private vulnerability reporting: the repository's **Security** tab, then **Report a
vulnerability** ([direct link](https://github.com/troposteff/WinQEMU/security/advisories/new)). Only the maintainers
see such a report. You can write in English or in French.

> **This channel is not enabled yet** (checked on 13 December 2026); the maintainer has still to switch it on. Until
> then, open an issue titled "Security contact request" **without any detail of the problem**, and the maintainer will
> give you a private way to send it. This notice is removed once the channel is open.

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
4. The fix is published as a new version. The details of the fix stay private until then: no public issue, pull request
   description or commit message describes the vulnerability before the fixed version is available.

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
