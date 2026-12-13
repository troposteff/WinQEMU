# WinQEMU — Project vision

**Version:** 1.0  
**Status:** Validated by the maintainer; initial version

## 1. Purpose

WinQEMU was born of the wish to democratize the use of QEMU on Windows, where its adoption remains marginal, according to the observation that started the project, despite its many technical capabilities.

The project aims to make virtualization and emulation accessible without requiring prior mastery of QEMU and its internal mechanisms.

WinQEMU stands for the idea that a complete, high-performance and accessible virtualization solution can be entirely free and open source.

## 2. Ambition

WinQEMU aims to become a credible alternative to the main virtualization solutions on Windows, notably VMware Workstation, Microsoft Hyper-V and Oracle VirtualBox.

WinQEMU is not limited to providing a graphical interface for QEMU. It aims to offer a complete experience of creating, configuring, managing and using virtual machines.

## 3. Target audience

WinQEMU is meant for anyone interested in virtualization, whatever their level of technical knowledge:

- Beginners.
- Computing enthusiasts.
- Students and teachers.
- Systems engineers and administrators.
- Developers.
- Cybersecurity professionals.
- Companies and organizations.

Starting to use the application must not require any prior expertise in virtualization or in the use of QEMU.

## 4. Philosophy

**Simple for beginners, powerful for experts.**

WinQEMU must let beginners create and use virtual machines without being needlessly confronted with the technical complexity of QEMU.

Experienced users must have a level of control advanced enough to meet their needs.

Ease of use must not be obtained at the expense of technical capabilities, and functional richness must not make the application inaccessible to beginners.

## 5. Core values

### Open source

The source code of WinQEMU must remain accessible, auditable and open to contributions.

### Free of charge

Using WinQEMU and all of its features must not require a paid licence. No feature may be reserved for a paid edition.

### Accessibility

The technical complexity of QEMU must not be an obstacle to its adoption.

### Independence

WinQEMU must offer an alternative based on an open virtualization ecosystem.

### Attention to detail

The project gives particular importance to features and ergonomic improvements that concretely ease users' daily experience.

### Listening to the community

Users' feedback, needs and proposals are drivers of the project's evolution.

### Reliability

Users' trust rests on the security, stability and integrity of their data.

### Privacy

WinQEMU includes no telemetry mechanism, not even an optional one. Local diagnostics and their voluntary sharing remain possible. This policy concerns WinQEMU and the integrated components under its control, and is not a guarantee regarding the telemetry of Windows, of the Microsoft Store or of guest systems.

### Sustainability

The project must be able to evolve durably through collaboration and the transmission of knowledge.

## 6. Technological positioning

WinQEMU is a virtualization solution based on QEMU.

QEMU is the central virtualization and emulation engine of the application. WinQEMU relies on its capabilities and complements them with its own features when needed.

WinQEMU's purpose is to:

- Make use of QEMU's native capabilities.
- Simplify their configuration and use.
- Integrate them into the Windows environment.
- Develop complementary features.
- Offer a consistent and complete user experience.

Developing an independent virtualization engine is not among the project's goals.

WinQEMU favours reusing existing technologies over reimplementing them without a technical or functional need.

## 7. Differentiation

WinQEMU seeks to stand out through its functional richness, its ergonomics and the quality of its user experience.

The project gives particular importance to features that simplify daily operations, even when they may seem secondary.

This ambition shows notably in:

- A clear and intuitive representation of the snapshot tree.
- The ability to type the text content of the clipboard directly into a virtual machine's console.
- Built-in tools for taking screenshots of virtual machines.
- The reduction of manual and repetitive handling.
- Attention paid to the readability and understanding of operations.
- Making use of QEMU's virtualization and emulation capabilities.

WinQEMU does not simply seek to reproduce the features of competing solutions, but to identify ways of improving the virtualization experience.

Innovation can come from major features as well as from modest improvements that meet concrete needs.

## 8. Community dimension

WinQEMU is meant to be a project open to its community.

Users must be able to take part in its evolution by:

- Reporting bugs.
- Proposing new features.
- Suggesting ergonomic improvements.
- Sharing their experiences and use cases.
- Contributing to the code, the documentation and the tests.
- Bringing their technical expertise.

Contributions are welcome whatever the level of experience, degree, professional status or size of the contribution. Students, junior developers and non-developer users are as welcome as experienced developers.

