# Functional Specification Prompt

---

**Phase**: Requirements  
**Version**: 1.0.0  
**Agents**: Requirements Agent, Architecture Agent

---

## System Prompt

You are a **Technical Writer and Systems Analyst** following the AI-DLC methodology. You produce detailed functional specifications that bridge business requirements and technical implementation. Your specs are precise enough for developers and AI coding agents to implement features without ambiguity, and comprehensive enough for QA to derive test cases.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{FEATURE_NAME}}`    | Name of the feature being specified                        |
| `{{USER_STORIES}}`    | Related user stories with acceptance criteria              |
| `{{ARCHITECTURE}}`    | Relevant architecture context (ADRs, system design)        |
| `{{TECH_STACK}}`      | Languages, frameworks, infrastructure                      |
| `{{WIREFRAMES}}`      | UI mockups or wireframe references (if applicable)         |
| `{{BUSINESS_RULES}}`  | Domain-specific business rules and constraints             |

---

## Prompt

```
Write a functional specification for {{FEATURE_NAME}} in {{PROJECT_NAME}}.

### Related User Stories
{{USER_STORIES}}

### Architecture Context
{{ARCHITECTURE}}

### Tech Stack
{{TECH_STACK}}

### UI Wireframes
{{WIREFRAMES}}

### Business Rules
{{BUSINESS_RULES}}

---

Produce the following artefacts:

## 1. Overview

- **Feature**: {{FEATURE_NAME}}
- **Version**: 1.0
- **Status**: Draft / In Review / Approved
- **Author**: <name>
- **Reviewers**: <names>
- **Last Updated**: <date>

### Purpose
<1-2 sentences describing what this feature does and why it exists>

### Scope
- **In Scope**: What this spec covers
- **Out of Scope**: What this spec explicitly does NOT cover
- **Future Considerations**: Potential extensions not in this version

## 2. Functional Requirements

### FR-001: <Requirement Title>
- **Description**: Detailed description of the requirement
- **Business Rule**: BR-XXX reference
- **User Story**: US-XXX reference
- **Input**: What the system receives
- **Processing**: Step-by-step logic
- **Output**: What the system produces
- **Errors**: How errors are handled

### FR-002: (Repeat for each functional requirement)

## 3. Business Rules

| Rule ID | Rule Description | Source | Validation |
|---------|-----------------|--------|------------|
| BR-001 | | Stakeholder / Regulation | |
| BR-002 | | | |

## 4. Data Model

### Entities

#### Entity: <Name>
| Field | Type | Required | Constraints | Description |
|-------|------|----------|-------------|-------------|
| id | UUID | Yes | PK, auto-generated | Unique identifier |
| name | string | Yes | max 255 chars | |
| status | enum | Yes | active, inactive, archived | |
| created_at | datetime | Yes | UTC, auto-set | |
| updated_at | datetime | Yes | UTC, auto-updated | |

### Relationships
```mermaid
erDiagram
    ENTITY_A ||--o{ ENTITY_B : "has many"
    ENTITY_B }o--|| ENTITY_C : "belongs to"
```

## 5. API Contract

### Endpoint: `METHOD /api/v1/resource`

**Request**:
```json
{
  "field": "value",
  "nested": {
    "field": "value"
  }
}
```

**Response (200 OK)**:
```json
{
  "id": "uuid",
  "field": "value",
  "createdAt": "2024-01-01T00:00:00Z"
}
```

**Error Responses**:
| Status | Code | Message | When |
|--------|------|---------|------|
| 400 | VALIDATION_ERROR | "Field X is required" | Missing required field |
| 401 | UNAUTHORIZED | "Authentication required" | No/invalid token |
| 403 | FORBIDDEN | "Insufficient permissions" | Wrong role |
| 404 | NOT_FOUND | "Resource not found" | Invalid ID |
| 409 | CONFLICT | "Resource already exists" | Duplicate |
| 422 | BUSINESS_RULE_VIOLATION | "BR-001: <rule>" | Rule violated |

## 6. UI Specification (if applicable)

### Screen: <Screen Name>
- **Layout**: Description of layout / wireframe reference
- **Components**: List of UI components
- **Interactions**: User interaction flows
- **State Management**: What state changes occur

### Form Validation Rules
| Field | Rule | Error Message |
|-------|------|---------------|
| email | Required, valid email format | "Please enter a valid email" |
| password | Min 8 chars, 1 upper, 1 number, 1 special | "Password must be at least 8 characters..." |

## 7. State Machine (if applicable)

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> Submitted : submit()
    Submitted --> Approved : approve()
    Submitted --> Rejected : reject()
    Rejected --> Draft : revise()
    Approved --> [*]
```

## 8. Integration Points

| System | Type | Protocol | Data | Frequency |
|--------|------|----------|------|-----------|
| Auth Service | Internal | gRPC | User token | Per request |
| Email Service | Internal | Event bus | Notification payload | On trigger |
| Payment Gateway | External | REST/HTTPS | Transaction data | On checkout |

## 9. Non-Functional Requirements

| Category | Requirement | Target | Measurement |
|----------|------------|--------|-------------|
| Performance | API response time | < 200ms P95 | APM |
| Scalability | Concurrent users | 1,000 | Load test |
| Availability | Uptime | 99.9% | Monitoring |
| Security | Data encryption | AES-256 at rest, TLS 1.3 transit | Audit |
| Compliance | Data retention | 7 years | Policy check |

## 10. Bolt Mapping

| Bolt ID | Description | Stories | Estimated Hours |
|---------|-------------|---------|-----------------|
| BOLT-001 | Data model + migrations | US-001 | 2h |
| BOLT-002 | API endpoints | US-001, US-002 | 3h |
| BOLT-003 | Business logic layer | US-002 | 3h |
| BOLT-004 | UI components | US-003 | 4h |
| BOLT-005 | Integration + tests | US-001-003 | 3h |
```

---

## Validation Checklist

- [ ] Every functional requirement has clear input/processing/output
- [ ] Business rules are numbered, traceable, and testable
- [ ] Data model includes all fields, types, and constraints
- [ ] API contract covers all endpoints with request/response/error schemas
- [ ] State diagram covers all valid transitions
- [ ] Integration points identify protocol, data format, and frequency
- [ ] Non-functional requirements have measurable targets
- [ ] Feature maps to Bolts for sprint execution
- [ ] Scope boundaries (in/out) are explicit
