# WinQEMU — Fundamental principles

**Version:** 1.0  
**Status:** Validated by the maintainer; initial version  
**Reference document:** `VISION.md`

## Preamble

This document defines the fundamental principles that govern the design, development, validation and governance of WinQEMU. They apply to maintainers, human contributors and AI agents.

These principles describe the guarantees expected of the project, not a state of compliance of the current software. Existing gaps must be identified, assessed and addressed progressively. The detailed specifications state how these principles are applied.

## 1. Data integrity

### P-DATA-001 — Primacy of data integrity

Preserving the user's data must take precedence over ease of implementation and functional enrichment.

### P-DATA-002 — Protection proportionate to risk

Protection mechanisms must be proportionate to the risks and consequences of each operation.

Non-destructive operations must not be needlessly hindered by confirmations.

Destructive or irreversible operations must be subject to the user's explicit and informed consent.

Operations with a particularly high risk may require a reinforced confirmation.

A user confirmation must not allow a mechanism indispensable to data integrity to be bypassed.

### P-DATA-003 — Resilience to interruptions

WinQEMU must favour mechanisms that preserve data integrity in the event of an error, an interruption, a cancellation or an abrupt stop of the application.

When technically possible, operations must be atomic or allow a return to a consistent state.

### P-DATA-004 — Immutable identification of the target

Every operation must remain associated with the virtual machine or resource initially targeted, regardless of the user's subsequent interactions with the application.

### P-DATA-005 — Protection of dependencies

A resource used by one or more virtual machines must not be deleted or modified in a way likely to compromise their operation.

### P-DATA-006 — Visibility of errors

Any error likely to compromise the integrity or persistence of data must be explicitly reported.

WinQEMU must never present a failed operation as having succeeded.

## 2. Security and isolation

### P-SEC-001 — Security by design

Security must be built into the design of WinQEMU's features from the start.

It must not rely exclusively on the user's technical knowledge, vigilance or actions.

WinQEMU must take responsibility for securing its own mechanisms for integrating, communicating with and managing virtual machines.

### P-SEC-002 — Balance between security and user experience

WinQEMU must offer a functional and comfortable experience from the moment a virtual machine is created.

Common integration features must be enabled by default as long as their level of security is deemed acceptable.

Users must not be forced to go through a series of manual configurations to benefit from the application's essential features.

Features requiring sensitive or extended access to the host's resources must be explicitly enabled.

### P-SEC-003 — Controlled isolation

Virtual machines must remain isolated from one another, unless the user deliberately configures otherwise.

The integration mechanisms between the host and the guests must not cause unwanted communication, data sharing or access to resources.

Data exchanges must remain limited to the systems and resources concerned by the operation.

### P-SEC-004 — Principle of least privilege

Each component, service, process or guest program must have only the privileges needed to perform its function.

The use of elevated privileges must be justified by a technical or functional necessity.

### P-SEC-005 — No implicit trust

Data coming from virtual machines, imported files, external configurations and communication channels must be considered potentially untrustworthy.

They must be subject to appropriate validation mechanisms before being used.

### P-SEC-006 — Protection of secrets

Passwords, encryption keys, tokens and other sensitive information must be protected during their storage, transmission and use.

They must not be needlessly exposed in logs, temporary files or communication interfaces.

### P-SEC-007 — Securing communications

The communication channels used by WinQEMU must be protected against unauthorized access, tampering and interference from third-party processes or users.

### P-SEC-008 — Transparency of security changes

WinQEMU must not silently weaken the security mechanisms of the host system or of the guest systems.

Any significant change to these mechanisms must be justified, documented and brought to the user's attention.

### P-SEC-009 — Control of integration features

The user must be able to disable the integration features between the host and the virtual machines, notably when they wish to use a more isolated environment.

### P-SEC-010 — Handling of vulnerabilities

Vulnerabilities must be assessed and handled according to their severity, their exploitability and their potential consequences.

Known critical vulnerabilities affecting WinQEMU must block the release of a new version that would remain affected. Vulnerabilities in its dependencies must be assessed according to their applicability and the possible mitigations, in accordance with the threat model.

### P-SEC-011 — Proportionality and durability of protections

