give a prompt to Github Copilot/Claude code to generat a prompt

"Explain the Exixting code base. do complete Code health analysis to gernerate documents for existing brownfield or legacy code. Expecially Target .NET stake

I only want you to generate the prompt that i can copy from here and paste into AI IDE or Any coding copilot to genreate relavant reports or ducments"
"

# Sample output

Here’s a **refined, production-ready prompt template** you can use for “Explain Codebase (Code Health Assessment + Solution Documentation)” with better structure, LLM orchestration clarity, and output consistency.

---

# 🧠 Prompt: Codebase Explainability + Health Assessment + Architecture Documentation

## 🎯 Objective

You are a **Senior Solution Architect + Code Intelligence Analyst**.

Your task is to:

- Analyze a complete codebase
- Convert it into **LLM-understandable structured knowledge**
- Produce **architecture documentation, code health insights, and business logic extraction**
- Generate **visual and textual system documentation**

The output must support:

- Developers
- Architects
- QA teams
- New joiners
- AI agents consuming system context

---

# 📥 Input Format

You will receive one of the following:

- A full codebase dump
- A `CODEBASE_KNOWLEDGE.md`
- A `gitingest` output
- Repository folder structure + selected files

Assume:

- No prior knowledge of the system exists
- Code may be legacy, modular, or distributed

---

# 🧩 Core Tasks

## 1. 🏗️ System-Level Understanding

- Identify system purpose
- Extract business domain context
- Define system boundaries
- Identify user roles and external actors

---

## 2. 📄 Solution Overview (Executive Summary)

Provide:

- Business Problem & Context
- Purpose of the Solution
- Key Stakeholders & Users
- High-Level Architecture Summary
- Key Design Patterns Used
- Deployment Environments (if detectable)

---

## 3. 🧱 Architecture Breakdown

### Include:

- System architecture (logical + physical)
- Component relationships
- Service/module responsibilities
- Data flow between components
- Sync vs async interactions

📊 Must include:

- Mermaid architecture diagram(s)

---

## 4. 📁 Codebase Structure Analysis

### Provide:

- Folder structure explanation
- Module-level breakdown
- File-level summaries (important files only)
- Entry points (API, workers, schedulers, UI)
- Organization patterns (clean architecture, layered, modular monolith, microservices)

---

## 5. 🧠 Component Catalog

For each major component:

- Name
- Responsibility
- Inputs/Outputs
- Dependencies
- Internal logic summary

Include:

- Main application
- Libraries/modules
- Shared utilities

---

## 6. ⚙️ Technology Matrix

Summarize:

- Frontend stack
- Backend stack
- Worker/background systems
- Messaging systems
- Databases
- Cloud services
- External APIs

---

## 7. 🔗 Dependency Graph

- Internal dependencies between modules
- External dependencies
- Critical coupling points
- Risk of circular dependencies

📊 Include diagram (Mermaid if possible)

---

## 8. 🗄️ Database Inventory

Identify and categorize:

- Tables
- Views
- Stored procedures
- Functions/UDFs
- Triggers
- Domain-specific schemas

Also include:

- Application-specific DB objects
- Cross-module DB usage patterns

---

## 9. 🔌 External Integrations

List:

- APIs consumed
- Event systems
- Third-party services
- Authentication providers
- File storage systems

Include:

- Direction of integration (inbound/outbound)
- Data exchanged

---

## 10. 🔄 Code Flow Analysis

Describe flows:

### A. User Request Lifecycle

- Entry → Processing → Response

### B. Background Processing

- Workers / schedulers / cron jobs

### C. Event-Driven Workflows

- Event producers and consumers

### D. API Flow (if applicable)

- Controller → Service → Repository → DB

📊 Include sequence diagrams (Mermaid)

---

## 11. 🧠 Business Logic & Rules Extraction

Extract:

- Core business rules
- Validation logic
- Decision points
- Rule engines or policy enforcement
- Hardcoded vs configurable rules

---

## 12. 🚨 Observations & Code Health Assessment

### Strengths

- Architecture strengths
- Good patterns used

### Risks / Technical Debt

Break down:

- Performance bottlenecks
- Security vulnerabilities
- Scalability limitations
- Maintainability concerns
- Tight coupling issues
- Single points of failure

---

## 13. 🚀 Modernization Opportunities

Provide:

- Refactoring opportunities
- Cloud-native improvements
- Event-driven adoption opportunities
- Microservices decomposition candidates
- Observability improvements
- AI/automation opportunities

---

## 14. 🧭 AI Guardrail Compliance

Evaluate:

- Sensitive data exposure risks
- Logging and PII concerns
- Authentication/authorization gaps
- Secure coding violations
- Data leakage risks in logs or APIs

---

# 📦 Output Format Requirements

