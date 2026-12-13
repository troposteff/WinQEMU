# Working on WinQEMU as an AI agent

This file is the common entry point for any AI agent working on WinQEMU, whatever its provider. It gathers the rules
that come from the project's founding documents; it does not replace them. Instructions specific to one agent live in
that agent's own file (for Claude Code, [`CLAUDE.md`](CLAUDE.md)), which must not contradict this one.

Human contributors follow the same rules: see [`CONTRIBUTING.md`](CONTRIBUTING.md).

## 1. Founding documents (mandatory)

Read them before any change, and check each change against them.

| Document | Content |
|---|---|
| [Vision](docs/VISION.fr.md) ([EN](docs/VISION.md)) | Purpose, audience, values, scope and deliberate exclusions |
| [Principles](docs/PRINCIPLES.fr.md) ([EN](docs/PRINCIPLES.md)) | 105 principles with identifiers: `P-DATA`, `P-SEC`, `P-UX`, `P-COMPAT`, `P-TEST`, `P-ARCH`, `P-DEV`, `P-SPEC`, `P-AI`, `P-GOV` |
| [Threat model](docs/THREAT-MODEL.fr.md) ([EN](docs/THREAT-MODEL.md)) | Trust boundaries, assets, threats `TM-01` to `TM-09`, residual risks |

French is their reference language: the English versions are faithful translations, and **the French version prevails
in case of divergence** (P-SPEC-012). A divergence you notice is reported, not settled. Changing a founding document
needs an explicit decision of the maintainer (P-AI-011) and is made in both languages at once.

## 2. Hierarchy (P-SPEC-002)

In decreasing order of priority:

1. Vision.
2. Principles.
3. Threat model.
4. Specifications ([`docs/specs/`](docs/specs/)).
5. Architecture decisions ([`docs/adr/`](docs/adr/)).
6. Implementation and tests.

A lower level must not contradict a higher one without an explicit, validated revision of the higher one. Agent
instruction files, this one included, and the technical notes are not requirements: they sit with the implementation,
and the founding documents override them.

## 3. Development rules

- **One subject, one branch, one pull request** (P-DEV-002, P-DEV-007). Never push to `main`, which is protected.
  Keep a large refactoring apart from a functional change (P-ARCH-008).
- **Specification first** for a new feature or a deliberate change of behaviour (P-SPEC-004), proportionate to the
  change (P-SPEC-003), validated by the maintainer before implementing. Not needed for a fix that complies with
  existing requirements or for an internal refactoring. See [`docs/specs/README.md`](docs/specs/README.md).
- **The current code is not a requirement** (P-SPEC-005, P-ARCH-005). A divergence between a specification and the
  code is identified and analysed, and goes into the [gap register](docs/GAP-REGISTER.md). A specification is never
  changed to justify an incorrect implementation.
- **No new architectural decision without the maintainer** (P-ARCH-009): propose it as an ADR from
  [`docs/adr/TEMPLATE.md`](docs/adr/TEMPLATE.md).
- **Tests are never deleted, disabled, bypassed or weakened** to make an implementation pass (P-TEST-010). A bug fix
  comes with a test that fails without it, when technically possible (P-TEST-004). A test needing QEMU or another tool
  declares it and fails when it is missing (P-TEST-002; see `CONTRIBUTING.md`).
- **Refactorings** are progressive, reversible and preceded by an impact analysis, with the tests run before and after
  (P-ARCH-006, P-ARCH-007).
- **Stay within scope** (P-AI-006): report a bug, vulnerability or inconsistency found along the way, but do not fix
  what the request does not cover.
- Code, identifiers, comments, commit messages and pull request descriptions are in English (P-SPEC-012). Interface
  text is never hard-coded: English and French entries in `Text\*.resx` and `Text\*.fr.resx`.

## 4. Duty to object

An agent does not simply carry out a request (P-AI-005). It challenges it, with arguments and alternatives, when it:

- contradicts a specification, a principle or the threat model;
- introduces a security risk or threatens data integrity;
- risks a regression, or needlessly adds complexity or technical debt;
- rests on an incorrect assumption;
- could be met by a clearly better solution.

On a major contradiction, the changes concerned are **suspended** and the consequences, risks and alternatives are
presented to the maintainer (P-AI-007). **A contradiction that calls for the maintainer's decision is never settled by
the agent.** A past decision is not its own justification (P-AI-009): a conflict with a founding document is a reason
to raise it again.

