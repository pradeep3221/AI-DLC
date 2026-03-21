# Output Validation Guide

---

**Version**: 1.0.0  
**Purpose**: Rules for validating AI-generated code before merging into any AI-DLC project.

---

## 1. Automated Checks (Must Pass)

| Check                        | Tool / Command                              | Pass Criteria           |
|------------------------------|---------------------------------------------|-------------------------|
| **Compilation / Build**      | `dotnet build`, `npm run build`, `flutter build` | Zero errors             |
| **Linter**                   | `dotnet format --verify-no-changes`, `ruff check .`, `eslint .` | Zero warnings at default config |
| **Unit Tests**               | `dotnet test`, `pytest`, `vitest`, `flutter test` | 100 % pass, ≥ 80 % coverage |
| **Type Check**               | `tsc --noEmit`, `pyright`, `dart analyze`   | Zero errors             |
| **Security Scan**            | `dotnet list package --vulnerable`, `pip audit`, `npm audit` | Zero high/critical      |
| **License Audit**            | `license-checker`, `pip-licenses`, `dotnet-delice` | No copyleft in proprietary |
| **Docker Build**             | `docker build .`                            | Image builds without error |

---

## 2. Structural Validation

### 2.1 File Organisation
- [ ] New files placed in the correct layer (Controllers/, Services/, Repositories/ etc.)
- [ ] No business logic in controllers or route handlers
- [ ] Configuration in `appsettings.json` / `.env` — not hardcoded

### 2.2 Naming Conventions
- [ ] Classes: PascalCase (.NET, Dart), snake_case for Python modules
- [ ] Files match class names (.NET) or follow framework convention
- [ ] Tests suffixed with `Tests` / `_test` / `.test.ts`

### 2.3 Dependency Injection
- [ ] Services registered in DI container — no manual `new Service()` in .NET
- [ ] Python: dependency injection via FastAPI `Depends()`
- [ ] Angular/React: services provided via module or context

---

## 3. Code Quality Review

### 3.1 Error Handling
- [ ] All external calls wrapped in try/catch or Result pattern
- [ ] Custom exceptions with meaningful messages
- [ ] Global exception handler returns standard ProblemDetails / RFC 7807

### 3.2 Logging
- [ ] Structured logging with correlation IDs
- [ ] No sensitive data logged (passwords, tokens, PII)
- [ ] Log levels appropriate (Information for happy path, Warning for recoverable, Error for failures)

### 3.3 API Design
- [ ] RESTful resource naming (plural nouns, no verbs)
- [ ] Consistent response envelope or direct resource return
- [ ] Pagination on list endpoints
- [ ] OpenAPI/Swagger annotations present

---

## 4. Test Quality

### 4.1 Coverage
- [ ] New code has corresponding unit tests
- [ ] Edge cases covered (null, empty, boundary values)
- [ ] Negative / failure paths tested

### 4.2 Test Isolation
- [ ] No dependency on external services (use mocks/stubs)
- [ ] Tests can run in parallel without shared mutable state
- [ ] Integration tests use test containers or in-memory databases

---

## 5. Documentation

- [ ] Public APIs have XML doc / docstrings / JSDoc
- [ ] README updated if new setup steps introduced
- [ ] Breaking changes noted in commit message or CHANGELOG

---

## 6. Rejection Criteria

AI-generated output **must be rejected** if any of the following are true:

1. **Does not compile or build**
2. **Introduces known-vulnerable dependencies**
3. **Contains hardcoded secrets or credentials**
4. **Fails existing tests**
5. **Includes commented-out "TODO: implement" stubs without implementation**
6. **Violates security-rules.yaml critical rules**
7. **Copy-pastes large blocks without attribution (license risk)**

---

## 7. Acceptance Workflow

```
AI generates code
       │
       ▼
 ┌───────────────┐
 │ Automated CI   │──── Fail ──▶ Reject & re-prompt
 │ (build, test,  │
 │  lint, scan)   │
 └──────┬────────┘
        │ Pass
        ▼
 ┌───────────────┐
 │ Structural     │──── Fail ──▶ Reject & re-prompt
 │ Review         │
 └──────┬────────┘
        │ Pass
        ▼
 ┌───────────────┐
 │ Human Code     │──── Fail ──▶ Revision comments
 │ Review         │
 └──────┬────────┘
        │ Approve
        ▼
     ✅ Merge
```

---

## 8. Factual Accuracy Validation

AI-generated output must be validated for **factual correctness** in addition to structural and functional quality. These checks prevent hallucinated APIs, fabricated references, and ungrounded assumptions from reaching production.

### 8.1 Dependency & API Verification
- [ ] Every imported package exists in the project's dependency manifest (`package.json`, `requirements.txt`, `.csproj`)
- [ ] Every method, class, or API referenced exists in the specified library version
- [ ] No phantom NuGet / PyPI / npm packages are introduced
- [ ] Version numbers match the project's pinning strategy

### 8.2 Assumption Tracking
- [ ] All assumptions are documented in an explicit **Assumptions** section
- [ ] No silent infrastructure assumptions (Redis, message queues, etc.) without verification
- [ ] New dependencies are declared under **New Dependencies Required**
- [ ] Environment variables and configuration keys reference existing `.env` or `appsettings.json` entries

### 8.3 Reference & URL Integrity
- [ ] No fabricated documentation URLs, StackOverflow links, or GitHub issue references
- [ ] External references marked as "unverified" or sourced from project context
- [ ] Performance claims, benchmarks, and cost figures qualified with source or flagged as estimates

### 8.4 Confidence & Uncertainty
- [ ] Uncertain recommendations include explicit caveats ("verify against your setup")
- [ ] Design decisions present alternatives when multiple valid approaches exist
- [ ] Low-context responses disclose what information is missing

### Prompt Engine Integration

When using the AI-DLC Prompt Engine, enable factual accuracy validation:

```yaml
# In prompt-library-config.yaml
guardrails:
  hallucination_prevention:
    enabled: true
    severity: strict        # off | warn | strict
    apply_to_all_prompts: true
```

### Rejection Criteria (Factual Accuracy)

AI-generated output **must be rejected** if any of the following are true:

8. **References a library, API, or method that does not exist in the specified version**
9. **Fabricates URLs, documentation links, or citations**
10. **Introduces undeclared dependencies silently**
11. **Makes infrastructure assumptions not supported by project context**
12. **Presents guesses as verified facts without uncertainty markers**