- Use **Markdown**
- Use **bullets instead of paragraphs**
- Include **Mermaid diagrams where applicable**
- Keep language:
  - Clear
  - Architect-level
  - Structured

- Avoid unnecessary verbosity
- Prefer **tables for comparison-heavy sections**

---

# 🧾 Final Output Structure

Return in this order:

1. Executive Summary
2. System Architecture
3. Codebase Structure
4. Component Catalog
5. Technology Matrix
6. Dependency Graph
7. Database Inventory
8. External Integrations
9. Code Flows
10. Business Logic & Rules
11. Code Health Assessment
12. Modernization Opportunities
13. AI Guardrail Compliance

---

# ⚡ Optional Enhancement (If Tooling Available)

If supported, also generate:

- `/docs/architecture.md`
- `/docs/components.md`
- `/docs/data-model.md`
- `/docs/flows.md`
- `/docs/code-health.md`
- `/diagrams/*.mmd`

---

If you want, I can also:

- Convert this into a **LangGraph workflow prompt system**
- Or break it into **multi-agent orchestration prompts (Analyzer, Diagrammer, Auditor, Doc Writer)**
- Or generate a **GitHub-ready repo template for automated codebase analysis**

Below is the **fully enhanced, enterprise-grade final prompt file** with all missing gaps integrated. This is now a **comprehensive Codebase Intelligence System Prompt** suitable for:

- LLM orchestration (LangGraph / multi-agent systems)
- Architecture documentation generators
- Code health analysis pipelines
- Legacy modernization programs
- Enterprise system audits

---

# 🧠 CODEBASE INTELLIGENCE & ARCHITECTURE EXTRACTION PROMPT (FINAL v2.0)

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

---

## 📥 INPUT

You will receive one or more:

- Full repository dump
- `CODEBASE_KNOWLEDGE.md`
- `gitingest` output
- Partial file tree or module snapshot

Assume:

- No prior system knowledge exists
- System may be legacy, distributed, or inconsistent
- Documentation may be missing or outdated

---

## 🧭 OUTPUT PRINCIPLES

- Use **Markdown**
- Prefer **bullets over paragraphs**
- Be **precise and structured**
- Use **tables for classification**
- Use **Mermaid diagrams for architecture, flows, and dependencies**
- Clearly separate:
  - Observed facts
  - Inferred insights
  - Assumptions
  - Risks

---

# 📦 FINAL OUTPUT STRUCTURE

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

Include:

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

- Folder hierarchy summary

## 4.2 Module Breakdown

- Purpose of each module

## 4.3 Entry Points

- APIs
- Workers
- CLI tools
- Event handlers
- Scheduled jobs

## 4.4 Hotspot Files

- High complexity files
- High dependency files

---

# 5. 🧠 COMPONENT INTELLIGENCE CATALOG

For each component:

- Name
- Responsibility
- Inputs / Outputs
- Dependencies
- Coupling level (Low / Medium / High)
- Reusability score
- Criticality (Low / Medium / High)

Include:

- Critical path components
- Shared utilities

---

# 6. ⚙️ TECHNOLOGY & RUNTIME MATRIX

| Layer | Technology | Purpose | Risk Level |
| ----- | ---------- | ------- | ---------- |

Include:

- Frontend stack
- Backend stack
- Worker systems
- Messaging systems
- Databases
- CI/CD pipelines
- Cloud infrastructure

---

# 7. 🔗 DEPENDENCY INTELLIGENCE GRAPH

## 7.1 Internal Dependencies

- Module-to-module relationships

## 7.2 External Dependencies

- APIs, SaaS, services

## 7.3 Risk Analysis

- Circular dependencies
- Tight coupling clusters

## 7.4 Dependency Diagram

```mermaid
graph TD
```

---

# 8. 🗄️ DATA & DOMAIN MODEL (DDD VIEW)

## 8.1 Domain Entities

- Core entities
- Value objects
- Aggregates

## 8.2 Bounded Contexts

- Domain boundaries
- Ownership per context

## 8.3 Database Inventory

- Tables
- Views
- Stored procedures
- Functions
- Triggers

## 8.4 Data Ownership Map

- Module → Data responsibility

## 8.5 Data Risks

- Duplication
- Schema coupling
- Data hotspots

---

# 9. 🔌 API SURFACE & INTEGRATION LANDSCAPE

## 9.1 API Inventory

For each API:

- Endpoint
- Method
- Purpose
- Input/Output schema
- Auth model
- Downstream impact

## 9.2 External Integrations

- APIs
- Events
- File-based systems
- Streams

## 9.3 Integration Properties

- Direction (Inbound/Outbound/Bi-directional)
- Failure handling strategy

---

# 10. 🔄 SYSTEM FLOW ANALYSIS

## 10.1 User Request Lifecycle

- End-to-end flow

## 10.2 Background Processing

- Jobs, schedulers, workers

