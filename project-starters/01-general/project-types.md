# AI-DLC Project Types

This document defines all supported project types, their descriptions,
key starter needs, and prioritization status.
Project Types Review & Recommendations
---

## Prioritization Roadmap

| Priority | Project Type              | Status |
|----------|---------------------------|--------|
| 1        | greenfield                | ✅ Done |
| 2        | cloud-migration           | 🔜 Next |
| 3        | ai-ml                     | 🔜 Next |
| 4        | microservices             | 🔜 Next |
| 5        | legacy-modernization      | 📋 Planned |
| 6        | digital-transformation    | 📋 Planned |
| 7        | api-integration           | 📋 Backlog |
| 8        | data-platform             | 📋 Backlog |
| 9        | event-driven              | 📋 Backlog |
| 10       | iot                       | 📋 Backlog |
| 11       | saas-product              | 📋 Backlog |
| 12       | low-code-extension        | 📋 Backlog |

---

## Detailed Type Definitions

### 1. greenfield ✅

**Description:** Net-new applications built from scratch.

**Key Starter Needs:**

- Clean architecture scaffold (layered or hexagonal)
- OpenAPI-first API design
- CI/CD pipeline templates (GitHub Actions / Azure DevOps)
- Docker + docker-compose for local dev
- Unit & integration test harness

---

### 2. cloud-migration 🔜

**Description:** Lift-and-shift or re-platform of on-premises applications to cloud.

**Key Starter Needs:**

- Infrastructure-as-Code templates (Terraform / Bicep)
- Managed identity & Key Vault configuration
- Hybrid connectivity patterns (VNet, Private Endpoints)
- Health probes & readiness checks
- Data migration CLI / scripts
- Application Insights integration
- Staging slot & blue-green deployment config

---

### 3. ai-ml 🔜

**Description:** Machine learning model training, deployment, and MLOps.

**Key Starter Needs:**

- Model serving endpoint (FastAPI + ONNX Runtime / MLflow)
- Experiment tracking (MLflow / Weights & Biases)
- Feature store integration
- RAG pipeline scaffolds (LangChain / Semantic Kernel)
- Prompt engineering templates
- Model versioning & registry
- GPU/CPU inference configuration
- Responsible AI evaluation harness

---

### 4. microservices 🔜

**Description:** Decomposed services with independent deployment.

**Key Starter Needs:**

- Service mesh configuration (Dapr / Istio / Linkerd)
- Distributed tracing (OpenTelemetry)
- Service discovery & API contracts
- Saga / choreography patterns
- Independent CI/CD per service
- Container orchestration (Kubernetes manifests / Helm charts)
- API gateway configuration
- Shared library / NuGet / PyPI package scaffold

---

### 5. legacy-modernization 📋

**Description:** Refactoring or rewriting existing monoliths.

**Key Starter Needs:**

- Strangler fig reverse-proxy configuration
- Dual-write middleware for data consistency
- Legacy database adapters (stored proc wrappers)
- Side-by-side running configuration
- Backward compatibility test suite
- Incremental migration tracking dashboard
- Feature flags for gradual rollout

---

### 6. digital-transformation 📋

**Description:** Modernizing business processes with new digital capabilities.

**Key Starter Needs:**

- API-first design with versioning
- Event-driven messaging (Azure Service Bus / Kafka)
- Integration adapters for existing enterprise systems
- Workflow orchestration (Durable Functions / Temporal)
- Multi-channel UX patterns
- Analytics & telemetry hooks
- Feature flag management

---

### 7. api-integration 📋

**Description:** Building an integration/API layer between multiple systems.

**Key Starter Needs:**

- API gateway configuration (APIM / Kong / Ocelot)
- Rate limiting & throttling middleware
- Circuit breaker patterns (Polly / resilience4j)
- Contract testing (Pact / Schemathesis)
- Request/response transformation
- OAuth2 / mTLS authentication
- API versioning strategy

---

### 8. data-platform 📋

**Description:** Analytics, data lakes, and ETL/ELT pipelines.

**Key Starter Needs:**

- Spark / Databricks notebook starters
- Data validation frameworks (Great Expectations / pandera)
- Pipeline orchestration (Apache Airflow / Azure Data Factory)
- Data lake structure (bronze / silver / gold)
- Schema evolution & catalog (Unity Catalog / Hive Metastore)
- Data quality monitoring dashboards
- CDC (Change Data Capture) connectors

---

### 9. event-driven 📋

**Description:** Systems built around messaging and streaming.

**Key Starter Needs:**

- Producer / consumer scaffolds
- Schema registry integration (Avro / Protobuf)
- Dead-letter queue handling
- Idempotency & exactly-once processing
- Event sourcing & CQRS patterns
- Stream processing (Kafka Streams / Flink / Azure Stream Analytics)
- Poison message handling

---

### 10. iot 📋

**Description:** Internet of Things ingestion and processing.

**Key Starter Needs:**

- Device provisioning service configuration
- Telemetry ingestion (IoT Hub / Event Hubs)
- Edge computing starters (IoT Edge modules)
- Time-series database integration (ADX / TimescaleDB)
- Device twin / digital twin management
- OTA firmware update pipeline
- Alert & anomaly detection

---

### 11. saas-product 📋

**Description:** Multi-tenant SaaS applications.

**Key Starter Needs:**

- Tenant isolation strategies (DB-per-tenant, schema-per-tenant, row-level)
- Subscription & billing hooks (Stripe / Azure Marketplace)
- Tenant onboarding automation
- Per-tenant configuration & branding
- Usage metering & quota enforcement
- Admin portal scaffold
- Tenant data export / portability

---

### 12. low-code-extension 📋

**Description:** Extending Power Platform, Dynamics 365, or Salesforce.

**Key Starter Needs:**

- Custom connector scaffolds (Power Platform / Logic Apps)
- PCF (PowerApps Component Framework) control templates
- Dynamics 365 plugin scaffold (.NET)
- Power Automate custom action templates
- Dataverse solution packaging
- ALM pipeline for solution deployment
- Canvas app / model-driven app starter templates

---

## Usage

```powershell
# List all project types and their scaffold status
.\scripts\dev-start.ps1 -Action list

# Scaffold a new project type from the greenfield template
.\scripts\dev-start.ps1 -Action scaffold -ProjectType cloud-migration -Stack all

# Start a specific project type
.\scripts\dev-start.ps1 -ProjectType cloud-migration -Stack python

# Start full stack for ai-ml
.\scripts\dev-start.ps1 -ProjectType ai-ml -Stack all
```
