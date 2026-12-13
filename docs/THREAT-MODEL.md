# WinQEMU — Threat model

**Version:** 1.0  
**Status:** Validated by the maintainer; initial version  
**Reference documents:** `VISION.md`, `PRINCIPLES.md` (v1.0)  
**Reference assessment:** audit of 11 December 2026, commit `4f9b3a7`

## Preamble

This model defines WinQEMU's trust boundaries, the assets to protect, the threats taken into account and the limits of WinQEMU's responsibility. It describes the project's security objectives, not a certification of compliance of the current application.

WinQEMU is a local virtualization and emulation application on Windows based on QEMU. The model covers the host, the guest systems, their integration mechanisms, external files, networks, and the development and distribution chain. Remote administration, a possible future evolution, will require a revision of the model before it is introduced. Infrastructure orchestration and specialized malware containment are outside the product's purpose.

Security must be built into the design. Beginners must enjoy a comfortable experience without being forced to master the technical mechanisms that protect them. The fundamental requirements apply to all configuration profiles.

## Assets and trust boundaries

| Asset | Property to preserve |
|---|---|
| Windows host and local resources | Integrity, confidentiality, respect of permissions |
| Virtual machines, disks, snapshots, clones and descriptors | Integrity, confidentiality, availability and dependencies |
| Secrets, passwords and keys | Confidentiality and authorized access |
| Guest systems and accounts | Respect of privilege boundaries |
| Clipboard, transfers and shared folders | Exchanges limited to authorized resources and systems |
| Control and integration channels | Authorized access, integrity of communications |
| Virtual networks and external connections | Respect of the chosen configuration and isolation |
| Code, dependencies, build and distribution | Authenticity, integrity and control of access |

Main boundaries: between the host's accounts and processes; between WinQEMU, QEMU and each guest; between guests; between the users of a same guest; between the application and external files; between virtual and physical networks; between the repository, the dependencies, the build and the distribution.

The authorized user of the host may administer their VMs within the limits of their permissions. Other accounts, processes, guests, external data and networks receive no implicit trust. QEMU, Windows, WHPX and the hardware components take part in isolation but are not an absolute guarantee.

## 1. Trust in guest systems

### Trust assumption

Every guest system run by WinQEMU must be considered potentially compromised, regardless of its origin, its operating system or its intended use.

Data and communications coming from a guest system must receive no implicit trust. Integration features must be designed with this assumption in mind.

WinQEMU must seek to preserve the isolation of guest systems, to limit unauthorized access to the host's resources and to prevent unwanted interactions between virtual machines.

WinQEMU does not, however, claim to be a specialized solution for containing or analysing malware. The level of isolation also depends on the guarantees and limitations of QEMU, Windows and the hardware virtualization mechanisms.

### Virtual machine isolation profiles

**Standard profile.** It favours a comfortable user experience that works immediately. Common integration mechanisms, notably the clipboard and drag and drop, are enabled by default, subject to compliance with the security requirements. Sensitive or extended access to the host's resources, notably the sharing of local folders, requires explicit configuration. Exchanges must not be propagated indiscriminately to other guests.

**Reinforced isolation profile.** WinQEMU must offer a simple action to reinforce the isolation of a VM by disabling the sensitive integration mechanisms. The user must be able to identify the disabled features and understand the consequences of the configuration. The precise settings, notably those for the network, the guest tools, physical devices and the clipboard, will be defined in a dedicated functional specification.

This profile reduces the attack surface; it is not an absolute guarantee of malware containment. It does not replace the securing of the standard profile and of WinQEMU's components.

## 2. Trust in the host system

### Authorized users

A Windows user must be able to administer the virtual machines and resources for which they have the necessary permissions.

### Other users of the host system

Other non-privileged Windows accounts must be considered potentially hostile. WinQEMU must prevent unauthorized access to the configurations, virtual disks, secrets and communication channels of the VMs, within the limits of the permissions of the file system and the operating system.

### Local processes

Local processes must receive no implicit trust. Communication over a loopback address is not by itself a guarantee of security.

QEMU's control channels and WinQEMU's communication mechanisms must be protected against unauthorized access and interference.

### Processes running under a shared identity

WinQEMU must limit the risks posed by malicious processes running under the same Windows account as the application. Complete isolation between processes with the same privileges and permissions cannot, however, be guaranteed.

### Administrators and host compromise

Protection against a malicious Windows administrator, an attacker with SYSTEM privileges or a compromise of the Windows kernel is not part of WinQEMU's security guarantees. The security of the VMs also depends on the integrity of the host.

### WinQEMU's privileges

WinQEMU must run with the privileges of a standard user whenever possible. Operations requiring elevation must be limited, justified and explicitly identified.

## 3. Trust in external files

### No implicit trust

Files coming from external sources must be considered potentially malicious, regardless of their format or origin. This includes `.wqvm`, `.vmx`, `.vbox` and `.ovf` descriptors, `.ova` archives, disk images and ISO images.

