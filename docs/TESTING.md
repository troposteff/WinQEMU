# WinQEMU — Validation strategy

- **Version:** 1.0
- **Status:** Validated by the maintainer; initial version to be integrated into the repository.
- **Reference language:** French — [version française](TESTING.fr.md).
- **References:** [Vision](VISION.md), [fundamental principles](PRINCIPLES.md), [threat model](THREAT-MODEL.md), [security policy](../SECURITY.md).

This document defines WinQEMU's validation strategy. It applies the founding documents, notably the P-TEST, P-DEV, P-ARCH, P-SPEC and P-AI principles, without replacing them. In case of conflict, the hierarchy defined by P-SPEC-002 applies.

These provisions describe expected guarantees, not a claim that every mechanism already exists. Implementation is progressive; non-confidential gaps are tracked in the [gap register](GAP-REGISTER.md), sensitive gaps in a private space. This transition does not authorize bypassing existing mandatory checks.

## 1. Validation philosophy

### 1.1. Objectives

Validation must demonstrate that the implementation complies with functional, technical and security requirements. A successful build or test suite does not, by itself, prove overall compliance.

### 1.2. Validation levels

| Level | Name |
|---|---|
| V0 | Build |
| V1 | Unit testing |
| V2 | Integration testing |
| V3 | Functional validation |
| V4 | Compatibility validation |
| V5 | Independent review |

These levels are complementary forms of validation, not a security certification or a mandatory sequence for every change. They do not replace one another.

### 1.3. Proportionality

Validation methods are adapted to complexity, criticality and risk. Particular attention is paid to security, data integrity, virtual machine persistence, storage, trust boundaries and compatibility.

| Change | Expected complementary validation |
|---|---|
| Documentation | Consistency and review |
| Visual fix | Build and targeted functional test |
| Functional fix | Automated and regression tests |
| New feature | Acceptance criteria and functional tests |
| Disks and snapshots | In-depth data integrity tests |
| Security | Targeted tests, adversarial scenarios and a preference for independent review |
| Release | All applicable mandatory checks |

### 1.4. Mandatory checks

Proportionality of complementary validation does not permit bypassing the project's mandatory checks, including for documentation changes.

### 1.5. Transparency

Results distinguish behaviours actually verified, partial checks and behaviours not verified. A feature must not be presented as validated in an environment in which it was not tested.

## 2. Automated testing strategy

### 2.1. Test categories

WinQEMU uses unit, integration, end-to-end, regression, security, robustness and performance tests. Their distribution is adapted to component risks and technical characteristics.

### 2.2. Test relevance

A test must verify an identifiable behaviour, contain relevant assertions and be able to detect an incorrect implementation of the behaviour it claims to verify. Tests must not be added solely to artificially improve coverage.

### 2.3. Code coverage

Line and branch coverage must be measured during continuous integration campaigns and tracked over time. No arbitrary global minimum threshold is imposed. Any significant decrease must be analysed and justified.

### 2.4. Critical components

Coverage prioritizes components whose failure could compromise data integrity, host security, VM isolation, configuration persistence, disk and snapshot consistency, or VM availability. Scenario relevance takes precedence over the percentage achieved.

### 2.5. Reliability of results

Mandatory prerequisites are explicitly checked. A missing mandatory prerequisite causes validation to fail explicitly. Tests must not be removed, weakened or bypassed solely to obtain a successful validation.

### 2.6. Regression testing

Every bug fix is accompanied by a regression test when technically possible. The inability to automate a check must be justified and, where possible, compensated for by a reproducible procedure.

## 3. Validation environments

### 3.1. Classification

| Category | Definition |
|---|---|
| E1 — Reference | Regularly tested environments forming the project's official validation baseline. |
| E2 — Complementary | Environments tested according to the features concerned and identified risks. |
| E3 — Experimental | Environments whose operation remains insufficiently verified. |

Classification may evolve according to results, environment popularity and available resources.

### 3.2. Validation dimensions

Campaigns consider, among other things, the host system, architecture and processor, QEMU version, acceleration (WHPX, TCG), guest architecture and system, storage, networking and privilege context.

### 3.3. Compatibility matrix