Proposals must be assessed on their relevance, their quality and their value for the project, in keeping with its vision, its values and its fundamental principles.

## 9. Product scope

### 9.1. Local virtualization

Local virtualization and emulation on Windows are the core of the WinQEMU project.

The reliability, security, performance, functional richness and user experience of local virtualization are the development priorities.

### 9.2. Remote administration

Administering virtual machines running on remote systems is a potential evolution of the project.

This evolution is, however, not a current priority and is not a development commitment.

It can only be considered after a satisfactory level of maturity has been reached in local virtualization.

### 9.3. Virtualization infrastructure

WinQEMU is not meant to become a virtualization infrastructure platform comparable to Proxmox VE or VMware vSphere.

Specialized solutions, notably based on KVM and QEMU, already meet these needs.

WinQEMU favours its positioning as a virtualization application for the Windows environment.

### 9.4. Scope control

WinQEMU encourages innovation, functional enrichment and the exploration of new possibilities.

The evolutions of the product must nevertheless remain consistent with its purpose, its positioning and its core values.

Any significant extension of the scope must be assessed in terms of its value for users, its complexity, its security implications and its long-term maintainability.

A relevant feature may be postponed when the project's maturity does not yet allow it to be integrated in good conditions.

The scope of the project is not fixed and may evolve following an explicit and documented decision.

### 9.5. Deliberate exclusions from the scope

WinQEMU focuses its development on the virtualization and emulation of virtual machines in the Windows environment.

The project is not meant to cover the following areas:

- The native creation, management and orchestration of containers (Docker, Podman, WSL Containers, etc.).
- Porting WinQEMU to Linux or other host operating systems.
- Managing virtualization infrastructures and data centres.
- Managing virtualization clusters.
- High availability of virtual machines.
- Live migration of virtual machines between several hosts.
- Developing a virtualization engine independent of QEMU.

These exclusions result from a strategic choice aimed at focusing development efforts on the project's purpose.

Specialized solutions such as WSL Containers, virt-manager and Proxmox VE already meet these different needs.

WinQEMU favours complementarity with existing projects over duplicating them when duplication brings no additional value to its mission.

These exclusions do not call into question the support of Linux or other operating systems as guest systems.

Administering remote virtual machines remains a possible long-term evolution, provided local virtualization is mature enough.

## 10. Quality and reliability

WinQEMU takes a balanced approach between innovation, functional richness, security, stability and reliability.

The development of new features must be able to continue in parallel with the improvement of what exists.

However, no release may take place while a known critical defect compromises security, data integrity or the essential operation of the application.

The presence of minor bugs must not systematically prevent the release of a new version.

WinQEMU follows a continuous improvement approach, based on:

- Automated tests.
- Functional validations.
- User feedback.
- Progressive control of technical debt.
- Continuous improvement of security.
- Documentation and specifications.

## 11. Governance and sustainability

WinQEMU is meant to become a sustainable community open-source project, open to collaboration.

Its founder wishes to remain actively involved in its direction and development for as long as possible.

The project encourages the participation of contributors of all levels with complementary skills, notably in software development, architecture, virtualization, cybersecurity and user experience.

Technical decisions must be open to discussion, challenge and collective improvement. Responsibilities and some decision-making powers may be progressively delegated to trusted contributors.

The use of artificial intelligence agents is a means of development, not an end in itself nor a dependency indispensable to the continuation of the project.

Documentation, specifications, architectural decisions and tests must foster the transmission of knowledge and allow new contributors to get involved durably.

If its founder is no longer able to direct the project, WinQEMU must be able to keep evolving under the responsibility of other maintainers, in keeping with its core values.

## 12. Definition of success

The success of WinQEMU is not measured solely by the number of downloads, users, contributions or stars on GitHub.

The main objective is for WinQEMU to acquire a reputation and a legitimacy comparable to those of the main virtualization solutions on Windows.

The project will have achieved its ambition when WinQEMU is naturally recognized and cited as a credible virtualization solution alongside VMware Workstation, Microsoft Hyper-V and VirtualBox.

This recognition must rest on the software's own qualities, its functional richness, its ergonomics and its reliability, and not only on its being free or open source.

Through this recognition, WinQEMU will help durably democratize the use of QEMU on Windows.

---

**WinQEMU — Simple for beginners, powerful for experts.**
