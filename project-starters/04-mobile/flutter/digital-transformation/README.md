# Flutter Digital Transformation

## Overview

This directory contains projects focused on enabling new digital capabilities through Flutter mobile applications. Digital transformation applies when organizations need a new mobile channel — customer-facing apps, field worker tools, or IoT companion apps — built on top of existing backend services.

---

## When to Use Digital Transformation

| Indicator | Description |
|-----------|-------------|
| **New Mobile Channel** | Launching a customer-facing mobile app for an existing web-based service |
| **Field Worker Tools** | Digitizing paper-based workflows for mobile field teams |
| **IoT Companion App** | Building a mobile interface for IoT devices or sensor networks |
| **Multi-Platform Delivery** | Need iOS, Android, and web from a single codebase |
| **Offline-First Requirements** | Users operate in areas with limited connectivity |
| **Real-Time Data** | Need for live dashboards, tracking, or notifications on mobile |

---

## Assessment Checklist

Before starting a digital transformation project, complete these assessments:

- [ ] **User Journey Mapping** — Define target mobile experiences and identify gaps
- [ ] **API Readiness** — Verify backend APIs are mobile-friendly (pagination, auth tokens, push webhooks)
- [ ] **Design System** — Determine Material Design 3, Cupertino, or custom design language
- [ ] **Offline Strategy** — Define what data and workflows must work offline
- [ ] **Device Matrix** — Identify target devices, OS versions, and form factors
- [ ] **Success Metrics** — Define KPIs (app store rating, daily active users, task completion time)

---

## Approach

### 1. Feature-Driven Development
Build the app feature-by-feature, each as an independent module with its own state management, UI, and tests.

### 2. API-First Integration
Design the mobile API layer using typed HTTP clients and repository pattern. Mock APIs during development for parallel frontend/backend work.

### 3. Progressive Capability
Deliver core workflows in early Bolts, then layer on notifications, offline sync, biometrics, and advanced features.

### 4. Clean Architecture
Separate presentation, domain, and data layers. Use dependency injection (GetIt/Injectable) for testability and modularity.

---

## Typical Bolt Sequence

```
Bolt 1: Discovery
  → Map user journeys and define screen inventory
  → Evaluate API readiness and plan offline strategy
  → Set up Flutter project scaffold with CI/CD

Bolt 2: Core Workflows
  → Implement primary screens (auth, main navigation, CRUD)
  → Integrate API layer with authentication
  → Add unit and widget tests

Bolt 3–N: Advanced Features
  → Push notifications and background sync
  → Offline mode with local persistence (Hive/Isar)
  → Camera, GPS, biometrics, and device features

Final Bolt: Polish & Launch
  → Performance optimization (startup < 3s, 60 FPS)
  → Accessibility audit
  → App store submission (TestFlight / Google Play Beta)
```

---

## Tech Stack Recommendations

| Purpose | Technology | Notes |
|---------|------------|-------|
| **State Management** | Riverpod / BLoC / Provider | Choose based on complexity |
| **Navigation** | GoRouter | Declarative, deep-link friendly |
| **HTTP Client** | Dio / http | Interceptors, retry logic |
| **Local Storage** | Hive / Isar / SharedPreferences | Offline data persistence |
| **Push Notifications** | Firebase Cloud Messaging | Cross-platform support |
| **Testing** | flutter_test + Mocktail | Unit, widget, and integration tests |
| **CI/CD** | Codemagic / GitHub Actions | Automated build and distribution |

---

## Key Considerations

- **Offline-First** — Design data layer assuming intermittent connectivity; sync when online
- **Platform Conventions** — Respect platform UX patterns (back button, gestures, notifications)
- **Performance** — Target 60 FPS; profile with Flutter DevTools
- **Incremental Delivery** — Ship via TestFlight/Beta tracks every Bolt

---

## Related Prompts & Resources

- [`prompt-library/sdlc/02-requirements/requirements-gathering.md`](../../../prompt-library/sdlc/02-requirements/requirements-gathering.md) — Requirements gathering for transformation scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [`prompt-library/sdlc/03-architecture/architecture-decision.md`](../../../prompt-library/sdlc/03-architecture/architecture-decision.md) — Architecture decision records
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../../templates/bolt-sprint-template.md)

---

## Quick Links

- [Flutter Documentation](https://docs.flutter.dev/)
- [Flutter Cookbook](https://docs.flutter.dev/cookbook)
- [Riverpod](https://riverpod.dev/)
