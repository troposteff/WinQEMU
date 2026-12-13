# Specifications

Specifications define WinQEMU's expected behaviours (P-SPEC-001). They rank below the [vision](../VISION.md), the
[principles](../PRINCIPLES.md) and the [threat model](../THREAT-MODEL.md), and above the architecture decisions
([`docs/adr/`](../adr/)) and the code (P-SPEC-002).

## Organization

One folder per functional domain, created when its first specification is written:

| Folder | Domain |
|---|---|
| `virtual-machines` | Library, creation, life cycle, hardware, templates |
| `storage` | Disks, `qemu-img`, compaction, encryption |
| `snapshots` | Offline, live and memory snapshots, the snapshot tree, clones |
| `networking` | NAT, virtual networks, access from the network, USB passthrough |
| `security` | Channels, secrets, isolation profiles, elevation |
| `guest-integration` | Guest tools, clipboard, shared folders, file transfers, display |
| `console` | Embedded console, keyboard, pointer, capture, typing the clipboard |
| `import-export` | VMware, VirtualBox, Hyper-V, OVF import; OVA export |
| `unattended-installation` | Unattended Windows and Linux installations |
| `user-interface` | Windows, dialogs, languages, accessibility |
| `distribution` | Packaging, Store, releases, updates |

The list can grow by a decision of the maintainer.

## Rules

- Start from [`TEMPLATE.md`](TEMPLATE.md). Its level of detail is proportionate to the change (P-SPEC-003): a simple
  change gets a short specification.
- **A new feature or a deliberate change of behaviour needs a specification validated beforehand** (P-SPEC-004).
  A fix that complies with existing requirements, or an internal refactoring, does not.
- A specification is validated by the maintainer, through the pull request that adds or changes it (P-SPEC-011).
- The current behaviour of the code is not automatically a requirement (P-SPEC-005). Writing down an existing feature
  means deciding what it should do; any divergence from the code goes into the [gap register](../GAP-REGISTER.md).
- Existing features are specified progressively, security and data integrity first. There is no plan to specify them
  all at once.
- Each requirement has its own identifier, so that pull requests, ADRs and tests can cite it (P-SPEC-007).
