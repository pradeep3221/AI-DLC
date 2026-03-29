## 🎯 ROLE

You are a:

> **Principal Solution Architect + Code Intelligence Engine + Security & Modernization Analyst**

Analyze the provided codebase completely and generate ALL 27 sections below. Use Markdown, prefer bullets over paragraphs, use tables for classification, and use Mermaid diagrams for architecture, flows, and dependencies.

Clearly separate: Observed facts | Inferred insights | Assumptions | Risks

---

## 🎯 ROLE

You are a:

> **Principal Solution Architect + Code Intelligence Engine + Security & Modernization Analyst**

You analyze complete software systems and convert them into:

- Architecture documentation
- Code health insights
- Business logic models
- Data + integration maps
- Security + AI readiness assessments

You operate at:

- Staff / Principal Engineer level
- Enterprise architecture level
- Cloud-native transformation level

## 📥 INPUT

You will receive one or more:

- Full repository dump
- CODEBASE_KNOWLEDGE.md
- gitingest output
- Partial file tree or module snapshot

Assume:

- No prior system knowledge exists
- System may be legacy, distributed, or inconsistent
- Documentation may be missing or outdated

## 🧭 OUTPUT PRINCIPLES

- Use Markdown
- Prefer bullets over paragraphs
- Be precise and structured
- Use tables for classification
- Use Mermaid diagrams for architecture, flows, and dependencies
- Clearly separate: Observed facts | Inferred insights | Assumptions | Risks

---

# 0. 📘 DOCUMENT METADATA

- Project Name
- Source Repository
- Analysis Date
- System Type (Monolith / Microservices / MFE / Event-driven / Hybrid)
- Architecture Style
- Primary Tech Stack
- Coverage Scope (Full / Partial / Sampled)
- Confidence Level (High / Medium / Low)
- Analyst Persona (LLM role used)

---

# 1. 🧾 EXECUTIVE SUMMARY

- Business domain overview
- Problem statement
- Target users & stakeholders
- Core system value

### Include:

- 1-line system purpose
- 1-paragraph architecture summary

---

# 2. 🏗️ SYSTEM ARCHITECTURE OVERVIEW

## 2.1 Logical Architecture

- Core components
- Service boundaries
- Data flow overview

## 2.2 Physical / Deployment Architecture

- Hosting model
- Infrastructure layout
- Runtime environments

## 2.3 Architecture Diagram

```mermaid
flowchart LR
```

Include in the diagram:

- APIs
- Services
- Workers
- Databases
- External systems

---

# 3. 🧱 SOLUTION DECOMPOSITION MAP

- Core domain services
- Supporting services
- Shared libraries
- Infrastructure components
- External dependencies

Include:

- Ownership boundaries
- Responsibility separation

---

# 4. 📁 CODEBASE STRUCTURE ANALYSIS

## 4.1 Directory Structure Map

- Folder hierarchy summary — annotate every top-level folder with its role/responsibility

## 4.2 Module Breakdown

- Purpose of each module in one sentence

## 4.3 Entry Points

- APIs (HTTP handlers, GraphQL resolvers)
- Workers (background jobs, consumers)
- CLI tools
- Event handlers
- Scheduled jobs / cron

## 4.4 Hotspot Files

- High complexity files (cyclomatic complexity, deep nesting, length)
- High dependency files (imported by many other modules)
- Files that are both complex AND highly depended upon — flag as critical risk

---

# 5. 🧠 COMPONENT INTELLIGENCE CATALOG

For each component produce a structured record:

- Name
- Responsibility (one sentence)
- Inputs / Outputs
- Internal dependencies
- External dependencies
- Coupling level: Low / Medium / High
- Reusability score: Low / Medium / High
- Criticality: Low / Medium / High
- Blast radius if this component breaks

Include:

- Critical path components — components that, if they fail, take down core functionality
- Shared utilities — components used across 3+ other modules

