# Flutter Legacy Modernization

## Overview

This directory contains projects focused on incrementally modernizing legacy mobile applications by migrating to Flutter. Legacy modernization applies when existing native iOS/Android apps (or older cross-platform frameworks) need a unified codebase while preserving business value.

---

## When to Use Legacy Modernization

| Indicator | Description |
|-----------|-------------|
| **Dual Native Codebases** | Separate iOS (Swift/ObjC) and Android (Kotlin/Java) apps with divergent features |
| **Outdated Cross-Platform** | Xamarin, Cordova, or React Native apps needing upgrade to a supported framework |
| **Feature Parity Gaps** | Platforms have different feature sets requiring costly dual implementation |
| **Poor Testability** | Tightly coupled code with no automated test coverage |
| **Scaling Limitations** | Adding developers is slow due to platform-specific expertise requirements |
| **High Maintenance Cost** | Disproportionate effort maintaining two separate codebases |

---

## Assessment Checklist

Before starting modernization, complete these assessments:

- [ ] **Platform Audit** — Inventory both iOS and Android codebases, SDKs, and native dependencies
- [ ] **Feature Matrix** — Document feature parity between platforms; identify gaps
- [ ] **Native Plugin Inventory** — Catalog native integrations (camera, GPS, push, biometrics) and find Flutter equivalents
- [ ] **Test Coverage Analysis** — Measure existing test coverage on both platforms
- [ ] **UI/UX Review** — Document current design patterns and platform-specific UI conventions
- [ ] **Risk Register** — Identify high-risk features (payments, authentication, hardware access)

> **Prompt Reference:** Use [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) for a detailed AI-assisted code health assessment workflow.

---

## Modernization Strategies

### 1. Add-to-App (Recommended)
Embed Flutter modules inside the existing native iOS/Android apps using the [Add-to-App](https://docs.flutter.dev/add-to-app) approach. Migrate screens incrementally while the native shell remains.

**Best for:** Large apps where a full rewrite is too risky.

### 2. Feature-by-Feature Rewrite
Build a new Flutter app and re-implement features one-by-one, releasing the Flutter version for new features while the native apps serve existing functionality.

**Best for:** Apps where the add-to-app integration cost exceeds the rewrite cost.

### 3. Full Rewrite
Replace both native apps with a single Flutter codebase in one release.

**Best for:** Small apps with comprehensive specifications and low business risk.

---

## Typical Bolt Sequence

```
Bolt 1: Assess
  → Audit native codebases and create feature matrix
  → Evaluate native plugin availability in Flutter
  → Produce modernization roadmap

Bolt 2: Foundation
  → Set up Flutter project with shared design system
  → Integrate add-to-app or standalone project structure
  → Establish test harness (unit, widget, integration)

Bolt 3–N: Migrate Screen-by-Screen
  → Port one screen or feature per Bolt
  → Implement with Flutter widgets and state management
  → Add unit and widget tests; validate on both platforms

Final Bolt: Retire Native Code
  → Remove native implementations of migrated features
  → Consolidate into pure Flutter navigation
  → Archive legacy codebases
```

---

## Key Considerations

- **Platform Channels** — Use MethodChannel for native features with no Flutter plugin equivalent
- **Design Consistency** — Decide between Material Design everywhere vs. platform-adaptive (Cupertino on iOS)
- **Performance Baselines** — Capture app startup time, frame rate, and memory usage before and after
- **Incremental Release** — Use feature flags to toggle between native and Flutter screens

---

## Related Prompts & Resources

- [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) — AI-assisted code health assessment
- [`prompt-library/sdlc/02-requirements/requirements-gathering.md`](../../../prompt-library/sdlc/02-requirements/requirements-gathering.md) — Requirements gathering for modernization scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../../templates/bolt-sprint-template.md)

---

## Quick Links

- [Flutter Add-to-App](https://docs.flutter.dev/add-to-app)
- [Platform Channels](https://docs.flutter.dev/platform-integration/platform-channels)