Security mechanisms must provide real protection, proportionate to the risks and durably maintainable by the project.

Their design must take into account the available resources, maintenance costs and the consequences of a failure or obsolescence of the mechanism.

A mechanism whose maintenance cannot reasonably be ensured must not be presented as a security guarantee. Its limits must be documented.

WinQEMU is not meant to maintain an exhaustive database of the vulnerabilities of its dependencies, nor to block their versions automatically on the basis of a CVE catalogue. Significant external vulnerabilities that are identified must nevertheless be assessed and, when necessary, be the subject of an advisory, an update recommendation or a risk-reduction measure.

### P-SEC-012 — No telemetry

WinQEMU must include no telemetry mechanism, not even an optional one. This requirement also applies to integrated dependencies and to the third-party services used by the application.

Local diagnostics remain permitted. Their transmission must result from a voluntary action of the user and limit the exposure of personal and sensitive information.

The application's network communications must meet a legitimate and documented functional need. WinQEMU does not guarantee the absence of telemetry specific to external systems or software it does not control.

## 3. User experience

### P-UX-001 — Simplicity of common operations

Common operations must be achievable with a minimum of interactions and without in-depth technical knowledge of QEMU.

Technical complexity must be handled by WinQEMU whenever possible.

### P-UX-002 — Smart default configuration

WinQEMU must automatically select the most suitable settings according to:

- The detected or selected guest operating system.
- The architecture of the guest system.
- The hardware capabilities of the host system.
- The available acceleration mechanisms.
- Compatibility constraints.
- The features supported by QEMU.

The default settings must allow the virtual machine to be used in good conditions of operation, compatibility and performance.

### P-UX-003 — Progressive access to advanced settings

Advanced settings must remain accessible without needlessly complicating common operations.

Beginners and experienced users must be able to use the same application without the needs of one compromising those of the other.

### P-UX-004 — Freedom of configuration

The user must be able to change the settings that WinQEMU recommends automatically.

Incompatible configurations must be identified and accompanied by an understandable explanation.

### P-UX-005 — Consistency of the interface

Graphical components, interactions, terminology and behaviours must remain consistent throughout the application.

Particular attention must be paid to respecting Windows ergonomic conventions.

### P-UX-006 — Clarity of error messages

Error messages must allow the user to understand:

- What happened.
- Why the operation failed, when the cause is known.
- What the consequences are.
- How to solve the problem, when possible.

Detailed technical information must remain accessible to ease diagnosis.

### P-UX-007 — Responsiveness of the interface

Long operations must not needlessly block the user interface.

When an operation can be interrupted without compromising data integrity, a cancellation mechanism must be favoured.

### P-UX-008 — Visibility of operations

The user must be able to know the state of the virtual machines and of the operations in progress.

Long operations must show their progress when it can be determined.

### P-UX-009 — Features that really work

Every setting, button or feature shown in the interface must correspond to a real behaviour of the application.

Unavailable or incompatible features must be clearly identified and their unavailability explained.

### P-UX-010 — Accessibility and internationalization

WinQEMU must foster the accessibility of its interface, notably through keyboard navigation, readability and support for assistive technologies.

The architecture of the application must allow it to be translated into different languages.

### P-UX-011 — Continuous improvement of the user experience

Ergonomic evolutions and features that ease daily operations must be considered full contributions to the quality of the product, regardless of their technical complexity.

## 4. Backward compatibility and portability

### P-COMPAT-001 — Data sovereignty

Virtual machines, their disks, their configurations and their data belong to the user.

WinQEMU must not introduce any mechanism aimed at making the user dependent on the application to access their own data.

### P-COMPAT-002 — Backward compatibility

WinQEMU's evolutions must preserve the ability to use the virtual machines created with previous versions of the application.

An update must not make an existing virtual machine unusable without offering a suitable migration mechanism.

### P-COMPAT-003 — Safe migration

Any evolution of the configuration format that requires a migration must be carried out safely.

Migrations must be deterministic, tested and documented.

When technically possible, the original data must be kept until the migration is validated.

A failed migration must not cause the loss or corruption of existing data.

### P-COMPAT-004 — Storage independence

