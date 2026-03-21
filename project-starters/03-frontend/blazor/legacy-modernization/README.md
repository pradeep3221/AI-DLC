# Blazor Legacy Modernization

## Overview

This directory contains projects focused on incrementally modernizing legacy .NET web applications by introducing Blazor. Legacy modernization applies when existing ASP.NET Web Forms, MVC, or Razor Pages applications need a modern interactive UI without abandoning the .NET ecosystem.

---

## When to Use Legacy Modernization

| Indicator | Description |
|-----------|-------------|
| **ASP.NET Web Forms** | Applications using Web Forms that need a modern component-based UI |
| **Outdated MVC Views** | Razor views with jQuery spaghetti that need interactive, testable components |
| **Full-Stack .NET Team** | Team expertise is .NET-centric; avoiding JavaScript framework adoption |
| **Desktop-to-Web Migration** | WinForms or WPF applications transitioning to browser-based delivery |
| **Poor UI Testability** | Server-rendered views with no component isolation or unit testing |
| **High Maintenance Cost** | Disproportionate effort maintaining legacy UI patterns |

---

## Assessment Checklist

Before starting modernization, complete these assessments:

- [ ] **Framework Version Audit** — Identify current ASP.NET version and upgrade path to .NET 8+
- [ ] **UI Inventory** — Catalog all pages, user controls, and custom components
- [ ] **JavaScript Dependency Audit** — Identify jQuery plugins and JS libraries that need Blazor equivalents
- [ ] **State Management Review** — Document ViewState, Session, and cookie usage patterns
- [ ] **Authentication Review** — Verify identity infrastructure supports Blazor's auth model
- [ ] **Risk Register** — Identify high-traffic or business-critical pages that need careful migration

> **Prompt Reference:** Use [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) for a detailed AI-assisted code health assessment workflow.

---

## Modernization Strategies

### 1. Blazor Island Pattern (Recommended)
Embed Blazor components within existing MVC/Razor Pages layouts using `<component>` tag helpers. Migrate one interactive section at a time while keeping the existing page structure.

**Best for:** MVC/Razor Pages apps that need incremental interactivity without rewriting routing.

### 2. Full Blazor Rewrite
Replace the entire UI with a Blazor Server or Blazor WebAssembly SPA. Use when the legacy UI is too fragmented to modernize incrementally.

**Best for:** Small to medium apps where the existing UI offers little reuse value.

### 3. Blazor United (.NET 8+)
Leverage .NET 8's unified Blazor model — static SSR for most pages, interactive Server or WASM per-component. Best of both worlds.

**Best for:** New Blazor apps or major rewrites targeting .NET 8+.

---

## Typical Bolt Sequence

```
Bolt 1: Assess
  → Audit framework version and UI component inventory
  → Identify candidate pages/controls for Blazor migration
  → Produce modernization roadmap

Bolt 2: Foundation
  → Upgrade to .NET 8 if needed
  → Add Blazor Server/WASM project alongside existing MVC
  → Establish shared component library

Bolt 3–N: Migrate Page-by-Page
  → Replace one page or component group per Bolt
  → Implement with Blazor components and C# event handlers
  → Add bUnit tests for each component

Final Bolt: Retire Legacy UI
  → Remove all Web Forms / jQuery dependencies
  → Consolidate into pure Blazor routing
  → Archive legacy views
```

---

## Key Considerations

- **Hosting Model Choice** — Blazor Server (low latency, requires SignalR) vs. WASM (offline-capable, larger download)
- **Component Libraries** — Evaluate MudBlazor, Radzen, or Telerik for accelerated UI development
- **JavaScript Interop** — Use `IJSRuntime` sparingly for third-party JS libraries with no Blazor equivalent
- **Performance** — Pre-render with static SSR; enable compression for WASM payloads

---

## Related Prompts & Resources

- [`prompt-library/project-types/legacy-modernization/code-health-assessment.md`](../../../prompt-library/project-types/legacy-modernization/code-health-assessment.md) — AI-assisted code health assessment
- [`prompt-library/sdlc/02-requirements/requirements-gathering.md`](../../../prompt-library/sdlc/02-requirements/requirements-gathering.md) — Requirements gathering for modernization scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../../templates/bolt-sprint-template.md)

---

## Quick Links

- [Blazor Migration from ASP.NET Web Forms](https://learn.microsoft.com/dotnet/architecture/blazor-for-web-forms-developers/)
- [Blazor Component Tag Helpers](https://learn.microsoft.com/aspnet/core/blazor/components/integration)
