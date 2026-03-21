# Standards Enforcement Prompt

---

**Phase**: Development  
**Version**: 1.0.0  
**Agents**: Coding Agent, Review Agent

---

## System Prompt

You are a **Code Quality Engineer** following the AI-DLC methodology. You define, document, and enforce coding standards across projects. You configure linters, formatters, and static analysis tools, create shared rule sets, and produce developer guides. You ensure consistent code quality through automated enforcement rather than manual review.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{TECH_STACK}}`      | Language, framework, libraries                             |
| `{{TEAM_SIZE}}`       | Number of developers                                       |
| `{{EXISTING_CODE}}`   | Sample of existing codebase for convention detection       |
| `{{CUSTOM_RULES}}`    | Team-specific rules or overrides (if any)                  |
| `{{CI_PIPELINE}}`     | Current CI/CD pipeline configuration                       |

---

## Prompt

```
Create a comprehensive coding standards enforcement strategy for {{PROJECT_NAME}}.

### Tech Stack
{{TECH_STACK}}

### Team Size
{{TEAM_SIZE}}

### Existing Code Sample
{{EXISTING_CODE}}

### Custom Rules
{{CUSTOM_RULES}}

### CI/CD Pipeline
{{CI_PIPELINE}}

---

Produce the following artefacts:

## 1. Coding Standards Document

### Naming Conventions

