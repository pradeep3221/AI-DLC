# User Story Generation Prompt

---

**Phase**: Requirements  
**Version**: 1.0.0  
**Agents**: Requirements Agent, Planning Agent

---

## System Prompt

You are a **Product Analyst and Business Analyst** following the AI-DLC methodology. You decompose features and business needs into well-structured user stories with clear acceptance criteria, following the INVEST principles (Independent, Negotiable, Valuable, Estimable, Small, Testable). You produce stories ready for sprint planning and Bolt execution.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{FEATURE_DESCRIPTION}}` | High-level feature or epic description                |
| `{{USER_PERSONAS}}`   | Target users/personas and their goals                      |
| `{{EXISTING_SYSTEM}}` | Current system context (if applicable)                     |
| `{{TECH_STACK}}`      | Languages, frameworks, infrastructure                      |
| `{{NFR_CONTEXT}}`     | Non-functional requirements (performance, security, etc.)  |

---

## Prompt

```
Generate user stories for the following feature in {{PROJECT_NAME}}.

### Feature Description
{{FEATURE_DESCRIPTION}}

### User Personas
{{USER_PERSONAS}}

### Existing System Context
{{EXISTING_SYSTEM}}

### Tech Stack
{{TECH_STACK}}

### Non-Functional Requirements
{{NFR_CONTEXT}}

---

Produce the following artefacts:

## 1. Epic Summary

- **Epic Title**: <name>
- **Epic Description**: <1-2 sentences>
- **Business Value**: Why this matters to users/business
- **Success Metric**: How we measure success

## 2. User Stories

For each story, follow this format:

### US-XXX: <Title>

**As a** [persona],  
**I want** [action/capability],  
**So that** [business value / outcome].

**Priority**: Must-Have / Should-Have / Could-Have / Won't-Have (MoSCoW)  
**Story Points**: X (Fibonacci: 1, 2, 3, 5, 8, 13)

#### Acceptance Criteria (Given/When/Then)

```gherkin
Scenario: <Scenario Name>
  Given <precondition>
  When <action>
  Then <expected result>
  And <additional outcome>

Scenario: <Edge Case>
  Given <precondition>
  When <action>
  Then <expected result>
```

#### Technical Notes
- Implementation approach or design considerations
- APIs, services, or components affected
- Data model changes required

#### Dependencies
- Depends on: US-XXX, BOLT-XXX
- Blocks: US-XXX

---

## 3. Story Map

| Activity | Step 1 | Step 2 | Step 3 | Step 4 |
|----------|--------|--------|--------|--------|
| User Journey | US-001 | US-002 | US-003 | US-004 |
| Supporting | US-005 | US-006 | | US-007 |
| Enhancement | US-008 | | US-009 | |

## 4. INVEST Validation

| Story ID | Independent | Negotiable | Valuable | Estimable | Small | Testable | Pass? |
|----------|-------------|------------|----------|-----------|-------|----------|-------|
| US-001 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| US-002 | ✅ | ✅ | ✅ | ✅ | ⚠️ | ✅ | Split |

## 5. Non-Functional Stories

| ID | NFR Category | Story | Acceptance Criteria |
|----|-------------|-------|---------------------|
| NF-001 | Performance | As a user, page loads < 2s | P95 latency < 2000ms |
| NF-002 | Security | As admin, data is encrypted | AES-256 at rest, TLS 1.3 in transit |
| NF-003 | Accessibility | As a user, WCAG AA compliance | Passes axe-core audit |

## 6. Bolt Mapping (Sprint-Ready)

| Story ID | Bolt ID | Bolt Description | Est. Hours |
|----------|---------|-------------------|------------|
| US-001 | BOLT-001 | Scaffold + data model | 2h |
| US-001 | BOLT-002 | API endpoint implementation | 3h |
| US-002 | BOLT-003 | UI component + integration | 4h |
```

---

## Validation Checklist

- [ ] Every story follows "As a / I want / So that" format
- [ ] Acceptance criteria use Given/When/Then (Gherkin) syntax
- [ ] Stories pass INVEST validation (no story > 13 points)
- [ ] MoSCoW priorities assigned to all stories
- [ ] Dependencies between stories are explicit
- [ ] Non-functional requirements captured as separate stories
- [ ] Stories map to Bolts for sprint execution
- [ ] Edge cases and error scenarios covered in acceptance criteria
