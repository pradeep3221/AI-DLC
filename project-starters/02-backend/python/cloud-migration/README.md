# Python Cloud Migration

## Overview

This directory contains projects focused on migrating Python applications from on-premises infrastructure to cloud platforms. Cloud migration applies when organizations need to exit data centers, reduce infrastructure costs, improve scalability, or adopt hybrid cloud architectures.

---

## When to Use Cloud Migration

| Indicator | Description |
|-----------|-------------|
| **Data Center Exit** | Organization is decommissioning on-premises infrastructure |
| **On-Premises to Cloud** | Python applications currently hosted on physical or virtual servers moving to Azure/AWS/GCP |
| **Hybrid Cloud Strategy** | Need to span workloads across on-premises and cloud environments |
| **Scalability Requirements** | Current infrastructure cannot meet growing demand |
| **Cost Optimization** | CapEx-to-OpEx shift or reducing over-provisioned hardware costs |
| **Disaster Recovery** | Need for improved resilience, geo-redundancy, and automated failover |

---

## The 6 R's of Cloud Migration

| Strategy | Description | Effort | Best For |
|----------|-------------|--------|----------|
| **Rehost** (Lift-and-Shift) | Move as-is to cloud VMs or containers | Low | Quick wins, tight timelines |
| **Replatform** | Minor optimizations — e.g., swap SQLite for managed Postgres | Medium | Moderate cloud benefit without rewrite |
| **Refactor** | Re-architect to cloud-native (serverless, microservices) | High | Maximum cloud benefit, long-term ROI |
| **Repurchase** | Replace with SaaS equivalent | Varies | Commodity workloads |
| **Retire** | Decommission applications no longer needed | Low | Portfolio rationalization |
| **Retain** | Keep on-premises for compliance or technical reasons | None | Regulatory constraints |

---

## Assessment Checklist

Before starting migration, complete these assessments:

- [ ] **Infrastructure Audit** — Inventory all servers, cron jobs, file-system dependencies, and network configurations
- [ ] **Dependency Mapping** — Document inter-service communication, shared databases, and external integrations
- [ ] **Data Gravity Analysis** — Identify large datasets and access patterns to determine optimal cloud placement
- [ ] **Compliance & Security Review** — Verify data residency, encryption, and access control requirements
- [ ] **Cost Modeling** — Estimate cloud costs using the cloud provider's pricing calculator
- [ ] **Performance Baseline** — Capture current latency, throughput, and resource utilization metrics

---

## Migration Strategies in Detail

### 1. Rehost (Lift-and-Shift)
Containerize the Python application with Docker and deploy to cloud VMs or container services (Azure Container Apps, ECS, Cloud Run).

### 2. Replatform
Replace on-premises components with managed cloud services (e.g., local Postgres → Azure Database for PostgreSQL, local Redis → Azure Cache for Redis) while keeping the application architecture.

### 3. Refactor
Re-architect for cloud-native patterns — Azure Functions / AWS Lambda for event processing, managed queues for async work, and serverless databases.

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
  → Enable auto-scaling and monitoring
  → Implement cost governance (budgets, alerts, right-sizing)
  → Decommission on-premises resources
```

---

## Key Considerations

- **Python Version Compatibility** — Ensure the cloud runtime supports your Python version (3.10+ recommended)
- **File System Dependencies** — Replace local file-system usage with cloud storage (Blob, S3) where applicable
- **Secret Management** — Transition from config files to Azure Key Vault or equivalent
- **Incremental Rollout** — Migrate non-critical workloads first to build confidence

---

## Related Prompts & Resources

- [`prompt-library/sdlc/02-requirements/requirements-gathering.md`](../../../prompt-library/sdlc/02-requirements/requirements-gathering.md) — Requirements gathering for migration scope
- [`prompt-library/core-prompts/quality-standards.md`](../../../prompt-library/core-prompts/quality-standards.md) — Quality standards and guardrails
- [Mob Elaboration Template](../../../templates/mob-elaboration-template.md)

---

## Quick Links

- [Azure App Service — Python](https://learn.microsoft.com/azure/app-service/quickstart-python)
- [Docker Official Python Image](https://hub.docker.com/_/python)
