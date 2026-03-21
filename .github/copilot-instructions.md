# GitHub Copilot Instructions for AI-DLC

**Last Updated**: March 21, 2026  
**Version**: 1.0.0

---

## Overview

This file configures GitHub Copilot behavior for the **AI Development Lifecycle (AI-DLC)** repository. All generated code must adhere to the standards and patterns defined in the `prompt-library/blocks/` directory.

---

## General Principles

1. **Always follow the modular blocks:** Refer to reusable patterns in `prompt-library/blocks/`
2. **Language-specific standards:** Check the language-specific prompt in `prompt-library/languages/[language]/`
3. **SDLC phase compliance:** Follow phase-specific guidance in `prompt-library/sdlc/[phase]/`
4. **Consistent with project type:** Adhere to patterns in `prompt-library/project-types/[type]/`

---

## Core Standards (Required for All Code)

### Error Handling
**Reference**: `prompt-library/blocks/error-handling.yaml`

When generating error handling code:
- Use language-specific exception types (not generic `Exception`)
- Include meaningful error messages with context
- Always log exceptions with full stacktrace
- Provide recovery mechanisms where possible
- Never silently swallow exceptions

### Logging & Observability
**Reference**: `prompt-library/blocks/logging-standards.yaml`

When generating logging code:
- Use structured logging (key-value pairs, not string concatenation)
- Include correlation IDs for request tracing
- Never log sensitive data (passwords, tokens, PII)
- Use appropriate log levels (DEBUG, INFO, WARNING, ERROR, CRITICAL)
- Include context: `correlation_id`, `user_id`, `service_name`, `timestamp`

### Asynchronous Programming
**Reference**: `prompt-library/blocks/async-patterns.yaml`

When generating async code:
- Always mark async methods with `async` keyword
- Always use `await` for async calls
- Never use `.Result` or `.Wait()` (causes deadlocks)
- Always name async methods ending with `Async`
- Support `CancellationToken` for cancellable operations
- Use `Task<T>` for I/O operations, `ValueTask<T>` only for hot paths

### Security
**Reference**: `prompt-library/blocks/security-headers.yaml`

When generating security code:
- Validate all inputs on the server-side
- Use parameterized queries (prevent SQL injection)
- Implement CSRF tokens for state-changing operations
- Enforce HTTPS with HSTS headers
- Encrypt sensitive data at rest and in transit
- Implement rate limiting for APIs
- Never expose internal errors in responses

### Testing
**Reference**: `prompt-library/blocks/testing-setup.yaml`

When generating test code:
- Follow AAA pattern: Arrange, Act, Assert
- Use descriptive test names: `Test_Method_Condition_ExpectedBehavior`
- Mock external dependencies
- Test both happy path and error scenarios
- Aim for 70%+ code coverage (95%+ for critical paths)
- Use language-specific test frameworks (xUnit for .NET, pytest for Python, etc.)

---

## Language-Specific Guidance

### C# / .NET
**Primary Reference**: `prompt-library/languages/dotnet/code-generation-dotnet.md`

- **Testing Framework**: xUnit (or NUnit)
- **Mocking Library**: Moq
- **Async Pattern**: async/await with Task<T>
- **DI Container**: Microsoft.Extensions.DependencyInjection
- **Logging**: Serilog with structured logging
- **ORM**: Entity Framework Core
- **HTTP Client**: HttpClientFactory
- **Validation**: fluentvalidation

### Python
**Primary Reference**: `prompt-library/languages/python/code-generation-python.md`

- **Web Framework**: FastAPI
- **ORM**: SQLAlchemy
- **Testing Framework**: pytest
- **Async Pattern**: asyncio with async/await
- **Type Safety**: Python 3.9+ type hints with mypy
- **Validation**: Pydantic
- **Logging**: structlog or stdlib logging

### Java
**Primary Reference**: `prompt-library/languages/java/code-generation-java.md`

- **Framework**: Spring Boot
- **Testing Framework**: JUnit 5 with Mockito
- **Async Pattern**: CompletableFuture or Project Reactor
- **ORM**: Hibernate with Spring Data
- **Validation**: Jakarta Bean Validation
- **Logging**: SLF4J with Logback

### TypeScript / JavaScript
**Primary Reference**: `prompt-library/languages/typescript/code-generation-ts.md`

- **Backend Framework**: Node.js with Express/Fastify
- **Frontend Framework**: React (or Angular)
- **Testing Framework**: Jest or Vitest
- **Type Safety**: TypeScript strict mode
- **Async Pattern**: async/await with Promises
- **Validation**: zod or joi
- **Logging**: winston or pino

---

## SDLC Phase Guidance

### Phase 1: Requirements
**Reference**: `prompt-library/sdlc/requirements/`

- Generate functional specifications with user stories
- Create acceptance criteria with given/when/then format
- Validate requirements for completeness

### Phase 2: Architecture
**Reference**: `prompt-library/sdlc/architecture/`

- Design systems following SOLID principles
- Create API contracts before implementation
- Design databases with proper normalization
- Use domain-driven design (DDD) for complex domains

