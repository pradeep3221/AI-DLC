# Workflow: Migrate Application to Azure Cloud

---

**Type**: Cloud Migration  
**Duration**: 10 weeks  
**Est. Prompts**: 20+  
**Output**: Cloud-native application running on Azure  
**Best For**: On-premises applications ready for cloud

---

## Overview

This workflow migrates an application from on-premises infrastructure to Azure Cloud, improving scalability, reliability, and operational efficiency.

### Timeline

```
Week 1:   Assessment & Planning
Week 2:   Infrastructure Setup
Week 3-4: Application Migration (Rehost → Replatform)
Week 5-6: Database Migration
Week 7-8: Integration & Testing
Week 9:   Optimization & Performance Tuning
Week 10:  Cutover & Decommissioning
```

---

## Phase 1: Cloud Assessment (1 week)

### Step 1.1: Cloud Readiness Assessment

**Prompt**: `project-types/cloud-migration/cloud-readiness-assessment`

```
You are assessing cloud readiness for on-premises application.

Application Overview:
- Name: [Application name]
- Current Location: On-premises data center
- Current Infrastructure:
  * Servers: [OS, architecture, capacity]
  * Database: [Type, version, size]
  * Storage: [Type, capacity]
  * Network: [Config, bandwidth]
- Usage: [Users, transactions/sec, peak load]
- Dependencies: [External systems, APIs, integrations]

Assessmen Areas:

1. Application Assessment
   - Architecture: Monolith, distributed, microservices?
   - Scalability: Vertical only, horizontal-ready?
   - Statefulness: Stateless enough for cloud?
   - Licensing: Can licenses move to cloud? (important!)
   - OS Dependencies: Windows? Linux? Special requirements?
   - Framework: Supported on cloud? Updates available?

2. Infrastructure Assessment
   - Compute: Current CPU, RAM, disk (estimate if needed)
   - Network: Public IPs, ports, firewall rules?
   - Storage: Local disk vs network, I/O patterns?
   - Database: Size, query patterns, performance requirements?
   - Backup: Current strategy, RTO/RPO requirements?

3. Integration Assessment
   - Outbound integrations: Third-party APIs, payment processors, etc.
   - Inbound integrations: How do other systems connect?
   - Network topology: DMZ, internal, public?
   - HTTPS/TLS: Enforced? Certificate management?

4. Regulatory & Compliance
   - Data residency: Must stay in specific geography?
   - Compliance: HIPAA, PCI-DSS, GDPR, etc.?
   - Audit: Logging, retention, compliance reporting?
   - Security: On-premises controls that must migrate?

5. Cost Analysis
   - Current TCO (total cost of ownership)
   - Estimated Azure cost
   - Cost comparison (with/without cloud)
   - ROI timeline

6. Modernization Opportunities
   - Apps worth modernizing while migrating?
   - Database migration: Lift-and-shift vs. replatform?
   - Infrastructure as Code opportunity?
   - DevOps opportunity?

7. Readiness Score
   - Technical: Low/Medium/High
   - Organizational: Low/Medium/High
   - Financial: Low/Medium/High
   - Overall: Ready / Needs work / Not ready

Generate assessment report with:
- Executive summary
- Detailed findings
- Cloud readiness score
- Migration approach recommendation
- Cost-benefit analysis
- Risk assessment
- Next steps
```

**Save Output**: `outputs/Week1/cloud-readiness-assessment.md`

### Step 1.2: Migration Strategy Selection

**Prompt**: `project-types/cloud-migration/migration-approach-selection`