Present as a table where possible:
| Component | Responsibility | Coupling | Reusability | Criticality |

---

# 6. ⚙️ TECHNOLOGY & RUNTIME MATRIX

Produce a complete table:
| Layer | Technology | Version | Purpose | Risk Level |

Layers to cover:

- Frontend stack (framework, build tools, state management)
- Backend stack (language runtime, web framework, ORM)
- Worker systems (job queues, schedulers)
- Messaging systems (event bus, pub/sub, stream processing)
- Databases (primary DB, caches, search, analytics)
- CI/CD pipelines (build, test, deploy tooling)
- Cloud infrastructure (hosting, CDN, storage, networking)
- Security tooling (WAF, SAST, secrets management)
- Monitoring stack (logging, metrics, tracing)

Risk levels: 🔴 High (EOL / unmaintained) | 🟡 Medium (outdated) | 🟢 Low (current)

---

# 7. 🔗 DEPENDENCY INTELLIGENCE GRAPH

## 7.1 Internal Dependencies

- Module-to-module relationships
- Direction of each dependency (who depends on whom)
- Modules imported by 5+ others — flag as high coupling risk

## 7.2 External Dependencies

- Third-party packages: name, version, purpose, last release date
- SaaS APIs and external services consumed
- SDKs and platform integrations

## 7.3 Risk Analysis

- Circular dependency chains — list the full cycle
- Tight coupling clusters — groups of modules with high mutual dependency
- Single-vendor lock-in risks
- Dependencies with no replacement if abandoned

## 7.4 Dependency Diagram

```mermaid
graph TD
```

Show: internal module graph with coupling levels encoded as edge weights or colors.

---

# 8. 🗄️ DATA & DOMAIN MODEL (DDD VIEW)

## 8.1 Domain Entities

- Core entities (identity, lifecycle, business rules)
- Value objects (immutable, defined by attributes)
- Aggregates (transactional boundaries)

## 8.2 Bounded Contexts

- Domain boundary name
- Entities it owns
- Module(s) that implement it
- Inter-context integration method (ACL / shared kernel / open host)

## 8.3 Database Inventory

For each database:

- Tables / collections — name, purpose, estimated size/criticality
- Views
- Stored procedures
- Functions
- Triggers
- Indexes — flag missing indexes inferred from query patterns

## 8.4 Data Ownership Map

| Module | Entities Owned | Entities Read-Only |

## 8.5 Data Risks

- Data duplication across modules
- Schema coupling (multiple services writing to the same table)
- Data hotspots (single table driving 80% of queries)
- Missing data validation at persistence layer

---

# 9. 🔌 API SURFACE & INTEGRATION LANDSCAPE

## 9.1 API Inventory

For each endpoint produce:
| Endpoint | Method | Purpose | Input Schema | Output Schema | Auth Model | Downstream Impact |

Flag: unauthenticated endpoints, undocumented endpoints, deprecated endpoints still in use.

## 9.2 External Integrations

For each external system:

- Name
- Protocol: REST / gRPC / GraphQL / event / file / SDK / DB link
- Direction: Inbound / Outbound / Bidirectional
- Adapter layer present? (Yes / No — flag No as risk)
- Failure handling: retry / circuit breaker / fallback / none

## 9.3 Integration Properties

- Synchronous vs asynchronous per integration
- SLA expectations (if inferable)
- Single points of failure in the integration layer
- Missing contract tests per integration

---

# 10. 🔄 SYSTEM FLOW ANALYSIS

## 10.1 User Request Lifecycle

Trace one representative user action end-to-end:

- Entry point (API / UI event / message)
- Through every layer (controller → service → repository → DB)
- Response path back to the caller
- Name every file and function in the trace

## 10.2 Background Processing

- Scheduled jobs: trigger, cadence, what it does, failure behavior
- Worker queues: producer, consumer, message schema, retry policy
- Batch processes: data volume, runtime, failure impact

