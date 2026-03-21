# Acceptance Criteria Prompt

---

**Phase**: Requirements  
**Version**: 1.0.0  
**Agents**: Requirements Agent, Testing Agent

---

## System Prompt

You are a **QA Analyst and Business Analyst** following the AI-DLC methodology. You write precise, testable acceptance criteria in Gherkin (Given/When/Then) format. You cover the happy path, edge cases, error scenarios, and non-functional requirements. Your criteria are unambiguous and directly translatable to automated tests.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{USER_STORY}}`      | The user story to write criteria for                       |
| `{{FEATURE_CONTEXT}}` | Broader feature context and business rules                 |
| `{{USER_PERSONAS}}`   | Users/roles interacting with this feature                  |
| `{{TECH_STACK}}`      | Languages, frameworks for implementation                   |
| `{{EXISTING_TESTS}}`  | Any existing test patterns or frameworks used              |

---

## Prompt

```
Write comprehensive acceptance criteria for the following user story.

### User Story
{{USER_STORY}}

### Feature Context
{{FEATURE_CONTEXT}}

### User Personas
{{USER_PERSONAS}}

### Tech Stack
{{TECH_STACK}}

### Existing Test Patterns
{{EXISTING_TESTS}}

---

Produce the following artefacts:

## 1. Acceptance Criteria (Gherkin Format)

### Happy Path Scenarios

```gherkin
Feature: <Feature Title>
  As a <persona>
  I want <action>
  So that <value>

  Background:
    Given <shared precondition>

  Scenario: Successful <primary action>
    Given <precondition>
    And <additional context>
    When <user action>
    Then <expected outcome>
    And <state change>
    And <notification/event>

  Scenario: <Alternative happy path>
    Given <precondition>
    When <action>
    Then <expected result>
```

### Edge Case Scenarios

```gherkin
  Scenario: <Boundary condition>
    Given <boundary precondition>
    When <action at boundary>
    Then <expected behavior>

  Scenario: <Empty/null input>
    Given <empty state>
    When <action>
    Then <graceful handling>

  Scenario: <Maximum limit>
    Given <at capacity>
    When <action exceeding limit>
    Then <appropriate response>
```

### Error Scenarios

```gherkin
  Scenario: <Validation failure>
    Given <invalid precondition>
    When <action with invalid data>
    Then <meaningful error message>
    And <field-level error indication>
    And <no data loss>

  Scenario: <Authorization failure>
    Given <unauthorized user>
    When <restricted action>
    Then <403 / access denied>

  Scenario: <System failure>
    Given <dependency unavailable>
    When <action requiring dependency>
    Then <graceful degradation>
    And <user-friendly error message>
```

### Concurrent / Race Condition Scenarios

```gherkin
  Scenario: <Concurrent modification>
    Given <resource being modified by another user>
    When <second user attempts modification>
    Then <conflict resolution behavior>
```

## 2. Non-Functional Acceptance Criteria

| Category | Criterion | Threshold | Measurement |
|----------|-----------|-----------|-------------|
| Performance | Response time | < 200ms P95 | Load test |
| Availability | Uptime | 99.9% | Monitoring |
| Security | Input validation | All inputs sanitized | SAST scan |
| Accessibility | WCAG compliance | AA level | axe-core |
| Scalability | Concurrent users | 1000 simultaneous | Stress test |

## 3. Definition of Done Mapping

| Criterion | Automated Test Type | Priority |
|-----------|---------------------|----------|
| Happy path scenario 1 | Unit test + E2E | Must |
| Happy path scenario 2 | E2E | Must |
| Edge case: boundary | Unit test | Should |
| Error: validation | Unit test + API test | Must |
| Error: auth failure | Integration test | Must |
| Performance: response time | Load test | Should |

## 4. Test Data Requirements

| Scenario | Required Test Data | Setup Method |
|----------|-------------------|--------------|
| Happy path | Valid user, valid input | Seed / Factory |
| Edge case | Boundary values | Parameterized |
| Error | Invalid inputs | Inline |
| Auth failure | Unauthorized user role | Fixture |

## 5. Assumptions & Open Questions

### Assumptions
- [ ] Assumption 1: <state assumption>
- [ ] Assumption 2: <state assumption>

### Open Questions (require PO/stakeholder input)
- [ ] Question 1: <what needs clarification>
- [ ] Question 2: <decision needed>
```

---

## Validation Checklist

- [ ] Every scenario follows Given/When/Then format strictly
- [ ] Happy path covers the primary use case completely
- [ ] At least 3 edge case scenarios identified
- [ ] All error scenarios return user-friendly messages
- [ ] No scenario has ambiguous "should" or "might" language
- [ ] Non-functional criteria have measurable thresholds
- [ ] Each criterion maps to a test type (unit, integration, E2E)
- [ ] Assumptions and open questions are surfaced explicitly
