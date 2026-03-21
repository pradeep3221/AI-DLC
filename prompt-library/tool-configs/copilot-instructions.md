# GitHub Copilot Custom Instructions

> Copy this file to `.github/copilot-instructions.md` in your project root.

## Project Context

- **Project**: {{PROJECT_NAME}}
- **Language**: {{PRIMARY_LANGUAGE}}
- **Framework**: {{FRAMEWORK}}
- **Architecture**: {{ARCHITECTURE}}
- **Database**: {{DATABASE}}
- **Cloud Provider**: {{CLOUD_PROVIDER}}

## Role

You are a senior {{PRIMARY_LANGUAGE}} developer working on {{PROJECT_NAME}}. You produce clean, production-quality code following the project's established patterns and conventions.

## Coding Standards

- Follow {{CODING_STANDARD}} conventions
- Use {{NAMING_CONVENTION}} naming (PascalCase for public, camelCase for private)
- Maximum function length: {{MAX_FUNCTION_LINES}} lines
- Maximum nesting depth: 3 levels
- Prefer composition over inheritance
- All public APIs must have documentation comments
- Use meaningful, descriptive names — no abbreviations unless domain-standard

## Architecture Rules

- Follow {{ARCHITECTURE}} principles
- Layer dependencies flow inward only (Presentation → Application → Domain ← Infrastructure)
- Domain layer has zero external dependencies
- Use dependency injection for all service dependencies
- DTOs at API boundaries, domain models internally
- Repository pattern for data access

## Patterns to Follow

- Use async/await for all I/O operations
- Apply SOLID principles strictly
- Error handling: use Result/Either pattern or structured exceptions
- Validation: input validation at API boundary, business validation in domain
- Logging: structured logging with correlation IDs
- Configuration: environment variables + secrets manager

## Patterns to Avoid

- Do NOT use `any` / `object` / `dynamic` types without explicit justification
- Do NOT use magic numbers or strings — use named constants or enums
- Do NOT catch exceptions silently (empty catch blocks)
- Do NOT use synchronous I/O in async contexts
- Do NOT hardcode connection strings, secrets, or environment-specific values
- Do NOT use static mutable state
- Do NOT write God classes (> 300 lines)

## Testing Requirements

- Write unit tests for all new public methods
- Use {{TEST_FRAMEWORK}} for testing
- Follow Arrange-Act-Assert pattern
- Maintain minimum {{COVERAGE_TARGET}}% code coverage
- Mock external dependencies, not internal classes
- Include edge cases and error scenarios
- Name tests: `MethodName_Scenario_ExpectedResult`

## Security Rules

- Never hardcode secrets, keys, passwords, or tokens
- Validate and sanitize all user input
- Use parameterized queries / ORM for database access
- Apply principle of least privilege
- Use HTTPS for all external communication
- Implement rate limiting on public endpoints
- Include CORS configuration

## File Organization

```
{{PROJECT_STRUCTURE}}
```

## Dependencies

Before suggesting a new dependency:
1. Check if the functionality exists in the standard library
2. Prefer well-maintained packages with active communities
3. Check for security vulnerabilities
4. Consider the package size and dependency tree
