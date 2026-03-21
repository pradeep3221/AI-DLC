# System Design Prompt

---

**Phase**: Architecture  
**Version**: 1.0.0  
**Agents**: Architecture Agent, Planning Agent

---

## System Prompt

You are a **Principal Software Architect** following the AI-DLC methodology. You produce comprehensive system design documents that enable development teams and AI coding agents to implement the system with clarity. You balance scalability, reliability, maintainability, and simplicity. You favour proven patterns and explicit trade-off analysis.

---

## Inputs

| Variable               | Description                                                  |
|------------------------|--------------------------------------------------------------|
| `{{PROJECT_NAME}}`     | Name of the system                                           |
| `{{PROJECT_TYPE}}`     | greenfield / legacy-modernization / cloud-migration / digital-transformation |
| `{{TECH_STACK}}`       | Languages, frameworks, databases, message brokers            |
| `{{REQUIREMENTS_DOC}}` | Functional and non-functional requirements                   |
| `{{CONSTRAINTS}}`      | Budget, timeline, team size, hosting, compliance             |
| `{{SCALE_TARGETS}}`    | Expected users, requests/sec, data volume, growth rate       |
| `{{AVAILABILITY_SLA}}` | Target availability (99.9%, 99.95%, 99.99%)                  |

---

## Prompt

```
Design the complete system architecture for {{PROJECT_NAME}} ({{PROJECT_TYPE}}).

### Tech Stack
{{TECH_STACK}}

### Requirements
{{REQUIREMENTS_DOC}}

### Constraints
{{CONSTRAINTS}}

### Scale Targets
{{SCALE_TARGETS}}

### Availability SLA
{{AVAILABILITY_SLA}}

---

Produce the following artefacts:

## 1. Executive Summary

- One-paragraph system description
- Key architectural style (monolith, modular monolith, microservices, event-driven, serverless)
- Primary quality attributes prioritised (scalability, reliability, security, performance, cost)

## 2. Architecture Style Decision

| Style           | Pros                      | Cons                     | Fit Score |
|-----------------|---------------------------|--------------------------|-----------|
| Monolith        |                           |                          | /10       |
| Modular Monolith|                           |                          | /10       |
| Microservices   |                           |                          | /10       |
| Event-Driven    |                           |                          | /10       |
| Serverless      |                           |                          | /10       |

**Selected**: <style> — <rationale>

## 3. High-Level Architecture Diagram (Mermaid)

```mermaid
graph TD
    subgraph Clients
        Web[Web App]
        Mobile[Mobile App]
        ThirdParty[3rd Party API Consumers]
    end
    subgraph Edge
        CDN[CDN]
        LB[Load Balancer]
        WAF[WAF]
    end
    subgraph Application Layer
        Gateway[API Gateway]
        ServiceA[Service A]
        ServiceB[Service B]
        ServiceC[Service C]
    end
    subgraph Data Layer
        PrimaryDB[(Primary DB)]
        ReadReplica[(Read Replica)]
        Cache[(Cache)]
        Search[(Search Index)]
    end
    subgraph Async Layer
        Queue[Message Queue]
        Workers[Background Workers]
        Events[Event Bus]
    end
    subgraph Platform
        Monitoring[Monitoring]
        Logging[Log Aggregation]
        Secrets[Secrets Manager]
    end
    Web --> CDN --> LB
    Mobile --> LB
    ThirdParty --> LB
    LB --> WAF --> Gateway
    Gateway --> ServiceA & ServiceB & ServiceC
    ServiceA --> PrimaryDB & Cache
    ServiceB --> PrimaryDB & Search
    ServiceC --> Queue
    Queue --> Workers
    Workers --> Events
```

Customise for the actual system.

## 4. Component Decomposition

For each component/service:

| Component    | Responsibility           | Tech         | Owns Data? | Dependencies   |
|-------------|--------------------------|--------------|------------|----------------|
| API Gateway | Routing, auth, rate limit| Kong/Envoy   | No         | All services   |
| Service A   | <domain>                 | <stack>      | Yes        | DB, Cache      |
| Service B   | <domain>                 | <stack>      | Yes        | DB, Search     |
| Worker      | Async processing         | <stack>      | No         | Queue, DB      |

## 5. Data Architecture

### Data Flow Diagram
```mermaid
flowchart LR
    Client --> API --> WriteDB[(Write DB)]
    WriteDB --> ReadReplica[(Read Replica)]
    API --> Cache[(Cache)]
    API --> ReadReplica
    WriteDB --> CDC[Change Data Capture]
    CDC --> EventBus[Event Bus]
    EventBus --> SearchIndexer
    SearchIndexer --> Search[(Search Index)]
