# WinQEMU — Architecture

**Version:** 1.0  
**Status:** Validated by the maintainer.  
**Language:** English translation of the [authoritative French version](ARCHITECTURE.fr.md).

## Preamble

This document defines the target architecture of WinQEMU. It applies [VISION](VISION.md), [PRINCIPLES](PRINCIPLES.md) and [THREAT-MODEL](THREAT-MODEL.md), consistently with [TESTING](TESTING.md). It does not change the document hierarchy defined by P-SPEC-002. Specifications and ADRs refine behaviours and technical decisions within this framework.

The target architecture does not certify the conformity of the current software. Gaps must be identified and addressed progressively, in accordance with the project principles. Non-confidential gaps are tracked in [GAP-REGISTER](GAP-REGISTER.md); undisclosed vulnerabilities are governed by [SECURITY.md](../SECURITY.md).

## 1. Architectural philosophy

### 1.1. Architectural model

WinQEMU adopts a modular monolithic architecture.

The application constitutes a coherent whole, consisting of internal modules with clearly identified responsibilities.

### 1.2. Simplicity

The architecture must favour the simplest solutions that meet the project requirements.

Complex abstractions, dependencies and mechanisms must address a genuine technical or functional need.

### 1.3. Modularity

Components must promote:

- Separation of responsibilities.
- Reduced coupling.
- Absence of circular dependencies.
- Independent testability.
- Maintainability.
- Comprehensibility of the code for human contributors.

### 1.4. Component isolation

Separate processes or services may be used when justified by security, isolation, stability or operational requirements.

They do not constitute the default architectural model.

### 1.5. Progressive evolution

The existing architecture must evolve progressively towards this organisation.

Adopting this direction does not justify a complete rewrite of the software.

Architectural changes remain subject to principles P-ARCH-001 to P-ARCH-012.

## 2. Component organisation

### 2.1. Logical organisation

The WinQEMU architecture is organised around four complementary logical layers:

- Presentation.
- Application services.
- Domain core.
- Technical infrastructure.

### 2.2. Presentation

The presentation layer handles interactions with the user, particularly through the graphical user interface and command-line interface.

It must not be the primary place where business rules are implemented.

### 2.3. Application services

Application services orchestrate functional operations and coordinate the components required to perform them.

They enable operations to be shared regardless of their entry point.

### 2.4. Domain core

The domain core contains models, business rules, functional constraints and mechanisms for validating states and configurations.

It must remain independent of presentation technologies and, as far as reasonably possible, infrastructure details.

### 2.5. Technical infrastructure

Technical infrastructure handles interactions with external systems, including QEMU, Windows, the file system, networks and drivers.

Technical details must be encapsulated to limit their propagation into other layers.

### 2.6. Physical organisation

Logical separation of the layers does not require their immediate separation into distinct projects, libraries or processes.

Physical organisation must evolve according to actual needs for maintainability, testability, security and performance.

## 3. Separation of responsibilities

### 3.1. Functional domains

The WinQEMU architecture distinguishes, among others, the following domains:

- Virtual machine library.
- Virtual machine lifecycle.
- Configuration.
- Storage.
- Snapshots and cloning.
- Networking.
- Console.
- Guest integration.
- Import and export.
- Unattended installation.
- Security.
- Diagnostics.
- Host platform.

This logical organisation may evolve according to the project's needs.

### 3.2. Component responsibilities

Each component must have a clearly identifiable responsibility.

Excessive concentration of responsibilities and duplication of business rules must be progressively reduced.

### 3.3. Single source of truth

Each authoritative piece of data or state must have a component responsible for managing it.

Other components must consult this source or use derived and synchronised representations.

Internal states must remain consistent with the actual state of external systems, particularly QEMU.

### 3.4. Communication between components

Interactions between components must rely on explicit contracts.

Circular dependencies and unnecessary coupling must be avoided.

### 3.5. Cross-cutting responsibilities

Common mechanisms, particularly those related to security, validation and diagnostics, must be available to the relevant domains.

### 3.6. Proportionate decomposition

Component decomposition must address actual needs for maintainability, comprehensibility and testability.

No arbitrary size limit is imposed on files, classes or methods.

Modularity must not lead to excessive fragmentation of the code.

## 4. QEMU engine integration

### 4.1. Virtualisation engine

QEMU is the virtualisation and emulation engine of WinQEMU.