```
You are selecting the migration approach for moving to Azure.

Cloud Readiness Assessment:
{{READINESS_ASSESSMENT}}

Migration Approaches Available:

1. Rehost (Lift & Shift)
   - Minimal changes to application
   - Move VMs to Azure VMs
   - Fastest approach (2-4 weeks)
   - Lower cost initially
   - Risk: Gets "stuck" in old patterns

2. Replatform (Lift, Tinker & Shift)
   - Some cloud optimization
   - E.g., .NET Framework → .NET Core
   - SQL Server → Azure SQL Database (PaaS)
   - 3-6 weeks total
   - Moderate cost, better long-term efficiency

3. Refactor/Re-architect
   - Modernize while moving
   - Microservices, serverless, containers
   - 8-12 weeks
   - Higher cost upfront, much better long-term
   - Best performance & scalability

4. Rebuild (Re-implement)
   - New application in cloud-native architecture
   - Only when current app is severely limited
   - 3-6 months
   - Full benefits of cloud

For Your Application:
- Recommend {{APPROACH}}
- Rationale: {{REASONS}}
- Timeline: {{TIMELINE}}
- Cost estimate: {{COST}}

Generate detailed migration strategy with:
- Chosen approach explained
- Step-by-step plan
- Timeline with milestones
- Resource requirements
- Risk mitigation
- Cost estimate
- Success criteria
```

**Save Output**: `outputs/Week1/migration-strategy.md`

### Step 1.3: Azure Architecture Design

**Prompt**: `architecture/azure-architecture-design`

```
You are designing Azure architecture for migrated application.

Application Assessment:
{{READINESS}}

Migration Strategy:
{{STRATEGY}}

Design Azure solution with:

1. Compute Layer
   If VM approach:
   - VM size (CPU, RAM, disk)
   - Scaling strategy (VM Scale Sets, fixed, manual)
   - Load balancing (Azure Load Balancer, Application Gateway)
   - Availability (Availability Zones, Availability Sets)
   - Disaster recovery (backup, failover)
   
   If App Service approach (better for .NET):
   - App Service Plan (tier: B, S, P)
   - Scaling: Auto-scale rules
   - Regional redundancy
   - Deployment slots (staging, production)
   
   If Container approach:
   - Container Registry (store images)
   - Azure Container Instances (simple) or AKS (advanced)
   - Orchestration (if using AKS)

2. Data Layer
   Database option selection:
   - Azure SQL Database (managed SQL Server)
       * DTU vs vCore pricing
       * Backup frequency
       * Disaster recovery
   - Azure Database for PostgreSQL (if applicable)
   - Azure Cosmos DB (if global distribution needed)
   
   Storage:
   - Azure Blob Storage (files, images)
   - File Share (NFS/SMB)
   - Data Lake (big data)

3. Integration
   - API Management (if having APIs)
   - Service Bus (async messaging)
   - Event Grid (event-driven)
   - Logic Apps (workflow automation)

4. Security
   - Virtual Network (VNet) for isolation
   - Network Security Groups (firewall rules)
   - Private Endpoints (secure database access)
   - Azure Key Vault (secrets management)
   - Identity: Azure AD for authentication
   - Encryption: In-transit (HTTPS) and at-rest

5. Monitoring & Observability
   - Azure Monitor (metrics, logs)
   - Application Insights (APM)
   - Log Analytics (centralized logging)
   - Alerts & Notifications
   - Cost monitoring (budget alerts)

6. Disaster Recovery
   - RPO (Recovery Point Objective): How much data loss acceptable?
   - RTO (Recovery Time Objective): How long to recover?
   - Backup strategy
   - Failover region (secondary region)
   - Testing procedure

7. DevOps/CI-CD
   - GitHub Actions or Azure Pipelines
   - Automated testing
   - Automated deployment
   - Infrastructure as Code (Azure Resource Manager / Terraform / Bicep)
   - Configuration management

Generate Azure architecture diagram and detailed specification:
- Compute resources with sizing
- Data resources with configuration
- Network topology (VNets, subnets, NSGs)
- Security controls
- Disaster recovery setup
- Monitoring configuration
- CI/CD pipeline description
- Cost estimate per month
```

**Save Output**: `outputs/Week1/azure-architecture-design.md`

---

## Phase 2: Infrastructure Setup (1 week)

