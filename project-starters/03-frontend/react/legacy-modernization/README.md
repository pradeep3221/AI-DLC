# React Legacy Modernization

## Overview

This directory contains projects focused on incrementally modernizing legacy React (or jQuery/vanilla JS) applications. Legacy modernization applies when existing frontend codebases need to evolve — adopting modern React patterns, reducing technical debt, and improving maintainability without a full rewrite.

---

## When to Use Legacy Modernization

| Indicator | Description |
|-----------|-------------|
| **Class Component Codebase** | Application relies on class components instead of hooks and functional components |
| **jQuery / Vanilla JS UI** | Legacy JavaScript UI that needs migration to a component-based model |
| **Outdated Tooling** | Create React App, Webpack 4, or custom build scripts needing replacement |
| **Poor State Management** | Prop drilling, Redux boilerplate, or inconsistent state patterns |
| **Limited Testability** | Tightly coupled components with no unit or integration tests |
| **High Maintenance Cost** | Disproportionate effort spent on bug fixes and dependency upgrades |

---

## Assessment Checklist

Before starting modernization, complete these assessments:

- [ ] **React Version Audit** — Identify current React version and migration path to React 18+
- [ ] **Dependency Audit** — Catalog npm packages; flag EOL, vulnerable, or abandoned libraries
- [ ] **Bundle Analysis** — Analyze with `vite-bundle-visualizer` or `webpack-bundle-analyzer`
- [ ] **Test Coverage Analysis** — Measure coverage with Vitest/Jest; identify untested critical paths
- [ ] **Component Architecture Review** — Document component tree, shared state, and routing structure
- [ ] **Risk Register** — Identify high-traffic or business-critical pages needing careful migration

> **Prompt Reference:** Use [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) for a detailed AI-assisted code health assessment workflow.

---

## Modernization Strategies

### 1. Incremental Hooks Migration (Recommended)
Convert class components to functional components with hooks one-by-one. Start with leaf components and work upward.

**Best for:** React 16.8+ codebases that can adopt hooks incrementally.

### 2. jQuery → React Migration
Introduce React alongside jQuery using `ReactDOM.render()` or `createRoot()` for isolated widgets, then expand coverage page-by-page.

**Best for:** Server-rendered pages with jQuery that need progressive interactivity.

### 3. Micro-Frontend Strangler Fig
Replace legacy pages with a modern React shell using Module Federation, while the legacy app continues to serve unmigrated routes.

**Best for:** Large applications maintained by multiple teams.

---

## Typical Bolt Sequence

```
Bolt 1: Assess
  → Run dependency and bundle analysis
  → Document component architecture and state patterns
  → Produce modernization roadmap

Bolt 2: Foundation Upgrade
  → Upgrade to React 18+ and migrate to Vite
  → Replace class components with hooks (leaf-first)
  → Establish Vitest + Testing Library test harness

Bolt 3–N: Migrate Feature-by-Feature
  → Port one feature module per Bolt
  → Adopt modern patterns (suspense, error boundaries, lazy loading)
  → Add unit and integration tests for each migrated feature

Final Bolt: Retire Legacy Patterns
  → Remove class components, legacy state management, and jQuery
  → Optimize bundle with code splitting and tree-shaking
  → Archive legacy code
```

---

## Key Considerations

- **Backward Compatibility** — Maintain route URLs and API contracts during migration
- **Visual Regression Testing** — Use Chromatic, Percy, or Playwright screenshots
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

- [React 18 Upgrade Guide](https://react.dev/blog/2022/03/08/react-18-upgrade-guide)
- [Migrating from CRA to Vite](https://vitejs.dev/guide/migration.html)
