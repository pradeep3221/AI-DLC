---
type: bolt-sprint
version: "1.0.0"
updated: "2026-03-21"
status: template
tags: [sprint, execution, bolt, code-generation]
---

# Bolt Sprint Template

> **Version**: 1.0.0 | **Last Updated**: 2026-03-21

## Sprint Information
- **Sprint ID**: [BOLT-YYYY-MM-DD-NNN] <!-- e.g., BOLT-2026-03-21-001 -->
- **Sprint Name**: [Feature Name - Bolt #X]
- **Start Date**: [DATE]
- **Estimated Duration**: [2-4 hours typically]
- **Lead**: [Human lead for this sprint]
- **AI Agent**: [Assigned]
- **Related Mob Elaboration**:
  - **Session ID**: [MOB-YYYY-MM-DD-NNN]
  - **Date**: [DATE]
  - **Link**: [Link to session document]

---

## Scope & Deliverables

### What We're Building
[Summary of what this Bolt accomplishes]

### Deliverables Checklist
- [ ] [Specific feature/component]
- [ ] [Unit tests for feature]
- [ ] [Integration tests]
- [ ] [Code committed to main/feature branch]
- [ ] [Documentation updated]

---

## Context & Requirements

### Feature Requirements (from Mob Elaboration)
- Requirement 1: [Description]
- Requirement 2: [Description]
- Requirement 3: [Description]

### Acceptance Criteria
- [ ] Criterion 1
- [ ] Criterion 2
- [ ] Criterion 3
- [ ] Criterion 4

### Success Metrics
- [Performance metric]: [Target]
- [Quality metric]: [Target]
- [Coverage metric]: [Target %]

---

## AI Agent Directives

### Implementation Approach
[Specific technical approach for this sprint]

### Code Standards to Follow
- **Language/Framework**: [Specify version/variant]
- **Style Guide**: [Reference/link]
- **Patterns to Use**: [List — see also [`patterns-and-practices.md`](../docs/framework/patterns-and-practices.md)]
- **Patterns to Avoid**: [List anti-patterns]

### Key Considerations
- [Performance consideration]
- [Security consideration]
- [Scalability consideration]
- [Backward compatibility requirements]

### Testing Requirements
- **Unit test coverage**: [Minimum %]
- **Key scenarios to test**: [List]
- **Mock external dependencies**: [Yes/No]
- **Performance testing needed**: [Yes/No]

### Output Format
Generate code with:
- [ ] Proper comments for complex logic
- [ ] Type hints/annotations where supported
- [ ] Docstrings for public APIs
- [ ] Error handling for all code paths
- [ ] Logging at appropriate levels

### Applicable Guardrails
Check off and enforce the guardrails that apply to this sprint:

- [ ] [Coding Standards](../prompt-library/guardrails/coding-standards.yaml) — Naming, formatting, async, error handling
- [ ] [Security Rules](../prompt-library/guardrails/security-rules.yaml) — OWASP compliance, auth, encryption
- [ ] [Performance Rules](../prompt-library/guardrails/performance-rules.yaml) — Response times, DB optimization, caching
- [ ] [Hallucination Prevention](../prompt-library/guardrails/hallucination-prevention.yaml) — No invented APIs, phantom URLs
- [ ] [Compliance Rules](../prompt-library/guardrails/compliance-rules.yaml) — Regulatory requirements
- [ ] [Output Validation](../prompt-library/guardrails/output-validation.md) — Validate generated output

**Guardrail overrides / notes**: [Any sprint-specific exceptions]

---

## Implementation Checklist

### Code Generation Phase
- [ ] Create/modify [files needed]
- [ ] Implement [core functionality]
- [ ] Add [edge case handling]
- [ ] Ensure [specific requirement]

### Testing Phase
- [ ] Unit tests written and passing
- [ ] Integration test written and passing
- [ ] Edge cases covered
- [ ] Performance verified
- [ ] Code coverage at/above target

### Self-Review Readiness
- [ ] Code compiles/lint passes
- [ ] All tests pass
- [ ] Documentation updated
- [ ] Commit messages clear and atomic
- [ ] Ready for peer review

---

## Checkpoint Tracking

### Checkpoint 1: [+30 min / After Phase X]
**Expected progress**: [What should be complete]
**Status**: ⬜ Not started | 🟡 In progress | ✅ Complete | 🔴 Blocked
**Notes**: [Blockers or observations]

### Checkpoint 2: [+1 hour / After Phase Y]
**Expected progress**: [What should be complete]
**Status**: ⬜ Not started | 🟡 In progress | ✅ Complete | 🔴 Blocked
**Notes**: [Blockers or observations]

### Checkpoint 3: [+2 hours / After Phase Z]
**Expected progress**: [What should be complete]
**Status**: ⬜ Not started | 🟡 In progress | ✅ Complete | 🔴 Blocked
**Notes**: [Blockers or observations]

---

## Technical Details

### Files to Create/Modify
```
[path/to/file1.ext]
[path/to/file2.ext]
[path/to/test1.ext]
```

### Dependencies
- New packages needed: [List with versions]
- Configuration changes: [List]

### Database Changes (if applicable)
- New tables/migrations: [List]
- Schema changes: [List]

---

## Testing Strategy

### Unit Tests
**File location**: `[path/to/tests]`
**Framework**: [Framework name]
**Key test cases**:
1. [Test case 1]
2. [Test case 2]
3. [Edge case 1]

### Integration Tests
**File location**: `[path/to/integration-tests]`
**Setup required**: [Configuration/data setup]
**Test scenarios**:
1. [Scenario 1]
2. [Scenario 2]

### Manual Testing (if applicable)
**Steps to verify**:
1. [Step 1]
2. [Step 2]
3. [Verify success condition]

---

## Potential Issues & Mitigation

| Risk | Likelihood | Mitigation |
|------|------------|-----------|
| [Issue] | High/Medium/Low | [How to handle] |
| [Issue] | High/Medium/Low | [How to handle] |

---

## Handoff to Review

### Code Review Checklist (Peer Review)
- [ ] All code follows style guide
- [ ] All tests pass
- [ ] Documentation is complete
- [ ] Performance requirements met
- [ ] Security checklist completed
- [ ] Guardrails verified (see [Applicable Guardrails](#applicable-guardrails))

### Coverage Report
- Current coverage: [%]
- Target coverage: [%]
- Gap areas: [List]

### Performance Metrics
- [Metric]: [Value]
- [Metric]: [Value]

### Deployment Notes
- Breaking changes: [Yes/No, details]
- Database migrations: [Yes/No]
- Environment variables: [New/changed ones]
- Rollback plan:
  - **Trigger**: [What condition triggers a rollback?]
  - **Steps**:
    1. [Revert commit / redeploy previous tag]
    2. [Restore database backup if migration was applied]
    3. [Verify rollback — run smoke tests]
  - **Communication**: [Who to notify, channel/email]
  - **Verified by**: [Name/Role]

---

## Human Review Section

### Review Completed By
**Reviewer**: [Name/Role]
**Date**: [DATE]
**Status**: ⬜ Approved | 🟡 Changes requested | ❌ Rejected

### Review Comments
[Reviewer notes and feedback]

### Requested Changes
- [ ] Change 1: [Description]
- [ ] Change 2: [Description]

### Approval Sign-Off
**Approved by**: [Name/Role] | **Date**: [DATE]

---

## Integration & Deployment

### Merge Details
- **Target branch**: [branch name]
- **PR/Merge request**: [Link]
- **Merge date**: [DATE]

### Deployment Plan
- **Environment**: [Dev/Staging/Prod]
- **Deployment method**: [Automated/Manual]
- **Testing post-deployment**: [Steps]

### Success Confirmation
- [ ] All tests passing in target environment
- [ ] Feature working as expected
- [ ] No regressions detected
- [ ] Monitoring configured

---

## Sprint Retrospective (After Completion)

### What Went Well
- [Success 1]
- [Success 2]

### What Could Improve
- [Improvement 1]
- [Improvement 2]

### Lessons for Next Sprint
- [Learning 1]
- [Learning 2]

### Time Tracking
- **Estimated**: [Hours]
- **Actual**: [Hours]
- **Variance**: [+/- Hours]

---

**Next Sprint**: [Link to next Bolt sprint if planning continues]

**Related Mob Elaboration**: [Session ID] — [Link]
