# Prompt Orchestration: Workflow Framework

---

**Version**: 1.0.0  
**Last Updated**: March 20, 2026  
**Purpose**: Coordinate multiple prompts across SDLC phases for complete projects

---

## Overview

Prompt orchestration enables sequential, coordinated execution of prompts to build entire features, applications, or transformations. Rather than using individual prompts in isolation, orchestration combines them with context passing and quality gates.

## Workflow Architecture

### Core Components

```
┌─────────────────────────────────────────────────────────────┐
│                    WORKFLOW ENGINE                          │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  ┌──────────────┐   ┌──────────────┐   ┌──────────────┐   │
│  │  Phase 1     │──>│  Phase 2     │──>│  Phase N     │   │
│  │  (Planner)   │   │  (Developer) │   │  (Tester)    │   │
│  └──────────────┘   └──────────────┘   └──────────────┘   │
│         │                   │                   │            │
│         └───> CONTEXT <─────┘                   │            │
│               PASSING                           │            │
│                                                 │            │
│         ┌─────────────────────────────────────┤            │
│         │      QUALITY GATES & VALIDATION      │            │
│         │  (Tests, Coverage, Standards Check)  │            │
│         └─────────────────────────────────────┘            │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

### Workflow States

Each workflow progresses through well-defined states:

```
PLANNING → DESIGN → DEVELOPMENT → TESTING → DEPLOYMENT → MONITORING
   ↓         ↓          ↓           ↓          ↓            ↓
Planner   Architect   Developer   Tester    DevOps       Alerts
```

## Workflow Structure

### Standard Workflow Template

```yaml
workflow:
  name: "Feature Development Workflow"
  version: "1.0.0"
  duration: "2-4 hours"
  
  phases:
    - name: "Requirements"
      prompts:
        - "requirements/write-user-story"
        - "requirements/acceptance-criteria"
      inputs:
        - feature_description
        - business_context
      outputs:
        - user_stories
        - acceptance_criteria
      duration: "15 minutes"
      
    - name: "Architecture"
      prompts:
        - "architecture/api-design"
        - "architecture/database-design"
      dependencies:
        - requirements
      inputs:
        - user_stories
        - technical_constraints
      outputs:
        - api_specification
        - schema_design
      duration: "30 minutes"
      
    - name: "Development"
      prompts:
        - "languages/dotnet/code-generation"
      dependencies:
        - architecture
      inputs:
        - api_specification
        - schema_design
      outputs:
        - source_code
        - models
        - services
      duration: "2 hours"
      
    - name: "Testing"
      prompts:
        - "sdlc/testing/unit-test-generation"
        - "sdlc/testing/integration-test-generation"
      dependencies:
        - development
      inputs:
        - source_code
        - acceptance_criteria
      outputs:
        - unit_tests
        - integration_tests
        - test_report
      duration: "1 hour"
      
    - name: "Quality Assurance"
      quality_gates:
        - test_coverage >= 80%
        - no_critical_security_issues
        - all_standards_followed
      outputs:
        - quality_report
        - approval_status

  success_criteria:
    - all_tests_passing
    - coverage_above_80_percent
    - code_review_approved
    - deployment_ready
```

## Context Passing

### Context Chain Pattern

Context flows from phase to phase, accumulating detail:

```
Phase 1 (Requirements)
  ↓ Outputs →
  [CONTEXT: Stories, Acceptance Criteria]
  ↓
Phase 2 (Architecture)
  ↓ Accepts context + Outputs →
  [CONTEXT: API Design, Schema, Stories, Criteria]
  ↓
Phase 3 (Development)
  ↓ Accepts context + Outputs →
  [CONTEXT: Complete Spec, Architecture, Stories, Code Started]
  ↓
Phase 4 (Testing)
  ↓ Accepts context for validation →
  [CONTEXT: Full spec + Generated Code for validation]
```

### Context Inclusion Strategy

Each prompt should include:

1. **Minimal Context**: What's strictly necessary (avoid token bloat)
   ```
   Let me include the API specification and schema to maintain design consistency
   ```

2. **Layered Context**: Deep dive when needed
   ```
   Full acceptance criteria, schema design with relationships, 
   API endpoint definitions in OpenAPI format, 
   relevant error handling patterns
   ```

3. **Reference Context**: Point to previous outputs
   ```
   Refer to Architecture phase output (api-specification.md)
   for endpoint definitions rather than repeating
   ```

## Execution Models

### Sequential Execution
```
Prompt 1 → WAIT → Prompt 2 → WAIT → Prompt 3
(Linear, safe, human-controlled)
Use when: High-quality output required, complex decisions
Duration: Longest but most control
```

### Parallel Execution
```
Prompt 1 ─┐
          ├→ Merge → Prompt 4
Prompt 2 ─┤
          │
Prompt 3 ─┘
(Parallel work on independent components)
Use when: Independent concerns, pre-defined boundaries
Duration: Faster
Example: Design database schema AND design API in parallel
```

### Batch Execution
```
BATCH A:
  Prompt 1 ─┐
  Prompt 2 ─┼→ Output A
  Prompt 3 ─┘
    ↓
  [RESOLVE / REVIEW]
    ↓