The project aims neither to develop its own engine nor to provide a universal abstraction allowing QEMU to be replaced by other hypervisors.

### 4.2. Specialised integration layer

Technical interactions with QEMU must be progressively centralised in specialised components covering, among other things:

- Argument generation.
- Process management.
- QMP and QGA communications.
- Disk image operations.
- Capability detection.
- Handling of incompatibilities and errors.

### 4.3. Capability detection

Detection of QEMU's actual capabilities must be favoured over assumptions based solely on its version number.

The particularities of different versions and distributions must be encapsulated in the integration layer.

### 4.4. Handling incompatibilities

Incompatibilities must be identified before the affected features are used, when technically possible.

They must result in explicit and understandable messages.

Silent degradation of security guarantees or expected behaviour is prohibited.

### 4.5. Use of native features

WinQEMU must favour native QEMU features when they meet the project requirements.

Complementary features remain legitimate when they improve the user experience or address a need not covered by QEMU.

### 4.6. Interoperability

Specialisation around QEMU does not undermine interoperability with other virtualisation solutions, particularly through virtual machine import and export.

## 5. Virtual machine lifecycle

### 5.1. Centralised management

The virtual machine lifecycle must be managed by specialised components that constitute the authoritative source of VM state.

The application's different entry points must use the same management mechanisms.

### 5.2. State machine

The lifecycle relies on an explicit state machine.

States, transitions and permitted operations must be defined in a dedicated specification.

Transitional states must not be treated as stable states.

### 5.3. Operation checks

Operations must be validated by the WinQEMU core before they are executed.

Restrictions applied by the user interface are not sufficient protection.

Operations incompatible with the machine's state or dependencies must be explicitly refused.

### 5.4. Consistency with QEMU

The internal state of a virtual machine must remain consistent with the actual state of its QEMU process.

A communication interruption must not automatically be interpreted as the machine having stopped.

Situations of uncertainty must be identified and handled safely.

### 5.5. Machine and session identity

The permanent identity of a virtual machine must be distinguished from the temporary identity of its execution session.

Each new session must have a unique identity.

Operations associated with an earlier session must not be able to affect a new session.

### 5.6. Failure handling

The architecture must provide for handling incomplete starts, unexpected stops, communication interruptions, cancellations and concurrent commands.

Handling these situations must favour security, data integrity and restoration of a consistent state.

## 6. Persistence and data integrity

### 6.1. Persistence model

WinQEMU favours a persistence architecture based on the file system and open formats.

The `.wqvm` descriptors constitute the authoritative source of virtual machine configurations.

Data must remain accessible, capable of being backed up, and recoverable independently of the WinQEMU installation.

This requirement covers the persistent data needed to recover and use the virtual environment, notably virtual machine configurations, disks, snapshots, UEFI variables, virtual networks, the organisation of the library and operating policies. User preferences must be capable of being exported and restored. Rebuildable caches and temporary files are not covered.

Preserving these data directly, or a reliable backup and restore mechanism, are both acceptable solutions.

### 6.2. Databases

A database may be considered when it addresses a genuine technical need, notably indexing, searching or caching.

It must not compromise virtual machine portability or make recovery dependent on a centralised database.

### 6.3. Safe writes

Sensitive writes must favour atomic mechanisms when supported by the file system.

Complex operations involving multiple files must favour transactional or recoverable mechanisms.

An interruption must not cause avoidable loss of existing data.

### 6.4. Protection of dependencies

Dependencies between virtual machines, disks, snapshots and clones must be identified before any potentially destructive operation.

An operation that would compromise an existing dependency must be refused.

When uncertainty exists, preservation of data must be favoured.

### 6.5. Format evolution

Persistence formats must be versioned and documented.

Migrations must be tested and must preserve original data when warranted by the risks.

An unreadable or incompatible configuration must never be silently replaced by a default configuration.

The `.wqvm` format must be publicly documented.

### 6.6. Ownership and portability

The user retains ownership of their data.

Architectural choices must favour data portability, recovery and use by compatible tools, in accordance with P-DATA and P-COMPAT principles.

## 7. Concurrency and asynchronous operations

### 7.1. Parallelism

Independent operations must be able to run simultaneously.

Parallelism must be adapted to the capabilities and resources available on the host.

### 7.2. Synchronisation

Synchronisation mechanisms must favour a granularity appropriate to the virtual machines and resources concerned.