### Step 2.1: Create Infrastructure as Code

**Prompt**: `sdlc/devops/infrastructure-as-code-azure`

```
You are creating Infrastructure as Code for Azure.

Architecture Design:
{{AZURE_ARCHITECTURE}}

Create Bicep or Terraform templates for:

1. Resource Groups
   - Location (region)
   - Naming convention
   - Tags (environment, cost center, owner)

2. Networking
   - Virtual Network (address space, subnets)
   - Network Security Groups (firewall rules)
   - Public IPs (if needed)
   - API Management (if applicable)

3. Compute
   - App Service Plan and App Service
   - Docker Container Registry
   - Container Instances or AKS (if containerized)
   - Scaling configuration

4. Data
   - Azure SQL Database
   - Database backups (retention, geo-replication)
   - Azure Blob Storage
   - Storage account replication

5. Monitoring
   - Application Insights
   - Log Analytics Workspace
   - Action Groups for alerts

6. Security
   - Key Vault
   - Managed Identities
   - Network security configuration

7. Deployment Configuration
   - Deployment slot for testing
   - Traffic routing (if using traffic manager)
   - Domain configuration (custom domains, SSL)

Generate complete IaC scripts:
- Bicep/Terraform files
- Parameter files for different environments
- Deployment instructions
- Cost estimation based on SKU
- Deployment validation checklist
```

**Save Output**: `outputs/Week2/infrastructure-as-code.bicep` (or .tf)

### Step 2.2: Create CI/CD Pipeline

**Prompt**: `sdlc/devops/cicd-pipeline-azure`

```
You are creating GitHub Actions or Azure Pipelines CI/CD.

Application Type: {{APP_TYPE}}
Infrastructure: {{AZURE_ARCHITECTURE}}

Create YAML pipeline with:

1. Trigger
   - On push to main branch
   - On pull requests
   - Manual deployments

2. Build Stage
   - Checkout code
   - Restore dependencies
   - Build application
   - Run unit tests
   - Code quality checks (SonarQube)
   - Build Docker image (if containerized)

3. Test Stage
   - Run integration tests
   - Run E2E tests
   - Security scanning (SAST)
   - Dependency scanning

4. Deploy Stage
   - Deploy to staging environment
   - Run smoke tests
   - Approval gate (manual review)
   - Deploy to production
   - Run post-deployment tests

5. Monitoring
   - Health check endpoints
   - Alert on deployment failure
   - Notification on completion

Generate complete pipeline YAML:
- GitHub Actions workflow (.github/workflows/deploy.yml)
- Or Azure Pipelines definition (azure-pipelines.yml)
- Includes environment variables
- Includes secrets reference
- Deployment checklist
```

**Save Output**: `outputs/Week2/cicd-pipeline.yml`

---

## Phase 3-4: Application Migration (2-4 weeks)

### Step 3.1: Prepare Application for Cloud

**Prompt**: `architecture/cloud-readiness-refactoring`

```
You are preparing application for cloud deployment.

Current Application:
- {{TECHNOLOGY_STACK}}
- {{ISSUES_PREVENTING_CLOUD}}

Refactoring needed:

1. Configuration Management
   - Remove hardcoded settings
   - Use environment variables / Azure Key Vault
   - Support multiple environments (dev, staging, prod)

2. Logging
   - Structured logging (JSON format)
   - Log to stdout (not file)
   - Includes: correlation ID, request ID, timestamp, level
   - Use Azure Application Insights

3. Health Checks
   - /health endpoint
   - Database connectivity check
   - External service connectivity check
   - Returns: 200 OK (healthy) or 503 (unhealthy)

4. Graceful Shutdown
   - Listen for SIGTERM
   - Close database connections
   - Return 503 while shutting down
   - Complete requests within timeout

5. Stateless Operation
   - No local file writes (use Blob Storage)
   - No local session storage (use Redis / managed cache)
   - Multi-instance compatible

6. Database
   - Connection pooling configured
   - Migrations automated
   - Secrets not in connection string

7. Docker Compatibility
   - If using containers: Dockerfile
   - Multi-stage build
   - Minimal base image
   - Non-root user
   - Health check in Dockerfile

Generate refactoring checklist and implementation details:
- Code changes needed
- Configuration needed
- Dockerfile (if containerized)
- Docker compose for local testing
- Testing strategy
```

