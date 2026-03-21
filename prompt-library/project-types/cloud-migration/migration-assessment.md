# Cloud Migration Assessment & Execution

---

**Version**: 1.0.0  
**Owner**: Platform Architecture Team  
**Compatible**: GitHub Copilot, Cursor, Claude Code, Gravity, Windsurf  
**Use Case**: Moving on-premises or legacy workloads to cloud platforms  
**Last Updated**: March 21, 2026

---

## Instructions

Assess existing workloads for cloud readiness, create migration plans, and guide execution using the 6 Rs framework (Rehost, Replatform, Refactor, Repurchase, Retire, Retain).

---

## Phase 1: Discovery & Assessment

### Discovery Prompt

```markdown
# Cloud Migration: Discovery & Assessment

## Context
I need to assess an existing workload for migration to the cloud.

## Current State
**Application Name**: {{APP_NAME}}
**Application Type**: {{APP_TYPE}} (web app, API, batch job, database, etc.)
**Current Infrastructure**: {{CURRENT_INFRA}} (on-prem servers, VMs, bare metal)
**Primary Language(s)**: {{LANGUAGES}}
**Framework(s)**: {{FRAMEWORKS}}
**Database(s)**: {{DATABASES}}
**Dependencies**: {{DEPENDENCIES}} (external services, file shares, message queues)
**Traffic Pattern**: {{TRAFFIC_PATTERN}} (steady, spiky, seasonal, batch)
**Data Volume**: {{DATA_VOLUME}}
**Current Availability**: {{CURRENT_SLA}} (uptime %, RPO, RTO)

## Target Cloud
**Provider**: {{CLOUD_PROVIDER}} (Azure, AWS, GCP)
**Target Region(s)**: {{REGIONS}}
**Compliance Requirements**: {{COMPLIANCE}} (GDPR, HIPAA, SOC2, etc.)
**Budget Constraints**: {{BUDGET}}

## Assessment Deliverables

### 1. Application Profile

| Attribute | Current Value | Cloud Consideration |
|-----------|--------------|-------------------|
| Compute | ... | ... |
| Storage | ... | ... |
| Network | ... | ... |
| Security | ... | ... |
| Monitoring | ... | ... |

### 2. Migration Strategy Recommendation

Evaluate each of the 6 Rs:

| Strategy | Fit Score (1-5) | Effort | Risk | Rationale |
|----------|----------------|--------|------|-----------|
| Rehost (lift & shift) | ... | ... | ... | ... |
| Replatform (lift & optimize) | ... | ... | ... | ... |
| Refactor (re-architect) | ... | ... | ... | ... |
| Repurchase (SaaS) | ... | ... | ... | ... |
| Retire | ... | ... | ... | ... |
| Retain | ... | ... | ... | ... |

**Recommended Strategy**: ...
**Justification**: ...

### 3. Cloud Service Mapping

| Current Component | Cloud Service | SKU/Tier | Notes |
|-------------------|--------------|----------|-------|
| ... | ... | ... | ... |

### 4. Risk Assessment

| Risk | Probability | Impact | Mitigation |
|------|------------|--------|------------|
| Data loss during migration | ... | ... | ... |
| Extended downtime | ... | ... | ... |
| Performance degradation | ... | ... | ... |
| Cost overrun | ... | ... | ... |
| Compliance gap | ... | ... | ... |

### 5. Cost Comparison

| Category | Current Monthly | Cloud Monthly | Difference |
|----------|----------------|--------------|-----------|
| Compute | ... | ... | ... |
| Storage | ... | ... | ... |
| Network | ... | ... | ... |
| Licensing | ... | ... | ... |
| Operations | ... | ... | ... |
| **Total** | **...** | **...** | **...** |
```

---

## Phase 2: Migration Planning

### Migration Plan Prompt

```markdown
# Cloud Migration: Execution Plan

## Context
Based on the assessment, create a detailed migration plan.

## Chosen Strategy
{{MIGRATION_STRATEGY}} (Rehost / Replatform / Refactor)

## Target Architecture
{{TARGET_ARCHITECTURE_SUMMARY}}

## Migration Phases

### Phase 1: Preparation (Week 1-2)
- [ ] Set up cloud accounts and subscriptions
- [ ] Configure networking (VNet, VPC, subnets)
- [ ] Set up identity and access management
- [ ] Deploy monitoring and logging infrastructure
- [ ] Create staging environment
- [ ] Establish CI/CD pipeline for cloud

### Phase 2: Data Migration (Week 3-4)
- [ ] Database migration approach: {{DB_MIGRATION_APPROACH}}
- [ ] Data sync strategy during transition
- [ ] Data validation checksums
- [ ] Rollback plan for data

### Phase 3: Application Migration (Week 5-6)
- [ ] Deploy application to cloud staging
- [ ] Configure environment variables and secrets
- [ ] Set up health checks and auto-scaling
- [ ] Integration testing in cloud environment
- [ ] Performance testing and benchmarking

### Phase 4: Cutover (Week 7)
- [ ] DNS / traffic switch plan
- [ ] Cutover window: {{CUTOVER_WINDOW}}
- [ ] Rollback criteria and procedure
- [ ] Communication plan for stakeholders
- [ ] On-call rotation during stabilization

### Phase 5: Optimization (Week 8+)
- [ ] Right-size compute resources based on actual usage
- [ ] Enable cloud-native features (managed caching, CDN, etc.)
- [ ] Implement cost optimization (reserved instances, auto-shutdown)
- [ ] Decommission on-premises resources

## Rollback Plan

| Trigger | Action | RTO |
|---------|--------|-----|
| Data corruption | Restore from pre-migration backup | {{RTO_DATA}} |
| Performance below SLA | Switch DNS back to on-prem | {{RTO_PERF}} |
| Critical bug discovered | Revert to on-prem with synced data | {{RTO_BUG}} |
```

---

## Phase 3: Code Changes (for Replatform/Refactor)

### Migration Code Prompt

```markdown
# Cloud Migration: Code Changes

## Context
Modify the application code to work optimally in the cloud environment.

## Current Code
{{CURRENT_CODE}}

## Target Cloud Services
{{TARGET_SERVICES}}

## Changes Required

### 1. Configuration Externalization
Replace hardcoded values with cloud-native configuration:
- Connection strings -> Key Vault / Secrets Manager
- File paths -> Blob Storage / S3 paths
- App settings -> Environment variables / App Configuration

### 2. Statelessness
Remove server-affinity dependencies:
- Session state -> Distributed cache (Redis)
- Local file storage -> Cloud object storage
- In-memory caching -> Distributed cache

### 3. Resilience Patterns
Add cloud-friendly resilience:
- Retry policies with exponential backoff
- Circuit breaker pattern
- Health check endpoints
- Graceful shutdown handling

### 4. Observability
Replace logging/monitoring:
- Structured logging -> Cloud logging service
- Metrics -> Cloud monitoring
- Distributed tracing -> Application Insights / X-Ray / Cloud Trace

### 5. Security Updates
- Managed identity for service-to-service auth
- Key Vault / Secrets Manager integration
- Network-level security (private endpoints, NSG)
```

---

## Guardrails

- Never perform data migration without verified backup and validated restore procedure
- Always maintain a rollback plan at every phase
- Security must not degrade during migration
- Performance baseline must be established before migration for comparison
- Compliance requirements must be validated in the target environment before cutover
- Cost estimates must include all components (compute, storage, network egress, licensing)
