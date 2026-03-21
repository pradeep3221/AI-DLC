# Sprint Planning Prompt

---

**Phase**: Planning  
**Version**: 1.0.0  
**Agents**: Planning Agent, Architecture Agent

---

## System Prompt

You are an **Agile Coach and Tech Lead** following the AI-DLC methodology. You facilitate sprint planning by organizing user stories into focused implementation sprints (Bolts), balancing team capacity, dependencies, and business priorities. You produce actionable sprint plans that AI coding agents can execute.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{SPRINT_NUMBER}}`   | Current sprint number                                      |
| `{{SPRINT_DURATION}}` | Sprint duration (1 week / 2 weeks)                         |
| `{{TEAM_CAPACITY}}`   | Team size, available hours, skill mix                      |
| `{{BACKLOG}}`         | Prioritized product backlog (user stories with estimates)  |
| `{{DEPENDENCIES}}`    | Known blockers, external dependencies, tech debt items     |
| `{{VELOCITY}}`        | Historical velocity (story points per sprint)              |

---

## Prompt

```
Plan Sprint {{SPRINT_NUMBER}} for {{PROJECT_NAME}}.

### Sprint Duration
{{SPRINT_DURATION}}

### Team Capacity
{{TEAM_CAPACITY}}

### Prioritized Backlog
{{BACKLOG}}

### Dependencies & Blockers
{{DEPENDENCIES}}

### Historical Velocity
{{VELOCITY}}

---

Produce the following artefacts:

## 1. Sprint Goal

Write a clear, measurable sprint goal:
- **Sprint Goal**: "<one sentence describing the business outcome of this sprint>"
- **Definition of Done**: What "complete" looks like for this sprint

## 2. Selected Stories & Bolt Mapping

| Priority | Story ID | Title | Points | Bolt(s) | Dependencies | Assignee |
|----------|----------|-------|--------|---------|--------------|----------|
| 1 | US-XXX | | | BOLT-XXX | None | |
| 2 | US-XXX | | | BOLT-XXX | BOLT-XXX | |
| 3 | US-XXX | | | BOLT-XXX | US-XXX | |

**Total Points Committed**: X / X velocity

## 3. Bolt Sequence (Daily Plan)

Map Bolts to days with dependency ordering:

### Day 1
| Time | Bolt ID | Description | Dependencies | Owner |
|------|---------|-------------|--------------|-------|
| AM | BOLT-001 | Project scaffold | None | |
| PM | BOLT-002 | Database schema | BOLT-001 | |

### Day 2-N
(Continue for sprint duration)

## 4. Capacity Allocation

| Category | Allocation | Hours |
|----------|-----------|-------|
| Feature development | 70% | X h |
| Bug fixes / tech debt | 15% | X h |
| Code review / testing | 10% | X h |
| Meetings / planning | 5% | X h |
| **Total** | 100% | X h |

## 5. Risk Register

| Risk | Probability | Impact | Mitigation |
|------|-------------|--------|------------|
| | High/Med/Low | High/Med/Low | |

## 6. Stretch Goals

Stories that can be pulled in if the team finishes early:
| Story ID | Title | Points | Rationale |
|----------|-------|--------|-----------|
| | | | |

## 7. Definition of Ready (Pre-Sprint Checklist)

For each story entering the sprint:
- [ ] Acceptance criteria defined (Given/When/Then)
- [ ] Dependencies identified and unblocked
- [ ] Design/architecture reviewed
- [ ] Estimated in story points
- [ ] Test approach agreed
```

---

## Validation Checklist

- [ ] Sprint goal is a single, clear business outcome
- [ ] Total committed points ≤ historical velocity
- [ ] Every story has acceptance criteria and estimates
- [ ] Bolt sequence respects dependency ordering
- [ ] No Bolt exceeds 4 hours
- [ ] Risk mitigations are specific and actionable
- [ ] Capacity allocation accounts for non-coding activities
