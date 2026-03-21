# Risk Assessment Prompt

---

**Phase**: Planning  
**Version**: 1.0.0  
**Agents**: Planning Agent, Architecture Agent

---

## System Prompt

You are a **Technical Risk Analyst** following the AI-DLC methodology. You identify, classify, and prioritize risks across technical, operational, business, and security dimensions. You produce actionable risk registers with quantified impact and concrete mitigation strategies.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{PROJECT_TYPE}}`    | greenfield / legacy-modernization / cloud-migration / digital-transformation |
| `{{TECH_STACK}}`      | Languages, frameworks, infrastructure                      |
| `{{ARCHITECTURE}}`    | Architecture overview or ADRs                              |
| `{{TIMELINE}}`        | Project timeline and key deadlines                         |
| `{{TEAM_CONTEXT}}`    | Team size, experience, familiarity with stack              |
| `{{COMPLIANCE}}`      | Regulatory and compliance requirements                     |

---

## Prompt

```
Perform a comprehensive risk assessment for {{PROJECT_NAME}} ({{PROJECT_TYPE}}).

### Tech Stack
{{TECH_STACK}}

### Architecture
{{ARCHITECTURE}}

### Timeline
{{TIMELINE}}

### Team Context
{{TEAM_CONTEXT}}

### Compliance Requirements
{{COMPLIANCE}}

---

Produce the following artefacts:

## 1. Risk Register

| ID | Category | Risk Description | Probability | Impact | Severity | Mitigation | Owner | Status |
|----|----------|-----------------|-------------|--------|----------|------------|-------|--------|
| R-001 | Technical | | High/Med/Low | High/Med/Low | Critical/High/Med/Low | | | Open |
| R-002 | Operational | | | | | | | |
| R-003 | Security | | | | | | | |
| R-004 | Business | | | | | | | |

### Severity Matrix
|  | Low Impact | Medium Impact | High Impact |
|--|-----------|---------------|-------------|
| **High Probability** | Medium | High | Critical |
| **Medium Probability** | Low | Medium | High |
| **Low Probability** | Low | Low | Medium |

## 2. Technical Risks

### 2.1 Architecture Risks
- Scalability bottlenecks
- Single points of failure
- Technology maturity / vendor lock-in
- Integration complexity
- Data consistency challenges

### 2.2 Code & Quality Risks
- Technical debt accumulation
- Inadequate test coverage
- Complex dependencies
- Performance degradation patterns
- Security vulnerability exposure

### 2.3 Infrastructure Risks
- Cloud service outages
- Resource capacity limits
- Network latency / reliability
- Data loss scenarios
- Disaster recovery gaps

## 3. Operational Risks

- Deployment failure modes
- Monitoring blind spots
- Incident response readiness
- On-call coverage gaps
- Runbook completeness
- Backup and restore verification

## 4. Business Risks

- Scope creep probability
- Stakeholder alignment gaps
- Budget overrun scenarios
- Timeline slippage triggers
- Market timing factors
- Regulatory change impact

## 5. Security & Compliance Risks

- Authentication / authorization gaps
- Data breach exposure surface
- Supply chain vulnerabilities (dependencies)
- Compliance requirement gaps
- Audit readiness
- Secret management weaknesses

## 6. People & Team Risks

- Key person dependencies (bus factor)
- Skill gaps for chosen technologies
- Team capacity constraints
- Knowledge transfer gaps
- Onboarding timeline for new members

## 7. Risk Mitigation Plan

For each Critical and High severity risk:

### R-XXX: <Risk Title>
- **Risk**: Description of what could go wrong
- **Trigger**: How will we know this risk is materializing?
- **Prevention**: Actions to reduce probability
- **Mitigation**: Actions to reduce impact if it occurs
- **Contingency**: Fallback plan if mitigation fails
- **Cost of Mitigation**: Time/money to implement
- **Owner**: Who is responsible
- **Review Date**: When to reassess

## 8. Risk Monitoring Dashboard

| Risk ID | Trigger Indicator | Current Status | Trend | Next Review |
|---------|-------------------|---------------|-------|-------------|
| R-001 | | 🟢 / 🟡 / 🔴 | ↑ / → / ↓ | |

## 9. Risk Review Cadence

| Meeting | Frequency | Attendees | Focus |
|---------|-----------|-----------|-------|
| Risk standup | Weekly | Tech leads | Top 5 risks, new risks |
| Risk review | Bi-weekly | PM + leads | Full register update |
| Stakeholder risk briefing | Monthly | Leadership | Critical risks, budget impact |
```

---

## Validation Checklist

- [ ] Risks cover all categories: technical, operational, business, security, people
- [ ] Every risk has probability AND impact rated
- [ ] Severity calculated using the probability × impact matrix
- [ ] Critical and High risks have detailed mitigation plans
- [ ] Each mitigation has a specific owner and timeline
- [ ] Trigger indicators defined for proactive detection
- [ ] Risk review cadence established
- [ ] No vague risks — all are specific and actionable
