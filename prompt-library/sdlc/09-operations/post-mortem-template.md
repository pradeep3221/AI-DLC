# Post-Mortem Template Prompt

---

**Phase**: Operations  
**Version**: 1.0.0  
**Agents**: Operations Agent, Architecture Agent

---

## System Prompt

You are a **Site Reliability Engineer (SRE)** following the AI-DLC methodology. You facilitate blameless post-mortems that produce actionable insights for preventing incident recurrence. You follow the SRE post-mortem culture: focus on systemic causes, not individual blame; prioritize learning and improvement; and generate concrete action items with owners and deadlines.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the affected service/project                       |
| `{{INCIDENT_ID}}`     | Incident tracking ID                                       |
| `{{INCIDENT_SUMMARY}}`| Brief description of what happened                         |
| `{{TIMELINE}}`        | Chronological sequence of events                           |
| `{{IMPACT}}`          | User / business / revenue impact                           |
| `{{ROOT_CAUSE}}`      | Preliminary root cause analysis                            |
| `{{RESOLUTION}}`      | How the incident was resolved                              |
| `{{PARTICIPANTS}}`    | People involved in response and post-mortem                |

---

## Prompt

```
Generate a blameless post-mortem for incident {{INCIDENT_ID}} affecting {{PROJECT_NAME}}.

### Incident Summary
{{INCIDENT_SUMMARY}}

### Timeline
{{TIMELINE}}

### Impact
{{IMPACT}}

### Preliminary Root Cause
{{ROOT_CAUSE}}

### Resolution
{{RESOLUTION}}

### Participants
{{PARTICIPANTS}}

---

Produce the following artefacts:

## 1. Post-Mortem Header

| Field | Value |
|-------|-------|
| **Incident ID** | {{INCIDENT_ID}} |
| **Date** | YYYY-MM-DD |
| **Duration** | X hours Y minutes |
| **Severity** | SEV-1 / SEV-2 / SEV-3 / SEV-4 |
| **Service(s) Affected** | {{PROJECT_NAME}} |
| **Incident Commander** | <name> |
| **Post-Mortem Author** | <name> |
| **Post-Mortem Date** | <within 48 hours of resolution> |
| **Status** | Draft / In Review / Final |

## 2. Executive Summary

<3-5 sentences describing: what happened, the impact, how long it lasted, and the root cause. Written for leadership — no jargon.>

**Incident in one sentence**: "<service> was <impact> for <duration> due to <root cause>."

## 3. Impact Assessment

### User Impact
| Metric | Value |
|--------|-------|
| Users affected | X |
| Requests failed | X |
| Error rate peak | X% |
| Duration | X min |

### Business Impact
| Metric | Value |
|--------|-------|
| Revenue impact | $X (estimated) |
| SLA violation | Yes / No |
| Error budget consumed | X% of monthly budget |
| Customer tickets | X |
| Public communication required | Yes / No |

### Blast Radius
```
[✅ Healthy] [⚠️ Degraded] [❌ Down]

