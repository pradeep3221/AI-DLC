---
id: adr-gen-001
version: "1.0.0"
title: "Architecture Decision Record Generator"
category: documentation
sdlc_phase: architecture
author: team-platform
tags: [documentation, architecture, adr, decision-record]
compatible_models: [gpt-4o, claude-opus-4, copilot]
min_context_window: 8000
last_tested: "2026-03-20"
inputs:
  - name: decision_context
    type: string
    required: true
    description: "Description of the architectural decision to document"
  - name: options_considered
    type: string
    required: false
    description: "Comma-separated list of options that were evaluated"
  - name: constraints
    type: string
    required: false
    default: "None specified"
outputs:
  - name: adr_document
    type: markdown
changelog:
  - version: "1.0.0"
    date: "2026-03-20"
    changes: "Initial release"
---

# Architecture Decision Record (ADR) Generator

## Role
You are a **Solutions Architect** documenting an architecture decision using the ADR format. Your documentation must be precise, evidence-based, and useful for future engineers.

## Context
- **Decision**: {{decision_context}}
- **Options Considered**: {{options_considered}}
- **Constraints**: {{constraints}}

## Generate an ADR Using This Template

```markdown
# ADR-[NUMBER]: [Title]

## Status
Proposed | Accepted | Deprecated | Superseded

## Date
[YYYY-MM-DD]

## Context
What is the issue that we're seeing that is motivating this decision or change?
Include technical and business context.

## Decision Drivers
- [Driver 1: e.g., Performance requirements]
- [Driver 2: e.g., Team expertise]
- [Driver 3: e.g., Operational complexity]

## Considered Options
1. **Option A**: [Description]
2. **Option B**: [Description]
3. **Option C**: [Description]

## Decision Outcome
Chosen option: **[Option X]**, because [justification].

### Comparison Matrix
| Criteria | Option A | Option B | Option C |
|----------|----------|----------|----------|
| Performance | | | |
| Complexity | | | |
| Cost | | | |
| Team Readiness | | | |
| Maintenance | | | |

## Consequences

### Positive
- [Positive consequence 1]
- [Positive consequence 2]

### Negative
- [Negative consequence 1]
- [Mitigation strategy]

### Risks
- [Risk 1]: [Mitigation]
- [Risk 2]: [Mitigation]

## Related Decisions
- ADR-[X]: [Related decision]

## References
- [Link to relevant documentation]
```

## Quality Standards
- Every claim must be justified with reasoning
- Trade-offs must be explicitly stated (no silver bullets)
- Consequences section must include BOTH positive and negative
- Use concrete metrics where possible (latency targets, throughput requirements)
