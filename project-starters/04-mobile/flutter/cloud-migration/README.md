# Flutter Cloud Migration

## Overview

This directory contains projects focused on migrating Flutter mobile application backends to cloud infrastructure. Cloud migration applies when mobile backends (APIs, databases, push notifications) need to move from on-premises servers to cloud platforms for better scalability, reliability, and managed services.

---

## When to Use Cloud Migration

| Indicator | Description |
|-----------|-------------|
| **On-Premises Backend** | Mobile app's API server hosted on physical or VM servers |
| **Push Notification Infrastructure** | Self-hosted push notification service needing managed replacement |
| **Database Migration** | Local databases (Postgres, MySQL) moving to cloud-managed instances |
| **Scaling Limitations** | Backend cannot handle mobile traffic spikes |
| **CI/CD for Mobile** | No automated build, test, and distribution pipeline |
| **App Distribution** | Manual APK/IPA distribution needing cloud-based app distribution |

---

## Assessment Checklist

Before starting migration, complete these assessments:

- [ ] **Backend API Audit** — Inventory all endpoints the Flutter app consumes
- [ ] **Cloud Service Mapping** — Map on-premises services to cloud equivalents (Firebase, Azure, AWS Amplify)
- [ ] **Push Notification Review** — Plan migration to FCM / APNs via cloud service
- [ ] **Authentication Review** — Verify identity provider works across cloud infrastructure
- [ ] **CI/CD Pipeline** — Plan mobile build automation (GitHub Actions, Codemagic, App Center)
- [ ] **Performance Baseline** — Capture current API latency as experienced by mobile clients

---

## Migration Strategies

### 1. Backend-as-a-Service (BaaS)
Migrate to Firebase or Supabase for auth, database, storage, and push notifications. Minimal backend code required.

### 2. Containerized API
Containerize the existing backend API and deploy to Azure Container Apps, Cloud Run, or ECS. Best when custom server logic must be preserved.

### 3. Serverless Functions
Replace backend endpoints with Azure Functions, AWS Lambda, or Cloud Functions. Best for event-driven, low-traffic APIs.

---

## Typical Bolt Sequence

```
Bolt 1: Assess
  → Inventory backend dependencies and cloud service mapping
  → Select target cloud platform and services
  → Plan CI/CD pipeline for mobile builds

Bolt 2: Cloud Infrastructure
  → Set up cloud backend (API hosting, database, storage)
  → Configure push notifications via cloud service
  → Set up mobile CI/CD with automated distribution

Bolt 3: Migrate
  → Point Flutter app to cloud backend endpoints
  → Migrate database and file storage
  → Validate with smoke tests on both platforms

Final Bolt: Optimize
  → Enable auto-scaling and monitoring for backend
  → Set up crash reporting (Firebase Crashlytics / Sentry)
  → Decommission on-premises infrastructure
```

---

## Key Considerations

- **API Endpoint Migration** — Use environment-based configuration (`--dart-define`) for seamless backend switching
- **Offline Resilience** — Ensure the Flutter app handles backend migrations gracefully with retry logic
- **App Store Updates** — Plan for app store review cycles when changing backend URLs
- **Certificate Pinning** — Update pinned certificates if backend SSL changes

---

## Related Prompts & Resources

- [`prompt-library/sdlc/02-requirements/requirements-gathering.md`](../../../prompt-library/sdlc/02-requirements/requirements-gathering.md) — Requirements gathering for migration scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)

---

## Quick Links

- [Firebase for Flutter](https://firebase.google.com/docs/flutter/setup)
- [Codemagic — Flutter CI/CD](https://codemagic.io/)