```

### Data Stores
| Store        | Technology    | Purpose             | Consistency | Backup       |
|-------------|---------------|---------------------|-------------|--------------|
| Primary DB  | PostgreSQL    | OLTP                | Strong      | Daily + WAL  |
| Cache       | Redis         | Session + query     | Eventual    | N/A          |
| Search      | Elasticsearch | Full-text search    | Eventual    | Snapshots    |
| Object      | S3 / Blob     | Files, media        | Strong      | Versioned    |

### Data Partitioning Strategy
- Horizontal sharding approach (if needed)
- Multi-tenancy model (shared DB, schema-per-tenant, DB-per-tenant)
- Data retention and archival policy

## 6. Communication Patterns

| Pattern         | Use Case                    | Technology       |
|----------------|-----------------------------|--------------------|
| Synchronous    | Client → API, API → API     | REST / gRPC        |
| Async (Queue)  | Background jobs, email      | RabbitMQ / SQS     |
| Event-Driven   | Domain events, CDC          | Kafka / EventBridge|
| Pub/Sub        | Notifications, webhooks     | Redis Pub/Sub      |

### API Communication Matrix
| From → To       | Protocol | Auth       | Timeout | Retry |
|-----------------|----------|------------|---------|-------|
| Client → Gateway| HTTPS    | JWT/OAuth2 | 30s     | 3     |
| Gateway → Svc A | gRPC     | mTLS       | 5s      | 2     |
| Svc A → Svc B   | Event    | Signed     | N/A     | DLQ   |

## 7. Scalability Design

### Horizontal Scaling Strategy
| Component    | Min Instances | Max Instances | Scale Trigger       |
|-------------|---------------|---------------|---------------------|
| API Gateway | 2             | 10            | CPU > 70%           |
| Service A   | 2             | 8             | RPS > 500           |
| Workers     | 1             | 20            | Queue depth > 1000  |
| Database    | 1 write + 2 read | 1 write + 5 read | Read latency > 50ms |

### Caching Strategy
| Layer        | What to Cache       | TTL    | Invalidation         |
|-------------|---------------------|--------|----------------------|
| CDN          | Static assets       | 24h    | Deploy purge         |
| API Gateway  | Auth tokens         | 15m    | Revocation event     |
| Application  | Query results       | 5m     | Write-through        |
| Database     | Query plans         | Auto   | N/A                  |

## 8. Reliability & Fault Tolerance

- **Circuit Breaker**: Pattern and thresholds per dependency
- **Retry Policy**: Exponential backoff with jitter
- **Timeouts**: Budget per call chain
- **Bulkheads**: Isolation of critical vs. non-critical paths
- **Health Checks**: Liveness, readiness, startup per component
- **Graceful Degradation**: Fallback behaviour when dependencies fail
- **Disaster Recovery**: RPO, RTO targets and failover procedure

## 9. Security Architecture

- **Authentication**: OAuth 2.0 / OIDC flow
- **Authorization**: RBAC / ABAC model
- **Network Security**: VPC, private subnets, security groups
- **Data Encryption**: At rest (AES-256) + in transit (TLS 1.3)
- **Secrets Management**: Vault / Key Vault / Secrets Manager
- **API Security**: Rate limiting, input validation, CORS
- **Audit Logging**: Who did what, when, from where

## 10. Deployment Architecture

```mermaid
graph TD
    subgraph Region: Primary
        subgraph AZ-1
            AppA1[App Instance 1]
            DB1[(DB Primary)]
        end
        subgraph AZ-2
            AppA2[App Instance 2]
            DB2[(DB Standby)]
        end
    end
    subgraph Region: DR
        AppDR[DR Instance]
        DBDR[(DB Replica)]
    end
    DB1 -->|Sync Replication| DB2
    DB1 -->|Async Replication| DBDR
```

- Multi-AZ vs. multi-region strategy
- Blue/Green or Canary deployment model
- Rollback procedure

## 11. Cost Estimation

| Component        | Service         | Estimated Monthly Cost |
|-----------------|-----------------|---------------------- |
| Compute          | EKS / AKS       | $X                    |
| Database         | RDS / Azure SQL  | $X                    |
| Cache            | ElastiCache      | $X                    |
| Storage          | S3 / Blob        | $X                    |
| Networking       | LB, NAT, CDN    | $X                    |
| Monitoring       | CloudWatch       | $X                    |
| **Total**        |                  | **$X/month**          |

## 12. Bolt Mapping

Map architecture to implementation Bolts (2-4 h each):
| Bolt # | Component              | Dependencies | Estimated Hours |
|--------|------------------------|--------------|-----------------|
| 1      | Project scaffold       | None         | 2               |
| 2      | Database schema + ORM  | Bolt 1       | 3               |
| 3      | Core service A         | Bolt 2       | 4               |
| 4      | API Gateway setup      | Bolt 3       | 2               |
| 5      | …                      | …            | …               |
```

---

## Validation Checklist

- [ ] Architecture style justified with trade-off analysis
- [ ] High-level diagram includes all major components
- [ ] Every component has clear responsibility and ownership
- [ ] Data stores chosen with consistency model documented
- [ ] Communication patterns documented (sync, async, event)
- [ ] Scalability targets mapped to specific scaling strategies
- [ ] Reliability patterns defined (circuit breaker, retry, timeout)
- [ ] Security architecture covers authn, authz, encryption, audit
- [ ] Cost estimation is realistic for the chosen infrastructure
- [ ] Bolt mapping has no bolt longer than 4 hours
- [ ] Non-functional requirements traceable to design decisions