A public matrix is progressively maintained in `docs/COMPATIBILITY.md`. It distinguishes validated, partially validated, non-working and untested environments. Results are associated with the relevant component versions and validation date. Lack of validation does not automatically imply incompatibility.

### 3.4. Community contributions

Community-reported results may enrich the matrix and must be distinguished from validation by maintainers or the project's automated mechanisms.

### 3.5. Campaign proportionality

Exhaustive validation of all combinations is not required. Campaigns are adapted to risks, changed components and available resources. Limitations must be explicitly documented.

## 4. Manual functional testing

### 4.1. Campaign categories

| Category | Purpose |
|---|---|
| M1 — Smoke tests | Rapid checks of essential features. |
| M2 — Targeted functional tests | Validation of changed features and their dependencies. |
| M3 — Regression campaigns | Validation of a representative set of features. |

### 4.2. Reproducible scenarios

Scenarios are progressively documented in `docs/testing/scenarios/`, using a common template (`docs/testing/TEMPLATE.md`). Each scenario has a stable identifier (for example `TEST-MAN-SNAPSHOT-001`) and states its objective, associated requirements, prerequisites, procedure and expected results.

### 4.3. Traceability

Results specify the exact version and commit tested, environment, identity or nature of the executor, date, outcome (pass, fail, partial or not run), available evidence and limitations. Large or confidential evidence is kept in an appropriate space.

### 4.4. Nature of validation

Automated tests, functional tests performed in the application by an AI agent, and those performed by a human must be explicitly distinguished.

### 4.5. User experience

Technical validation of an interface is not complete validation of its usability. Significant user experience changes must favour human validation.

### 4.6. Knowledge retention

Scenarios are progressively reused and enriched. Validation knowledge must not depend exclusively on an AI agent, a conversation or a particular development environment.

## 5. Independent review

### 5.1. Review levels

| Level | Application |
|---|---|
| R1 — Self-review | Simple, low-risk changes. |
| R2 — Targeted independent review | Complex fixes and functional changes. |
| R3 — In-depth independent review | Sensitive changes, notably security, data integrity and structural architectural decisions. |

Review is proportionate to complexity and criticality. Independent review must be favoured for sensitive changes, in accordance with P-DEV-006.

### 5.2. Independence

An independent review may be performed by a human contributor or an AI agent distinct from the author. It is based on requirements, implementation, risks and evidence, not solely on the author's report. The project does not depend on a particular reviewer or provider.

### 5.3. Classification of findings

| Category | Consequence |
|---|---|
| Blocking | Prevents validation; merge suspended until resolved in compliance with requirements. |
| Major | A fix or documented decision is required. |
| Minor | Immediate or deferred fix. |
| Suggestion | Optional improvement. |

### 5.4. Mutual challenge

The author may challenge conclusions with verifiable arguments and evidence. The reviewer must be able to reconsider their conclusions. Persistent disagreements are submitted to the maintainer in accordance with the documentation hierarchy.

### 5.5. Traceability

Conclusions, responses and decisions are retained. Fixes arising from a review undergo appropriate rechecks. Confidential findings remain private.

### 5.6. Human authority

Independent review never replaces final human validation. A maintainer's decision does not waive mandatory requirements.

## 6. Continuous integration

### 6.1. Mandatory checks

Every change proposed for merge must satisfy the following checks:

- Prerequisite verification.
- Software build.
- Full execution of mandatory tests.
- Verification that tests actually ran.
- No skipped mandatory tests.
- Code coverage measurement.
- Retention of validation results.
- Validation on a branch up to date with the target branch.

Merging requires explicit human authorization. Coverage measurement is mandatory, but no global coverage threshold gates merging.

### 6.2. Campaign categories

- **CI1 — Continuous validation:** mandatory checks run on every pull request and every change to `main`.
- **CI2 — In-depth validation:** complementary compatibility, robustness, performance and long-duration campaigns, adapted to risks and resources.

### 6.3. Validation of CI mechanisms

Validation mechanisms themselves are checked regularly. A missing mandatory prerequisite, a skipped mandatory test, a failed build, a deliberately incorrect assertion, an abnormally low test count or missing or incomplete results must cause an explicit failure.

### 6.4. Intermittent failures

Intermittent failures must be analysed and documented. A rerun may aid diagnosis, but its success alone does not invalidate a previous failure. Mandatory tests must not be disabled or weakened to artificially resolve a stability problem.