### Validation of configurations

WinQEMU must validate external configurations before using them, notably the parameters passed to QEMU, the paths, the dependencies between disk images, the references to external resources, the permissions needed and the compatibility of configurations.

### Protection of the host's resources

An imported configuration must not give implicit access to host resources that have not been explicitly authorized. Legitimate external references must be identified and subjected to an appropriate authorization.

### Custom QEMU arguments

WinQEMU must preserve the ability for experienced users to customize the arguments passed to QEMU. However, custom arguments coming from an external configuration must not be executed without the user's explicit validation. The risks of bypassing the protections must be clearly indicated.

### Protection against malformed data

WinQEMU must handle invalid, incomplete or malformed files without compromising the security of the application, the stability of the host or the integrity of existing virtual machines.

## 4. Internal security of guest systems

### Respect of security boundaries

WinQEMU must respect the security mechanisms and privilege boundaries of the guest operating systems. Integration features must not allow a user to bypass the restrictions imposed by their system.

### Non-privileged users

Non-privileged users of a guest are potentially hostile actors. WinQEMU's components running in guests must not allow unauthorized privilege escalation, access to protected files, unauthorized execution of privileged commands, unauthorized modification of system files, or access to other users' data without authorization.

### Privileged components

Guest tools and services must run with the minimum level of privileges needed. When running as root, SYSTEM or administrator is indispensable, the data, commands and resources handled must be subject to suitable validation.

### Respect of native protections

WinQEMU must favour compatibility with the guests' native security mechanisms, notably file system permissions, access controls, SELinux and the other protection mechanisms available. Any exception must be justified, documented and reported to the user.

### Legitimate administration and limits

Protections must not prevent the authorized user of the host from deliberately administering their VMs. Legitimate administration should be distinguished from privilege bypasses initiated by unauthorized users.

WinQEMU does not guarantee the intrinsic security of guest systems or of the software installed in them. It must, however, take care not to introduce new vulnerabilities through its own features and integration mechanisms.

## 5. Network security and privacy

### Default network configuration

WinQEMU must favour a configuration that lets VMs reach the Internet without automatically exposing their services to external networks. Incoming connections and port forwarding must result from a deliberate configuration by the user.

### Network isolation

Communications between VMs must respect the configuration of the virtual networks and the isolation boundaries chosen by the user. Enabling an external network must be deliberate.

### Protection of administration channels

The control and administration channels of WinQEMU and QEMU must be protected against unauthorized network access.

### Respect of the firewall

WinQEMU must limit its changes to the Windows firewall to the rules strictly necessary for its operation. Existing rules must not be deleted or modified without explicit authorization.

### Complete absence of telemetry

WinQEMU must include no telemetry mechanism, not even an optional one.

The application must not collect for telemetry purposes nor automatically transmit usage statistics, information about the VMs or the hardware, user or hardware identifiers, performance statistics, error or crash reports, or data about usage habits.

This requirement also applies to the integrated dependencies and the third-party services used by WinQEMU. It is not a guarantee regarding the telemetry of Windows, of the Microsoft Store or of guest systems.

### Local diagnostics

WinQEMU may generate logs and diagnostic reports kept locally. Their transmission must result from a voluntary action of the user. Reports intended to be shared must limit the exposure of personal and sensitive information.

### Transparency of communications

The network communications initiated by WinQEMU must meet a legitimate and documented functional need. No communication for advertising, statistical or user-profiling purposes may be built into the application.

## 6. Software supply chain security

### Control of dependencies

WinQEMU must limit its external dependencies to components that bring a justified technical or functional value. Every new dependency must be assessed in terms of its necessity, its security, its licence, its maintainability, its compatibility with the project's values and its impact on privacy.

QEMU is indispensable. TAP-Windows, Npcap and the WinUSB mechanisms needed for USB redirection are tied to particular features. Platform, build and guest integration dependencies must also be taken into account. The precise versions and arrangements belong to the technical documentation.

### Optional dependencies

The absence of an optional dependency must not prevent the use of the features that do not depend on it. WinQEMU must identify missing dependencies and guide the user in installing them when necessary.

### Origin, integrity and versions

Dependencies must come from identified and trustworthy sources. Their authenticity and integrity must be verified when the necessary mechanisms are available.

The versions used for builds and test campaigns must be identifiable and reproducible. Their updates must be subject to compatibility and security checks.

### Security of development and distribution

Access to the repository, to build secrets and to release mechanisms must follow the principle of least privilege. Build and distribution mechanisms must be protected against unauthorized changes.

Official versions must be distributed through identified channels and allow their authenticity and integrity to be verified. Human contributions and AI-generated changes are subject to the validation checks provided for in `PRINCIPLES.md`.

### Vulnerabilities and privacy

Vulnerabilities in dependencies must be assessed when they are identified, according to their real impact on the application, in accordance with section 8. Introducing a dependency must not bypass the no-telemetry policy.

## 7. Vulnerability management and disclosure

### Confidential reporting

