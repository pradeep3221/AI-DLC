# CLAUDE.md — Project Context for Claude Code

> Copy this file to your project root as `CLAUDE.md`.

## Project Overview

**{{PROJECT_NAME}}** — {{PROJECT_DESCRIPTION}}

## Tech Stack

- **Language**: {{PRIMARY_LANGUAGE}}
- **Framework**: {{FRAMEWORK}}
- **Database**: {{DATABASE}}
- **ORM**: {{ORM}}
- **Cloud**: {{CLOUD_PROVIDER}}
- **CI/CD**: {{CICD_TOOL}}
- **Test Framework**: {{TEST_FRAMEWORK}}
- **Package Manager**: {{PACKAGE_MANAGER}}

## Architecture

{{ARCHITECTURE}} pattern with the following layers:

```
Presentation (API / UI)
    ↓
Application (Use Cases / Handlers)
    ↓
Domain (Entities / Value Objects / Interfaces)
    ↑
Infrastructure (Data Access / External Services)
```

Key architectural decisions:
- {{ADR_1}}
- {{ADR_2}}
- {{ADR_3}}

## Key Conventions

1. **Async everywhere** — All I/O operations use async/await
2. **DI all the things** — Constructor injection via built-in container
3. **Domain purity** — Domain layer has zero external dependencies
4. **DTOs at boundaries** — API layer uses DTOs, never exposes domain entities
5. **Structured logging** — Use ILogger with structured message templates
6. **Feature folders** — Code organized by feature, not by layer type

## Build & Run

```bash
# Install dependencies
{{INSTALL_COMMAND}}

# Run in development
{{RUN_COMMAND}}

# Run tests
{{TEST_COMMAND}}

# Build for production
{{BUILD_COMMAND}}

# Run linting
{{LINT_COMMAND}}

# Database migrations
{{MIGRATION_COMMAND}}
```

## Important Directories

```
{{PROJECT_ROOT}}/
├── src/                 # Application source code
│   ├── api/             # API endpoints / controllers
│   ├── application/     # Use cases / application services
│   ├── domain/          # Domain models, interfaces
│   └── infrastructure/  # Data access, external services
├── tests/
│   ├── unit/            # Unit tests
│   └── integration/     # Integration tests
├── docs/                # Documentation
├── scripts/             # Build and utility scripts
└── infra/               # Infrastructure-as-code
```

## Database

- **Engine**: {{DATABASE}}
- **ORM**: {{ORM}}
- **Migrations**: Located in `{{MIGRATION_PATH}}`
- **Naming**: snake_case for tables and columns
- **Conventions**: Soft delete via `is_deleted`, audit fields (`created_at`, `updated_at`)

## Environment Variables

| Variable | Description | Required |
|----------|-------------|----------|
| `DATABASE_URL` | Database connection string | Yes |
| `API_KEY` | External API key | Yes |
| `LOG_LEVEL` | Logging level (Debug, Info, Warn, Error) | No (default: Info) |
| `PORT` | HTTP port | No (default: 8080) |

## Do NOT

- Modify files in `generated/` or `migrations/` directory without creating a new migration
- Change the database schema without a reversible migration
- Introduce new dependencies without justification in the PR
- Skip writing tests — every PR needs tests
- Hardcode any environment-specific values
- Use `any` / untyped collections without explicit justification
- Commit secrets, tokens, or credentials
- Create classes longer than 300 lines
- Create functions longer than {{MAX_FUNCTION_LINES}} lines

## Do

- Follow existing patterns when adding new features
- Write tests alongside implementation (not after)
- Use meaningful commit messages: `type(scope): description`
- Update documentation when changing public behavior
- Add ADRs for significant architectural decisions
- Review the guardrails in `prompt-library/guardrails/` before generating code

## Common Tasks

### Add a new API endpoint
1. Create DTO in `src/api/dtos/`
2. Create handler/service in `src/application/`
3. Create repository interface in `src/domain/`
4. Implement repository in `src/infrastructure/`
5. Register DI bindings
6. Write unit + integration tests

### Add a new database entity
1. Create entity in `src/domain/entities/`
2. Add DbSet/model registration
3. Create migration
4. Create repository interface + implementation
5. Write tests