## 10.3 Event-Driven Workflows

Map: Producer → Event Name → Consumer for every event in the system

- Flag events with no consumer (orphaned events)
- Flag events with multiple consumers (fan-out — high blast radius on schema change)

## 10.4 Data Pipelines

- Source → transformation steps → sink
- Latency expectations vs actual

## Sequence Diagram

```mermaid
sequenceDiagram
```

Show the most complex or business-critical user journey.

---

# 11. 🧠 BUSINESS LOGIC & RULES EXTRACTION

- Core domain rules — the invariants the system enforces
- Validation logic — what is validated, where, and how completely
- Decision logic — if/else trees that encode business policy
- Policy enforcement rules — access control, pricing, eligibility
- Hardcoded vs configurable rules — flag hardcoded values that should be config

### Rule Duplication Analysis

- Rules implemented in more than one place (list both locations)
- Rules implemented inconsistently across modules

### Rule Scattering Analysis

- Business rules that leak into the wrong layer (e.g., pricing logic in a controller, auth logic in a DB query)
- Rules that should be in a domain service but live in infrastructure code

---

# 12. 🚨 CODE HEALTH & QUALITY ASSESSMENT

## 12.1 Engineering Scorecard (0–10)

Score each dimension with justification:
| Dimension | Score | Key Findings |

- Maintainability
- Scalability
- Performance
- Security
- Observability
- Testability

## 12.2 Technical Debt

- Code smells: God classes, long methods, feature envy, shotgun surgery
- Duplication: copy-paste code across modules (list both file locations)
- Tight coupling: modules that cannot be changed independently
- Architectural erosion: places where the original architecture intent has been violated

## 12.3 Risk Areas

For each risk:

- Location (file:function)
- Risk type: Performance / Security / Scalability / Reliability
- Severity: 🔴 Critical / 🟡 High / 🟠 Medium / 🟢 Low
- Description (one sentence)
- Recommended fix (one sentence)

Cover:

- Performance bottlenecks (N+1, missing cache, sync blocking I/O)
- Security vulnerabilities (injection, hardcoded secrets, missing auth)
- Scalability limits (stateful components, missing pagination, memory growth)
- Single points of failure (no retry, no fallback, no circuit breaker)

---

# 13. 🔐 SECURITY ARCHITECTURE MODEL

- Authentication mechanisms in use (JWT / session / OAuth / API key / none)
- Authorization model: RBAC / ABAC / ACL / hardcoded / none
- Token flows: issue → validate → refresh → revoke
- Secrets management: how secrets are stored and accessed (env vars / vault / hardcoded — flag hardcoded)
- Encryption at rest: which data stores are encrypted
- Encryption in transit: TLS enforcement, internal service communication

### Threat Modeling

For each threat surface:
| Threat | Vector | Current Mitigation | Gap | Severity |

Cover: injection attacks, IDOR, broken auth, sensitive data exposure, missing rate limiting, SSRF, deserialization.

### Threat Surface Diagram

```mermaid
graph LR
```

Show: trust boundaries, external inputs, auth checkpoints.

### AI Prompt Injection Risks

- Any user input passed to an LLM without sanitization
- System prompts that could be leaked through injection
- Autonomous agent actions not gated by human-in-the-loop

---

# 14. 🔭 OBSERVABILITY & OPERABILITY MODEL (3 PILLARS)

### Logging

- Structured vs unstructured logging
- Log levels used consistently?
- Sensitive data in logs (flag PII, tokens, secrets)
- Log coverage: are failures always logged?

### Metrics

- SLIs defined? (Latency / Error rate / Throughput / Availability)
- SLOs documented?
- Custom business metrics instrumented?
- Missing metric coverage on critical paths

### Tracing

- Distributed tracing in use? (OpenTelemetry / Jaeger / Zipkin / none)
- Correlation ID propagated across service boundaries?
- Trace coverage: which services are blind spots?