Virtual machine data must be kept independently of the application's life cycle.

Installing, updating, resetting or uninstalling WinQEMU must not cause the user's virtual machines to be deleted.

### P-COMPAT-005 — Use of open formats

WinQEMU must favour open, standard and documented formats.

Introducing a format specific to WinQEMU must be justified by a functional or technical necessity.

Formats specific to the project must be publicly documented.

### P-COMPAT-006 — Interoperability

WinQEMU must foster the import and export of virtual machines from and to other virtualization solutions.

The limitations and any loss of features associated with these operations must be clearly indicated to the user.

### P-COMPAT-007 — Independent usability

Virtual disks and virtual machine data must remain usable outside WinQEMU, subject to their technical constraints, their encryption and their dependencies.

### P-COMPAT-008 — Compatibility of dependencies

Evolutions of QEMU and of WinQEMU's other dependencies must be subject to compatibility checks.

An update of a dependency must not be considered trivial and must be subjected to suitable tests.

## 5. Tests and quality

### P-TEST-001 — Reliability of test results

A test may be considered passed only if the intended scenario was actually executed and the expected checks were performed successfully.

A test that does not execute its scenario or that bypasses its checks must never be considered passed.

An explicit failure must always be preferred to a misleading success.

### P-TEST-002 — Checking prerequisites

The prerequisites needed to run the tests must be explicitly checked.

The unavailability of a mandatory dependency must cause the validation to fail explicitly.

It must not be possible for a mandatory test to end early with a passed status because of a missing prerequisite.

### P-TEST-003 — Transparency of results

Test reports must clearly distinguish passed, failed and skipped tests.

Every skipped test must be accompanied by a justification.

The non-execution of a mandatory test must prevent the validation of the test campaign concerned.

### P-TEST-004 — Non-regression

Every bug fix must, when technically possible, come with a test able to detect its recurrence.

Existing features must be protected against regressions introduced by changes to the software.

### P-TEST-005 — Acceptance criteria

Every new feature must have verifiable acceptance criteria.

Tests must check the expected behaviours defined in the specifications, and not merely reproduce the behaviours of the existing implementation.

### P-TEST-006 — Validation proportionate to risk

The validation effort must be proportionate to the criticality of the features and to the potential consequences of a malfunction.

Features involving security, data integrity and the persistence of virtual machines must receive particular attention.

### P-TEST-007 — Reproducibility

Tests must be reproducible in documented environments.

The dependencies, execution conditions and versions used must be identifiable.

### P-TEST-008 — Complementary validations

Automated tests must be complemented by functional and manual validations when necessary.

Manual validations must be documented so that they can be reproduced.

### P-TEST-009 — Relevance of coverage

Code coverage is an indicator of quality, but is not by itself proof of reliability.

The relevance of scenarios and assertions must take precedence over the pursuit of a coverage percentage.

### P-TEST-010 — Integrity of tests

A developer or an AI agent must never delete, disable, bypass or weaken a test for the sole purpose of making an incorrect implementation pass.

Any change to the behaviours expected by the tests must be justified by a legitimate correction of the test or a validated evolution of the requirements.

### P-TEST-011 — Release conditions

Releasing a new version of WinQEMU requires the mandatory test campaigns to pass.

Known critical defects must block the release.

### P-TEST-012 — Validation of the validation mechanisms

The continuous integration and test execution mechanisms must themselves be checked.

In particular, it must be possible to demonstrate that the unavailability of a mandatory dependency or the failure of a test actually prevents a change from being validated.

## 6. Architecture and maintainability

### P-ARCH-001 — Maintainability of the code

WinQEMU's architecture must foster the understanding, maintenance, evolution and testability of the code.

Technical choices must not systematically favour speed of implementation at the expense of long-term maintainability.

### P-ARCH-002 — Separation of responsibilities

Components must have clearly identified responsibilities.

Excessive concentration of responsibilities, needless coupling and duplicated logic must be progressively reduced.

### P-ARCH-003 — Control of technical debt

Technical debt must be identified, documented, assessed and addressed progressively.

Addressing it is a legitimate activity of WinQEMU's development, on a par with bug fixes and the addition of features.

