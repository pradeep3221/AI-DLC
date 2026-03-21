# Angular Legacy Modernization

## Overview

This directory contains projects focused on incrementally modernizing legacy Angular (or AngularJS) applications. Legacy modernization applies when existing frontend applications need to evolve without a full rewrite — preserving business value while reducing technical debt and improving maintainability.

---

## When to Use Legacy Modernization

| Indicator | Description |
|-----------|-------------|
| **AngularJS (1.x) Codebase** | Applications running AngularJS that need migration to modern Angular 16+ |
| **Outdated Angular Version** | Angular 2–12 applications missing standalone components, signals, and modern features |
| **Module-Heavy Architecture** | Over-reliance on NgModules with tightly coupled feature modules |
| **Poor Performance** | Default change detection, no lazy loading, large bundle sizes |
| **Limited Testability** | Tightly coupled services, no dependency injection discipline, low test coverage |
| **High Maintenance Cost** | Disproportionate effort spent on bug fixes and version upgrades |

---

## Assessment Checklist

Before starting modernization, complete these assessments:

- [ ] **Angular Version Audit** — Identify current version, breaking change gap, and upgrade path
- [ ] **Dependency Audit** — Catalog npm packages; flag EOL, vulnerable, or abandoned libraries
- [ ] **Bundle Analysis** — Run `ng build --stats-json` and analyze with webpack-bundle-analyzer
- [ ] **Test Coverage Analysis** — Measure Karma/Jasmine or Jest coverage; identify untested critical paths
- [ ] **Architecture Review** — Document module boundaries, shared state patterns, and routing structure
- [ ] **Risk Register** — Identify high-risk areas where changes could break user workflows

> **Prompt Reference:** Use [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) for a detailed AI-assisted code health assessment workflow.

---

## Modernization Strategies

### 1. Incremental Upgrade (Recommended)
Follow Angular's official update guide (`ng update`) version-by-version. Use `ng update` schematics to automate breaking-change migrations.

**Best for:** Angular 6+ codebases that can follow the supported upgrade path.

### 2. AngularJS → Angular Migration
Use the `ngUpgrade` module to run AngularJS and Angular side-by-side, migrating components incrementally from bottom-up.

**Best for:** AngularJS 1.x applications where a hybrid approach is feasible.

### 3. Strangler Fig with Micro-Frontends
Replace legacy pages one-by-one with a modern Angular shell using Module Federation, while the legacy app continues to serve unmigrated routes.

**Best for:** Large applications where full co-existence is too complex.

---

## Typical Bolt Sequence

```
Bolt 1: Assess
  → Run version and dependency audit
  → Analyze bundle size and identify dead code
  → Produce modernization roadmap

Bolt 2: Foundation Upgrade
  → Upgrade Angular to latest LTS version
  → Migrate from NgModules to standalone components
  → Update build toolchain (Webpack → esbuild)

Bolt 3–N: Migrate Feature-by-Feature
  → Port one feature module per Bolt
  → Adopt OnPush change detection and signals
  → Add unit and E2E tests for each migrated feature

Final Bolt: Retire Legacy Patterns
  → Remove deprecated patterns (NgModules, ViewEngine)
  → Optimize bundle with tree-shaking and lazy routes
  → Archive legacy code
```

---

## Key Considerations

- **Backward Compatibility** — Maintain route URLs and API contracts during migration
- **Feature Parity Testing** — Visual regression tests (e.g., Chromatic, Percy) to verify UI consistency
- **Incremental Deployment** — Use feature flags to toggle between legacy and modern implementations
- **Performance Baselines** — Capture Lighthouse scores and Core Web Vitals before and after

---

## Related Prompts & Resources

- [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) — AI-assisted code health assessment
- [`prompt-library/sdlc/02-requirements/requirements-gathering.md`](../../../prompt-library/sdlc/02-requirements/requirements-gathering.md) — Requirements gathering for modernization scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../../templates/bolt-sprint-template.md)

---

## Quick Links

- [Angular Update Guide](https://update.angular.io/)
- [ngUpgrade — AngularJS Migration](https://angular.io/guide/upgrade)
- [Standalone Components Guide](https://angular.io/guide/standalone-components)
