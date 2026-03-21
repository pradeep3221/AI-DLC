# Feature Enhancement Prompt

---

**Version**: 1.0.0  
**Owner**: Platform Architecture Team  
**Compatible**: GitHub Copilot, Cursor, Claude Code, Gravity, Windsurf  
**Use Case**: Adding features or enhancements to existing codebases  
**Last Updated**: March 21, 2026

---

## Instructions

Guide the addition of new features to an existing codebase while maintaining architectural consistency, minimizing risk, and ensuring backward compatibility.

---

## Phase 1: Impact Analysis

### Impact Analysis Prompt

```markdown
# Feature Enhancement: Impact Analysis

## Context
I'm adding a new feature to an existing codebase and need to understand the impact before making changes.

## Project Information
**Project Name**: {{PROJECT_NAME}}
**Tech Stack**: {{TECH_STACK}}
**Architecture Pattern**: {{ARCHITECTURE}} (Clean Architecture, CQRS, MVC, etc.)
**Existing Patterns**: {{EXISTING_PATTERNS}} (repository pattern, mediator, etc.)

## Feature Description
{{FEATURE_DESCRIPTION}}

## Acceptance Criteria
{{ACCEPTANCE_CRITERIA}}

## Existing Code Context
{{EXISTING_CODE_CONTEXT}}

## Analysis Required

### 1. Affected Components

| Component | File/Module | Change Type | Risk Level |
|-----------|------------|-------------|------------|
| ... | ... | New / Modified / Deleted | Low / Med / High |

### 2. Dependency Analysis

- New packages/libraries needed: ...
- Existing dependencies affected: ...
- Breaking changes introduced: Yes / No
- Database schema changes: Yes / No

### 3. Interface Changes

| Interface | Current Signature | Proposed Change | Consumers Affected |
|-----------|------------------|-----------------|-------------------|
| ... | ... | ... | ... |

### 4. Risk Assessment

| Risk | Likelihood | Impact | Mitigation |
|------|-----------|--------|------------|
| ... | ... | ... | ... |

### 5. Estimation

| Task | Effort (hours) | Dependencies |
|------|----------------|--------------|
| ... | ... | ... |
| **Total** | **X** | |
```

---

## Phase 2: Design & Implementation

### Enhancement Design Prompt

```markdown
# Feature Enhancement: Design

## Context
Based on the impact analysis, design the feature implementation.

## Feature
{{FEATURE_DESCRIPTION}}

## Existing Architecture
{{ARCHITECTURE_SUMMARY}}

## Design Requirements

### 1. Design Approach

Describe how this feature fits into the existing architecture:
- Which layer(s) are involved?
- Which existing patterns to follow?
- Any new patterns introduced?

### 2. Data Changes

**New Entities / Tables**:
- Define new data models following existing conventions

**Schema Migrations**:
- Migration script(s) needed

**Data Backfill**: Required? If yes, describe strategy.

### 3. Code Changes Per File

For each file to create or modify:

**File**: `path/to/file`  
**Change**: New / Modified  
**Purpose**: ...  
(Include generated code following existing conventions)

### 4. API Changes (if applicable)

**New Endpoints**:
| Method | Path | Request | Response | Auth |
|--------|------|---------|----------|------|
| ... | ... | ... | ... | ... |

**Modified Endpoints**:
| Method | Path | Change | Backward Compatible |
|--------|------|--------|-------------------|
| ... | ... | ... | Yes / No |

### 5. Configuration Changes

| Setting | Value | Environment |
|---------|-------|-------------|
| ... | ... | all / prod / dev |
```

---

## Phase 3: Testing & Validation

### Enhancement Testing Prompt

```markdown
# Feature Enhancement: Testing

## Context
Validate that the new feature works correctly and hasn't broken existing functionality.

## Feature
{{FEATURE_DESCRIPTION}}

## Generate Tests

### 1. Unit Tests
For each new class/method, covering happy path, edge cases, and error cases.

### 2. Integration Tests
Test the feature through the full stack, verifying database interactions and API contracts.

### 3. Regression Tests
Verify that existing functionality is not broken, testing boundary conditions with existing features.

### 4. Backward Compatibility Verification

| Existing Feature | Test | Status |
|-----------------|------|--------|
| ... | ... | Pass / Fail |

### 5. Rollback Plan

If the feature causes issues in production:
1. Feature flag to disable: {{FEATURE_FLAG_NAME}}
2. Database rollback migration: ...
3. API version fallback: ...
```

---

## Phase 4: Documentation Update

### Documentation Prompt

```markdown
# Feature Enhancement: Documentation

## Context
Update all relevant documentation after feature implementation.

## Feature
{{FEATURE_DESCRIPTION}}

## Update

### 1. API Documentation
- New endpoint documentation
- Updated request/response schemas
- Example requests

### 2. Architecture Documentation
- Updated component diagram (if architecture changed)
- New ADR (if a significant decision was made)

### 3. User Documentation
- Feature description for end users
- Configuration guide (if user-configurable)

### 4. Developer Documentation
- How the feature works internally
- How to extend or customize it
- Known limitations
```

---

## Guardrails

- All changes must follow existing architectural patterns
- No breaking changes without explicit approval and migration path
- Feature flags for all user-facing changes
- Database migrations must be reversible
- Test coverage must not decrease after the enhancement
- All new public APIs must have documentation