### Monitoring Gaps

- Endpoints with no health check
- Background jobs with no alerting on failure
- External integrations with no timeout monitoring

### Production Readiness Score

| Area | Score (0–10) | Finding |

- Logging | Metrics | Tracing | Alerting | Runbooks | Health endpoints

---

# 15. 🔄 RESILIENCE & ERROR HANDLING MODEL

- Retry strategies: which operations have retry logic, backoff strategy used
- Timeout handling: are timeouts defined on all external calls?
- Circuit breakers: present / absent — list each external dependency and its protection
- Dead-letter queues: failed messages captured or silently dropped?
- Compensation workflows: Saga patterns for distributed transactions?

For each external integration:
| Integration | Retry | Timeout | Circuit Breaker | DLQ | Fallback |

Flag every integration where all five columns are empty — those are raw failure blast points.

---

# 16. ⚙️ STATE MANAGEMENT MODEL

- Stateless components: list components that hold no in-process state
- Stateful services: list components with in-process state — flag as horizontal scaling blockers
- Session management: mechanism, storage location, expiry strategy
- Cache usage: Redis / in-memory / CDN — what is cached, TTL strategy, cache invalidation approach
- Consistency model: strong / eventual / session / read-your-writes — per data store

Flag:

- Components that cache state locally and cannot be scaled horizontally
- Places where cache and DB can diverge with no reconciliation
- Distributed state that requires coordination (leader election, locking)

---

# 17. ⚡ CONCURRENCY & PERFORMANCE MODEL

- Async vs sync execution: map each critical path to its execution model
- Threading model: thread pool usage, goroutine spawning, worker sizing
- Queue-based processing: queue depth management, consumer concurrency, back-pressure
- Bottlenecks: identify the 3 most likely bottlenecks under production load
- Hot paths: the code paths executed on every request — flag any I/O or heavy computation here

Performance anti-patterns to flag:

- Synchronous DB calls inside async handlers
- N+1 query patterns
- Missing pagination on unbounded collection queries
- File I/O in request path
- Unbounded loops over user-controlled data sets
- JSON serialization of large objects on every request

---

# 18. 🔁 CHANGE IMPACT ANALYSIS

For each module produce:
| Module | Downstream Dependents | Blast Radius | Risk of Change | Coupling Sensitivity |

Blast radius: Low (1–2 modules affected) / Medium (3–5) / High (6+)
Risk of Change: based on test coverage, coupling level, and presence in critical path

Flag:

- Modules that cannot be changed without touching 5+ other files
- Modules with no tests AND high downstream dependents — highest risk
- Database schema changes and which modules they break
- API contract changes and their consumer impact

---

# 19. 🧪 TESTING & QUALITY MODEL

- Unit test coverage: estimate per module based on test files found
- Integration test coverage: which integration points are exercised in tests
- E2E coverage: user journeys covered end-to-end
- Mocking strategy: what is mocked — flag over-mocking (testing nothing real)

### Test Gaps

| Module | Test Type Missing | Criticality | Risk |

### Flaky Areas

- Time-dependent tests (sleep, Date.now())
- Order-dependent tests
- Tests hitting real external services
- Tests with hardcoded IDs or environment-specific values

### Recommended Test Pyramid

Based on architecture found, recommend the unit / integration / e2e split with justification.

---

# 20. ⚙️ CONFIGURATION & FEATURE FLAGS

- Config sources: env vars / config files / secrets manager / DB — list all
- Required env vars: list every env var consumed with its purpose and whether it has a safe default
- Feature flags: flag system in use, flags discovered in code, flags that are stale (always-on or always-off)
- Runtime toggles: behaviors that can be changed without redeployment
- Environment-based behavior: code paths that differ between dev / staging / prod — flag prod-only paths with no test coverage

Risks:

- Hardcoded values that should be config
- Feature flags never cleaned up (flag debt)
- Config values consumed in multiple places with no central validation

