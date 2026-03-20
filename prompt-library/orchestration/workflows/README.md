# Orchestrated Workflow Library

Complete collection of AI-assisted workflows organized by architecture coverage area.

---

## 📁 Folder Structure

```
workflows/
├── backend/              # Backend Architecture Patterns
├── frontend/             # Frontend Architecture Patterns
├── strategic/            # Strategic Design Approaches
├── operations/           # Operations & Infrastructure
└── README.md            # This file
```

---

## 🏗️ Backend Architecture (`backend/`)

Backend service architecture patterns and organization strategies.

### Workflows

1. **[Microservice Development](backend/microservice-development.md)**
   - Duration: ~8 hours
   - Use Case: Building new microservice from scratch
   - Phases: 5 (Requirement Analysis → Deployment & Monitoring)
   - Topics: Service design, API contracts, testing, orchestration

2. **[Modular Monolith](backend/modular-monolith.md)**
   - Duration: 2-4 weeks
   - Use Case: Structure large monolith with clear modules
   - Phases: 3 (Architecture Planning → Quality & Testing)
   - Topics: Module boundaries, event-driven communication, scaling

3. **[Monorepo Architecture](backend/monorepo-architecture.md)**
   - Duration: 2-6 weeks
   - Use Case: Organize multiple services/packages in single repo
   - Phases: 3 (Architecture & Setup → DevOps & Optimization)
   - Topics: Workspace setup, build orchestration, CI/CD, Turbo

### When to Use

| Pattern | Team Size | Deployment | Coupling | Complexity |
|---------|-----------|-----------|----------|-----------|
| Microservice | 5-10 | Independent | Low | High |
| Modular Monolith | 3-8 | Coupled | Medium | Medium |
| Monorepo | 5-20 | Flexible | Low-Medium | Medium |

---

## 🎨 Frontend Architecture (`frontend/`)

Frontend application patterns and component organization.

### Workflows

1. **[Single Page Application (SPA)](frontend/spa-development.md)**
   - Duration: 3-6 weeks
   - Use Case: Build responsive web app with client-side routing
   - Phases: 3 (Architecture Design → Testing & Quality)
   - Topics: Framework selection, component design, state management, API integration
   - Frameworks: React, Vue, Angular, Svelte, Next.js
   - Best For: Dashboards, eCommerce, SaaS applications

2. **[Micro Frontends (MFE)](frontend/mfe-architecture.md)**
   - Duration: 4-8 weeks
   - Use Case: Distributed frontend with independent team deployments
   - Phases: 3 (Architecture Design → Deployment & Operations)
   - Topics: Module Federation, team ownership, communication patterns, shell apps
   - Best For: Large organizations, multiple feature teams, independent releases

3. **Frontend + Monorepo**
   - See: [Monorepo Architecture](backend/monorepo-architecture.md)
   - Use for organizing multiple frontend apps, shared UI libraries, and tools in single repo

### When to Use

| Pattern | Team Size | Deployments | Scale | Complexity |
|---------|-----------|-------------|-------|-----------|
| SPA | 1-5 | Single | Medium | Low-Medium |
| MFE | 8-15 | Independent | Large | High |
| Monorepo (Frontend) | 5-20 | Flexible | Large | Medium |

---

## 🎯 Strategic Design Approaches (`strategic/`)

Architectural and development methodologies that inform design decisions.

### Workflows

1. **[Domain-Driven Design (DDD)](strategic/ddd-system-design.md)**
   - Duration: 3 weeks
   - Use Case: Design complex domain with clear boundaries
   - Phases: 3 (Strategic Analysis → Integration & Implementation)
   - Topics: Bounded contexts, aggregates, domain events, ubiquitous language
   - Best For: Business-critical systems, complex domains, large teams

2. **[Test-Driven Development (TDD)](strategic/tdd-workflow.md)**
   - Duration: 2.5 hours (per feature)
   - Use Case: Develop features with quality assurance
   - Phases: Repeating Red-Green-Refactor cycle
   - Topics: Unit testing, integration testing, test coverage
   - Best For: Safety-critical code, refactoring, long-term maintenance

### Integration

- Use **DDD** for architecture decisions (bounded contexts align with services)
- Use **TDD** for implementation (red-green-refactor in each service)
- Combine both for high-confidence systems

### When to Use

| Approach | Domain Complexity | Team Size | Timeline | Risk Tolerance |
|----------|------------------|-----------|----------|----------------|
| DDD | High | 5+ | Medium-Long | Low |
| TDD | All | 1+ | Standard | Low |

---

## ⚙️ Operations & Infrastructure (`operations/`)

Operations, deployment, and infrastructure transformation workflows.

### Workflows

