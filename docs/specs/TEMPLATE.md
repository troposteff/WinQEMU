<!--
Template for a WinQEMU specification. Copy it to docs/specs/<domain>/<SPEC-ID>-<short-name>.md, for example
docs/specs/snapshots/SPEC-SNAPSHOTS-001-live-snapshots.md, fill it in and remove these comments.

Keep it proportionate (P-SPEC-003): a simple change can have two or three requirements, one table for criteria and
checks, and "None" in the sections that do not apply.

Identifiers (decided by the maintainer, stable, never reused, even for a withdrawn requirement):
- specification: SPEC-<DOMAIN>-<NNN>, <DOMAIN> being the folder name in capitals, for example SPEC-SNAPSHOTS-001;
- requirement:   <SPEC-ID>-R<NN>, for example SPEC-SNAPSHOTS-001-R03.

Links start with "/" (the repository root), so they work from any folder.
-->

# SPEC-<DOMAIN>-<NNN> — <Title>

| | |
|---|---|
| **Identifier** | SPEC-<DOMAIN>-<NNN> |
| **Version** | 0.1 |
| **Status** | Draft / Validated / Superseded by SPEC-… / Withdrawn |
| **Domain** | <folder name> |
| **Validated by** | <maintainer>, in <pull request> (once validated) |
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

| ID | Requirement | Principles, threats | Implemented in |
|---|---|---|---|
| SPEC-<DOMAIN>-<NNN>-R01 | WinQEMU must … | P-…, TM-… | (component or class, once implemented) |
| SPEC-<DOMAIN>-<NNN>-R02 | … | P-… | |

## 4. Related principles

The [principles](/docs/PRINCIPLES.md) this specification applies, and how. Note any tension between principles and
how it is resolved; a conflict with a principle or the threat model is submitted to the maintainer, not settled here
(P-SPEC-002).

- P-… : …

## 5. Threats and security constraints

The threats of the [threat model](/docs/THREAT-MODEL.md) that concern this behaviour (`TM-…`), the trust boundaries it
crosses, the untrusted inputs it handles (guest data, imported files, local channels) and the constraints that follow.
Never describe a vulnerability that is not fixed and disclosed: see [`SECURITY.md`](/SECURITY.md).

- TM-… : …

## 6. Acceptance criteria and verification

Each requirement has at least one criterion, and each criterion says how it is verified, so that a requirement can be
followed to its tests (P-SPEC-007). Criterion numbers (`AC1`, `AC2`…) are local to this specification; in the tables,
`R01` is short for the full identifier `SPEC-<DOMAIN>-<NNN>-R01`, which is used everywhere outside this document.

| Criterion | Requirements | Verified by |
|---|---|---|
| AC1. Given …, when …, then … | R01 | test `ClassName.Method_name` |
| AC2. Given …, when …, then … | R01, R02 | manual check (section 7) |

A test that verifies a criterion names the requirement in a comment (`// SPEC-<DOMAIN>-<NNN>-R01`), so that searching
for the identifier finds it.

## 7. Validation strategy

How the criteria are verified (P-TEST-005, P-TEST-006, P-TEST-008):

- **Automated tests**: which ones, which prerequisites (QEMU, guest tools…), and what makes them fail if the behaviour
  regresses.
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