Global application locking must be avoided when more targeted protection is sufficient.

### 7.3. Resource protection

Incompatible concurrent operations must be prevented.

Protection must also account for resources shared by multiple virtual machines.

Rules governing compatibility between operations must be defined in the relevant specifications.

### 7.4. Responsiveness

Long-running operations must not unnecessarily block the user interface.

Their progress, state and any errors must be capable of being communicated to the user.

### 7.5. Cancellation

Operations must be cancellable when technically possible without compromising data integrity.

Safe interruption points must be identified.

When an operation can no longer be cancelled, this limitation must be explicitly communicated.

### 7.6. Immutable operation identity

The target of an operation must be determined when it is initiated and remain immutable until it ends.

Changing the selection in the user interface must never affect the target of an ongoing operation.

Execution session identity must also be taken into account when necessary.

### 7.7. Failure handling

Concurrency mechanisms must account for the risks of deadlocks, timeouts, interruptions and partial failures.

Resources must be released appropriately and recovery to a consistent state must be favoured.

## 8. Security architecture

### 8.1. Defence in depth

The architecture must favour complementary protection mechanisms suited to the identified threats.

Security must not rely exclusively on a single mechanism when multiple relevant protections can be combined.

### 8.2. Trust boundaries

Trust boundaries between the host, processes, virtual machines, user accounts and external systems must be explicitly identified.

Communications crossing these boundaries must be controlled and justified.

### 8.3. Security components

Security mechanisms must be progressively encapsulated in specialised, reusable components.

These notably cover access controls, communications, secret management, input validation, privileges and isolation policies.

Sharing these mechanisms must not lead to excessive concentration of responsibilities.

### 8.4. Least privilege

Each component must operate with only the privileges necessary for its responsibilities.

Operations requiring elevation must be isolated as far as reasonably possible.

### 8.5. Isolation profiles

The architecture must enable consistent application of isolation profiles.

The standard profile must meet the fundamental security requirements.

The enhanced isolation profile provides complementary protections without being a substitute for the security of the standard profile.

The exact behaviour of these profiles is defined in dedicated specifications.

### 8.6. Security failures

When an indispensable protection cannot be applied, the affected operation must not continue in an insufficiently secure state.

Silent degradation of security guarantees is prohibited.

Limitations must be explicitly communicated to the user.

### 8.7. No telemetry

The architecture must not incorporate any telemetry mechanism, even an optional one.

Diagnostics remain local. Any transmission must result from an explicit action by the user.

### 8.8. Conformity

Security architecture choices must comply with the fundamental principles and the threat model.

Structuring decisions are documented and validated in accordance with P-ARCH-009.

## 9. User interface architecture

### 9.1. Presentation technologies

WinQEMU retains WinUI 3 as its primary graphical user interface technology and favours the MVVM pattern.

Any architecturally significant technology migration must address a demonstrated need and undergo prior validation.

### 9.2. Separation of responsibilities

Views are responsible for presentation and user interactions.

ViewModels coordinate the interface, present data and forward commands to application services.

Business rules and technical operations must not be primarily implemented in the presentation layer.

### 9.3. Maintainability

Excessive concentration of responsibilities in ViewModels must be progressively reduced.

Presentation components must favour specialisation and reuse when this provides a genuine benefit.

### 9.4. Independence

The domain core must remain independent of WinUI 3.

Features common to the graphical user interface and the CLI must use the same application services.

### 9.5. Consistency and accessibility

The architecture must promote:

- Reuse of visual components.
- Consistent interactions.
- Centralisation of language resources.
- Theme support.
- Accessibility.
- Understandable presentation of errors.
- Visualisation of progress for long-running operations.

### 9.6. Testability

The presentation architecture must enable the progressive introduction of automated tests, notably for ViewModels, commands and state changes.

These tests complement the functional and human validations defined in TESTING.md.

## 10. Dependencies and extensibility

### 10.1. Introduction of dependencies

Every new dependency must address an identifiable technical or functional need.

Its evaluation must notably consider:

- Its usefulness.
- Its security.
- Its licence.
- Its maintainability.
- Its compatibility.
- Its respect for privacy.
- Its distribution constraints.
- Its replaceability.

Dependencies with significant architectural consequences are subject to prior validation.

### 10.2. Dependency management

Dependencies must be identifiable, documented and their versions controlled where possible.

Their updates must undergo appropriate validation.

### 10.3. Optional dependencies