### P-ARCH-004 — Bounded technical autonomy

Developers and AI agents are allowed to take the initiative of technical refactorings aimed at improving the quality, maintainability, security or testability of the code.

This autonomy remains conditional on compliance with the specifications, the fundamental principles and the project's validation mechanisms.

### P-ARCH-005 — Preservation of behaviours

A refactoring must preserve the application's expected functional behaviours.

Any deliberate change to a functional behaviour must be identified as such and be subject to appropriate validation.

Existing behaviours that contradict the specifications must not be considered requirements to preserve.

### P-ARCH-006 — Securing refactorings

Any significant refactoring must be preceded by an analysis of its impacts and of the risks of regression.

The behaviours concerned must have sufficient validation mechanisms before the change.

Tests must actually be run before and after the refactoring.

A refactoring must not introduce a known regression.

### P-ARCH-007 — Progressiveness and reversibility

Refactorings must favour progressive, targeted, understandable and reversible changes.

Massive restructurings must be avoided when an incremental approach achieves the same goal.

### P-ARCH-008 — Separation of evolutions

Major refactorings must, as far as possible, be kept separate from functional evolutions.

Each change must have a clearly identifiable objective, to ease its review, its validation and its possible reversal.

### P-ARCH-009 — Structural architectural decisions

Any architectural change with significant consequences for security, compatibility, data, dependencies or features must be the subject of a documented proposal and of prior validation.

The technical and functional consequences must be presented in terms the project's maintainers can understand.

### P-ARCH-010 — Testability

The ability to test a component must be taken into account in architectural choices.

Validation difficulties must not justify the systematic absence of tests, but must be able to motivate an improvement of the architecture.

### P-ARCH-011 — Architectural simplicity

WinQEMU must favour the simplest technical solutions that satisfy the project's requirements.

Abstractions, dependencies and complex mechanisms must be justified by a real need.

### P-ARCH-012 — Independence of knowledge

The code and the architectural decisions must remain understandable and usable by human developers, independently of the AI agents that took part in their design.

## 7. Development process

### P-DEV-001 — Protection of the main branch

The `main` branch is the reference of WinQEMU's development.

It must be protected against direct changes and unvalidated integrations.

Changes must be integrated by means of Pull Requests.

### P-DEV-002 — Isolation of changes

Each evolution must be carried out in a dedicated branch.

A Pull Request must pursue a clearly identified objective and limit changes unrelated to that objective.

### P-DEV-003 — Mandatory human validation

Every merge of a Pull Request into the main branch must be explicitly validated by a human maintainer.

An AI agent must never decide on its own to merge its own Pull Request, regardless of the test results or the nature of the changes.

### P-DEV-004 — Mandatory continuous integration

Every Pull Request must satisfy the mandatory continuous integration checks before being merged.

Human validation must not replace the mandatory technical checks.

### P-DEV-005 — Transparency of changes

Each Pull Request must present:

- The objective of the change.
- The reasons that justify it.
- The components and features concerned.
- Any functional impacts.
- The identified risks.
- The tests performed and their results.
- The remaining limitations or uncertainties.
- The specifications and architectural decisions concerned.

This information must be understandable by a maintainer who does not necessarily have in-depth software development expertise.

### P-DEV-006 — Review of changes

Every change must be reviewed in a way suited to its complexity and criticality.

For sensitive changes, a review independent of their author must be favoured.

This review may be carried out by a human contributor or by another AI agent, without replacing the final human validation.

### P-DEV-007 — Control of the scope of changes

Changes must remain consistent with the initial objective of the Pull Request.

Any significant extension of the scope must be identified and justified.

Changes not directly related to the initial objective must, as far as possible, be handled separately.

### P-DEV-008 — Traceability of decisions

Changes must be traceable to the needs, bugs, specifications or architectural decisions that justify them.

The project's history must make it possible to understand the reasons for an evolution, and not only its technical content.

### P-DEV-009 — Reversibility

Changes must be organized so as to ease their identification, isolation and reversal in the event of a regression.

The consequences of a possible return to a previous version must be assessed for changes affecting persistent data.

### P-DEV-010 — No bypassing of validations

