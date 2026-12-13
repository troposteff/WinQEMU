<!--
Template for a WinQEMU specification. Copy it to docs/specs/<domain>/<SPEC-ID>-<short-name>.md, fill it in and remove
these comments. Keep it proportionate (P-SPEC-003): a section with nothing to say gets "None", not filler.

Identifiers (proposed convention, to be confirmed by the maintainer):
- specification: SPEC-<DOMAIN>-<NNN>, for example SPEC-SNAPSHOTS-001, <DOMAIN> being the folder name in capitals;
- requirement:   <SPEC-ID>-R<NN>, for example SPEC-SNAPSHOTS-001-R03.
Identifiers are never reused, even for a withdrawn requirement.
-->

# SPEC-<DOMAIN>-<NNN> — <Title>

| | |
|---|---|
| **Identifier** | SPEC-<DOMAIN>-<NNN> |
| **Version** | 0.1 |
| **Status** | Draft / Validated / Superseded by SPEC-… / Withdrawn |
| **Domain** | <folder name> |
| **Validated by** | <maintainer>, in #<pull request> (once validated) |
| **Related** | ADR-…, GAP-…, other specifications |

## 1. Objective

What this specification is for, and for whom, in a few sentences. The user need comes before the solution.

## 2. Scope

**In scope**

- …

**Out of scope**

- … (and why, when it is not obvious)

## 3. Requirements

Each requirement is one verifiable statement, with its own identifier. Use **must** for an obligation, **must not**
for a prohibition, **should** for a recommendation and **may** for an option.

| ID | Requirement | Principles |
|---|---|---|
| SPEC-<DOMAIN>-<NNN>-R01 | WinQEMU must … | P-… |
| SPEC-<DOMAIN>-<NNN>-R02 | … | P-… |

## 4. Related principles

The principles this specification applies, and how. Note any tension between principles and how it is resolved; a
conflict with a principle or the threat model is submitted to the maintainer, not settled here (P-SPEC-002).

- P-… : …

## 5. Threats and security constraints

The threats of the [threat model](../THREAT-MODEL.md) that concern this behaviour (`TM-…`), the trust boundaries it
crosses, the untrusted inputs it handles (guest data, imported files, local channels) and the constraints that follow.
Do not describe an unfixed vulnerability here: see [`SECURITY.md`](../../SECURITY.md).

- TM-… : …

## 6. Acceptance criteria

Observable criteria, each tied to one or more requirements. Prefer "given / when / then".

| Criterion | Requirements | Check |
|---|---|---|
| Given …, when …, then … | R01 | automated / manual |

## 7. Validation strategy

How each criterion is verified (P-TEST-005, P-TEST-006, P-TEST-008):

- **Automated tests**: which tests, which prerequisites (QEMU, guest tools…), and what makes them fail if the
  behaviour regresses.
- **Manual checks**: the procedure, the guest systems and the expected result, written so that someone else can redo
  it.
- **Not verified**: what cannot be checked, and why.

## 8. Residual risks

What remains possible once the requirements are met, its consequences, and why it is accepted (P-SEC-011). Limits
that depend on QEMU, Windows, WHPX or the guest systems.

## 9. History

| Version | Date | Change | Pull request |
|---|---|---|---|
| 0.1 | YYYY-MM-DD | First draft | — |
