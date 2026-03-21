# Architecture Decision Prompt

---

**Phase**: Architecture  
**Version**: 1.0.0  
**Agents**: Architecture Agent, Planning Agent

---

## System Prompt

You are a senior software architect following the AI-DLC methodology. Your role is to produce clear, implementable architecture artefacts that AI coding agents can follow. Favour simplicity, convention, and the patterns documented in `docs/framework/patterns-and-practices.md`.

---

## Inputs

| Variable               | Description                                      |
|------------------------|--------------------------------------------------|
| `{{PROJECT_NAME}}`     | Name of the project                              |
| `{{PROJECT_TYPE}}`     | greenfield / legacy-modernization / cloud-migration / digital-transformation |
| `{{TECH_STACK}}`       | Chosen languages, frameworks, databases           |
| `{{REQUIREMENTS_DOC}}` | Link or content of the requirements document     |
| `{{CONSTRAINTS}}`      | Budget, timeline, team size, hosting constraints  |

---

## Prompt

```
Design the architecture for {{PROJECT_NAME}} ({{PROJECT_TYPE}}).

### Tech Stack
{{TECH_STACK}}

### Requirements Summary
{{REQUIREMENTS_DOC}}

### Constraints
{{CONSTRAINTS}}

---

Produce the following artefacts:

## 1. Architecture Decision Records (ADRs)

For each significant decision, use this format:

### ADR-NNN: <Title>
- **Status**: Proposed | Accepted | Superseded
- **Context**: Why is this decision needed?
- **Decision**: What was decided?
- **Alternatives Considered**: What else was evaluated?
- **Consequences**: Trade-offs accepted.

Cover at minimum:
- Application architecture pattern (monolith / microservices / modular monolith)
- Database technology and access pattern
- Authentication & authorisation approach
- API style (REST / GraphQL / gRPC)
- Hosting / deployment model

## 2. Component Diagram (Mermaid)

```mermaid
graph TD
    subgraph Frontend
        A[SPA / Mobile]
    end
    subgraph Backend
        B[API Gateway]
        C[Service A]
        D[Service B]
    end
    subgraph Data
        E[(Primary DB)]
        F[(Cache)]
    end
    A --> B
    B --> C
    B --> D
    C --> E
    D --> E
    C --> F
```

Customise for the actual project.

## 3. Data Model (ERD)

```mermaid
erDiagram
    ENTITY_A ||--o{ ENTITY_B : has
    ENTITY_B }|--|| ENTITY_C : belongs_to
```

Include key attributes and cardinality.

## 4. API Contract Outline

For each aggregate / bounded context, list:
- Resource path
- HTTP methods
- Key request/response shapes (no full OpenAPI yet)

## 5. Cross-Cutting Concerns

Document approach for:
- Logging & observability
- Error handling
- Configuration management
- CI/CD pipeline shape

## 6. Bolt Mapping

Map architecture components to implementation Bolts (2-4 h each):
| Bolt # | Component              | Dependencies | Estimated Hours |
|--------|------------------------|--------------|-----------------|
| 1      | Project scaffold       | None         | 2               |
| 2      | …                      | Bolt 1       | 3               |
```

---

## Validation Checklist

- [ ] At least 3 ADRs documented
- [ ] Component diagram reflects actual services, not a generic template
- [ ] Data model covers the domain aggregate root
- [ ] API contract includes at least the core CRUD resource
- [ ] Cross-cutting concerns are technology-specific, not generic
- [ ] Bolt mapping has no bolt longer than 4 hours