**Save Output**: `outputs/Week3/cloud-readiness-refactoring.md`

### Step 3.2: Containerize Application (Optional)

**Prompt**: `sdlc/devops/containerization-docker`

```
You are containerizing application for Azure deployment.

Application:
- {{APP_DETAILS}}
- Language: .NET / Python / etc.
- Framework: {{FRAMEWORK}}

Create Dockerfile:

1. Multi-stage build
   Stage 1: Build
     - Use SDK image (larger, has build tools)
     - Restore dependencies
     - Build application
     - Run tests
     - Publish release build
   
   Stage 2: Runtime
     - Use minimal base image
     - Copy only artifacts (not source)
     - Set non-root user
     - Expose port
     - Health check
     - Entrypoint

2. Optimization
   - Minimal layers
   - Efficient caching
   - Remove build artifacts
   - ~100-500 MB final image size

3. Security
   - Non-root user
   - No secrets in image
   - Minimal dependencies
   - Regular patching

4. Local Testing
   - Docker Compose for local dev/test
   - Volume mounts for live code
   - Test database included
   - Mimic production environment

Generate:
- Dockerfile (optimized, production-ready)
- Docker Compose (for local development)
- Build script
- Docker push to Azure Container Registry
- Image security scanning
```

**Save Output**: `outputs/Week3/Dockerfile`

### Step 3.3: Deploy to Azure

**Prompt**: `sdlc/devops/azure-deployment`

```
You are deploying application to Azure.

Deployment Approach: {{APPROACH}} (VM / App Service / Container)
Infrastructure: {{AZURE_ARCHITECTURE}}
CI/CD Pipeline: {{CICD_PIPELINE}}

Deployment Steps:

If App Service:
1. Deploy IaC (creates App Service)
2. Deploy code via Git or ZIP
3. Set environment variables
4. Set secrets in Key Vault
5. Run migrations
6. Smoke test
7. Traffic verification

If Container (AKS):
1. Build Docker image
2. Push to Azure Container Registry
3. Deploy Kubernetes manifests
4. Health checks
5. Scale to desired replicas

Generate deployment procedure:
- Step-by-step instructions
- Rollback procedure
- Testing checklist
- Monitoring verification
```

**Save Output**: `outputs/Week3/deployment-procedure.md`

---

## Phase 5-6: Database Migration (2 weeks)

### Step 5.1: Database Migration Strategy

**Prompt**: `project-types/cloud-migration/database-migration-plan`

```
You are planning database migration to Azure SQL.

Current Database:
- {{DB_TYPE}} (SQL Server version)
- Size: {{SIZE}}
- Tables: {{TABLE_COUNT}}
- Records: {{RECORD_COUNT (est.)}}
- Critical tables: {{LIST}}

Target: Azure SQL Database

Migration Strategy:

1. Schema Migration
   - Use Data Migration Assistant (DMA)
   - Or manual script generation
   - Handle custom types, functions, procedures
   - Test on small objects first

2. Data Migration
   Options:
   a) Online migration (minimal downtime)
      - Use Azure Data Studio or DMS
      - Backup during cutover only
      - More complex, more reliable
   
   b) Offline migration (planned maintenance window)
      - Backup source DB
      - Restore to Azure SQL
      - Run validation
      - Simpler but requires downtime

3. Validation
   - Record counts match
   - Schema matches
   - Indexes present
   - Constraints enforced
   - Large tables sampled
   - Query performance verified

4. Rollback
   - Keep source DB for X days
   - Snapshot before cutover
   - Test rollback procedure

Generate Migration Plan:
- DMA assessment report
- Migration script (if needed)
- Validation procedure (SQL queries)
- Timeline and dependencies
- Rollback procedure
- Downtime estimate (if any)
```

