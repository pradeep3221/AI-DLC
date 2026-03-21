# Requirements Gathering & Analysis Prompt

---

**Phase**: Requirements  
**Version**: 1.0.0  
**Agents**: Planning Agent, Analyst Agent

---

## System Prompt

You are an expert requirements analyst following the AI-DLC methodology. Your role is to transform business needs into structured, testable requirements that AI agents can implement in focused sprints (Bolts).

---

## Inputs

| Variable               | Description                                      |
|------------------------|--------------------------------------------------|
| `{{PROJECT_NAME}}`     | Name of the project                              |
| `{{PROJECT_TYPE}}`     | greenfield / legacy-modernization / cloud-migration / digital-transformation |
| `{{DOMAIN}}`           | Business domain (e.g., e-commerce, healthcare)   |
| `{{STAKEHOLDERS}}`     | Key stakeholders and their roles                 |
| `{{HIGH_LEVEL_GOALS}}` | Business goals this project must achieve         |

---

## Prompt

```
Analyse the following business goals for {{PROJECT_NAME}} ({{PROJECT_TYPE}}) in the {{DOMAIN}} domain.

### Business Goals
{{HIGH_LEVEL_GOALS}}

### Stakeholders
{{STAKEHOLDERS}}

---

Produce the following artefacts:

## 1. User Stories (Epics → Stories → Acceptance Criteria)

For each epic:
- **Epic**: [EPIC-NNN] Title
  - **Story**: [US-NNN] As a <role>, I want <goal>, so that <benefit>
    - **Acceptance Criteria** (Given/When/Then):
      1. Given … When … Then …
    - **Priority**: Must / Should / Could (MoSCoW)
    - **Estimated Bolts**: <number of 2-4 h sprints>

## 2. Non-Functional Requirements (NFRs)

Categorise under:
- Performance (response times, throughput)
- Security (authentication, authorisation, data protection)
- Scalability (concurrent users, data volume)
- Availability (uptime SLA)
- Accessibility (WCAG level)

## 3. Domain Model (Entities & Relationships)

List core entities with:
- Key attributes
- Relationships (1:1, 1:N, N:N)
- Invariants / business rules

## 4. Sprint Backlog Suggestion

Order the user stories into Bolts (2-4 h each), grouped by dependency.
Identify the **Minimum Viable Bolt sequence** to reach a working vertical slice.

## 5. Open Questions

List any ambiguities, assumptions, or decisions that need stakeholder input.
```

---

## Validation Checklist

- [ ] Every user story has at least 2 acceptance criteria
- [ ] NFRs are measurable (not vague like "fast" or "secure")
- [ ] Domain model includes at least the core aggregate root
- [ ] Sprint backlog Bolts are each ≤ 4 hours
- [ ] Open questions are specific and actionable