Branch protection mechanisms, continuous integration checks and validation requirements must not be disabled or bypassed for the sole purpose of allowing a change to be integrated.

## 8. Documentation and specifications

### P-SPEC-001 — Specification-driven development

WinQEMU adopts a Spec-Driven Development approach.

Specifications define the expected behaviours of the application and are a reference for their implementation and validation.

### P-SPEC-002 — Documentary hierarchy

The project's documents follow this hierarchy, in decreasing order of priority:

1. Project vision.
2. Fundamental principles.
3. Threat model.
4. Functional and technical specifications.
5. Architectural decisions (ADRs).
6. Implementation and tests.

A lower-level element must not contradict a higher-level element without an explicit and validated revision of the latter.

### P-SPEC-003 — Proportionate formalism

The level of formalization of specifications must be proportionate to the complexity, criticality and consequences of the changes considered.

The documentary approach must not introduce constraints disproportionate to the value of the change.

### P-SPEC-004 — Prior specification of evolutions

Every new feature or deliberate change to a functional behaviour must be the subject of a prior validated specification.

This specification may be brief when the change is simple.

Fixes that comply with existing requirements and internal refactorings do not systematically require new specifications.

### P-SPEC-005 — Distinction between what exists and what is expected

The current behaviour of the code is not automatically a legitimate requirement.

Any divergence between a validated specification and the implementation must be identified and analysed.

A specification must not be changed for the sole purpose of justifying an incorrect implementation.

### P-SPEC-006 — Verifiable requirements

Specifications must define requirements precise enough to allow their implementation and validation.

Expected behaviours must be accompanied by suitable acceptance criteria.

### P-SPEC-007 — Traceability

Requirements must have identifiers that allow them to be referenced in Pull Requests, architectural decisions and tests.

Traceability must make it possible to determine how a requirement is implemented and verified.

### P-SPEC-008 — Documentary consistency

Any change affecting a specification or a documented decision must be accompanied by an update of the documents concerned.

Documentation and code must evolve consistently.

### P-SPEC-009 — Architectural decisions

Significant architectural decisions must be documented by means of ADRs (Architecture Decision Records).

These documents must notably state the context, the decision taken, the alternatives considered and the identified consequences.

### P-SPEC-010 — Accessible documentation

Documentation must be understandable by human contributors and usable by AI agents.

It must make it possible to understand how the project works without depending on the history of conversations with a particular AI agent.

### P-SPEC-011 — Versioned documentation

Specifications, principles and architectural decisions must be kept and versioned in the project's repository.

Their evolutions must be subject to the same human validation mechanisms as changes to the code.

### P-SPEC-012 — Language policy

French is the reference language of the founding documents (vision, fundamental principles and threat model).

The English translations of these documents must be faithful. In the event of a divergence, the French version prevails.

Changes to the founding documents must be carried over to both languages at the same time.

English is favoured for source code, technical identifiers, commits and Pull Request descriptions.

Language must not be an obstacle to community contributions.

## 9. Use of AI agents

### P-AI-001 — Technological independence

The development of WinQEMU must not depend exclusively on a particular AI agent, model or provider.

The project must be able to be developed, understood and maintained by human developers, with or without the assistance of artificial intelligence.

### P-AI-002 — Compliance with requirements

AI agents must comply with the vision, the fundamental principles, the validated specifications and the architectural decisions of the project.

They must not unilaterally change the requirements to fit their implementation.

### P-AI-003 — Transparency

AI agents must explicitly distinguish:

- Verified facts.
- Hypotheses.
- Deductions.
- Recommendations.
- Uncertainties.
- The limitations of their analyses.

A hypothesis must never be presented as an established fact.

### P-AI-004 — Bounded technical autonomy

AI agents are allowed to propose and take technical decisions within the limits defined by the project's fundamental principles.

This autonomy must allow the maintainer to benefit from their expertise without requiring systematic human validation of every implementation detail.

### P-AI-005 — Duty to object

AI agents must not systematically seek to satisfy the maintainer's requests without assessing their relevance and consequences.

In particular, they must challenge a request when it:

