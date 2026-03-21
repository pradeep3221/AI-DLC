# .NET Legacy Modernization

## Overview

This directory contains projects focused on incrementally modernizing legacy .NET systems. Legacy modernization applies when existing applications need to evolve without a full rewrite — preserving business value while reducing technical debt, improving maintainability, and enabling future growth.

---

## When to Use Legacy Modernization

| Indicator | Description |
|-----------|-------------|
| **Outdated .NET Framework** | Applications running on .NET Framework 4.x or earlier that need upgrading to .NET 8+ |
| **Monolith Decomposition** | Large monolithic codebases that need breaking into smaller, maintainable services |
| **EOL Dependencies** | Critical dependencies reaching end-of-life with no security patches |
| **Poor Testability** | Tightly coupled code with little or no automated test coverage |
| **Scaling Limitations** | Systems that cannot scale horizontally or leverage cloud infrastructure |
| **High Maintenance Cost** | Disproportionate effort spent on bug fixes and minor changes |

---

## Assessment Checklist

Before starting modernization, complete these assessments:

- [ ] **Code Health Scan** — Static analysis with tools like SonarQube or NDepend to identify hotspots, cyclomatic complexity, and code smells
- [ ] **Dependency Audit** — Catalog all NuGet packages, third-party libraries, and framework dependencies; flag EOL or vulnerable components
- [ ] **Test Coverage Analysis** — Measure existing test coverage; identify critical paths with zero coverage
- [ ] **Architecture Review** — Document current architecture, coupling points, and integration boundaries
- [ ] **Data Layer Assessment** — Review database schemas, stored procedures, and ORM usage for migration readiness
- [ ] **Risk Register** — Identify high-risk areas where changes could cause regressions or downtime

> **Prompt Reference:** Use [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) for a detailed AI-assisted code health assessment workflow.

---

## Modernization Strategies

### 1. Strangler Fig Pattern (Recommended)
Gradually replace legacy components by routing traffic to new implementations while the old system remains operational. New features are built in the modern stack; legacy features are migrated incrementally.

**Best for:** Large systems with clear module boundaries that must remain operational during migration.

### 2. Branch by Abstraction
Introduce an abstraction layer over legacy code, then swap out the implementation behind the abstraction with modernized versions — one module at a time.

**Best for:** Tightly coupled codebases where direct replacement is risky.

### 3. Big Bang Rewrite
Replace the entire system in a single release. Use only as a last resort when the existing codebase is too far gone to modernize incrementally.

**Best for:** Small applications or systems with comprehensive specifications and low business risk.

---

## Typical Bolt Sequence

```
Bolt 1: Assess
  → Run code health scan and dependency audit
  → Document current architecture and integration points
  → Produce modernization roadmap

Bolt 2: Scaffold Wrapper
  → Introduce abstraction layers around legacy modules
  → Set up CI/CD pipeline for the modernized project
  → Establish test harness with characterization tests

Bolt 3–N: Migrate Module-by-Module
  → Port one bounded context per Bolt
  → Upgrade to modern .NET patterns (async, DI, middleware)
  → Add unit and integration tests for each migrated module

Final Bolt: Retire Legacy
  → Redirect all traffic to modernized services
  → Decommission legacy components
  → Archive legacy codebase
```

---

## Key Considerations

- **Backward Compatibility** — Maintain API contracts during migration to avoid breaking consumers
- **Feature Parity Testing** — Validate that modernized modules produce identical outputs for identical inputs
- **Incremental Deployment** — Use feature flags or traffic splitting to roll out changes safely
- **Performance Baselines** — Capture performance metrics before and after each migration phase

---

## Related Prompts & Resources

- [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) — AI-assisted code health assessment
- [`prompt-library/sdlc/requirements/requirements-gathering.md`](../../../prompt-library/sdlc/requirements/requirements-gathering.md) — Requirements gathering for modernization scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../../templates/bolt-sprint-template.md)

---

## Quick Links

- [.NET Upgrade Assistant](https://learn.microsoft.com/dotnet/core/porting/upgrade-assistant-overview)
- [Porting from .NET Framework to .NET](https://learn.microsoft.com/dotnet/core/porting/)
- [AI-DLC Framework Principles](../../../docs/framework/ai-dlc-principles.md)

---

**Ready to modernize?** Start with a Mob Elaboration session to assess your legacy system and build a phased modernization plan.
