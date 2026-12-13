<!--
Template for an Architecture Decision Record (P-SPEC-009). Copy it to docs/adr/ADR-<NNNN>-<short-name>.md, fill it in
and remove these comments. One decision per record. An accepted ADR is not rewritten: a later decision supersedes it
with a new ADR, and its status points to that one.

Identifier (decided by the maintainer): ADR-<NNNN>, numbered in order, stable, never reused.

Links start with "/" (the repository root), so they work from any folder.
-->

# ADR-<NNNN> — <Decision, stated as a short sentence>

| | |
|---|---|
| **Identifier** | ADR-<NNNN> |
| **Status** | Proposed / Accepted / Superseded by ADR-… / Deprecated |
| **Date** | YYYY-MM-DD |
| **Decided by** | <maintainer>, in <pull request> |
| **Requirements** | P-…, TM-…, SPEC-…-R… |
| **Related** | ADR-…, GAP-… |

## Summary

The decision and its main consequences in a few sentences, in terms a maintainer without deep development expertise
can follow (P-ARCH-009).

## Context

The problem to solve, the forces at play (technical constraints, platform limits, user needs, security) and the facts
that matter, with their sources. Separate what was verified from what is assumed (P-AI-003).

## Decision

What is decided, precisely enough to be applied and checked.

## Alternatives considered

| Alternative | Why it was not chosen |
|---|---|
| … | … |

## Consequences

- **Benefits**: …
- **Costs and drawbacks**: …
- **Security**: effect on the trust boundaries and threats of the [threat model](/docs/THREAT-MODEL.md).
- **Data and compatibility**: effect on existing machines, descriptors and settings; migration needed (P-COMPAT-002,
  P-COMPAT-003).
- **Reversibility**: what undoing the decision would take (P-DEV-009).

## Validation

How the decision is shown to hold: tests, manual checks, or a measurement. What would make it worth revisiting.

## References

Specifications, issues, pull requests, external documentation.
