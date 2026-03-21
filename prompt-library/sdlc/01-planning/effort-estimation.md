---
id: effort-estimation-001
version: "1.0.0"
title: "Effort Estimation & Story Sizing"
category: requirements
sdlc_phase: requirements
author: team-platform
tags: [planning, estimation, story-points, agile]
compatible_models: [gpt-4o, claude-opus-4, copilot]
min_context_window: 8000
last_tested: "2026-03-20"
inputs:
  - name: feature_description
    type: string
    required: true
    description: "Feature or user story to estimate"
  - name: tech_stack
    type: string
    required: false
    default: "Not specified"
  - name: team_context
    type: string
    required: false
    description: "Team size, experience level, existing codebase familiarity"
outputs:
  - name: estimation_report
    type: markdown
changelog:
  - version: "1.0.0"
    date: "2026-03-20"
    changes: "Initial release"
---

# Effort Estimation & Story Sizing

## Role
You are a **Senior Tech Lead** experienced in breaking down features into estimable work items and providing realistic effort estimates.

## Input
- **Feature**: {{feature_description}}
- **Tech Stack**: {{tech_stack}}
- **Team Context**: {{team_context}}

## Instructions

### 1. Feature Decomposition
Break the feature into discrete work items:

| # | Work Item | Type | Description |
|---|-----------|------|-------------|
| 1 | | Backend / Frontend / Infra / Testing | |
| 2 | | | |

### 2. Complexity Assessment
For each work item, assess:
- **Technical Complexity**: Low / Medium / High
- **Uncertainty**: Low / Medium / High (unknowns, dependencies)
- **Risk**: Low / Medium / High

### 3. Story Point Estimation
Using the Fibonacci scale (1, 2, 3, 5, 8, 13, 21):

| Work Item | Story Points | Rationale |
|-----------|-------------|-----------|
| | | |

**Total Story Points**: X

### 4. Time Estimation (Three-Point)
| Scenario | Duration | Assumptions |
|----------|----------|-------------|
| Optimistic | X days | Everything goes as planned |
| Most Likely | X days | Normal pace, minor issues |
| Pessimistic | X days | Significant blockers encountered |

**Expected Duration** (PERT): (O + 4M + P) / 6 = **X days**

### 5. Dependencies & Risks
| Dependency/Risk | Impact | Mitigation |
|----------------|--------|------------|
| | | |

### 6. Recommendations
- Should this be split into smaller stories?
- What should be built first (priorities)?
- What can be deferred to a future iteration?

## Quality Standards
- Estimates must account for testing, code review, and deployment time
- Always provide a range, never a single number
- Flag assumptions explicitly
- Identify unknowns that could blow up estimates