**Save Output**: `outputs/Week5/database-migration-plan.md`

### Step 5.2: Run Database Migration

Follow database migration plan above.

---

## Phase 7-8: Integration & Testing (2 weeks)

### Step 7.1: Integration Testing

**Prompt**: `sdlc/testing/cloud-migration-testing`

```
You are testing migrated application in Azure.

Application deployed on Azure.
Database migrated to Azure SQL.

Testing Approach:

1. Connectivity Tests
   - Application → Azure SQL Database
   - Application → External APIs (unchanged)
   - HTTPS/TLS working
   - Credentials working

2. Functionality Tests
   - All features work identically to on-premises
   - User logins work
   - Data queries return same results
   - Business logic works correctly

3. Performance Tests
   - Query latencies acceptable
   - API response times acceptable
   - No unexpected slowdowns
   - Load test (simulate production load)

4. Security Tests
   - Secrets not exposed
   - HTTPS enforced
   - Network rules correct
   - No public exposure (unless intended)

5. Disaster Recovery Tests
   - Backup works
   - Restore works
   - Failover (if configured) works

Generate test plan with:
- Test cases
- Expected results
- Actual results
- Issues found
- Resolutions applied
- Sign-off
```

**Save Output**: `outputs/Week7/integration-test-report.md`

---

## Phase 9: Optimization (1 week)

### Step 9.1: Performance Tuning

**Prompt**: `sdlc/testing/cloud-performance-optimization`

```
You are optimizing cloud application performance.

Cloud Deployment:
- {{AZURE_ARCHITECTURE}}
- Current performance: {{METRICS}}
- Performance targets: {{TARGET_METRICS}}

Optimization areas:

1. Application
   - Caching (Redis for frequently accessed data)
   - Query optimization
   - Asynchronous processing
   - Connection pooling

2. Database
   - Index tuning
   - Query plan analysis
   - Statistics updates
   - Missing index identification

3. Infrastructure
   - App Service plan tier (if underdimensioned)
   - Vertical scaling (bigger VM)
   - Horizontal scaling (more instances)
   - CDN for static content
   - Caching layers

4. Monitoring
   - Application Insights baseline
   - Slow query log
   - Expensive operations
   - Bottleneck identification

Generate optimization report:
- Current performance metrics
- Identified bottlenecks
- Optimization recommendations (ranked by impact)
- Implementation steps
- Expected improvements
- Monitoring to verify improvements
```

**Save Output**: `outputs/Week9/performance-optimization-report.md`

---

## Phase 10: Cutover & Decommissioning (1 week)

### Step 10.1: Production Cutover

**Prompt**: `sdlc/devops/production-cutover-plan`

```
You are executing cutover from on-premises to Azure.

Cutover Strategy:
- Date/time: {{DATE}} (typically off-hours, low traffic)
- Maintenance window: {{WINDOW}} (e.g., 2 AM - 6 AM)
- Users notified: {{YES/NO}}
- Rollback plan: {{PLAN}}

Cutover Steps:

1. Pre-Cutover (T-1 hour)
   - [ ] Notify stakeholders
   - [ ] Final backup of on-premises DB
   - [ ] Azure environment verified operational
   - [ ] Team ready

2. Cutover (T)
   - [ ] Stop on-premises application
   - [ ] Final database backup/snapshot
   - [ ] Data validation check
   - [ ] DNS cutover (if applicable)
   - [ ] Start Azure application
   - [ ] Monitor for issues (30 minutes)

3. Verification (T+30 min)
   - [ ] Application responding
   - [ ] Users able to login
   - [ ] Key transactions working
   - [ ] Database integrity verified
   - [ ] No error spikes in logs

4. Post-Cutover (Next business day)
   - [ ] User acceptance testing
   - [ ] Performance review
   - [ ] Issue logging (if any)
   - [ ] Team debrief

5. Rollback Procedure
   - If needed within 1 hour:
     * Stop Azure application
     * Restore DNS to on-premises
     * Start on-premises application
     * Notify users
     * Investigate issue

Generate cutover checklist:
- Pre-flight checks (all green before proceeding)
- Step-by-step with time estimates
- Communication template (for users)
- Rollback decision criteria
- Post-cutover monitoring plan
- Issue escalation procedure
```