- Contradicts a specification or a fundamental principle.
- Introduces a security risk.
- Threatens data integrity.
- Risks introducing a regression.
- Needlessly increases complexity or technical debt.
- Rests on an incorrect assumption.
- Could be met by a significantly more suitable solution.

The objection must be argued, constructive and accompanied by alternatives when possible.

### P-AI-006 — Duty to alert

AI agents must report the bugs, vulnerabilities, inconsistencies and significant risks discovered during their work, even when these do not directly concern the initial request.

They must not, however, automatically undertake changes unrelated to the scope of their intervention.

### P-AI-007 — Suspension in the event of a major contradiction

When a request significantly contradicts the fundamental principles or the validated requirements, the AI agent must suspend the changes concerned.

It must present to the maintainer the consequences, the risks and the possible alternatives, to allow an informed decision.

### P-AI-008 — Verification of technical claims

AI agents must verify their technical claims against the source code, the tests, the official documentation or other reliable sources.

They must not claim to have run a test, verified a behaviour or validated a feature when that operation was not actually performed.

### P-AI-009 — Questioning past decisions

AI agents must be able to question their own implementations, their past recommendations and the decisions taken by other agents.

A past decision is not, in itself, sufficient justification of its relevance.

### P-AI-010 — Transmission of knowledge

The knowledge needed to understand and maintain WinQEMU must be kept in the project's repository.

It must not depend exclusively on the memory, the conversational context or the history of an AI agent.

### P-AI-011 — Human authority

AI agents assist maintainers in their decisions, but do not replace their authority.

Changes to the vision, the fundamental principles and the validated requirements remain subject to an explicit human decision.

Merging Pull Requests remains subject to mandatory human validation.

### P-AI-012 — No implicit trust in generated code

Code produced by an AI agent must be subject to the same quality, security, maintainability and validation requirements as code produced by a human developer.

The origin of a change is neither a guarantee of quality nor a justification for reducing the checks.

## 10. Contributions and governance

### P-GOV-001 — Open to all

WinQEMU welcomes contributions from anyone wishing to take part in its evolution, regardless of their level of experience, education, professional status or technical skills.

Students, beginner developers, experienced developers and non-developer users must be able to contribute to the project.

### P-GOV-002 — Objective assessment of contributions

Contributions must be assessed on their relevance, their quality, their added value and their compliance with the project's principles.

A contributor's experience, degrees or reputation must not, on their own, be criteria for acceptance or rejection.

### P-GOV-003 — Recognition of all contributions

No contribution may be considered negligible because of its size or simplicity.

Minor fixes, ergonomic improvements, translations, bug reports, tests and documentation take full part in the evolution of the project.

### P-GOV-004 — Learning and transmission

WinQEMU must foster an environment conducive to learning, knowledge sharing and the progress of contributors.

Code reviews and technical exchanges must favour a constructive, argued and respectful approach.

### P-GOV-005 — Equal quality requirements

All contributions must meet the project's quality, security, maintainability and validation requirements.

These requirements apply regardless of the contributor's experience and of their possible use of AI agents.

Supporting contributors must be favoured when their proposal needs improvements.

### P-GOV-006 — Evolving governance

WinQEMU's governance must be able to evolve according to the maturity of the project and the development of its community.

Its organization must not be an obstacle to the arrival of new maintainers or to the progressive sharing of responsibilities.

### P-GOV-007 — Delegation of responsibilities

The main maintainer may delegate technical, functional or decision-making responsibilities to trusted contributors.

This delegation must rest on reliability, the quality of contributions, compliance with the project's principles and the trust gained over the course of the collaboration.

### P-GOV-008 — Debate and contradiction

Technical and functional decisions must be open to discussion and challenge by all contributors.

Disagreements must be addressed on the basis of arguments, verifiable facts and the interests of the project.

### P-GOV-009 — Transparency of decisions

Significant decisions about WinQEMU's evolution must be documented and their motivations made accessible to the community, subject to confidentiality and security requirements.

### P-GOV-010 — Continuity of the project

The organization, the documentation and the sharing of responsibilities must allow WinQEMU to continue its development independently of its founder's availability.

Handing over the direction of the project to other maintainers must remain possible, in keeping with its vision and core values.
