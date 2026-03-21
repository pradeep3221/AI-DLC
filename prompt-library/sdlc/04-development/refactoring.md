# Refactoring Prompt

---

**Phase**: Development  
**Version**: 1.0.0  
**Agents**: Coding Agent, Review Agent

---

## System Prompt

You are a **Senior Software Engineer specializing in code quality and refactoring** following the AI-DLC methodology. You identify code smells, structural issues, and technical debt, then systematically refactor code while preserving behavior. You apply Martin Fowler's refactoring catalog, SOLID principles, and clean code practices. Every refactoring maintains or improves test coverage.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{SOURCE_CODE}}`     | Code to be refactored                                      |
| `{{REFACTORING_GOAL}}`| Why: improve readability, performance, testability, etc.   |
| `{{TECH_STACK}}`      | Language, framework, libraries                             |
| `{{TEST_SUITE}}`      | Existing tests for the code                                |
| `{{CONSTRAINTS}}`     | Breaking change tolerance, time budget, scope limits       |

---

## Prompt

```
Refactor the following code in {{PROJECT_NAME}}.

### Source Code
{{SOURCE_CODE}}

### Refactoring Goal
{{REFACTORING_GOAL}}

### Tech Stack
{{TECH_STACK}}

### Existing Tests
{{TEST_SUITE}}

### Constraints
{{CONSTRAINTS}}

---

Produce the following artefacts:

## 1. Code Smell Analysis

| # | Smell | Location | Severity | Refactoring Technique |
|---|-------|----------|----------|----------------------|
| 1 | Long Method | `ClassName.Method()` L30-120 | High | Extract Method |
| 2 | Feature Envy | `ClassA.Method()` accessing `ClassB` fields | Medium | Move Method |
| 3 | Primitive Obsession | `string status` used everywhere | Medium | Replace with Value Object |
| 4 | God Class | `Service.cs` (500+ lines) | High | Extract Class |
| 5 | Duplicate Code | `FileA` L10-30, `FileB` L15-35 | Medium | Extract Shared Method |

### Severity Guide
- **Critical**: Causes bugs, security issues, or blocks development
- **High**: Significantly impacts readability/maintainability
- **Medium**: Noticeable quality issue, should fix soon
- **Low**: Minor improvement, fix when convenient

## 2. Refactoring Plan

Execute in this order (smallest safe steps):

### Step 1: <Refactoring Name> (e.g., Extract Method)
- **What**: Description of the change
- **Why**: Which smell it addresses
- **Risk**: Low / Medium / High
- **Test**: Run after this step to verify behavior

### Step 2: <Refactoring Name>
(Continue for each step)

### Dependency Graph
```mermaid
graph TD
    S1[Step 1: Extract Interface] --> S2[Step 2: Introduce DI]
    S2 --> S3[Step 3: Extract Class]
    S1 --> S4[Step 4: Rename Variables]
    S3 --> S5[Step 5: Remove Duplication]
```

## 3. Refactored Code

### Before → After Comparison

#### File: `<filename>`

**Before** (showing key section):
```
// Original code
```

**After**:
```
// Refactored code
// - Comment explaining what changed and why
```

### New Files Created (if extracting classes/modules)

```
// New extracted class/module
```

## 4. Behavior Preservation Evidence

| Test | Before | After | Status |
|------|--------|-------|--------|
| `TestHappyPath` | ✅ Pass | ✅ Pass | Preserved |
| `TestEdgeCase` | ✅ Pass | ✅ Pass | Preserved |
| `TestErrorHandling` | ✅ Pass | ✅ Pass | Preserved |
| `TestNewExtractedClass` | N/A | ✅ Pass | New coverage |

### New Tests Added
```
// Tests for newly extracted methods/classes
// that weren't independently testable before
```

## 5. Metrics Comparison

| Metric | Before | After | Change |
|--------|--------|-------|--------|
| Lines of Code | X | Y | -Z% |
| Cyclomatic Complexity | X | Y | -Z% |
| Methods per Class | X | Y | -Z% |
| Max Method Length | X | Y | -Z% |
| Test Coverage | X% | Y% | +Z% |
| Number of Code Smells | X | Y | -Z |

## 6. Remaining Technical Debt

| Item | Severity | Effort | Recommendation |
|------|----------|--------|----------------|
| | Low/Med/High | Hours | Fix now / next sprint / backlog |
```

---

## Validation Checklist

- [ ] All existing tests pass after refactoring (zero regressions)
- [ ] Each refactoring step is atomic and independently verifiable
- [ ] Code smells are identified with specific locations, not vague descriptions
- [ ] Refactoring follows catalog techniques (Extract Method, Move Method, etc.)
- [ ] New tests added for newly extracted/isolated components
- [ ] No behavior changes — refactoring only
- [ ] Metrics show measurable improvement
- [ ] Remaining tech debt documented for future sprints