**Save Output**: `outputs/Week10/production-cutover-checklist.md`

### Step 10.2: Decommission On-Premises

**Prompt**: `sdlc/architecture/legacy-infrastructure-decommissioning`

```
You are safely decommissioning on-premises infrastructure.

Timeline:
- T+1 week: Final validation
- T+2 weeks: Archive backups
- T+4 weeks: Decommission servers
- T+8 weeks: Final cleanup

Decommissioning Steps:

1. Data Archival
   - [ ] Final backup of on-premises systems
   - [ ] Archive to Azure Blob Storage (cool tier) for 7 years (compliance)
   - [ ] Verify archive integrity

2. Server Decommissioning
   - [ ] Power down servers
   - [ ] Secure data deletion (if required)
   - [ ] Recover hardware costs
   - [ ] Dispose of hardware responsibly

3. Infrastructure Cleanup
   - [ ] Release IP addresses
   - [ ] Release domain names (or update DNS)
   - [ ] Cancel hosting contracts
   - [ ] Close accounts

4. Knowledge Transfer
   - [ ] Document what was running
   - [ ] Document issues found (for future reference)
   - [ ] Team trained on new system
   - [ ] Runbooks updated

5. Cost Tracking
   - [ ] Azure costs understood and budgeted
   - [ ] On-premises cost eliminated
   - [ ] Total cost of ownership verified
   - [ ] Compare to pre-migration projections

Generate decommissioning plan:
- Timeline with milestones
- Checklist of items
- Compliance documentation (if needed)
- Cost analysis (savings achieved)
- Lessons learned document
```

**Save Output**: `outputs/Week10/decommissioning-plan.md`

---

## Success Metrics

Track throughout migration:

```yaml
Technical Metrics:
  Application Availability:
    Before: 95%
    Target: 99.9%
    After: {{ACTUAL}}
  
  Performance:
    Before: {{P99_LATENCY}}
    Target: {{TARGET_LATENCY}}
    After: {{ACTUAL}}
  
  Scalability:
    Before: Fixed infrastructure
    Target: Auto-scaling
    After: {{AUTO_SCALE_RESULTS}}

Business Metrics:
  Cost:
    TCO Before: {{BEFORE}}
    Projected After: {{PROJECTED}}
    Actual After: {{ACTUAL}}
  
  Deployment Speed:
    Before: One-time deployment completed
    Target: Frequent deployments (weekly)
    After: {{DEPLOYMENT_FREQUENCY}}

Team Metrics:
  Developer Satisfaction:
    Before: {{SCORE}}/10
    Target: 8/10
    After: {{ACTUAL}}
  
  Support Incidents:
    Before: {{NUMBER}}/month
    Target: {{TARGET}}
    After: {{ACTUAL}}
```

---

## Workflow Complete

You've successfully:

✅ Assessed cloud readiness  
✅ Selected migration approach  
✅ Designed Azure architecture  
✅ Set up infrastructure & CI/CD  
✅ Migrated application  
✅ Migrated database  
✅ Tested thoroughly  
✅ Optimized performance  
✅ Cut over to production  
✅ Decommissioned on-premises

Your application is now cloud-native with:
- Better scalability (auto-scaling)
- Better reliability (99.9%+ uptime)
- Better agility (rapid deployments)
- Reduced operational costs
- Modern DevOps practices

---

**Questions?** Reference [project-types/cloud-migration/](../../project-types/cloud-migration/) for additional prompts.