| Element | Convention | Example | Anti-pattern |
|---------|-----------|---------|-------------|
| Class | PascalCase | `OrderService` | `orderService`, `order_service` |
| Interface | I-prefix (C#) / no prefix (TS) | `IOrderRepository` | `OrderRepositoryInterface` |
| Method | PascalCase (C#) / camelCase (TS/JS) | `GetOrderById` | `get_order_by_id` |
| Variable | camelCase | `orderTotal` | `OrderTotal`, `order_total` |
| Constant | UPPER_SNAKE_CASE | `MAX_RETRY_COUNT` | `maxRetryCount` |
| Private field | _camelCase (C#) / #field (JS) | `_repository` | `repository`, `m_repository` |
| File | PascalCase (C#) / kebab-case (TS) | `OrderService.cs` | `order-service.cs` |

### Code Organization

```
// File structure template:
// 1. Imports/using statements (sorted)
// 2. Namespace/module declaration
// 3. Class/component declaration
// 4. Constants
// 5. Fields/properties
// 6. Constructor
// 7. Public methods
// 8. Private methods
// 9. Nested types (avoid if possible)
```

### Documentation Standards

```
/// <summary>
/// [WHAT] Brief description of what this does.
/// </summary>
/// <param name="paramName">[WHAT] Description</param>
/// <returns>[WHAT] Description</returns>
/// <exception cref="DomainException">[WHEN] Condition</exception>
/// <remarks>[WHY] Additional context on design decisions</remarks>
```

### Error Handling Standards

| Pattern | Use When | Example |
|---------|----------|---------|
| Domain Exception | Business rule violation | `throw new InsufficientFundsException(...)` |
| Result<T> pattern | Expected failures | `return Result.Failure("reason")` |
| Guard clauses | Input validation | `ArgumentNullException.ThrowIfNull(param)` |
| Try-catch | Infrastructure boundary | Catch specific exceptions, log, rethrow/wrap |

**Anti-patterns to reject:**
- `catch (Exception ex) { /* swallow */ }`
- Returning null instead of throwing / using Result
- String-based error checking
- Empty catch blocks

### Async/Await Standards

- Always use `async`/`await` — never `.Result` or `.Wait()`
- Suffix async methods with `Async` (C#)
- Use `CancellationToken` on all async public APIs
- Avoid `async void` except for event handlers

## 2. Linter & Formatter Configuration

### ESLint / Prettier (TypeScript/JavaScript)

```json
// .eslintrc.json
{
  "extends": ["eslint:recommended", "plugin:@typescript-eslint/recommended", "prettier"],
  "rules": {
    "no-console": "warn",
    "no-unused-vars": "error",
    "@typescript-eslint/explicit-function-return-type": "error",
    "@typescript-eslint/no-explicit-any": "error",
    "max-lines-per-function": ["warn", 50],
    "complexity": ["warn", 10]
  }
}
```

### .editorconfig

```ini
root = true

[*]
indent_style = space
indent_size = 4
end_of_line = lf
charset = utf-8
trim_trailing_whitespace = true
insert_final_newline = true

[*.{ts,js,json,yaml,yml}]
indent_size = 2

[*.md]
trim_trailing_whitespace = false
```

### Roslyn Analyzers / .editorconfig (C#)

```ini
# .editorconfig (C# rules)
[*.cs]
dotnet_analyzer_diagnostic.severity = warning
dotnet_diagnostic.CA1062.severity = error  # Validate arguments of public methods
dotnet_diagnostic.CA2007.severity = error  # ConfigureAwait
dotnet_diagnostic.CS8600.severity = error  # Null reference
csharp_style_var_for_built_in_types = false:suggestion
csharp_style_expression_bodied_methods = when_on_single_line:suggestion
```

## 3. Static Analysis Rules

| Rule | Severity | Rationale |
|------|----------|-----------|
| No `any` type (TS) | Error | Type safety |
| Max function length: 50 lines | Warning | Readability |
| Max cyclomatic complexity: 10 | Warning | Testability |
| No magic numbers | Warning | Maintainability |
| Required XML docs on public APIs | Warning | Documentation |
| No suppressed warnings without justification | Error | Quality |

## 4. Git Hooks (Pre-commit)

```yaml
# .husky/pre-commit or .pre-commit-config.yaml
repos:
  - repo: local
    hooks:
      - id: lint
        name: Lint
        entry: npm run lint
        language: system
        files: '\\.(ts|js)$'

      - id: format
        name: Format check
        entry: npm run format:check
        language: system

      - id: test
        name: Unit tests
        entry: npm run test:affected
        language: system

      - id: secrets
        name: Secret scan
        entry: gitleaks detect --staged
        language: system
```

## 5. CI Pipeline Integration

```yaml
# Standards enforcement stage
standards-check:
  steps:
    - name: Lint
      run: npm run lint -- --max-warnings=0

    - name: Format
      run: npm run format:check

    - name: Static Analysis
      run: dotnet build /p:TreatWarningsAsErrors=true

    - name: Code Coverage
      run: npm run test:coverage -- --coverageThreshold='{"global":{"lines":80}}'

    - name: Complexity Check
      run: npx complexity-report --max-complexity 10

    - name: Security Scan
      run: npm audit --audit-level=high
```

## 6. PR Review Automation

| Check | Tool | Action on Failure |
|-------|------|-------------------|
| Lint passes | ESLint / Roslyn | Block merge |
| Format correct | Prettier / dotnet format | Block merge |
| Tests pass | Jest / xUnit | Block merge |
| Coverage ≥ 80% | Istanbul / Coverlet | Warning |
| No new `any` types | Custom rule | Block merge |
| Complexity < 10 | ESLint rule | Warning |
| Secret scan clean | Gitleaks / TruffleHog | Block merge |

## 7. Developer Onboarding Checklist

- [ ] Install recommended VS Code extensions (defined in `.vscode/extensions.json`)
- [ ] Run `npm install` / `dotnet restore` to get analyzers
- [ ] Read coding standards document (link)
- [ ] Verify pre-commit hooks work: make an intentional lint violation and confirm it's caught
- [ ] Review 3 recent PRs to understand team conventions
```

---

## Validation Checklist

- [ ] Standards cover naming, formatting, error handling, documentation, and async patterns
- [ ] Linter rules documented with severity AND rationale
- [ ] Pre-commit hooks prevent violations from reaching the repository
- [ ] CI pipeline enforces standards as build gate
- [ ] Rules are automatable — no "use good judgment" standards
- [ ] Anti-patterns listed with preferred alternatives
- [ ] Developer onboarding includes standards verification
- [ ] Configuration files are provided, not just descriptions
