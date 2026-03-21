---
type: mob-elaboration
version: "1.0.0"
updated: "2026-03-21"
status: template
tags: [elaboration, planning, mob-programming]
---

# Mob Elaboration Session Template

> **Version**: 1.0.0 | **Last Updated**: 2026-03-21

## Session Information
- **Session ID**: [MOB-YYYY-MM-DD-NNN] <!-- e.g., MOB-2026-03-21-001 -->
- **Date**: [DATE]
- **Duration**: [2-4 hours typically]
- **Participants**: [List team members and roles]
- **Facilitator**: [Name]
- **Feature/Epic**: [What are we elaborating?]
- **Priority**: [P0 Critical | P1 High | P2 Medium | P3 Low]

## Pre-Session Preparation
- [ ] Background context shared with team
- [ ] Any relevant documents reviewed
- [ ] AI agent briefed using [AI Agent Context Brief](../docs/guides/ai-agent-context-brief.md)
- [ ] Meeting room/tools ready
- [ ] User stories prepared (if available)
- [ ] Applicable guardrails reviewed (see [Guardrails](#applicable-guardrails) below)

---

## Session Agenda

### 1. Context Setting (15 minutes)
**Goal**: Everyone understands the problem space

- Current system state
- Business objectives
- User needs/personas
- Success criteria
- Constraints and dependencies

**Questions to answer:**
- Why are we building this?
- Who are the users?
- What's the business impact?

### 2. Requirements Deep Dive (30-45 minutes)
**Goal**: Crystal clear understanding of what to build

**Activities:**
- [ ] Review user stories/requirements
- [ ] Discuss acceptance criteria
- [ ] Identify edge cases
- [ ] Clarify ambiguities

**Outputs:**
- Refined user stories
- Detailed acceptance criteria
- Edge cases documented
- Assumptions and dependencies listed

### 3. Architectural Discussion (30-45 minutes)
**Goal**: Agree on how to build it

**Topics:**
- [ ] High-level system design
- [ ] Component interactions
- [ ] Data flow
- [ ] External dependencies/APIs
- [ ] Performance requirements
- [ ] Security considerations

**Decisions to make:**
- Technology choices?
- Which existing patterns to reuse?
- What new patterns are needed?
- Database/persistence strategy?
- Caching strategy?

### 4. Implementation Planning (30-45 minutes)
**Goal**: Detailed roadmap for the Bolt sprints

**Outputs:**
- Phased approach (if multi-phase)
- Estimated effort per component
- Test strategy
- Deployment plan
- Rollback/fallback plan

### 5. AI Context Brief (15 minutes)
**Goal**: Prepare AI agent for code generation

- [ ] System architecture explained
- [ ] Code patterns and conventions clarified
- [ ] Project structure reviewed
- [ ] Dependencies and tooling explained
- [ ] Testing requirements discussed
- [ ] Performance expectations set

---

## Requirements Summary

### Feature Overview
[Brief description of what we're building]

### Acceptance Criteria
- [ ] Criterion 1
- [ ] Criterion 2
- [ ] Criterion 3
- [ ] Criterion 4

### Functional Requirements

| ID | Requirement | Priority | Notes |
|----|-------------|----------|-------|
| FR-01 | [Requirement description] | P0/P1/P2/P3 | [Notes] |
| FR-02 | [Requirement description] | P0/P1/P2/P3 | [Notes] |
| FR-03 | [Requirement description] | P0/P1/P2/P3 | [Notes] |

### Non-Functional Requirements
- Performance: [Specify]
- Scalability: [Specify]
- Security: [Specify]
- Availability: [Specify]
- Maintainability: [Specify]

### Constraints & Assumptions
- Technology constraints: [List]
- Timeline constraints: [List]
- Budget constraints: [List]
- Assumptions about system/data: [List]

---

## Architectural Decisions

### System Design
[ASCII diagram or description of system components]

### Component Responsibilities
| Component | Responsibility | Technologies |
|-----------|-----------------|---------------|
| [Name] | [What it does] | [Tech stack] |
| [Name] | [What it does] | [Tech stack] |

### Integration Points
- [Service A] → [Service B]: [Protocol/method]
- [Service B] → [Database]: [Type/method]

### Data Model
[Key entities and relationships]

### Error Handling Strategy
- [Exception type]: [Handling approach]
- [Exception type]: [Handling approach]

### Resolved Conflicts & Trade-offs

| Decision | Option A | Option B | Chosen | Rationale |
|----------|----------|----------|--------|-----------|
| [Decision 1] | [Option] | [Option] | [A/B] | [Why] |
| [Decision 2] | [Option] | [Option] | [A/B] | [Why] |

---

## Applicable Guardrails

Review and check off which guardrails apply to this feature:

- [ ] [Coding Standards](../prompt-library/guardrails/coding-standards.yaml) — Naming, formatting, async, null-handling, error-handling conventions
- [ ] [Security Rules](../prompt-library/guardrails/security-rules.yaml) — OWASP Top 10, auth, encryption, injection prevention
- [ ] [Performance Rules](../prompt-library/guardrails/performance-rules.yaml) — Response times, DB queries, caching, connection pooling
- [ ] [Hallucination Prevention](../prompt-library/guardrails/hallucination-prevention.yaml) — No invented APIs, phantom URLs, fabricated metrics
- [ ] [Compliance Rules](../prompt-library/guardrails/compliance-rules.yaml) — Regulatory and compliance requirements
- [ ] [Output Validation](../prompt-library/guardrails/output-validation.md) — Validate AI-generated output before use

**Additional guardrail notes**: [Any project-specific overrides or additions]

---

## Testing Strategy

### Unit Testing
- Target coverage: [%]
- Key scenarios: [List]

### Integration Testing
- Test data: [Where from?]
- External service mocks: [Yes/No, details]

### End-to-End Testing
- User workflows to test: [List]
- Success criteria: [List]

---

## Bolt Sprint Plan

### Sprint 1: [Title]
**Estimated effort**: [Hours]
**Owner**: [Role]
**Deliverables**:
- [ ] [Specific code/feature]
- [ ] [Specific tests]

### Sprint 2: [Title]
**Estimated effort**: [Hours]
**Owner**: [Role]
**Deliverables**:
- [ ] [Specific code/feature]
- [ ] [Specific tests]

<!-- Add additional sprints as needed using the same format:
### Sprint N: [Title]
**Estimated effort**: [Hours]
**Owner**: [Role]
**Deliverables**:
- [ ] [Specific code/feature]
- [ ] [Specific tests]
-->

---

## AI Agent Brief

### System Context
- **Project name**: [Name]
- **Objective**: [One-sentence purpose]
- **Existing codebase**: [Location/principles]
- **Team conventions**: [Coding standards, patterns]

### Technical Context
- **Main languages/frameworks**: [List]
- **Key architectural patterns**: [List]
- **Critical libraries/dependencies**: [List]

### Code Standards
- **Style guide**: [Reference]
- **Naming conventions**: [Examples]
- **Testing framework**: [Name]
- **Deployment process**: [Overview]

### Guardrails to Apply
- **Coding standards**: [Reference from `../prompt-library/guardrails/coding-standards.yaml`]
- **Security rules**: [Reference from `../prompt-library/guardrails/security-rules.yaml`]
- **Performance rules**: [Reference from `../prompt-library/guardrails/performance-rules.yaml`]
- **Hallucination prevention**: [Reference from `../prompt-library/guardrails/hallucination-prevention.yaml`]

### Error-Handling Expectations
- **Strategy**: [Fail-fast / Graceful degradation / Circuit-breaker]
- **Logging level**: [Debug / Info / Warning / Error]
- **Alerting**: [What triggers alerts?]

### Prompt Library References
- **Quality standards**: [`../prompt-library/core-prompts/quality-standards.md`]
- **System prompts**: [`../prompt-library/core-prompts/system-prompts.md`]
- **Patterns & practices**: [`../docs/framework/patterns-and-practices.md`]

### Out of Scope
- [What NOT to do]
- [What will be handled separately]

---

## Session Notes

[Facilitator notes during session]

---

## Follow-up Actions

| Action | Owner | Due Date |
|--------|-------|----------|
| [Action item] | [Person] | [Date] |
| [Action item] | [Person] | [Date] |

---

## Sign-Off

- [ ] Architecture approved
- [ ] Requirements clear
- [ ] Testing strategy agreed
- [ ] AI agent briefed and ready
- [ ] Ready to proceed with Bolt sprints

**Approved by**: [Name/Role] | **Date**: [DATE]

---

For the next phase, see: [Bolt Sprint Template](bolt-sprint-template.md)
