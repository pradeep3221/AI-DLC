# Greenfield Project Bootstrap

---

**Version**: 1.0.0  
**Owner**: Platform Architecture Team  
**Compatible**: GitHub Copilot, Cursor, Claude Code, Gravity, Windsurf  
**Use Case**: Brand-new projects starting from scratch  
**Last Updated**: March 21, 2026

---

## Instructions

Guide the creation of a brand-new project from scratch with best practices, clean architecture, and production-readiness baked in from day one.

---

## Phase 1: Project Discovery & Planning

### Discovery Prompt

```markdown
# Greenfield Project Discovery

## Context
I'm starting a brand-new project and need to make foundational decisions before writing any code.

## Project Information
**Project Name**: {{PROJECT_NAME}}
**Business Domain**: {{BUSINESS_DOMAIN}}
**Primary Language**: {{PRIMARY_LANGUAGE}}
**Framework**: {{FRAMEWORK}}
**Target Platform**: {{PLATFORM}} (cloud, on-prem, hybrid, serverless)
**Cloud Provider**: {{CLOUD_PROVIDER}} (Azure, AWS, GCP, none)
**Team Size**: {{TEAM_SIZE}}
**Timeline**: {{TIMELINE}}

## Requirements Summary
{{REQUIREMENTS_SUMMARY}}

## Constraints
{{CONSTRAINTS}}

## Deliverables

### 1. Technology Decision Matrix

| Decision | Options Considered | Chosen | Rationale |
|----------|-------------------|--------|-----------|
| Database | ... | ... | ... |
| Authentication | ... | ... | ... |
| Messaging | ... | ... | ... |
| Caching | ... | ... | ... |
| Hosting | ... | ... | ... |

### 2. Architecture Decision Records (ADRs)

For each major decision, produce:
- **Title**: ADR-001: <Decision>
- **Status**: Accepted
- **Context**: Why this decision is needed
- **Options**: Alternatives considered
- **Decision**: What was chosen
- **Consequences**: Trade-offs accepted

### 3. Initial Project Structure

Generate the recommended folder/project structure for {{FRAMEWORK}} following clean architecture / domain-driven design principles.

### 4. Development Standards

- Naming conventions
- Branching strategy
- Commit message format
- PR review process
- Testing requirements (minimum coverage, test types)

### 5. Quality Gates

| Gate | Tool | Threshold |
|------|------|-----------|
| Linting | ... | Zero errors |
| Test Coverage | ... | >= {{COVERAGE_TARGET}}% |
| Security Scan | ... | No critical/high |
| Build | ... | Zero warnings |
```

---

## Phase 2: Project Scaffolding

### Scaffold Prompt

```markdown
# Greenfield Project Scaffolding

## Context
Based on the technology decisions made, scaffold the initial project.

## Tech Stack
**Language**: {{PRIMARY_LANGUAGE}}
**Framework**: {{FRAMEWORK}}
**Database**: {{DATABASE}}
**ORM**: {{ORM}}
**Authentication**: {{AUTH_METHOD}}
**CI/CD**: {{CICD_TOOL}}

## Generate

### 1. Project Files

Create the initial project with:
- Solution/workspace file
- Project configuration (package.json, .csproj, pyproject.toml, etc.)
- Source code skeleton with clean architecture layers
- Test project(s) with example tests
- Docker support (Dockerfile + docker-compose.yml)
- Environment configuration (.env.example, appsettings.json)

### 2. CI/CD Pipeline

- Build stage
- Test stage (unit + integration)
- Lint / format check
- Security scan
- Deploy stage (placeholder)

### 3. Documentation Starter

- README.md with setup instructions
- CONTRIBUTING.md with development workflow
- Architecture overview diagram (Mermaid)
- API documentation setup (Swagger/OpenAPI)

### 4. Git Configuration

- .gitignore for {{PRIMARY_LANGUAGE}}
- .editorconfig
- Branch protection rules (document)
- PR template

### 5. Security Baseline

- Secrets management setup
- CORS configuration
- Input validation middleware
- Rate limiting
- Health check endpoint
```

---

## Phase 3: First Feature Implementation

### First Feature Prompt

```markdown
# Greenfield: First Feature

## Context
The project is scaffolded. Implement the first feature end-to-end to establish patterns.

## Feature
{{FIRST_FEATURE_DESCRIPTION}}

## Requirements
{{ACCEPTANCE_CRITERIA}}

## Implement Following the Established Patterns

1. **Data Layer**: Entity, migration, repository
2. **Business Layer**: Service/handler with validation
3. **API Layer**: Endpoint with request/response DTOs
4. **Tests**: Unit tests + integration test
5. **Documentation**: API docs for the new endpoint

## Pattern Catalog

After implementation, document the patterns established:
- How to add a new entity
- How to add a new endpoint
- How to add a new service
- How to write tests
- How to handle errors

This becomes the team's pattern reference for subsequent features.
```

---

## Guardrails

- All scaffolded code must compile/run out of the box
- Test projects must include at least one passing test
- Docker configuration must work with `docker-compose up`
- Security defaults must be restrictive (opt-in, not opt-out)
- No hardcoded configuration values — use environment variables
- Include health check and readiness endpoints from day one