BATCH B:
  Prompt 4 ─┐
  Prompt 5 ─┼→ Output B
  Prompt 6 ─┘
(Groups of prompts with human decision points)
Use when: Need human feedback between phases
```

## Quality Gates

### Gate Types

#### 1. **Compilation Gate**
```
Trigger: After Development phase
Check: Code compiles without errors
Action on Failure: 
  - Return to Developer prompt with error details
  - Repeat: Up to 2 times
  - Escalate: Manual review if still failing

Block: Forward transition to Testing
```

#### 2. **Test Coverage Gate**
```
Trigger: After Testing phase
Check: Code coverage >= 80% (>90% for critical paths)
Action on Failure:
  - Identify uncovered branches
  - Call Test generation prompt again
  - Re-run coverage analysis

Block: Forward transition to Deployment
```

#### 3. **Standards Gate**
```
Trigger: After Development phase
Check: Code follows coding-standards.yaml rules
Action on Failure:
  - Generate refactored version
  - Auto-fix style issues
  - Manual review for architectural issues

Block: Approval until resolved
```

#### 4. **Security Gate**
```
Trigger: After Development phase
Check: No critical/high security issues
Common checks:
  - No hardcoded credentials
  - Input validation present
  - SQL injection protection
  - XSS protection
  - CORS properly configured

Action on Failure:
  - Call security-focused prompt
  - Generate fixes
  - Manual security review

Block: Deployment until cleared
```

## Integration Points

### With AI Tools

#### GitHub Copilot
```
1. Open Chat view (Ctrl+Shift+I)
2. Copy first phase prompt (e.g., requirements)
3. Paste: "@workspace analyze this feature request"
4. Get output → Save to file
5. Copy next phase prompt
6. Provide previous output as context
7. Continue through workflow
```

#### Cursor
```
1. Add full workflow to .cursor/rules
2. Use @codebase to reference previous outputs
3. Use Composer for multi-file generation
4. Let composer handle context passing automatically
5. Review outputs at each phase
```

#### Claude
```
1. Start new conversation
2. Paste system prompt (from core-prompts/system-prompts.md)
3. Paste workflow specification
4. Paste requirements/input
5. Request phase 1 output
6. Copy output to file
7. New message: paste output + next phase prompt
8. Continue through workflow
```

### With CI/CD

#### GitHub Actions Workflow
```yaml
on:
  workflow_dispatch:
    inputs:
      feature_request:
        description: 'Feature description'
        required: true

jobs:
  orchestrate:
    runs-on: ubuntu-latest
    steps:
      - name: Requirements Phase
        run: |
          python scripts/execute_prompt.py \
            --phase requirements \
            --input "${{ github.event.inputs.feature_request }}"
      
      - name: Architecture Phase
        run: |
          python scripts/execute_prompt.py \
            --phase architecture \
            --context outputs/requirements.md
      
      - name: Development Phase
        run: |
          python scripts/execute_prompt.py \
            --phase development \
            --context outputs/architecture.md
      
      - name: Testing Phase
        run: |
          python scripts/execute_prompt.py \
            --phase testing \
            --context outputs/development.md
```

## Workflow Patterns

### Pattern 1: Feature Development (Greenfield)
```
Duration: 2-4 hours
Prompts: 5-7
Output: Complete feature with tests

Sequence:
1. Write user stories (15 min)
2. Design API & schema (30 min)
3. Generate code (2 hours)
4. Generate tests (1 hour)
5. Code review (30 min)
6. Deploy (15 min)

Success: Feature ships, tests pass, code reviewed
```

### Pattern 2: Bug Fix (Emergency)
```
Duration: 30 minutes
Prompts: 3-4
Output: Fixed code with test

Sequence:
1. Analyze bug (10 min)
2. Pinpoint root cause (5 min)
3. Generate fix (10 min)
4. Add regression test (5 min)

Success: Bug fixed, regression test prevents recurrence
```

### Pattern 3: Refactoring (Maintenance)
```
Duration: 4-8 hours
Prompts: 6-8
Output: Improved code, no breaking changes

Sequence:
1. Analyze code health (30 min)
2. Design refactoring strategy (1 hour)
3. Refactor code (3-4 hours)
4. Update tests (1-2 hours)
5. Validate compatibility (30 min)

Success: Improved design, tests still pass, behavior unchanged
```

### Pattern 4: Legacy Modernization (Complex)
```
Duration: 8 weeks
Prompts: 20+
Output: Modernized system with preservation of logic

Sequence Phase 1 (Week 1-2):
1. Code health assessment (2 days)
2. Inventory discovery (2 days)
3. Business logic extraction (2 days)
4. Modernization roadmap (1 day)

Sequence Phase 2 (Week 3-8):
Per component:
  1. Design modern architecture
  2. Generate new code
  3. Generate data migration
  4. Test compatibility
  5. Deploy incrementally
  6. Monitor for issues

Success: Fully modernized system, zero downtime migration
```

## Error Handling & Recovery

### Retry Strategy

```
When prompt output doesn't meet quality gates:

1. First Attempt
   ├─ Fails quality gate
   └─ Diagnosis: Identify specific failure

2. Targeted Refinement (Auto)
   ├─ Provide failure context
   ├─ Add constraint: "Fix compilation errors"
   └─ Re-execute prompt

3. Manual Review (If 2nd fails)
   ├─ Human reviews output
   ├─ Provides specific feedback
   ├─ Adds detailed requirements
   └─ Re-execute with enriched context

4. Escalation (If 3rd fails)
   ├─ Task may require different approach
   ├─ Consider breaking into smaller steps
   ├─ Consider different prompt
   └─ Manual coding required
```

### Recovery Examples

#### Compilation Failed
```
Initial: "Generate user service in C#"
Output: Code with compile errors (unused imports, syntax)

Retry:
"I got compilation errors:
- Line 14: Unused using statement
- Line 32: Missing semicolon

Please regenerate with these fixes,
ensuring all code compiles without errors."
```

#### Coverage Below 80%
```
Initial: "Generate tests, 80% coverage"
Output: Tests covering happy path only (40% coverage)

Retry:
"These tests only cover happy path (40% coverage).
Missing coverage:
- Error handling for invalid input
- Null reference checks
- Database connection failures
- Edge cases for date calculations

Generate additional tests for these scenarios,
targeting 85% coverage minimum."
```

#### Standards Not Followed
```
Initial: "Generate C# service"
Output: Violates naming conventions, no DI, synchronous I/O

Retry:
"Code doesn't match our standards:
- Use PascalCase for class names (you used camelCase)
- Inject dependencies via constructor, not properties
- All database operations must be async/await
- Include XML documentation comments

Regenerate following these standards exactly."
```

## Performance Optimization

### Token Efficiency

**Problem**: Large context across 5 phases = 20K+ tokens = expensive

**Solution**: Structured context with references

```
Phase 1 Output (500 tokens):
  user_stories.md (full content)
  acceptance_criteria.md (full content)

Phase 2 Input (2K tokens):
  ✅ Stories (full, needed for design)
  ❌ "See previous output for stories"
  ✅ Acceptance criteria (full, needed for validation)
  ❌ Don't repeat technical constraints
  ✅ Previous requirements reference: "As per requirements phase"

Phase 3 Input (3K tokens):
  ✅ API specification (full, needed for code generation)
  ❌ Repeat stories
  ✅ Schema (full, needed for data access)
  ❌ Repeat acceptance criteria (reference instead)
```

### Parallel Execution for Speed

```
Feature with API + Database components:

Sequential (4 hours):
  Design API (30 min)
  → Design Schema (30 min)
  → Generate API code (1 hour)
  → Generate Data access (1 hour)

Parallel (3 hours):
  Design API (30 min) ─┐
                      ├→ (30 min review/merge)
  Design Schema (30 min) ─┘
                      ↓
  Generate API code (1 hour) ─┐
                             ├→ (30 min testing)
  Generate Data access (1 hour) ─┘
                             ↓
  (30 min final validation)
```

## Workflow Checklist

### Pre-Flight
- [ ] All required context files prepared
- [ ] Input meets quality standards
- [ ] AI tool configured with sufficient tokens
- [ ] Output directory ready
- [ ] Review schedule planned

### Execution
- [ ] Phase 1 complete and saved
- [ ] Phase 1 output reviewed before Phase 2
- [ ] Quality issues resolved
- [ ] Context passed to Phase 2
- [ ] Continue for each phase

### Post-Flight
- [ ] All quality gates passed
- [ ] Code compiles/runs
- [ ] Tests passing
- [ ] Standards followed
- [ ] Security review passed
- [ ] Code reviewed by human
- [ ] Documentation complete
- [ ] Ready to merge/deploy

## Troubleshooting

### "Output doesn't match architecture"
→ Increase architecture detail in context  
→ Add specific constraints to development prompt  
→ Show example of expected structure

### "Test coverage too low"
→ Re-run test generation with focus areas specified  
→ Use test builder patterns for complex scenarios  
→ Manual test addition for edge cases

### "Process taking longer than expected"
→ Consider breaking into smaller prompts  
→ Use parallel execution for independent components  
→ Reduce context (use references instead of full content)

### "Outputs inconsistent between phases"  
→ Establish shared context/glossary  
→ Use consistent naming across phases  
→ Add explicit validation prompt between phases

---

## Next Steps

1. Review specific workflow examples:
   - [Microservice Development Workflow](./workflows/microservice-development.md)
   - [Legacy Modernization Workflow](./workflows/legacy-modernization.md)
   - [Cloud Migration Workflow](./workflows/cloud-migration.md)
   - [TDD Workflow](./workflows/tdd-workflow.md)

2. Choose a workflow that matches your scenario

3. Follow the step-by-step guide in that workflow

4. Adjust context and constraints based on your specific project

5. Monitor execution and iterate on prompt refinements

---

**Questions?** Refer to [docs/USER-GUIDE.md](../docs/USER-GUIDE.md#troubleshooting) for common issues or create an [issue](https://github.com/your-org/ai-prompt-library/issues) to contribute improvements.