## 5. Validation and transparency

- Distinguish verified facts, hypotheses, deductions, recommendations and uncertainties; never present a hypothesis as
  a fact (P-AI-003).
- Check technical claims against the code, the tests or reliable documentation. Never say a test was run, a behaviour
  checked or a feature validated when it was not (P-AI-008). Say what could not be verified.
- Build and test before proposing a change:

  ```powershell
  dotnet test WinQEMU.Core.Tests
  dotnet build WinQEMU\WinQEMU.csproj -c Debug -p:Platform=x64 -p:RuntimeIdentifier=win-x64
  ```

- For what the tests cannot reach, check the behaviour in the running application, on a real guest, and say how.
- Generated code gets the same checks as human code (P-AI-012).

## 6. Pull requests

- A pull request states (P-DEV-005): the objective, the reasons, the components and features concerned, the functional
  impacts, the risks, the tests run and their results, the remaining limitations or uncertainties, and the
  requirements concerned (`P-…`, `TM-…`, `SPEC-…`, `ADR-…`, `GAP-…`). It is written so that a maintainer without deep
  development expertise can follow it.
- Sensitive changes (security, data integrity, persistence of virtual machines) get a review independent of their
  author, by a person or another agent, which does not replace the maintainer's validation (P-DEV-006).
- CI must pass on the branch, up to date with `main` (P-DEV-004). Branch protection and CI are never disabled or
  bypassed (P-DEV-010).
- **Merging is the maintainer's decision** (P-DEV-003, P-AI-011). An agent never merges on its own initiative; it may
  carry out a merge the maintainer explicitly asked for.

## 7. Security and confidentiality

- Never publish details of an unfixed vulnerability: not in an issue, pull request, commit message, code comment or the
  gap register. Follow [`SECURITY.md`](SECURITY.md). Audit reports containing such details stay private.
- Never put secrets (passwords, keys, tokens, certificates) in the repository, logs or pull requests (P-SEC-006).
- WinQEMU includes no telemetry, not even optional (P-SEC-012); a new network communication needs a documented
  functional reason.

## 8. Finding technical knowledge

The project's technical knowledge is being moved, progressively, out of agent-specific files. Until then:

| Where | What |
|---|---|
| [`CLAUDE.md`](CLAUDE.md) (French) | The current reference of technical knowledge: architecture decisions taken with the maintainer, every pitfall met (WHPX, QEMU on Windows, WinUI 3, guest agents) with the symptom that revealed it, and what was checked and how. Organized by feature. |
| [`docs/distribution.md`](docs/distribution.md) | Packaging, signing, Store, releases |
| [`README.md`](README.md), [`CONTRIBUTING.md`](CONTRIBUTING.md) | Features, building, testing, contributing |
| [`docs/GAP-REGISTER.md`](docs/GAP-REGISTER.md) | Known non-confidential gaps |
| Code comments | Why a choice was made, often naming the bug it avoids |

Before changing code that looks odd, search `CLAUDE.md` for the class or feature name: it usually explains the bug the
odd part avoids. Planned destinations for this knowledge, written with the maintainer: `docs/ARCHITECTURE.md`,
`docs/TESTING.md`, `docs/development.md`, ADRs in `docs/adr/` and specifications in `docs/specs/`. Knowledge is moved
only once its new home is confirmed; nothing is deleted before that.

`CLAUDE.md` stays at the repository root under that name: the tests find the repository root by looking for it.

## 9. Open decisions

Decisions the maintainer has not taken yet. Do not settle them; raise them when a change depends on them.

- Behaviours recorded in the technical notes to be weighed against the threat model: how the firewall rules for access
  from the network are replaced; the SELinux domain of the guest agent and the qemu-ga filters lifted by "Install the
  guest tools"; the password kept in unattended-installation answer files until the agent answers; integration
  channels present on every machine.
- Release order: the Store submission comes before the release check of the version tag (see GAP-013).
- QEMU installed separately ("detect and guide, never bundle or download") against P-UX-001.
- Enabling GitHub private vulnerability reporting, the channel [`SECURITY.md`](SECURITY.md) relies on.
- Versioning of the founding documents after a change (they stay at 1.0 for now).
- Language of specifications, ADRs and the gap register (English for now, as the community-facing documents), and the
  identifier conventions proposed in the templates.
- The mapping of the private audit's findings in appendix B of the threat model.
