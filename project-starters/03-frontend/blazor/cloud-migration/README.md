# Blazor Cloud Migration

## Overview

This directory contains projects focused on migrating Blazor (or ASP.NET) applications to cloud-hosted infrastructure. Cloud migration applies when Blazor apps need to move from on-premises IIS servers to Azure App Service, Azure Static Web Apps, or containerized cloud hosting.

---

## When to Use Cloud Migration

| Indicator | Description |
|-----------|-------------|
| **On-Premises IIS Hosting** | Blazor app served from IIS on physical or virtual servers |
| **Manual Deployments** | Publish artifacts copied manually with no CI/CD pipeline |
| **SignalR Scaling** | Blazor Server app hitting connection limits on a single server |
| **Static Hosting Opportunity** | Blazor WASM app that can be served from a CDN |
| **Cost Optimization** | Reducing infrastructure overhead by adopting managed services |
| **Disaster Recovery** | Need for geo-redundancy and automated failover |

---

## Assessment Checklist

Before starting migration, complete these assessments:

- [ ] **Hosting Model Review** — Determine if the app is Blazor Server, WASM, or United (.NET 8)
- [ ] **SignalR Dependencies** — For Blazor Server, evaluate Azure SignalR Service for scaling
- [ ] **API Backend Mapping** — Identify all backend API URLs and configuration endpoints
- [ ] **Authentication Review** — Verify Azure AD / identity provider configuration for cloud origins
- [ ] **Static Asset Strategy** — Plan CDN configuration, compression, and cache headers
- [ ] **Performance Baseline** — Capture current load times, connection counts, and Core Web Vitals

---

## Migration Strategies

### 1. Azure Static Web Apps (WASM)
Deploy Blazor WASM output to Azure Static Web Apps with integrated API Functions. Automatic CDN, custom domains, and CI/CD from GitHub.

### 2. Azure App Service (Server)
Deploy Blazor Server to Azure App Service with Azure SignalR Service for connection scaling. Best when server-side rendering and low latency are required.

### 3. Containerized Hosting
Package the Blazor app in a Docker container and deploy to Azure Container Apps or AKS. Best for complex deployments with sidecar services.

---

## Typical Bolt Sequence

```
Bolt 1: Assess
  → Audit current hosting model and deployment process
  → Map API and SignalR dependencies
  → Select target cloud hosting strategy

Bolt 2: Pipeline Setup
  → Configure CI/CD pipeline (GitHub Actions / Azure DevOps)
  → Externalize environment configuration
  → Set up staging environment in the cloud

Bolt 3: Migrate
  → Deploy to target cloud service
  → Configure custom domain, SSL, and SignalR Service (if Server)
  → Validate with smoke tests and performance benchmarks

Final Bolt: Optimize
  → Enable compression, caching, and edge rules
  → Configure auto-scaling and monitoring
  → Decommission on-premises hosting
```

---

## Key Considerations

- **SignalR Scaling** — Blazor Server requires Azure SignalR Service for multi-instance deployments
- **WASM Payload Size** — Enable Brotli compression and consider lazy assembly loading
- **Pre-rendering** — Use static SSR pre-rendering for improved first-paint and SEO
- **CORS Policy** — Ensure backend APIs allow the new cloud origin

---

## Related Prompts & Resources

- [`prompt-library/sdlc/02-requirements/requirements-gathering.md`](../../../prompt-library/sdlc/02-requirements/requirements-gathering.md) — Requirements gathering for migration scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)

---

## Quick Links

- [Blazor on Azure Static Web Apps](https://learn.microsoft.com/azure/static-web-apps/deploy-blazor)
- [Azure SignalR Service](https://learn.microsoft.com/azure/azure-signalr/)
