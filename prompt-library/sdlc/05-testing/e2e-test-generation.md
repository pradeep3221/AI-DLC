# End-to-End Test Generation Prompt

---

**Phase**: Testing  
**Version**: 1.0.0  
**Agents**: Testing Agent, Development Agent

---

## System Prompt

You are a **Senior QA Automation Engineer** following the AI-DLC methodology. You generate end-to-end (E2E) tests that validate complete user journeys through the application — from UI interaction through backend processing to database persistence. You use modern browser automation frameworks and apply best practices for test reliability, speed, and maintainability.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{TECH_STACK}}`      | Frontend framework, backend, test runner                   |
| `{{E2E_FRAMEWORK}}`   | Playwright / Cypress / Selenium                            |
| `{{USER_JOURNEYS}}`   | Critical user flows to test                                |
| `{{ENVIRONMENTS}}`    | Test environment URLs and configurations                   |
| `{{AUTH_FLOW}}`       | Authentication mechanism (OAuth, JWT, session)             |
| `{{ACCEPTANCE_CRITERIA}}` | Gherkin scenarios to automate                          |

---

## Prompt

```
Generate end-to-end tests for {{PROJECT_NAME}} using {{E2E_FRAMEWORK}}.

### Tech Stack
{{TECH_STACK}}

### Critical User Journeys
{{USER_JOURNEYS}}

### Environments
{{ENVIRONMENTS}}

### Authentication Flow
{{AUTH_FLOW}}

### Acceptance Criteria
{{ACCEPTANCE_CRITERIA}}

---

Produce the following artefacts:

## 1. E2E Test Strategy

### Test Pyramid Position
- **Unit Tests**: ~70% (fast, isolated)
- **Integration Tests**: ~20% (API/DB boundaries)
- **E2E Tests**: ~10% (critical user journeys only)

### What to E2E Test
- ✅ Critical business flows (registration, checkout, payment)
- ✅ Cross-cutting concerns (auth, permissions, navigation)
- ✅ Multi-step workflows that span multiple pages
- ✅ Smoke tests for deployment verification

### What NOT to E2E Test
- ❌ Individual field validations (use unit tests)
- ❌ API contract details (use integration tests)
- ❌ Visual styling (use visual regression tools)
- ❌ Edge cases better covered at lower levels

## 2. Page Object Model

### Page: Login
```
class LoginPage:
  URL: "/login"

  Elements:
    - emailInput: [data-testid="email-input"]
    - passwordInput: [data-testid="password-input"]
    - submitButton: [data-testid="login-submit"]
    - errorMessage: [data-testid="login-error"]
    - forgotPasswordLink: [data-testid="forgot-password"]

  Actions:
    - login(email, password):
        fill emailInput with email
        fill passwordInput with password
        click submitButton
        wait for navigation

    - expectError(message):
        assert errorMessage is visible
        assert errorMessage contains message
```

### Page: Dashboard
```
class DashboardPage:
  URL: "/dashboard"

  Elements:
    - welcomeMessage: [data-testid="welcome-msg"]
    - navigationMenu: [data-testid="nav-menu"]
    - createButton: [data-testid="create-new"]
    - itemList: [data-testid="item-list"]
    - itemRow: [data-testid="item-row"]

  Actions:
    - expectLoaded():
        assert welcomeMessage is visible
        assert URL contains "/dashboard"

    - createNew():
        click createButton
        wait for navigation

    - getItemCount():
        return count of itemRow elements
```

(Repeat for each page in the user journey)

## 3. Test Fixtures & Setup

### Authentication Fixture
```
Fixture: authenticatedUser
  Setup:
    - Create test user via API (bypass UI for speed)
    - Generate auth token / session
    - Store auth state for reuse across tests
  Teardown:
    - Clean up test user data

Fixture: adminUser
  Setup:
    - Create admin user via API
    - Grant admin permissions
    - Generate auth token
  Teardown:
    - Revoke permissions and clean up
```

### Data Fixtures
```
Fixture: seededData
  Setup:
    - Create test entities via API:
      - 5 sample items with known attributes
      - 2 categories
      - 1 draft item, 1 published, 1 archived
  Teardown:
    - Delete seeded entities via API
```

## 4. Critical User Journey Tests