1. **[Cloud Migration (Azure)](operations/cloud-migration.md)**
   - Duration: 10 weeks
   - Use Case: Migrate on-premises systems to Azure cloud
   - Phases: 5 (Assessment → Optimization & Monitoring)
   - Topics: Infrastructure planning, IaC (Bicep), CI/CD, microservices
   - Best For: Enterprise migrations, greenfield cloud projects

2. **[Legacy Modernization](operations/legacy-modernization.md)**
   - Duration: 8 weeks
   - Use Case: Transform outdated system to modern architecture
   - Phases: Multiple (Discovery → Production)
   - Topics: Refactoring, strangler pattern, microservices extraction
   - Best For: Updating aging systems, improving maintainability

### Complementary Workflows

- Pair with **Microservice Development** for backend modernization
- Combine with **Cloud Migration** for infrastructure updates
- Use **TDD** during code refactoring

### When to Use

| Workflow | Situation | Timeline | Effort |
|----------|-----------|----------|--------|
| Cloud Migration | Moving to cloud | 10 weeks | High |
| Legacy Modernization | Updating old system | 8 weeks | High |

---

## 🚀 Quick Start

### Choose Your Path

**Starting a new project?**
1. Decide on backend pattern:
   - Simple service → **Microservice Development**
   - Growing monolith → **Modular Monolith**
   - Multiple services → **Monorepo Architecture**

2. Choose strategic approach:
   - Complex domain → **Domain-Driven Design**
   - Quality focus → **Test-Driven Development**

3. Select frontend:
   - Single app → **SPA Development**
   - Distributed apps → **Micro Frontends**
   - Multiple projects → **Monorepo Architecture**

**Transforming existing system?**
1. **Legacy Modernization** → Extract services, refactor
2. **Cloud Migration** → Move to infrastructure
3. Apply new patterns → SPA, Microservices, DDD, TDD

---

## 📊 Workflow Matrix

| Workflow | Duration | Complexity | Team Size | Best For |
|----------|----------|-----------|-----------|----------|
| Microservice Development | 8 hours | High | 5-10 | New service |
| Modular Monolith | 2-4w | Medium | 3-8 | Structured monolith |
| Monorepo Architecture | 2-6w | Medium | 5-20 | Multi-package org |
| SPA Development | 3-6w | Medium | 1-5 | Web app |
| Micro Frontends | 4-8w | Very High | 8-15 | Large frontend |
| Domain-Driven Design | 3w | High | 5+ | Complex domain |
| Test-Driven Development | 2.5h | Medium | 1+ | Quality focus |
| Cloud Migration | 10w | Very High | 10+ | Cloud transformation |
| Legacy Modernization | 8w | Very High | 8+ | System update |

---

## 📚 Using These Workflows

### For Each Workflow

1. **Read Overview** → Understand the approach
2. **Review Architecture** → Understand the design
3. **Follow Phases** → Execute step-by-step
4. **Use Prompts** → Reference AI library for detailed work
5. **Check Checklist** → Verify completion

### Integration

- **DDD** informs backend structure (microservices, monolith, monorepo)
- **TDD** applies during implementation in all phases
- **SPA/MFE** organizes frontend to match backend boundaries
- **Monorepo** coordinates all pieces in single repository
- **Cloud Migration** provides infrastructure for deployment
- **Legacy Modernization** guides transformation path

---

## 🎓 Learning Path

### Beginner (First Project)
1. Start with **SPA Development** (frontend basics)
2. Follow with **Microservice Development** (backend basics)
3. Use **Test-Driven Development** throughout

### Intermediate (Multiple Services)
1. Use **Monorepo Architecture** (organization)
2. Apply **Domain-Driven Design** (if complex)
3. Deploy with **Cloud Migration** guidance

### Advanced (Large Systems)
1. Combine **Micro Frontends** + **Microservices**
2. Use **DDD** for bounded contexts
3. Organize with **Monorepo**
4. Migrate with **Cloud Migration**

---

## 📖 Cross-References

**Service Architecture Questions:**
- Monolith vs Microservices? → See **Modular Monolith** and **Microservice Development**
- How to organize? → See **Monorepo Architecture**
- How to scale frontend? → See **Micro Frontends**

**Design Questions:**
- Complex domain? → See **Domain-Driven Design**
- Quality concerns? → See **Test-Driven Development**

**Operations Questions:**
- Moving to cloud? → See **Cloud Migration**
- Updating legacy system? → See **Legacy Modernization**

---

## 📝 Notes

- All workflows include **18+ orchestrated AI prompts** per workflow
- Each phase has **clear outputs and quality gates**
- Workflows reference **base prompt library** (50+ templates)
- Estimated timelines assume **full-time team**
- Can be **parallelized** where phases are independent

---

**Last Updated:** March 2026  
**Total Workflows:** 9  
**Total Lines:** 40,000+  
**Total Prompts:** 60+  
**Coverage:** Backend, Frontend, Strategic, Operations