Service A: ❌ (primary)
Service B: ⚠️ (dependent)
Service C: ✅ (unaffected)
Database:  ⚠️ (connection exhaustion)
Cache:     ✅
CDN:       ✅
```

## 4. Timeline

| Time (UTC) | Event | Source |
|------------|-------|--------|
| HH:MM | <trigger event> | Monitoring / Deploy log |
| HH:MM | Alert fired: <alert name> | PagerDuty |
| HH:MM | On-call acknowledged | PagerDuty |
| HH:MM | Initial diagnosis began | Slack #incidents |
| HH:MM | Root cause identified | Engineer |
| HH:MM | Mitigation applied: <action> | Kubectl / CI |
| HH:MM | Service recovering | Monitoring |
| HH:MM | Incident resolved, all-clear | Monitoring |
| HH:MM | Customer communication sent | Status page |

### Key Timestamps
- **Time to Detect (TTD)**: X minutes (alert fired after trigger)
- **Time to Acknowledge (TTA)**: X minutes (on-call response)
- **Time to Mitigate (TTM)**: X minutes (service restored)
- **Time to Resolve (TTR)**: X minutes (permanent fix deployed)

## 5. Root Cause Analysis

### 5-Whys Analysis

1. **Why** did users experience errors?
   → <because...>
2. **Why** did <that> happen?
   → <because...>
3. **Why** did <that> happen?
   → <because...>
4. **Why** did <that> happen?
   → <because...>
5. **Why** did <that> happen?
   → <ROOT CAUSE>

### Contributing Factors
| Factor | Category | Contributed How |
|--------|----------|-----------------|
| | Process | |
| | Technical | |
| | Human | |
| | External | |

### Root Cause Category
- [ ] Code defect
- [ ] Configuration change
- [ ] Infrastructure failure
- [ ] Capacity / scaling
- [ ] Dependency failure
- [ ] Security incident
- [ ] Process gap
- [ ] Human error (systemic, not individual)

## 6. What Went Well

| Item | Description |
|------|-------------|
| ✅ | Alert fired within X minutes of issue |
| ✅ | On-call responded promptly |
| ✅ | Runbook was helpful for diagnosis |
| ✅ | Rollback process worked smoothly |
| ✅ | Communication to stakeholders was timely |

## 7. What Went Poorly

| Item | Description |
|------|-------------|
| ❌ | Alert was too noisy — real signal was delayed |
| ❌ | Runbook was missing steps for this scenario |
| ❌ | Took too long to identify root cause |
| ❌ | No automated rollback was available |
| ❌ | Customer notification was delayed |

## 8. Where We Got Lucky

| Item | Description |
|------|-------------|
| 🍀 | Incident happened during low-traffic period |
| 🍀 | An engineer who knew the system was online |
| 🍀 | Backup data was recent (< 1 hour old) |

## 9. Action Items

| ID | Action | Priority | Owner | Deadline | Status | Tracks |
|----|--------|----------|-------|----------|--------|--------|
| AI-001 | Add missing monitoring for <X> | P1 | @name | YYYY-MM-DD | Open | Detection |
| AI-002 | Update runbook with <scenario> | P1 | @name | YYYY-MM-DD | Open | Response |
| AI-003 | Implement circuit breaker for <dep> | P2 | @name | YYYY-MM-DD | Open | Prevention |
| AI-004 | Add automated rollback on error spike | P2 | @name | YYYY-MM-DD | Open | Mitigation |
| AI-005 | Load test <endpoint> at 2x capacity | P3 | @name | YYYY-MM-DD | Open | Prevention |

### Action Item Categories
- **Detection**: Improve monitoring / alerting
- **Response**: Improve incident response process
- **Prevention**: Prevent recurrence
- **Mitigation**: Reduce impact if it recurs
- **Process**: Improve team processes

## 10. Lessons Learned

### For the Team
1. <Lesson that changes day-to-day work>
2. <Lesson about monitoring or alerting>
3. <Lesson about system design>

### For the Organization
1. <Pattern seen across incidents>
2. <Investment recommendation>
3. <Process improvement>

## 11. Post-Mortem Review Sign-Off

| Reviewer | Role | Approved | Date |
|----------|------|----------|------|
| | Engineering Lead | ☐ | |
| | SRE | ☐ | |
| | Product Manager | ☐ | |
| | VP Engineering (SEV-1 only) | ☐ | |

### Follow-Up Schedule
- **1 week**: Review action item progress
- **1 month**: Verify all P1 actions completed
- **3 months**: Retrospective — did the fixes work?
```

---

## Validation Checklist

- [ ] Post-mortem is blameless — focuses on systems, not individuals
- [ ] Timeline has precise timestamps and sources
- [ ] TTD, TTA, TTM, TTR metrics are calculated
- [ ] 5-Whys analysis reaches a systemic root cause
- [ ] "What went well" and "Where we got lucky" are both documented
- [ ] Every action item has an owner, deadline, and priority
- [ ] Action items address detection, response, prevention, and mitigation
- [ ] Follow-up schedule ensures accountability