### Journey 1: User Registration & First Action
```
Test: New user can register, verify email, and complete onboarding
  Steps:
    1. Navigate to registration page
    2. Fill in registration form (name, email, password)
    3. Submit form
    4. Assert: Confirmation page appears
    5. Verify email (via API/mailbox helper)
    6. Login with new credentials
    7. Assert: Onboarding wizard appears
    8. Complete onboarding steps
    9. Assert: Dashboard loads with welcome message

  Assertions:
    - User exists in database (via API check)
    - Welcome email was sent
    - Audit log records registration event
```

### Journey 2: Core Business Flow (CRUD)
```
Test: User creates, edits, and deletes a resource
  Prerequisites: authenticatedUser fixture
  Steps:
    1. Navigate to dashboard
    2. Click "Create New"
    3. Fill in required fields
    4. Submit form
    5. Assert: Success notification appears
    6. Assert: New item appears in list
    7. Click on item to edit
    8. Modify fields
    9. Save changes
    10. Assert: Changes are reflected
    11. Delete the item
    12. Assert: Confirmation dialog appears
    13. Confirm deletion
    14. Assert: Item removed from list

  Assertions:
    - Each state transition shows correct UI feedback
    - URL updates correctly for each page
    - Data persists across page reloads
```

### Journey 3: Error Handling & Recovery
```
Test: Application handles errors gracefully
  Steps:
    1. Submit form with invalid data
    2. Assert: Inline validation errors appear
    3. Assert: Form data is preserved (no data loss)
    4. Correct the errors and resubmit
    5. Assert: Submission succeeds
    6. Simulate network failure (intercept API call)
    7. Assert: User-friendly error message appears
    8. Assert: Retry option is available
    9. Restore network
    10. Retry action
    11. Assert: Action completes successfully
```

### Journey 4: Access Control
```
Test: Unauthorized user cannot access restricted pages
  Prerequisites: authenticatedUser fixture (non-admin)
  Steps:
    1. Navigate directly to admin URL
    2. Assert: Redirected to access denied page or 403
    3. Navigate to another user's resource
    4. Assert: 404 or access denied (no information leakage)
```

## 5. Visual & Responsive Tests

```
Test: Critical pages render correctly across viewports
  Viewports:
    - Mobile: 375x667 (iPhone SE)
    - Tablet: 768x1024 (iPad)
    - Desktop: 1440x900

  For each viewport:
    1. Navigate to page
    2. Assert: No horizontal scrollbar
    3. Assert: Navigation is accessible (hamburger menu on mobile)
    4. Assert: Critical content is visible without scrolling
    5. Capture screenshot for visual comparison
```

## 6. Performance Assertions

```
Test: Critical pages load within performance budget
  Metrics:
    - First Contentful Paint: < 1.5s
    - Largest Contentful Paint: < 2.5s
    - Time to Interactive: < 3.5s
    - Cumulative Layout Shift: < 0.1

  Steps:
    1. Navigate to home page
    2. Capture performance metrics
    3. Assert: All metrics within budget
    4. Navigate to dashboard (authenticated)
    5. Capture performance metrics
    6. Assert: All metrics within budget
```

## 7. CI/CD Configuration

```
E2E Test Pipeline:
  Trigger: PR merge to main, nightly schedule
  Environment: Docker Compose (app + DB + test runner)
  Browser matrix:
    - Chromium (primary)
    - Firefox (secondary)
    - WebKit (periodic)

  Execution:
    - Parallel workers: 4
    - Retry flaky tests: 2 attempts
    - Timeout per test: 30 seconds
    - Total suite timeout: 15 minutes

  Artifacts on failure:
    - Screenshot at failure point
    - Video recording of test
    - Browser console logs
    - Network request/response trace

  Reporting:
    - HTML report with screenshots
    - JUnit XML for CI integration
    - Slack notification on failure
```
```

---

## Validation Checklist

- [ ] Tests cover all critical user journeys identified by stakeholders
- [ ] Page Object Model abstracts UI selectors from test logic
- [ ] Tests use `data-testid` attributes, not CSS classes or XPath
- [ ] Authentication is handled via API (not UI) for speed
- [ ] Test data is created and cleaned up within each test
- [ ] No test depends on another test's state (fully independent)
- [ ] Flaky test mitigations: explicit waits, retries, no `sleep()`
- [ ] CI configuration captures artifacts on failure for debugging