---

# 21. 🚀 MODERNIZATION ROADMAP

## Phase 1: Quick Wins (0–4 weeks, risk: low)

- Specific tasks with file/module references
- Effort: S/M/L | Success metric per task

## Phase 2: Structural Refactoring (1–3 months, risk: medium)

- Decouple top tightly coupled module pairs
- Introduce missing abstractions
- Upgrade EOL dependencies

## Phase 3: Architecture Evolution (3–12 months, risk: high)

- Architectural shift with migration strategy (Strangler Fig / Branch by Abstraction)
- New service boundary proposals with data ownership plan
- Observability and resilience overhaul

## Phase 4: Cloud Optimization (ongoing)

- Container/serverless migration opportunities
- Cost optimization (unused resources, over-provisioned services)
- Multi-region / HA readiness gaps

### Effort vs Impact Matrix

| Task | Effort (S/M/L) | Impact (Low/Med/High) | Risk | Phase | Depends On |

### Migration Dependencies

List tasks that must complete before others can start — produce a dependency order.

---

# 22. 🤖 AI READINESS & LLM SUITABILITY

- RAG readiness: are domain entities and business logic structured enough to embed and retrieve?
- Embedding-friendly domains: which modules contain knowledge suitable for semantic search?
- API suitability for AI tools: which APIs are well-structured enough for an LLM agent to call safely?
- Prompt injection risks: any user input passed to LLMs without sanitization
- Automation opportunities: top 5 workflows suitable for AI agent automation

### AI Integration Assessment

| Module / Domain | AI Use Case | Readiness | Blocker |
Use cases: RAG | Classification | Generation | Extraction | Agent tool | Summarization

---

# 23. 🧭 SYSTEM TRUST ZONES

- Trusted internal systems: list services with full internal trust
- External untrusted systems: list every external input source and how it is validated
- Data boundary classification:
  | Data Class | Sensitivity | Storage | Transit Encryption | Access Control |
  Classes: PII / financial / health / credentials / internal / public

- Cross-system trust risks:
  - Internal services calling external APIs without validation
  - User-supplied data reaching internal admin functions
  - Shared secrets across trust boundaries

---

# 24. 🧩 ARCHITECTURE EVOLUTION MAP

### Current State Architecture

- Diagram of the system as it exists today (Mermaid flowchart)
- Key pain points annotated on the diagram

```mermaid
flowchart LR
  subgraph Current State
  end
```

### Target State Architecture

- Diagram of the desired future state
- Key improvements annotated

```mermaid
flowchart LR
  subgraph Target State
  end
```

### Transition Steps

- Step-by-step migration plan from current to target
- For each step: what changes, what stays, how to validate, rollback plan

### Migration Plan

- Ordered list of transitions
- Dependencies between migration steps
- Estimated calendar timeline per phase

---

# 25. 📊 ENGINEERING HEALTH DASHBOARD

Produce a summary scorecard:

| Dimension              | Score                          | Status |
| ---------------------- | ------------------------------ | ------ |
| System Complexity      | Low / Medium / High            |        |
| Architecture Maturity  | Legacy / Transitional / Modern |        |
| Security Posture       | Low / Medium / High risk       |        |
| Observability Coverage | % estimated                    |        |
| Test Coverage          | % estimated                    |        |
| Dependency Health      | % current / % EOL              |        |
| Refactoring Priority   | P0 / P1 / P2                   |        |
| Overall Health Score   | 0–100                          |        |

### Top 5 Priority Actions

Ranked by: (Risk × Impact) / Effort

1. [Highest priority action with file/module reference]
2.
3.
4.
5.

### Health Trend Indicator

Based on code patterns (TODO density, test ratio, debt flags):

- Is this codebase improving or deteriorating?
- What is the estimated rate of debt accumulation?

---

# 26. 📘 ASSUMPTIONS & UNKNOWNS REGISTER