Indispensable dependencies must be distinguished from optional dependencies.

The absence of an optional dependency must not prevent use of features that do not depend on it.

QEMU retains its independent installation model.

### 10.4. Internal extensibility

The modular architecture must facilitate adding and evolving features without requiring disproportionate changes to existing components.

Abstractions must address actual needs rather than hypothetical future developments.

### 10.5. External contributions

WinQEMU favours enriching its features through direct contributions to the source code.

Introducing a plugin system is not a current architectural objective.

It may be reconsidered if a concrete need arises, subject to architectural and security analysis.

### 10.6. Automation

The architecture must promote development of the CLI and automation capabilities.

Introducing public APIs, local or remote, or external extension mechanisms must be subject to specific architectural decisions.

## 11. Observability and diagnostics

### 11.1. Common mechanisms

Components must favour common logging and diagnostic mechanisms.

Events must be capable of being identified, classified and contextualised.

### 11.2. Logging levels

The architecture must enable different logging levels to be distinguished:

- TRACE: detailed technical diagnostics.
- DEBUG: development information.
- INFO: normal application operation.
- WARN: abnormal, non-blocking situation.
- ERROR: operation failure.
- CRITICAL: serious failure.

Detailed logging must be capable of being enabled temporarily when necessary.

### 11.3. Contextualisation

Events must be capable of being associated with the relevant components, virtual machines, sessions and operations.

Correlation identifiers must enable the course of an operation to be reconstructed.

### 11.4. Presentation of errors

Errors must be presented in a way that users can understand.

Additional technical information must remain accessible to advanced users and developers.

Errors must not be silently ignored when they affect expected operation.

### 11.5. Diagnostic reports

The architecture must enable local diagnostic reports to be generated.

The user must be able to inspect their contents before any voluntary transmission.

Secrets must always be excluded and personal information must be capable of being redacted.

### 11.6. Log retention

Logs must be subject to size limits, rotation and appropriate retention mechanisms.

The user must be able to delete them.

The exact arrangements will be defined in a dedicated specification.

### 11.7. Privacy

Observability mechanisms must not incorporate any telemetry, even optional telemetry.

Automatic transmission of diagnostic data to an external service is prohibited.

## 12. Architectural evolution and technical debt

### 12.1. Transition strategy

The transition towards the target architecture must favour progressive, targeted, comprehensible and reversible refactoring over a complete rewrite or a massive restructuring.

Expected behaviours must be preserved and appropriate validations performed before and after any significant refactoring, in accordance with P-ARCH principles and TESTING.md.

### 12.2. Nature of gaps

The project distinguishes functional defects, vulnerabilities, technical debt and architectural gaps.

These categories may overlap. Their treatment must be determined by their actual consequences, rather than solely by the amount of code involved.

### 12.3. Prioritisation

Architectural gaps and significant technical debt must be identified, assessed and tracked in the gap register, without creating a parallel public register.

The register's P1 to P4 priorities apply according to risks and impacts. Security and integrity rules take precedence, notably those relating to critical vulnerabilities. Undisclosed vulnerabilities remain subject to the confidential workflow defined by SECURITY.md.

### 12.4. Bounded technical autonomy

Human contributors and AI agents may initiate internal refactoring in accordance with P-ARCH-004, without prior architectural authorization when it does not constitute a structuring decision and its risks are controlled.

Changes with significant consequences for security, compatibility, data, dependencies or features require a documented proposal and prior validation in accordance with P-ARCH-009.

Explicit human authorization to merge and mandatory checks remain required in all cases.

### 12.5. Architecture decisions

Structuring decisions must be documented in ADRs, presenting the need, options considered, consequences, risks and the chosen decision.

They must be validated before implementation. Their implementation and conformity must be verified according to the project's validation rules.

The history of ADRs must be preserved. A superseded decision must remain accessible and reference the decision that replaces it. Confidential decisions follow the applicable security workflow.

### 12.6. Automated checks

Architectural rules must be capable of being checked automatically when the usefulness and reliability of such checks are demonstrated, notably for dependencies, layer boundaries and common mechanisms.

These checks are introduced progressively. They complement other validations and do not constitute exhaustive proof of conformity or absence of telemetry.

### 12.7. Reassessment

The architecture must be reassessed when warranted by changes in the project, its requirements, risks or constraints.

Any substantial change to this document must be explicitly validated by the maintainer.