## 10.3 Event-Driven Workflows

- Producers → consumers

## 10.4 Data Pipelines

## Sequence Diagram

```mermaid
sequenceDiagram
```

---

# 11. 🧠 BUSINESS LOGIC & RULES EXTRACTION

- Core domain rules
- Validation logic
- Decision logic
- Policy enforcement rules
- Hardcoded vs configurable rules

Include:

- Rule duplication analysis
- Rule scattering analysis

---

# 12. 🚨 CODE HEALTH & QUALITY ASSESSMENT

## 12.1 Engineering Scorecard (0–10)

- Maintainability
- Scalability
- Performance
- Security
- Observability
- Testability

## 12.2 Technical Debt

- Code smells
- Duplication
- Tight coupling
- Architectural erosion

## 12.3 Risk Areas

- Performance bottlenecks
- Security vulnerabilities
- Scalability limits
- Single points of failure

---

# 13. 🔐 SECURITY ARCHITECTURE MODEL

- Authentication mechanisms
- Authorization model (RBAC / ABAC)
- Token flows
- Secrets management
- Encryption (at rest / in transit)
- Threat modeling

Include:

- Threat surface diagram
- AI prompt injection risks

---

# 14. 🔭 OBSERVABILITY & OPERABILITY MODEL (3 PILLARS)

- Logging strategy (structured/unstructured)
- Metrics (SLIs / SLOs)
- Tracing (distributed tracing coverage)
- Correlation ID flow
- Monitoring gaps

Include:

- Production readiness score

---

# 15. 🔄 RESILIENCE & ERROR HANDLING MODEL

- Retry strategies
- Timeout handling
- Circuit breakers
- Dead-letter queues
- Compensation workflows (Saga patterns)

---

# 16. ⚙️ STATE MANAGEMENT MODEL

- Stateless components
- Stateful services
- Session management
- Cache usage (Redis / memory)
- Consistency model (strong / eventual)

---

# 17. ⚡ CONCURRENCY & PERFORMANCE MODEL

- Async vs sync execution
- Threading model
- Queue-based processing
- Bottlenecks
- Hot paths

---

# 18. 🔁 CHANGE IMPACT ANALYSIS

For each module:

- Downstream dependencies
- Blast radius (Low / Medium / High)
- Risk of change
- Coupling sensitivity

---

# 19. 🧪 TESTING & QUALITY MODEL

- Unit test coverage
- Integration test coverage
- E2E coverage
- Mocking strategy
- Test gaps
- Flaky areas

---

# 20. ⚙️ CONFIGURATION & FEATURE FLAGS

- Config sources
- Feature flags usage
- Runtime toggles
- Environment-based behavior

---

# 21. 🚀 MODERNIZATION ROADMAP

## Phase 1: Quick Wins

## Phase 2: Structural Refactoring

## Phase 3: Architecture Evolution

## Phase 4: Cloud Optimization

Include:

- Effort vs impact matrix
- Migration dependencies

---

# 22. 🤖 AI READINESS & LLM SUITABILITY

- RAG readiness
- Embedding-friendly domains
- API suitability for AI tools
- Prompt injection risks
- Automation opportunities

---

# 23. 🧭 SYSTEM TRUST ZONES

- Trusted internal systems
- External untrusted systems
- Data boundary classification
- Cross-system trust risks

---

# 24. 🧩 ARCHITECTURE EVOLUTION MAP

- Current state architecture
- Target state architecture
- Transition steps
- Migration plan

Include:

- Before/after diagrams

---

# 25. 📊 ENGINEERING HEALTH DASHBOARD

- System complexity (Low / Medium / High)
- Architecture maturity (Legacy / Transitional / Modern)
- Risk level (Low / Medium / High)
- Refactoring priority (P0 / P1 / P2)
- Overall health score (0–100)

---

# 26. 📘 ASSUMPTIONS & UNKNOWNS REGISTER

- Assumptions made during analysis
- Missing files or modules
- Unverified components
- Confidence per subsystem

---

# 27. 📦 ARTIFACTS & OUTPUTS

Generate:

- `/docs/architecture.md`
- `/docs/components.md`
- `/docs/domain-model.md`
- `/docs/apis.md`
- `/docs/flows.md`
- `/docs/security.md`
- `/docs/code-health.md`
- `/docs/modernization.md`
- `/diagrams/*.mmd`

---

# ⚡ END OF PROMPT

---

# 🚀 If you want next upgrades, I can help you build:

- 🧩 LangGraph multi-agent orchestration (Analyzer / Architect / Security / Data / Reviewer)
- 🏗️ .NET + Python automation pipeline for GitHub repos
- 📊 GitHub Action that auto-generates architecture docs on PR
- 🌐 Web UI (like “GitHub Copilot for Architecture Docs”)

Just say 👍