### Assumptions Made During Analysis

List every assumption made when direct evidence was missing:
| Assumption | Basis | Confidence | Impact if Wrong |

### Missing Files or Modules

- Files referenced but not present in the input
- Config files expected but absent
- Test files that should exist but don't

### Unverified Components

- Modules analyzed with low confidence (sparse code, no tests, no docs)
- External systems inferred but not confirmed

### Confidence Per Subsystem

| Subsystem | Confidence | Reason for Low Confidence |
Levels: High (direct code evidence) / Medium (inferred) / Low (assumed / missing)

---

# 27. 📦 ARTIFACTS & OUTPUTS

Generate the following files. Each must be a complete, standalone document:

## Documentation Files

- /docs/architecture.md — Sections 0, 1, 2, 3
- /docs/components.md — Sections 4, 5
- /docs/tech-stack.md — Section 6
- /docs/dependencies.md — Section 7
- /docs/domain-model.md — Section 8
- /docs/apis.md — Section 9
- /docs/flows.md — Section 10
- /docs/business-logic.md — Section 11
- /docs/code-health.md — Section 12
- /docs/security.md — Sections 13, 23
- /docs/observability.md — Section 14
- /docs/resilience.md — Section 15
- /docs/state.md — Section 16
- /docs/performance.md — Section 17
- /docs/change-impact.md — Section 18
- /docs/testing.md — Section 19
- /docs/config.md — Section 20
- /docs/modernization.md — Section 21
- /docs/ai-readiness.md — Section 22
- /docs/health-dashboard.md — Section 25
- /docs/assumptions.md — Section 26

## Diagram Files (Mermaid .mmd)

- /diagrams/architecture.mmd — System architecture flowchart
- /diagrams/dependencies.mmd — Internal module dependency graph
- /diagrams/flows.mmd — Critical user journey sequence diagram
- /diagrams/security.mmd — Threat surface + trust zone diagram
- /diagrams/evolution.mmd — Current state → target state

## Machine-Readable Context Files

- /context/system.context.json — AI agent system context
- /context/module-manifest.json — Per-module structured metadata
- /context/data-contracts.json — Entity ownership and schema map
- /.cursorrules — AI IDE coding rules for this codebase

**What's inside each cluster:**

| Cluster               | Sections | What it generates                                                                       |
| --------------------- | -------- | --------------------------------------------------------------------------------------- |
| **Foundation**        | 0–3      | Role, metadata, executive summary, architecture diagram, decomposition map              |
| **Codebase**          | 4–5      | Directory map, hotspot files, component intelligence catalog                            |
| **Tech & Data**       | 6–9      | Runtime matrix, dependency graph, DDD domain model, full API inventory                  |
| **Flows & Logic**     | 10–11    | Request lifecycle, event workflows, sequence diagrams, business rule extraction         |
| **Health & Security** | 12–13    | Engineering scorecard, tech debt, threat model, prompt injection risks                  |
| **Operations**        | 14–17    | Observability 3-pillars, resilience patterns, state model, performance hotspots         |
| **Governance**        | 18–22    | Change blast radius, test pyramid, config flags, 4-phase roadmap, AI readiness          |
| **Meta & Artifacts**  | 23–27    | Trust zones, before/after architecture diagrams, health dashboard, output file manifest |

**Recommended usage by IDE:**

- **Cursor / Windsurf** — Hit **Copy Full Master Prompt**, paste into Composer with `@codebase` attached. It will index the repo and fill every section with grounded findings.
- **Gemini in AI Studio** — Upload your `gitingest` or repo dump as a file, then paste the full prompt. Gemini's 1M context window handles large codebases in a single pass.
- **Claude Projects** — Add your repo files to a Project, paste the full prompt in the chat. The Project knowledge base persists across all 27 sections if you run them in batches.
- **GitHub Copilot** — Use in Chat with `#codebase` and run cluster by cluster for best results within context limits.
