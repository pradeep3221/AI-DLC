# Mob Elaboration Session Template

## Session Information
- **Date**: [DATE]
- **Duration**: [2-4 hours typically]
- **Participants**: [List team members and roles]
- **Facilitator**: [Name]
- **Feature/Epic**: [What are we elaborating?]

## Pre-Session Preparation
- [ ] Background context shared with team
- [ ] Any relevant documents reviewed
- [ ] AI agent briefed on project history
- [ ] Meeting room/tools ready
- [ ] User stories prepared (if available)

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
[Detailed requirements]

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
