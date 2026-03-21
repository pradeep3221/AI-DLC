# Blazor Digital Transformation

## Overview

This directory contains projects focused on enabling new digital capabilities through Blazor frontends. Digital transformation applies when organizations need modern interactive web applications — customer portals, dashboards, or internal tools — built by .NET-skilled teams without adopting a JavaScript framework.

---

## When to Use Digital Transformation

| Indicator | Description |
|-----------|-------------|
| **New Digital Channel** | Launching a customer portal, admin dashboard, or self-service platform |
| **Full-Stack .NET Team** | Team expertise is C#/.NET; want to avoid JavaScript SPA complexity |
| **Real-Time Requirements** | Need for live dashboards with SignalR or streaming data |
| **Internal Tools** | Line-of-business applications, data entry forms, or reporting tools |
| **Component Reuse** | Building a shared component library across multiple .NET projects |
| **Rapid Prototyping** | Need fast iteration with Razor syntax and hot reload |

---

## Assessment Checklist

Before starting a digital transformation project, complete these assessments:

- [ ] **User Journey Mapping** — Define target user experiences and identify gaps
- [ ] **Hosting Model Decision** — Choose Blazor Server, WASM, or Auto (.NET 8+) based on requirements
- [ ] **API Readiness** — Verify backend APIs are available and well-documented
- [ ] **Design System** — Select component library (MudBlazor, Radzen, Fluent UI Blazor)
- [ ] **Authentication** — Confirm identity provider and token flow (Azure AD, OIDC)
- [ ] **Success Metrics** — Define KPIs (task completion time, user adoption rate, error reduction)

---

## Approach

### 1. Component-Driven Development
Build the UI as a Razor component library. Use isolated CSS, cascading parameters, and render fragments for composability.

### 2. API-First Integration
Generate C# HTTP clients from OpenAPI specs using NSwag or Kiota. Ensures type safety and contract alignment between frontend and backend.

### 3. Progressive Enhancement
Deliver a core workflow MVP in the first Bolt, then layer on real-time features, offline support (WASM), and advanced visualizations.

### 4. Blazor United (.NET 8+)
Use static SSR for content pages, interactive Server for dashboards, and WASM for offline/client-heavy scenarios — all in one project.

---

## Typical Bolt Sequence

```
Bolt 1: Discovery
  → Map user journeys and define component inventory
  → Generate API clients from backend OpenAPI specs
  → Set up project scaffold with CI/CD pipeline

Bolt 2: Core Workflows
  → Implement primary user flows (CRUD, navigation, search)
  → Integrate authentication and role-based rendering
  → Add bUnit component tests

Bolt 3–N: Advanced Features
  → Real-time dashboards with SignalR
  → File upload, export, and printing
  → Multi-tenant theming

Final Bolt: Polish & Launch
  → Accessibility audit (WCAG 2.1 AA)
  → Performance optimization (pre-rendering, lazy assembly loading)
  → Launch monitoring and user analytics
```

---

## Tech Stack Recommendations

| Purpose | Technology | Notes |
|---------|------------|-------|
| **UI Components** | MudBlazor / Fluent UI Blazor | Material or Fluent design systems |
| **State Management** | Fluxor / Cascading Values | Depends on complexity |
| **API Client** | NSwag / Kiota / HttpClient | Auto-generated from OpenAPI |
| **Real-Time** | SignalR | Built-in with Blazor Server |
| **Testing** | bUnit + xUnit | Component-level unit tests |
| **Charting** | Radzen Charts / ApexCharts.Blazor | Data visualization |

---

## Key Considerations

- **Hosting Model** — Blazor Server for low latency + small payload; WASM for offline and CDN delivery
- **Accessibility** — Follow WCAG 2.1 AA; leverage component library a11y features
- **Performance** — Pre-render with static SSR; lazy-load assemblies for large WASM apps
- **Incremental Delivery** — Ship usable features every Bolt; avoid big-bang launches

---

## Related Prompts & Resources

- [`prompt-library/sdlc/02-requirements/requirements-gathering.md`](../../../prompt-library/sdlc/02-requirements/requirements-gathering.md) — Requirements gathering for transformation scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [`prompt-library/sdlc/03-architecture/architecture-decision.md`](../../../prompt-library/sdlc/03-architecture/architecture-decision.md) — Architecture decision records
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../../templates/bolt-sprint-template.md)

---

## Quick Links

- [Blazor Documentation](https://learn.microsoft.com/aspnet/core/blazor/)
- [MudBlazor](https://mudblazor.com/)
- [Fluent UI Blazor](https://www.fluentui-blazor.net/)