### 6.5. Reproducibility

Essential procedures must be reproducible independently of the CI provider. Validation scripts belong to the project; the platform orchestrates their execution.

### 6.6. Traceability

Results are associated with the exact commit tested, the environment and dependency versions.

### 6.7. Protection of checks

Mandatory checks and branch protection mechanisms must never be bypassed to facilitate a merge or accelerate a release.

## 7. Validation of security fixes

### 7.1. Confidential workflow

Fixes that could reveal an unfixed vulnerability are prepared in a private environment offering validation guarantees equivalent to the public workflow. The confidential workflow does not waive mandatory checks for final integration.

### 7.2. Enhanced validation

Validation includes confirmation of the vulnerability where possible, root cause analysis, regression tests where technically possible, verification of relevant trust boundaries, analysis of residual risks, a strong preference for independent review, and final human validation. Bypass scenarios are studied according to risk.

### 7.3. Vulnerability classification

| Severity | Treatment |
|---|---|
| Critical | Priority over functional changes and blocking of affected releases. |
| High | Priority fix and documented decision before publishing an affected version. |
| Medium | Fix scheduled according to actual risk. |
| Low | Normal maintenance. |

Classification considers exploitability, required privileges, consequences and extent of exposure. A standardized rating such as CVSS may be used but is not mandatory.

### 7.4. Confidentiality

Reports, reproduction tests, fixes, technical documents and evidence that could reveal an unfixed vulnerability remain confidential. Access is limited to authorized people and agents.

### 7.5. Technological independence

Security validation must remain reproducible independently of the CI provider.

### 7.6. Coordinated disclosure

Publication of fixes and advisories follows `SECURITY.md`. No publication may take place without explicit human validation.

## 8. Pre-release validation

### 8.1. Milestones

| Milestone | Condition |
|---|---|
| J1 — Scope | Planned features and fixes identified. |
| J2 — Quality | CI passed, applicable functional tests and reviews completed. |
| J3 — Security | No known critical vulnerability affecting the version. |
| J4 — Package | Build, identity, version, integrity and traceability verified. |
| J5 — Distribution | Applicable certification and release checks passed. |
| J6 — Availability | Version actually available to users. |

### 8.2. Standard workflow

1. Prepare the version, its scope and release notes.
2. Perform full validation: CI, applicable functional tests and reviews.
3. Merge into `main` after human authorization and successful mandatory checks.
4. Run pre-release checks on the reference commit, build and verify the package.
5. Submit the package to the Microsoft Store for certification.
6. Verify actual availability and the distributed package.
7. Publish the GitHub release with its reference tag and applicable checks.

Release-specific checks must be executable before Store submission, without waiting for creation of the public tag. Tag-related checks remain applicable.

### 8.3. Confidential workflow

1. Prepare and validate the fix in the private workflow: CI, review and human validation.
2. Freeze the candidate sources and prepare the final package with its traceability evidence.
3. Submit the package to the Microsoft Store for certification with deferred manual publication.
4. After certification, obtain human authorization for disclosure.
5. Open the public PR, run mandatory checks and merge after human validation.
6. Verify that the release sources match the certified package, then manually trigger Store publication and verify availability.
7. Publish the GitHub release and security advisory according to coordinated disclosure.

Early certification does not entirely eliminate the exposure window between opening the public PR and availability of the fix. It aims to reduce it without bypassing `main` protections. Operational feasibility and script adaptations must be verified before use. If the guarantees cannot be met, suspend publication and submit the issue to the maintainer.

### 8.4. Mandatory rules

- No mandatory check may be bypassed.
- No version affected by a known critical vulnerability may be released.
- Each package is linked to a precise Git commit and build and integrity evidence. For a privately prepared fix, correspondence with the published sources must be demonstrated even if commit identifiers differ after merging.
- Any change affecting the package after validation requires appropriate revalidation and, if necessary, recertification.
- A release is not complete until the version is actually available.
- Every release remains subject to explicit human authorization.
- In the event of a post-release regression, the project provides a procedure for a fix or a return to a safe version, depending on the distribution channel's capabilities.

Technical procedures are described in the [distribution documentation](distribution.md), which must remain consistent with this strategy.
