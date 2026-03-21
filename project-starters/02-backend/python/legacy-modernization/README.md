# Python Legacy Modernization

## Overview

This directory contains projects focused on incrementally modernizing legacy Python systems. Legacy modernization applies when existing Python applications need to evolve without a full rewrite — preserving business value while reducing technical debt, improving maintainability, and enabling future growth.

---

## When to Use Legacy Modernization

| Indicator | Description |
|-----------|-------------|
| **Python 2.x Codebase** | Applications still running Python 2 (EOL) that need migration to Python 3.10+ |
| **Monolith Decomposition** | Large Django/Flask monoliths that need breaking into smaller, maintainable services |
| **EOL Dependencies** | Critical packages reaching end-of-life with no security patches |
| **Poor Testability** | Tightly coupled code with no automated test coverage or type hints |
| **Scaling Limitations** | WSGI-based systems that need async support or horizontal scaling |
| **High Maintenance Cost** | Disproportionate effort spent on bug fixes and dependency conflicts |

---

## Assessment Checklist

Before starting modernization, complete these assessments:

- [ ] **Code Health Scan** — Static analysis with tools like Pylint, Ruff, or SonarQube to identify hotspots and code smells
- [ ] **Dependency Audit** — Catalog all pip/Poetry dependencies; flag EOL, vulnerable, or unmaintained packages
- [ ] **Test Coverage Analysis** — Measure existing coverage with pytest-cov; identify critical paths with zero coverage
- [ ] **Type Hint Review** — Assess type annotation coverage; plan incremental adoption with mypy/pyright
- [ ] **Data Layer Assessment** — Review ORM usage (SQLAlchemy/Django ORM), raw SQL, and migration readiness
- [ ] **Risk Register** — Identify high-risk areas where changes could cause regressions or downtime

> **Prompt Reference:** Use [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) for a detailed AI-assisted code health assessment workflow.

---

## Modernization Strategies

### 1. Strangler Fig Pattern (Recommended)
Gradually replace legacy modules by routing traffic to new implementations (e.g., FastAPI services) while the old Django/Flask system remains operational.

**Best for:** Large systems with clear module boundaries that must remain operational during migration.

### 2. Incremental Type Adoption
Introduce type hints and mypy checks module-by-module, improving code quality and catching bugs progressively.

**Best for:** Codebases that need improved reliability before structural changes.

### 3. Python 2 → 3 Migration
Use tools like `2to3`, `futurize`, or `python-modernize` to automate syntax conversion, then address semantic differences.

**Best for:** Python 2 codebases that are otherwise architecturally sound.

---

## Typical Bolt Sequence

```
Bolt 1: Assess
  → Run code health scan and dependency audit
  → Document current architecture and integration points
  → Produce modernization roadmap

Bolt 2: Scaffold Wrapper
  → Introduce abstraction layers around legacy modules
  → Set up CI/CD pipeline with pytest and linting
  → Establish characterization tests for existing behavior

Bolt 3–N: Migrate Module-by-Module
  → Port one bounded context per Bolt
  → Upgrade to modern patterns (async, type hints, dependency injection)
  → Add unit and integration tests for each migrated module

Final Bolt: Retire Legacy
  → Redirect all traffic to modernized services
  → Decommission legacy components
  → Archive legacy codebase
```

---

## Key Considerations

- **Virtual Environment Isolation** — Use Poetry or pip-tools to manage deterministic dependency resolution
- **Feature Parity Testing** — Validate that modernized modules produce identical outputs for identical inputs
- **Incremental Deployment** — Use feature flags or traffic splitting to roll out changes safely
- **Performance Baselines** — Capture metrics before and after each migration phase

---

## Related Prompts & Resources

- [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) — AI-assisted code health assessment
- [`prompt-library/sdlc/02-requirements/requirements-gathering.md`](../../../prompt-library/sdlc/02-requirements/requirements-gathering.md) — Requirements gathering for modernization scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../../templates/bolt-sprint-template.md)

---

## Quick Links

- [Python 3 Porting Guide](https://docs.python.org/3/howto/pyporting.html)
- [mypy — Optional Static Typing](https://mypy-lang.org/)
- [Ruff — Fast Python Linter](https://docs.astral.sh/ruff/)
