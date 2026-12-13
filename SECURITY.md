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

Such a fix follows the confidential path of the [validation strategy](docs/TESTING.md) (§7 and §8.3):

- **Private preparation.** The fix and its tests are developed and validated privately: locally without being pushed,
  in the temporary private fork that GitHub attaches to the security advisory, or in a separate private repository
  whose continuous integration offers guarantees equivalent to the public one (the same mandatory checks, results tied
  to the exact commit tested). The advisory's private fork runs no continuous integration: a fix prepared there is
  validated by an equivalent run elsewhere. Nothing is pushed to a public branch or opened as a public pull request
  before the disclosure is authorized.
- **Certification ahead of disclosure.** The final package is built from the frozen sources of the candidate, with its
  traceability evidence, and submitted to the Microsoft Store for certification with **deferred manual publication**,
  so that the fixed version can be made available soon after its code becomes public.
- **Explicit human authorization.** The disclosure, starting with the public pull request, needs the maintainer's
  explicit authorization, given after certification. The fix then goes through that pull request like any other change:
  all mandatory checks, merged only after human validation. **The protection of `main` and the mandatory checks stay
  fully in force**; no fix is merged around them.
- **Residual exposure window.** Between the publication of the fix in the source code and the effective availability
  of the fixed version, a short window remains in which the change is public and not every user can install it yet.
  It **must be kept as short as possible**: once the published sources are shown to match the certified package, the
  Store publication is triggered without delay and its effective availability checked, then the GitHub release and the
  advisory are published.
- **Coordinated disclosure.** The timing of the public pull request, the release and the advisory is agreed with the
  reporter, if there is one, as described below.
- Public commit messages, release notes and Store listings do not describe the vulnerability before the disclosure.
- If a change that must be public would reveal the vulnerability, it waits for the disclosure; the maintainer decides
  any exception, weighing the risk for users.

**This path is not considered operational until its feasibility has been demonstrated**, in particular the Store
submission with deferred manual publication and the proof that the published sources match the certified package
(see the [gap register](docs/GAP-REGISTER.md), GAP-035 and GAP-036). If its guarantees cannot be met, the release is
suspended and the maintainer decides.

WinQEMU is maintained by volunteers: delays are best effort. You will be kept informed of the progress.

## Coordinated disclosure

WinQEMU follows a responsible, coordinated disclosure policy. The publication date is agreed with the reporter, taking
into account the availability of the fix, protective measures, the risk for users and the short exposure window
described above.

Once the fix is available, a security advisory is published on GitHub. It states the versions concerned, the potential
consequences and the corrective measures. The project does not conceal vulnerabilities that affect its users.

With your consent, you are credited in the advisory.

## Audits and the gap register

Audit reports that contain details of unfixed vulnerabilities stay private. The public
[gap register](docs/GAP-REGISTER.md) lists only the non-confidential gaps between the project's requirements and its
implementation; a vulnerability appears there, if at all, once it is fixed and disclosed.