WinQEMU must offer a channel for reporting vulnerabilities confidentially. The procedure must be publicly documented in a `SECURITY.md` file.

### Assessment and priority handling

Reported vulnerabilities must be assessed according to their severity, their exploitability, their consequences, the features and versions concerned, and the available protection or workaround measures.

Critical vulnerabilities must be handled with priority over functional evolutions. A known critical vulnerability affecting WinQEMU must prevent the release of a version that would remain affected. For external vulnerabilities, applicability and the possible mitigations must be assessed in accordance with section 8.

### Coordinated disclosure and transparency

WinQEMU favours a responsible and coordinated disclosure policy. Public communication must take into account the availability of fixes, of protection measures and the risks for users.

The project must not deliberately conceal the existence of vulnerabilities affecting its users. Security advisories must state the versions concerned, the potential consequences and the available corrective measures.

### Recognition and non-regression

People who took part in identifying or fixing a vulnerability must be able to be publicly acknowledged with their consent. Every fix must, when technically possible, come with non-regression tests.

## 8. Responsibilities and residual risks

### Security of external dependencies

WinQEMU relies on components whose development it does not directly control, notably QEMU, Windows, WHPX and the drivers needed for certain features. WinQEMU must take care to use these components in accordance with their security recommendations and technical constraints.

### Handling of external vulnerabilities

WinQEMU is not meant to maintain an exhaustive database of the vulnerabilities of its dependencies. The application must not depend on a permanent CVE monitoring or classification mechanism to operate. No automatic blocking based on a catalogue of vulnerable versions is required.

When a significant external vulnerability directly affecting WinQEMU or its users is identified, the project may publish a security advisory, recommend an update, document a workaround or exceptionally adapt its implementation to reduce the risk.

This policy does not exempt the project from handling the applicable vulnerabilities that are identified, nor from complying with the project's release conditions. It does not forbid compatibility checks or exceptional measures justified by a concrete risk.

### User's responsibility

The user remains responsible for keeping up to date the host system, the guest systems and the dependencies installed independently of WinQEMU. WinQEMU must provide the information needed to identify the versions used, without claiming to guarantee that they are free of vulnerabilities.

### Residual risks

WinQEMU cannot guarantee absolute protection against unknown vulnerabilities in its dependencies, the compromise of the host system, its malicious administrators, hardware vulnerabilities, the intrinsic vulnerabilities of guests, and attacks that go beyond the isolation guarantees of the technologies used.

### Proportionality of security mechanisms

Security mechanisms must provide real and durable protection. A mechanism whose maintenance cannot reasonably be ensured must not be presented as a security guarantee. Its limits must be documented.

## Appendix A — Summary of threats and limits

| ID | Threat | Position |
|---|---|---|
| TM-01 | Other non-privileged Windows account | Protection expected within the limits of the host's permissions (§2) |
| TM-02 | Malicious local process | Protection of the channels; limited protection under the same identity (§2) |
| TM-03 | Non-privileged guest user | Preservation of privilege boundaries (§4) |
| TM-04 | Compromised guest system | Protection of the integration mechanisms expected; isolation dependent on the underlying technologies (§1) |
| TM-05 | Malicious or malformed external file | Validation and control of access to resources (§3) |
| TM-06 | Network attacker | Protection of the channels and respect of the network configuration (§5) |
| TM-07 | Compromised or vulnerable dependency | Prevention, assessment and risk reduction (§6, §8) |
| TM-08 | Malicious contribution or compromised development account | Prevention and risk reduction (§6) |
| TM-09 | Vulnerability introduced unintentionally by an AI agent or a contributor | Review, tests and validation (§6, §7) |

A malicious host administrator, a compromised host kernel and unknown platform vulnerabilities fall under the limits and residual risks defined in section 8. The reinforced isolation profile does not turn WinQEMU into a specialized sandbox.

## Appendix B — Mapping to the initial audit (informative)

The references below come from the assessment of 11 December 2026. They are neither an independent re-assessment nor a statement that the findings are still present. The `security/unix-socket-channels` branch was outside the scope of that audit; its effectiveness and possible merge must be checked separately.

| Audit findings | Direction in the model |
|---|---|
| A-03, A-20 | Protection of local channels and of access to them (§2, §5) |
| A-04, A-21, A-25 | Validation of imports, paths and parameters (§3) |
| A-07, A-08, A-09, A-31, A-32, A-33, A-37 | Respect of guest privileges and protections (§4) |
| A-10, A-23, A-24 | Untrusted guest data and robustness of the interfaces (§1) |
| A-17 | No unintended propagation of data between VMs (§1, §5) |
| A-22 | Respect of existing firewall rules (§5) |
| A-01, A-38, A-41 | Reliability of validations and control of the delivery chain (§6, `PRINCIPLES.md`) |

The acceptance criteria, technical measures, security tests and correction priorities must be defined in the specifications and in the gap register. This version does not prescribe any particular implementation solution or correction schedule.
