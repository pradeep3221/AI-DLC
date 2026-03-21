# .NET Cloud Migration

## Overview

This directory contains projects focused on migrating .NET applications from on-premises infrastructure to cloud platforms. Cloud migration applies when organizations need to exit data centers, reduce infrastructure costs, improve scalability, or adopt hybrid cloud architectures.

---

## When to Use Cloud Migration

| Indicator | Description |
|-----------|-------------|
| **Data Center Exit** | Organization is decommissioning on-premises infrastructure |
| **On-Premises to Azure/AWS/GCP** | Applications currently hosted on physical or virtual servers moving to cloud |
| **Hybrid Cloud Strategy** | Need to span workloads across on-premises and cloud environments |
| **Scalability Requirements** | Current infrastructure cannot meet growing demand |
| **Cost Optimization** | CapEx-to-OpEx shift or reducing over-provisioned hardware costs |
| **Disaster Recovery** | Need for improved resilience, geo-redundancy, and automated failover |

---

## The 6 R's of Cloud Migration

| Strategy | Description | Effort | Best For |
|----------|-------------|--------|----------|
| **Rehost** (Lift-and-Shift) | Move as-is to cloud VMs or containers | Low | Quick wins, tight timelines |
| **Replatform** | Minor optimizations to leverage cloud services (e.g., managed databases) | Medium | Moderate cloud benefit without rewrite |
| **Refactor** | Re-architect to be cloud-native (microservices, serverless) | High | Maximum cloud benefit, long-term ROI |
| **Repurchase** | Replace with SaaS equivalent | Varies | Commodity workloads |
| **Retire** | Decommission applications no longer needed | Low | Portfolio rationalization |
| **Retain** | Keep on-premises for compliance or technical reasons | None | Regulatory constraints |

---

## Assessment Checklist

Before starting migration, complete these assessments:

- [ ] **Infrastructure Audit** — Inventory all servers, services, network configurations, and dependencies
- [ ] **Dependency Mapping** — Document inter-service communication, shared databases, and external integrations
- [ ] **Data Gravity Analysis** — Identify large datasets and their access patterns to determine optimal cloud placement
- [ ] **Compliance & Security Review** — Verify regulatory requirements (data residency, encryption, access controls)
- [ ] **Cost Modeling** — Estimate cloud costs using Azure Pricing Calculator or equivalent; compare to current spend
- [ ] **Performance Baseline** — Capture current latency, throughput, and resource utilization metrics

---

## Migration Strategies in Detail

### 1. Rehost (Lift-and-Shift)
Move applications to cloud VMs or containers with minimal code changes. Fastest path to cloud but limited cloud-native benefits.

### 2. Replatform
Replace on-premises components with managed cloud services (e.g., SQL Server → Azure SQL Database, IIS → Azure App Service) while keeping the application architecture largely intact.

### 3. Refactor
Re-architect the application for cloud-native patterns — containerization, microservices, serverless functions, and managed services. Highest effort but delivers the greatest long-term value.

---

## Typical Bolt Sequence

```
Bolt 1: Assess
  → Inventory infrastructure and application dependencies
  → Classify each workload using the 6 R's
  → Produce migration plan with target architecture

Bolt 2: Containerize
  → Add Dockerfiles and docker-compose for local parity
  → Replace hardcoded configs with environment variables
  → Set up Infrastructure as Code (Bicep / Terraform)

Bolt 3–N: Deploy to Cloud
  → Migrate one service or bounded context per Bolt
  → Configure networking, identity, and secrets management
  → Validate with smoke tests and performance benchmarks

Final Bolt: Optimize
  → Enable auto-scaling and monitoring (Application Insights)
  → Implement cost governance (budgets, alerts, right-sizing)
  → Decommission on-premises resources
```

---

## Scaffolding

Use the scaffold command to generate the project structure:

```bash
./scripts/dev-start.sh scaffold --type cloud-migration --stack dotnet
```

This creates the recommended folder layout with Dockerfiles, IaC templates, and CI/CD pipeline stubs.

---

## Key Considerations

- **Network Latency** — Plan for latency changes between migrated and non-migrated components
- **Data Migration** — Use tools like Azure Database Migration Service for minimal-downtime database moves
- **Identity & Access** — Transition from on-premises AD to Azure AD / Managed Identity where possible
- **Incremental Rollout** — Migrate non-critical workloads first to build confidence

---

## Related Prompts & Resources

- [`prompt-library/sdlc/requirements/requirements-gathering.md`](../../../prompt-library/sdlc/requirements/requirements-gathering.md) — Requirements gathering for migration scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../../templates/bolt-sprint-template.md)
- [AI-DLC Framework Principles](../../../docs/framework/ai-dlc-principles.md)

---

## Quick Links

- [Azure Migration Center](https://azure.microsoft.com/migration/)
- [Cloud Adoption Framework](https://learn.microsoft.com/azure/cloud-adoption-framework/)
- [Azure Well-Architected Framework](https://learn.microsoft.com/azure/well-architected/)

---

**Ready to migrate?** Start with a Mob Elaboration session to assess your infrastructure and build a phased migration plan.
