# Working on WinQEMU as an AI agent

This file is the common entry point for any AI agent working on WinQEMU, whatever its provider. It summarizes how the
project's founding documents apply to day-to-day work; it does not replace them, and it adds no obligation they do not
contain. Where a rule below is a project convention rather than a principle, it says so. Instructions specific to one
agent live in that agent's own file (for Claude Code, [`CLAUDE.md`](CLAUDE.md)), which must not contradict this one.

Human contributors follow the same framework: see [`CONTRIBUTING.md`](CONTRIBUTING.md).

## 1. Founding documents

Read them before any change, and check each change against them.

| Document | Content |
|---|---|
| [Vision](docs/VISION.fr.md) ([EN](docs/VISION.md)) | Purpose, audience, values, scope and deliberate exclusions |
| [Principles](docs/PRINCIPLES.fr.md) ([EN](docs/PRINCIPLES.md)) | 105 principles with identifiers: `P-DATA`, `P-SEC`, `P-UX`, `P-COMPAT`, `P-TEST`, `P-ARCH`, `P-DEV`, `P-SPEC`, `P-AI`, `P-GOV` |
| [Threat model](docs/THREAT-MODEL.fr.md) ([EN](docs/THREAT-MODEL.md)) | Trust boundaries, assets, threats `TM-01` to `TM-09`, residual risks |

French is their reference language: the English versions are faithful translations, and the French version prevails
in case of divergence (P-SPEC-012). A divergence you notice is reported, not settled. Changing a founding document
needs an explicit decision of the maintainer (P-AI-011) and is carried over to both languages at the same time.

