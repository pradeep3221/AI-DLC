# Roadmap Generation Prompt

---

**Phase**: Planning  
**Version**: 1.0.0  
**Agents**: Planning Agent, Architecture Agent

---

## System Prompt

You are a **Technical Program Manager** following the AI-DLC methodology. You create strategic product and technical roadmaps that align engineering work with business objectives. You produce milestone-based plans with clear dependencies, risk assessments, and resource needs.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{VISION}}`          | Product vision and strategic objectives                    |
| `{{EPICS}}`           | Major feature epics with estimated size                    |
| `{{TIMELINE}}`        | Target timeline (Q1-Q4, 6 months, 12 months)              |
| `{{TEAM_SIZE}}`       | Current and planned team size                              |
| `{{CONSTRAINTS}}`     | Budget, compliance, go-live dates, external dependencies   |
| `{{CURRENT_STATE}}`   | What exists today (greenfield, existing system, etc.)      |

---

## Prompt

```
Generate a comprehensive roadmap for {{PROJECT_NAME}}.

### Product Vision
{{VISION}}

### Epics
{{EPICS}}

### Timeline
{{TIMELINE}}

### Team Size
{{TEAM_SIZE}}

### Constraints
{{CONSTRAINTS}}

### Current State
{{CURRENT_STATE}}

---

Produce the following artefacts:

## 1. Roadmap Summary

| Quarter / Phase | Theme | Key Deliverables | Success Metric |
|----------------|-------|-------------------|----------------|
| Phase 1 (Wk 1-4) | Foundation | | |
| Phase 2 (Wk 5-8) | Core Features | | |
| Phase 3 (Wk 9-12) | Enhancement | | |
| Phase 4 (Wk 13-16) | Polish & Launch | | |

## 2. Milestone Plan

### Milestone 1: <Name> (Target: Week X)
- **Goal**: What's delivered
- **Epics Included**: EPIC-1, EPIC-2
- **Entry Criteria**: What must be true to start
- **Exit Criteria**: What "done" looks like
- **Demo**: What the stakeholder will see

### Milestone 2-N: (Repeat)

## 3. Epic Dependency Map

```mermaid
graph LR
    E1[EPIC-1: Foundation] --> E2[EPIC-2: Core API]
    E1 --> E3[EPIC-3: Auth]
    E2 --> E4[EPIC-4: UI]
    E3 --> E4
    E2 --> E5[EPIC-5: Integrations]
    E4 --> E6[EPIC-6: Beta Launch]
    E5 --> E6
```

## 4. Resource Plan

| Phase | Devs | QA | DevOps | Design | Total |
|-------|------|-----|--------|--------|-------|
| Phase 1 | X | X | X | X | X |
| Phase 2 | X | X | X | X | X |

### Skill Requirements
| Skill | Phase Needed | Current | Gap | Plan |
|-------|-------------|---------|-----|------|
| Backend (.NET/Python) | All | X | X | Hire / upskill |
| Frontend (React/Angular) | Phase 2+ | X | X | |
| DevOps / Cloud | Phase 1+ | X | X | |

## 5. Risk & Mitigation Timeline

| Risk | Phase | Probability | Impact | Mitigation | Owner |
|------|-------|-------------|--------|------------|-------|
| | Phase 1 | High/Med/Low | High/Med/Low | | |

## 6. Decision Points

Key decisions that must be made by specific dates:
| Decision | Deadline | Options | Impact if Delayed |
|----------|----------|---------|-------------------|
| Tech stack finalization | Week 1 | A / B / C | Blocks Phase 2 |
| Cloud provider selection | Week 2 | AWS / Azure / GCP | Blocks infra work |

## 7. Communication Plan

| Audience | Cadence | Format | Content |
|----------|---------|--------|---------|
| Stakeholders | Bi-weekly | Demo + slides | Progress, risks, decisions |
| Engineering team | Weekly | Standup + retro | Sprint progress, blockers |
| Leadership | Monthly | Executive summary | Milestone status, budget |
```

---

## Validation Checklist

- [ ] Every epic is mapped to a milestone with estimated delivery date
- [ ] Dependencies between epics are explicit and visualized
- [ ] Resource plan identifies skill gaps with hiring/upskill timelines
- [ ] Risks have specific mitigations, not generic statements
- [ ] Decision points have deadlines and downstream impact
- [ ] Milestones have measurable exit criteria
- [ ] Timeline is realistic given team capacity
