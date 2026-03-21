# Angular Cloud Migration

## Overview

This directory contains projects focused on migrating Angular applications to cloud-hosted infrastructure. Cloud migration applies when frontend apps need to move from on-premises web servers to cloud CDNs, container services, or static-site hosting — improving availability, scalability, and deployment velocity.

---

## When to Use Cloud Migration

| Indicator | Description |
|-----------|-------------|
| **On-Premises Hosting** | Angular app served from IIS, Apache, or nginx on physical/VM servers |
| **Manual Deployments** | Build artifacts copied manually to servers with no CI/CD pipeline |
| **Scaling Limitations** | Cannot scale frontend independently of backend |
| **CDN Requirements** | Need edge caching and global distribution for performance |
| **Cost Optimization** | Reducing infrastructure overhead by adopting serverless or static hosting |
| **Disaster Recovery** | Need for geo-redundancy and automated failover |

---

## Assessment Checklist

Before starting migration, complete these assessments:

- [ ] **Hosting Audit** — Document current web server configuration, SSL certs, and reverse-proxy rules
- [ ] **Build Pipeline Review** — Catalog build steps, environment configurations, and deployment scripts
- [ ] **API Dependency Mapping** — Identify all backend URLs and environment-specific configurations
- [ ] **Authentication Review** — Verify OAuth/OIDC configuration works across cloud origins
- [ ] **CDN & Caching Strategy** — Plan cache headers, service worker behavior, and asset versioning
- [ ] **Performance Baseline** — Capture current Lighthouse scores and Core Web Vitals

---

## Migration Strategies

### 1. Static Hosting (Recommended for SPAs)
Deploy the Angular `dist/` output to Azure Static Web Apps, AWS S3 + CloudFront, or Firebase Hosting. Simplest path with built-in CDN and custom domain support.

### 2. Containerized Hosting
Package the Angular app with nginx in a Docker container and deploy to Azure Container Apps, ECS, or Cloud Run. Best when custom server-side logic (SSR, rewrite rules) is required.

### 3. Server-Side Rendering (SSR)
Use Angular Universal for SSR and deploy to a Node.js-based cloud service. Best when SEO or first-contentful-paint performance is critical.

---

## Typical Bolt Sequence

```
Bolt 1: Assess
  → Audit current hosting and deployment process
  → Map API dependencies and environment configurations
  → Select target cloud hosting strategy

Bolt 2: Pipeline Setup
  → Configure CI/CD pipeline (GitHub Actions / Azure DevOps)
  → Externalize environment config (environment.ts → runtime config)
  → Set up staging environment in the cloud

Bolt 3: Migrate
  → Deploy to cloud hosting service
  → Configure custom domain, SSL, and CDN
  → Validate with smoke tests and performance benchmarks

Final Bolt: Optimize
  → Enable compression, caching, and edge rules
  → Set up monitoring (Application Insights / Analytics)
  → Decommission on-premises hosting
```

---

## Key Considerations

- **Environment Configuration** — Replace build-time `environment.ts` with runtime configuration loaded at bootstrap
- **CORS Policy** — Ensure backend APIs allow the new cloud origin
- **Routing** — Configure cloud hosting to redirect all routes to `index.html` for SPA routing
- **Cache Busting** — Use content hashes in filenames (`[name].[contenthash].js`) for safe CDN caching

---

## Related Prompts & Resources

- [`prompt-library/sdlc/02-requirements/requirements-gathering.md`](../../../prompt-library/sdlc/02-requirements/requirements-gathering.md) — Requirements gathering for migration scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)

---

## Quick Links

- [Azure Static Web Apps — Angular](https://learn.microsoft.com/azure/static-web-apps/getting-started?tabs=angular)
- [Angular Deployment Guide](https://angular.io/guide/deployment)