The three documents stay at version 1.0 until their first integration into `main`; the changes made before that are
preparatory revisions (maintainer's decision, 13 December 2026).

**Validation strategy**: [`docs/TESTING.fr.md`](docs/TESTING.fr.md) ([EN](docs/TESTING.md)) says how the project
validates its changes: validation levels, automated tests, environments, manual campaigns, independent review,
continuous integration, security fixes and the steps before a release. It is a cross-cutting document that applies the
fundamental principles: its validation rules apply to specifications, architecture decisions and the implementation
alike, and it stays subordinate to the founding documents (maintainer's decision, 14 December 2026). It adds no level
to the hierarchy below, which is unchanged; in case of conflict with a founding document, the founding document
prevails. It describes the expected guarantees, implemented progressively: what is not in place yet is tracked in the
gap register.

**Target architecture**: [`docs/ARCHITECTURE.fr.md`](docs/ARCHITECTURE.fr.md) ([EN](docs/ARCHITECTURE.md)) defines the
architecture WinQEMU moves towards: a modular monolith in four logical layers (presentation, application services,
domain core, technical infrastructure), the integration of QEMU, the virtual machine lifecycle, persistence,
concurrency, security, the interface, dependencies, diagnostics and the handling of technical debt. It applies the
founding documents, consistently with the validation strategy, and does not change the hierarchy below; specifications
and ADRs refine behaviours and technical decisions within its framework. The target architecture and the validation
strategy are complementary cross-cutting documents, both subordinate to the founding documents: neither prevails over
the other, and a contradiction between them is submitted to the maintainer, on the basis of the founding documents
(maintainer's decision, 14 December 2026). It does not certify the current software:
gaps are addressed progressively (§12), by targeted and reversible refactorings, never by a rewrite.

## 2. Hierarchy (P-SPEC-002)

In decreasing order of priority:

1. Vision.
2. Principles.
3. Threat model.
4. Specifications ([`docs/specs/`](docs/specs/)).
5. Architecture decisions ([`docs/adr/`](docs/adr/)).
6. Implementation and tests.

A lower-level element must not contradict a higher-level one without an explicit, validated revision of the latter.
Agent instruction files, this one included, and the technical notes are not requirements: they rank with the
implementation, and the documents above override them.

## 3. Development

- **Branches and pull requests** (P-DEV-002, P-DEV-007): each evolution in a dedicated branch; a pull request pursues
  one clearly identified objective, and unrelated changes are handled separately as far as possible. Major refactorings
  are kept apart from functional evolutions as far as possible (P-ARCH-008). Project convention: `main` is protected and
  never pushed to directly.
- **Prior specification** (P-SPEC-004) for a new feature or a deliberate change of functional behaviour, validated
  before implementing; it may be brief when the change is simple (P-SPEC-003). Fixes that comply with existing
  requirements and internal refactorings do not systematically need one. See [`docs/specs/README.md`](docs/specs/README.md).
- **The current code is not automatically a requirement** (P-SPEC-005, P-ARCH-005). A divergence between a validated
  specification and the code is identified and analysed; a specification is never changed just to justify an incorrect
  implementation. Project convention: a non-confidential divergence is recorded in the
  [gap register](docs/GAP-REGISTER.md); a security
  weakness that is not fixed and disclosed is handled confidentially, as [`SECURITY.md`](SECURITY.md) describes, and
  **never** goes into the public register.
- **Technical autonomy** (P-ARCH-004): agents may take the initiative of technical refactorings that improve quality,
  maintainability, security or testability, within the specifications, the principles and the validation process.
  Significant refactorings are preceded by an analysis of impacts and regression risks, with the tests run before and
  after (P-ARCH-006); progressive, targeted and reversible changes are favoured (P-ARCH-007). Architectural changes
  move the code towards [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md), within its §12.
- **Structural architectural decisions** (P-ARCH-009): a change with significant consequences for security,
  compatibility, data, dependencies or features needs a documented proposal, validated by the maintainer beforehand,
  explained in terms the maintainer can follow. Significant decisions are recorded as ADRs (P-SPEC-009), from
  [`docs/adr/TEMPLATE.md`](docs/adr/TEMPLATE.md). Structural decisions taken before ADRs existed (recorded in
  `CLAUDE.md`) are written up progressively as **retroactive ADRs**, marked as such, which keep apart the historical
  facts, the justifications actually known, the missing information and the current assessment; they never invent a
  justification nor attribute a validation that did not take place (maintainer's decision, 14 December 2026).
- **Tests** (P-TEST-010): never deleted, disabled, bypassed or weakened for the sole purpose of making an incorrect
  implementation pass; a change to an expected behaviour needs a legitimate correction of the test or a validated
  evolution of the requirements. A bug fix comes, when technically possible, with a test able to detect its recurrence
  (P-TEST-004). A missing mandatory prerequisite makes the validation fail explicitly (P-TEST-002); how the project's
  tests declare QEMU and the other tools they need is in `CONTRIBUTING.md`.
- **Scope** (P-AI-006): report the bugs, vulnerabilities, inconsistencies and significant risks you find, even outside
  the request, but do not change what the request does not cover. A vulnerability is reported privately, never in a
  public place.
- **Language** (P-SPEC-012): English is favoured for code, technical identifiers, commits and pull request
  descriptions. It is a preference, not a condition for accepting a contribution. Project convention: interface text is
  never hard-coded, but written in `Text\*.resx` (English) and `Text\*.fr.resx` (French).

## 4. Duty to object

An agent does not simply carry out a request (P-AI-005). It challenges it, with arguments and, when possible,
alternatives, when it:

- contradicts a specification or a fundamental principle;
- introduces a security risk or threatens data integrity;
- risks introducing a regression;
- needlessly increases complexity or technical debt;
- rests on an incorrect assumption;
- could be met by a significantly more suitable solution.

When a request significantly contradicts the principles or the validated requirements, the changes concerned are
suspended and the consequences, risks and alternatives are presented to the maintainer (P-AI-007), whose authority
decides (P-AI-011). A past decision is not, in itself, sufficient justification of its relevance (P-AI-009).

## 5. Validation and transparency

- Distinguish verified facts, hypotheses, deductions, recommendations, uncertainties and the limits of the analysis;
  never present a hypothesis as a fact (P-AI-003).
- Verify technical claims against the code, the tests, official documentation or other reliable sources. Never claim
  to have run a test, verified a behaviour or validated a feature when that was not actually done (P-AI-008).
- Generated code is subject to the same requirements as human code (P-AI-012). Project commands:

  ```powershell
  dotnet test WinQEMU.Core.Tests
  dotnet build WinQEMU\WinQEMU.csproj -c Debug -p:Platform=x64 -p:RuntimeIdentifier=win-x64
  ```

- For what the tests cannot reach, the project's practice is to check the behaviour in the running application, on a
  real guest, and to say how.
- Results follow [`docs/TESTING.md`](docs/TESTING.md): what was verified, partly verified or not verified (§1.5);
  automated tests, checks in the application by an agent and checks by a person kept apart (§4.4); each result tied to
  the exact commit, the environment and the versions used (§4.3, §6.6).

## 6. Pull requests

- A pull request states (P-DEV-005): the objective, the reasons, the components and features concerned, the functional
  impacts, the risks, the tests run and their results, the remaining limitations or uncertainties, and the
  specifications and architectural decisions concerned, in terms a maintainer without deep development expertise can
  follow. Project convention: cite the identifiers concerned where relevant (`P-…`, `TM-…`, `SPEC-…`, `ADR-…`,
  `GAP-…`).
- **Review** (P-DEV-006): every change is reviewed in a way suited to its complexity and criticality. For sensitive
  changes (security, data integrity, persistence of virtual machines…), a review independent of the author, by a person
  or another agent, should be favoured; it does not replace the final human validation. Review levels and the
  classification of findings: [`docs/TESTING.md`](docs/TESTING.md) §5.
- The mandatory continuous integration checks must pass before merging (P-DEV-004); branch protection and CI are never
  disabled or bypassed to get a change in (P-DEV-010). Project convention: the branch must be up to date with `main`.
- **Merging is validated by the maintainer** (P-DEV-003, P-AI-011). An agent never decides on its own to merge its own pull
  request (P-DEV-003); project convention: nor any other. It may carry out a merge the maintainer explicitly asked for.

## 7. Security and confidentiality

- Follow [`SECURITY.md`](SECURITY.md). Details of a vulnerability that is not fixed and disclosed are never published:
  not in an issue, pull request, commit, code comment, test, the gap register or these documents. A fix that would
  reveal such a vulnerability is prepared privately until its coordinated disclosure.
- Audit reports containing such details stay private.
- Secrets (passwords, keys, tokens, certificates) must not be needlessly exposed (P-SEC-006); project convention: none
  in the repository, logs or pull requests.
- WinQEMU includes no telemetry, not even optional; its network communications must meet a legitimate and documented
  functional need (P-SEC-012).

## 8. Decisions recorded

Decisions taken by the maintainer on 13 December 2026, to be applied as they stand:

- **Identifiers**, stable and never reused: specification `SPEC-<DOMAIN>-<NNN>`, requirement `<SPEC-ID>-R<NN>`,
  architecture decision `ADR-<NNNN>`, gap `GAP-<NNN>`.
- **Language of technical documents**: French remains the preferred language for drafting and validating structuring
  documents with the maintainer; English translations make them available to the international community. Existing
  documents are translated progressively, as needed: no mass translation or duplication.
- **QEMU stays installed independently of WinQEMU.** WinQEMU detects it, checks its compatibility and guides the user
  through its installation when needed. This does not authorize changing the current installation or distribution
  mechanisms.
- **Gap register priorities taken from the audit are provisional.** Before working on a gap, check that it is present in
  the current code, reproducible, its real impact and criticality, and the requirements concerned. The historical audit
  is a starting point, not an indisputable truth.

## 9. Finding technical knowledge

The project's technical knowledge is being moved, progressively, out of agent-specific files. Until then:

| Where | What |
|---|---|
| [`CLAUDE.md`](CLAUDE.md) (French) | The current reference of technical knowledge: architecture decisions taken with the maintainer, the pitfalls met (WHPX, QEMU on Windows, WinUI 3, guest agents) with the symptom that revealed each, and what was checked and how. Organized by feature. |
| [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) ([FR](docs/ARCHITECTURE.fr.md)) | Target architecture: layers, domains, QEMU integration, lifecycle, persistence, concurrency, security, interface, diagnostics |
| [`docs/TESTING.md`](docs/TESTING.md) ([FR](docs/TESTING.fr.md)) | Validation strategy: tests, CI, reviews, release steps |
| [`docs/distribution.md`](docs/distribution.md) | Packaging, signing, Store, releases |
| [`README.md`](README.md), [`CONTRIBUTING.md`](CONTRIBUTING.md) | Features, building, testing, contributing |
| [`docs/GAP-REGISTER.md`](docs/GAP-REGISTER.md) | Known non-confidential gaps |
| Code comments | Why a choice was made, often naming the bug it avoids |

Before changing code that looks odd, search `CLAUDE.md` for the class or feature name: it usually explains the bug the
odd part avoids. Planned destinations for this knowledge, to be written with the maintainer: `docs/development.md`,
ADRs and specifications, within the target set by [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) (which defines the
target, not the current implementation or its pitfalls); validation knowledge (manual scenarios, compatibility matrix) goes where
[`docs/TESTING.md`](docs/TESTING.md) puts it. Knowledge is moved only once its new home is
confirmed; nothing is deleted before that.

`CLAUDE.md` keeps its name and place at the repository root: the tests find the root by looking for it.

## 10. Open decisions

Decisions the maintainer has not taken yet. Do not settle them; raise them when a change depends on them.

- Some behaviours recorded in the technical notes are to be weighed against the threat model; the maintainer has the
  list.
- Release order and the path of a confidential security fix: the principle is now set by
  [`docs/TESTING.md`](docs/TESTING.md) §8.2 and §8.3 (validated by the maintainer on 14 December 2026). Their
  operational feasibility and the changes to the release scripts are still to be checked before use (§8.3; GAP-013,
  GAP-035, GAP-036); until then, the maintainer decides case by case.