### Phase 3: Development
**Reference**: `prompt-library/sdlc/development/`

- Generate code following selected language patterns
- Implement refactoring strategies for technical debt
- Apply performance optimization techniques
- Enforce coding standards from guardrails

### Phase 4: Testing
**Reference**: `prompt-library/sdlc/testing/`

- Generate unit tests with high coverage
- Create integration tests for service boundaries
- Generate E2E test scenarios
- Validate code quality through automated checks

### Phase 5: DevOps
**Reference**: `prompt-library/sdlc/devops/`

- Generate infrastructure-as-code (IaC) templates
- Create CI/CD pipeline configurations
- Setup monitoring and alerting
- Configure container orchestration

---

## Project Type Guidance

### Greenfield Development
**Reference**: `prompt-library/project-types/greenfield/`

- Focus on modern best practices and clean architecture
- Use latest stable versions of frameworks
- Implement all SDLC phases comprehensively
- Build with microservices or domain-driven design

### Legacy Modernization
**Reference**: `prompt-library/project-types/legacy-modernization/code-health-assessment.md`

- Assess code health before modernization
- Extract business logic incrementally
- Run tests in parallel (old and new systems)
- Minimize breaking changes during migration

### Cloud Migration
**Reference**: `prompt-library/project-types/cloud-migration/`

- Assess architecture for cloud readiness
- Plan re-platforming strategy
- Optimize for cloud-native patterns
- Implement cost optimization strategies

### Digital Transformation
**Reference**: `prompt-library/project-types/digital-transformation/`

- Decompose monoliths into business capabilities
- Design event-driven architectures
- Implement API strategies
- Establish data governance

---

## Guardrails & Quality Gates

### Code Quality Standards
**Reference**: `prompt-library/guardrails/coding-standards.yaml`

- Follow SOLID principles
- Maintain clean code practices
- Avoid code smells (duplication, complexity, large methods)
- Implement proper abstraction levels

### Security Rules
**Reference**: `prompt-library/guardrails/security-rules.yaml`

- Validate all inputs
- Escape output for injection protection
- Use strong authentication/authorization
- Encrypt sensitive data

### Performance Rules
**Reference**: `prompt-library/guardrails/performance-rules.yaml`

- N+1 query detection and prevention
- Database index optimization
- Caching strategies for hot paths
- Async I/O for all blocking operations

### Compliance Rules
**Reference**: `prompt-library/guardrails/compliance-rules.yaml`

- GDPR compliance for user data handling
- PCI DSS compliance for payment processing
- Audit logging for sensitive operations
- Data retention policies

---

## Code Generation Checklist

When Copilot generates code, ensure it includes:

- [ ] Proper error handling with specific exception types
- [ ] Structured logging with correlation IDs
- [ ] Async/await patterns where applicable
- [ ] Security headers and input validation
- [ ] Unit tests with 70%+ coverage
- [ ] Type safety and null checks
- [ ] XML documentation comments
- [ ] No hardcoded secrets or credentials
- [ ] Performance considerations (N+1 queries, caching)
- [ ] Backward compatibility (if modifying existing code)

---

## Common Patterns to Use

### Create a service with dependency injection
1. Reference: `prompt-library/languages/[language]/code-generation-*.md`
2. Implement constructor-based DI
3. Include error handling from `blocks/error-handling.yaml`
4. Add logging from `blocks/logging-standards.yaml`
5. Generate unit tests using `blocks/testing-setup.yaml`

### Create an async API endpoint
1. Reference: `prompt-library/sdlc/architecture/api-design.md`
2. Use async/await from `blocks/async-patterns.yaml`
3. Add security headers from `blocks/security-headers.yaml`
4. Include input validation
5. Implement error handling from `blocks/error-handling.yaml`

### Refactor legacy code
1. Reference: `project-types/legacy-modernization/`
2. Start with `code-health-assessment.md`
3. Follow language refactoring guide
4. Add tests before refactoring
5. Keep changes incremental

---

## When in Doubt

1. **Check the blocks folder** for reusable patterns
2. **Check language-specific prompts** for framework guidance
3. **Check project-type prompts** for contextual patterns
4. **Check SDLC phase prompts** for phase-specific guidance
5. **Ask clarifying questions** before generating code

---

## Quick Links

| Resource | Path |
|----------|------|
| System Overview | `prompt-library/SYSTEM-OVERVIEW.md` |
| Prompt Index | `prompt-library/prompt-index.md` |
| User Guide | `prompt-library/docs/USER-GUIDE.md` |
| Workflow Framework | `prompt-library/orchestration/WORKFLOW-FRAMEWORK.md` |
| Agent Definitions | `prompt-library/agents/AGENT-DEFINITIONS.md` |

---

## Contributing

To update Copilot behavior:
1. Modify relevant blocks in `prompt-library/blocks/`
2. Update this file with new guidance
3. Test generated code against new patterns
4. Document changes in `prompt-library/docs/CONTRIBUTION-GUIDE.md`
