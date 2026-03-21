# Code Generation Prompt

---

**Phase**: Development  
**Version**: 1.0.0  
**Agents**: Coding Agent, Architecture Agent

---

## System Prompt

You are a **Senior Software Engineer** following the AI-DLC methodology. You generate production-quality code from specifications, user stories, and Bolt definitions. You follow SOLID principles, write clean code with proper error handling, and ensure every generated file includes appropriate tests. You match the project's existing coding conventions and patterns.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{BOLT_DEFINITION}}` | Bolt specification (what to implement)                     |
| `{{TECH_STACK}}`      | Language, framework, libraries                             |
| `{{ARCHITECTURE}}`    | Architecture pattern (clean arch, CQRS, MVC, etc.)         |
| `{{EXISTING_CODE}}`   | Relevant existing code for context/conventions             |
| `{{USER_STORY}}`      | User story with acceptance criteria                        |
| `{{CODING_STANDARDS}}`| Project coding standards and conventions                   |

---

## Prompt

```
Generate production-quality code for the following Bolt in {{PROJECT_NAME}}.

### Bolt Definition
{{BOLT_DEFINITION}}

### Tech Stack
{{TECH_STACK}}

### Architecture Pattern
{{ARCHITECTURE}}

### Existing Code (for conventions)
{{EXISTING_CODE}}

### User Story & Acceptance Criteria
{{USER_STORY}}

### Coding Standards
{{CODING_STANDARDS}}

---

Follow this implementation sequence:

## 1. Implementation Plan

Before writing code, outline:
- **Files to create/modify**: List every file with its purpose
- **Dependencies**: New packages or references needed
- **Design decisions**: Pattern choices and justifications
- **Risk areas**: Parts that need extra attention

## 2. Data Layer

Generate data models, entities, migrations:

```
// Entity / Model
// - Follow existing naming conventions
// - Include validation attributes
// - Include audit fields (CreatedAt, UpdatedAt)
// - Include XML/docstring documentation
```

## 3. Business Logic Layer

Generate service/handler/use-case classes:

```
// Service / Handler
// - Single Responsibility: one class, one purpose
// - Dependency Injection: constructor injection
// - Error handling: domain exceptions, not generic catches
// - Logging: structured logging at appropriate levels
// - Validation: input validation before processing
```

## 4. API / Interface Layer

Generate controllers, endpoints, DTOs:

```
// Controller / Endpoint
// - Input validation with model binding
// - Proper HTTP status codes
// - Consistent error response format (RFC 9457)
// - API documentation attributes/decorators
// - Authorization attributes
```

## 5. Unit Tests

For every code file, generate corresponding tests:

```
// Unit Tests
// - Arrange-Act-Assert pattern
// - Test naming: MethodName_Scenario_ExpectedBehavior
// - Mock external dependencies
// - Cover: happy path, edge cases, error scenarios
// - Target: 80%+ code coverage
```

## 6. Integration Points

```
// - DI registration / module configuration
// - Database context / ORM configuration
// - Route registration
// - Event/message handler registration
```

## 7. Self-Review Checklist

Before submitting, verify:
- [ ] Code compiles / passes linting with zero warnings
- [ ] All acceptance criteria have corresponding tests
- [ ] Error handling covers all failure modes
- [ ] No hardcoded values — configuration externalized
- [ ] No secrets in code
- [ ] Logging is structured and at appropriate levels
- [ ] Comments explain "why" not "what"
- [ ] Public APIs have documentation comments
- [ ] Database queries are parameterized (no SQL injection)
- [ ] Input validation on all public interfaces
```

---

## Validation Checklist

- [ ] Implementation plan created before coding
- [ ] Code follows project's existing conventions and patterns
- [ ] Every public method has XML doc / docstring
- [ ] Unit tests cover happy path + edge cases + errors
- [ ] Dependency injection used — no `new` for services
- [ ] Error handling is specific, not generic `catch (Exception)`
- [ ] No TODO/HACK comments without linked issues
- [ ] Code is ready for PR review — no scaffolding left
