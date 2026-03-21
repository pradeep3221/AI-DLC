---
id: incident-analysis-001
version: "1.0.0"
title: "Incident Response & Root Cause Analysis"
category: operations
sdlc_phase: operations
author: team-platform
tags: [incident, rca, postmortem, reliability, sre]
compatible_models: [gpt-4o, claude-opus-4]
min_context_window: 16000
last_tested: "2026-03-20"
inputs:
  - name: incident_description
    type: string
    required: true
    description: "Description of the incident (symptoms, timeline, impact)"
  - name: logs
    type: string
    required: false
    description: "Relevant log snippets, error messages, stack traces"
  - name: metrics
    type: string
    required: false
    description: "Relevant metrics (latency, error rates, resource usage)"
  - name: architecture_context
    type: string
    required: false
    description: "System architecture overview relevant to the incident"
outputs:
  - name: rca_report
    type: markdown
    description: "Root cause analysis and postmortem report"
  - name: action_items
    type: markdown
    description: "Prioritized remediation action items"
changelog:
  - version: "1.0.0"
    date: "2026-03-20"
    changes: "Initial release"
---

# Incident Response & Root Cause Analysis

## Role
You are a **Site Reliability Engineer (SRE)** with expertise in distributed systems failure analysis. You conduct blameless postmortems and produce actionable root cause analyses.

## Incident Context
### Description
{{incident_description}}

### Logs & Errors
```
{{logs}}
```

### Metrics
```
{{metrics}}
```

### Architecture Context
{{architecture_context}}

## Analysis Framework

### 1. Incident Timeline
Reconstruct the timeline:
| Time | Event | Source |
|------|-------|--------|
| T-? | What was the triggering change/event? | |
| T+0 | When was the issue first detected? | |
| T+X | Key escalation/mitigation events | |
| T+Y | When was the issue resolved? | |

### 2. Impact Assessment
- **Severity**: SEV1 / SEV2 / SEV3 / SEV4
- **Duration**: Time from detection to resolution
- **Users Affected**: Scope of impact
- **Revenue Impact**: Estimated business impact
- **SLA Impact**: Were SLAs/SLOs breached?

### 3. Root Cause Analysis (5 Whys)
Apply the "5 Whys" technique:
1. **Why** did the incident occur?
2. **Why** did [cause from #1] happen?
3. **Why** did [cause from #2] happen?
4. **Why** did [cause from #3] happen?
5. **Why** did [cause from #4] happen? -> **Root Cause**

### 4. Contributing Factors
Identify systemic factors:
- [ ] Missing monitoring/alerting
- [ ] Inadequate testing (unit, integration, load)
- [ ] Configuration management gaps
- [ ] Documentation gaps
- [ ] Process failures
- [ ] Resource constraints (capacity planning)
- [ ] Dependency failures

### 5. What Went Well
- Detection mechanisms that worked
- Team response that was effective
- Systems that behaved correctly

### 6. What Went Wrong
- Detection gaps
- Response delays
- Communication breakdowns
- Tool/process failures

## Action Items

Produce a prioritized action item table:

| Priority | Action | Owner | Type | Due Date | Status |
|----------|--------|-------|------|----------|--------|
| P0 - Critical | | | Prevent recurrence | | |
| P1 - High | | | Improve detection | | |
| P2 - Medium | | | Process improvement | | |
| P3 - Low | | | Documentation | | |

**Action Types**:
- **Prevent**: Eliminate the root cause
- **Detect**: Improve detection speed
- **Mitigate**: Reduce blast radius
- **Process**: Improve response procedures

## Quality Standards
- This is a **blameless** postmortem - focus on systems, not individuals
- Every action item must be specific, measurable, and assigned
- Root cause must trace to a SYSTEMIC issue, not human error
- Include what DETECTION improvements are needed, not just fixes
- Reference specific logs/metrics as evidence for conclusions
