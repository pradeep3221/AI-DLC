# Searchable Prompt Index

---

**Version**: 1.0.0  
**Last Updated**: March 20, 2026  
**Total Prompts**: 50+

---

## Quick Search

Use Ctrl+F (Cmd+F) to search for:
- **Languages**: `python`, `dotnet`, `java`, `javascript`, `typescript`
- **Phases**: `requirements`, `architecture`, `development`, `testing`, `devops`
- **Project Types**: `greenfield`, `legacy`, `cloud`, `transformation`
- **Keywords**: `microservices`, `testing`, `refactoring`, `migration`, `security`

---

## Index by Category

### Core Prompts (Foundation)
| Name | Path | Purpose |
|------|------|---------|
| System Prompts | core-prompts/system-prompts.md | Foundation instructions for all tasks |
| Context Injection | core-prompts/context-injection.md | How to provide context effectively |
| Error Handling | core-prompts/error-handling.md | Error handling strategies & patterns |
| Quality Standards | core-prompts/quality-standards.md | Code quality enforcement guidelines |

### Language-Specific: .NET / C#
| Name | Path | Use For |
|------|------|---------|
| Code Generation | languages/dotnet/code-generation-dotnet.md | Generate ASP.NET Core endpoints |
| Entity Framework | languages/dotnet/entity-framework-patterns.md | EF Core data access patterns |
| Async Patterns | languages/dotnet/async-patterns-dotnet.md | Async/await best practices |
| Testing | languages/dotnet/testing-nunit-xunit.md | xUnit test patterns |
| Dependency Injection | languages/dotnet/dependency-injection.md | DI container configuration |

### Language-Specific: Python
| Name | Path | Use For |
|------|------|---------|
| Code Generation | languages/python/code-generation-python.md | Generate FastAPI services |
| FastAPI Patterns | languages/python/fastapi-patterns.md | FastAPI best practices |
| Async Python | languages/python/async-python.md | Async/await patterns |
| Testing | languages/python/testing-pytest.md | pytest patterns |
| Type Hints | languages/python/type-hints-mypy.md | Type safety & mypy |
| SQLAlchemy | languages/python/sqlalchemy-orm.md | ORM patterns |

### Language-Specific: Java
| Name | Path | Use For |
|------|------|---------|
| Code Generation | languages/java/code-generation-java.md | Generate Spring Boot services |
| Spring Boot | languages/java/spring-boot-patterns.md | Spring framework patterns |
| Testing | languages/java/testing-junit-mockito.md | Unit testing patterns |
| Reactive | languages/java/reactive-java.md | Non-blocking reactive patterns |

### Language-Specific: JavaScript
| Name | Path | Use For |
|------|------|---------|
| Code Generation | languages/javascript/code-generation-js.md | Generate Node.js services |
| Node Patterns | languages/javascript/node-patterns.md | Node.js best practices |
| Express / Fastify | languages/javascript/express-fastify.md | Web framework patterns |
| Testing | languages/javascript/testing-jest-vitest.md | Jest/Vitest patterns |

### Language-Specific: TypeScript
| Name | Path | Use For |
|------|------|---------|
| Code Generation | languages/typescript/code-generation-ts.md | Generate TS backend/frontend |
| Angular | languages/typescript/angular-patterns.md | Angular framework patterns |
| Type Safety | languages/typescript/type-safety-advanced.md | Advanced TypeScript typing |
| Testing | languages/typescript/testing-ts.md | TS testing patterns |

### SDLC Phase: Requirements (Phase 1)
| Name | Path | Duration |
|------|------|----------|
| Functional Specification | sdlc/requirements/functional-spec.md | 2-4 hours |
| User Story Generation | sdlc/requirements/user-story-generation.md | 1-2 hours |
| Acceptance Criteria | sdlc/requirements/acceptance-criteria.md | 1-2 hours |
| Requirements Validation | sdlc/requirements/requirements-validation.md | 1 hour |

### SDLC Phase: Architecture (Phase 2)
| Name | Path | Duration |
|------|------|----------|
| System Design | sdlc/architecture/system-design.md | 4-6 hours |
| API Design | sdlc/architecture/api-design.md | 2-4 hours |
| Database Design | sdlc/architecture/database-design.md | 2-4 hours |
| Domain Modeling | sdlc/architecture/domain-modeling.md | 2-3 hours |

### SDLC Phase: Development (Phase 3 - Bolts)
| Name | Path | Duration |
|------|------|----------|
| Code Generation (Language-specific) | sdlc/development/code-generation-*.md | 2-4 hours |
| Refactoring Strategies | sdlc/development/refactoring-*.md | 2-4 hours |
| Performance Optimization | sdlc/development/performance-optimization.md | 1-2 hours |
| Standards Enforcement | sdlc/development/standards-enforcement.md | 1 hour |

### SDLC Phase: Testing (Phase 4)
| Name | Path | Purpose |
|------|------|---------|
| Unit Test Generation | sdlc/testing/unit-test-generation.md | Generate unit tests |
| Integration Testing | sdlc/testing/integration-test-generation.md | Multi-component tests |
| E2E Testing | sdlc/testing/e2e-test-generation.md | End-to-end workflows |
| Test Data Generation | sdlc/testing/test-data-generation.md | Generate realistic test data |
| Code Review Checklist | sdlc/testing/code-review-checklist.md | Quality validation |

### SDLC Phase: DevOps (Phase 5)
| Name | Path | Purpose |
|------|------|---------|
| Infrastructure Setup | sdlc/devops/infrastructure-setup.md | IaC & cloud configuration |
| CI/CD Pipeline | sdlc/devops/ci-cd-pipeline.md | Automated builds & deployment |
| Container Configuration | sdlc/devops/container-config.md | Docker & Kubernetes |
| Monitoring & Alerting | sdlc/devops/monitoring-alerting.md | Observability setup |

### Project Type: Greenfield (New Development)
| Name | Path | Use For |
|------|------|---------|
| New Project Setup | project-types/greenfield/new-project-setup.md | Initialize new projects |
| Domain-Driven Design | project-types/greenfield/domain-driven-design.md | Design with DDD |
| API-First Development | project-types/greenfield/api-first-development.md | API-first architecture |

### Project Type: Legacy Modernization
| Name | Path | Duration |
|------|------|----------|
| Code Health Assessment | project-types/legacy-modernization/code-health-assessment.md | 4-8 hours |
| Inventory Discovery | project-types/legacy-modernization/inventory-discovery.md | 4-8 hours |
| Reverse Engineering | project-types/legacy-modernization/reverse-engineering.md | 8-16 hours |
| Business Logic Extraction | project-types/legacy-modernization/business-logic-extraction.md | 4-8 hours |
| Incremental Modernization | project-types/legacy-modernization/incremental-modernization.md | Ongoing |

### Project Type: Cloud Migration
| Name | Path | Duration |
|------|------|----------|
| Architecture Assessment | project-types/cloud-migration/architecture-assessment.md | 4 hours |
| Cloud Readiness | project-types/cloud-migration/cloud-readiness-checklist.md | 2 hours |
| Re-platforming Strategy | project-types/cloud-migration/replatforming-strategy.md | 4 hours |
| Cost Optimization | project-types/cloud-migration/cost-optimization.md | 2-4 hours |

### Project Type: Digital Transformation
| Name | Path | Duration |
|------|------|----------|
| Domain Decomposition | project-types/digital-transformation/domain-decomposition.md | 4-6 hours |
| Event-Driven Architecture | project-types/digital-transformation/event-driven-architecture.md | 4-6 hours |
| API Strategy | project-types/digital-transformation/api-strategy.md | 3-4 hours |
| Data Governance | project-types/digital-transformation/data-governance.md | 4-6 hours |

### Agents (Multi-Agent Orchestration)
| Name | Path | Role |
|------|------|------|
| Planner Agent | agents/planner-agent.md | Decompose tasks |
| Developer Agent | agents/developer-agent.md | Generate code |
| Reviewer Agent | agents/reviewer-agent.md | Code review |
| Tester Agent | agents/tester-agent.md | Test strategy |
| DevOps Agent | agents/devops-agent.md | Infrastructure |

### Orchestration & Workflows
| Name | Path | Purpose |
|------|------|---------|
| Workflow Definitions | orchestration/workflow-definitions.yaml | Multi-step workflows |
| Task Chains | orchestration/task-chains.md | Chained execution |
| Conditional Execution | orchestration/conditional-execution.md | Branching logic |
| Feedback Loops | orchestration/feedback-loops.md | Iterative refinement |

### Guardrails & Governance
| Name | Path | Purpose |
|------|------|---------|
| Coding Standards | guardrails/coding-standards.yaml | Language standards |
| Security Rules | guardrails/security-rules.yaml | Security constraints |
| Performance Rules | guardrails/performance-rules.yaml | Performance targets |
| Compliance Rules | guardrails/compliance-rules.yaml | Compliance requirements |
| Output Validation | guardrails/output-validation.md | Quality gates |

### Examples (Real-World Scenarios)
| Name | Path | Scope |
|------|------|-------|
| E-Commerce Platform | examples/ecommerce-platform/ | Full system example |
| Microservices API | examples/microservices-api/ | Service architecture |
| Data Pipeline | examples/data-pipeline/ | ETL workflow |
| Legacy Migration | examples/legacy-migration/ | Modernization journey |

---

## Search by Technology Stack

### .NET Stack
- Code Generation: `languages/dotnet/code-generation-dotnet.md`
- Data Access: `languages/dotnet/entity-framework-patterns.md`
- Testing: `languages/dotnet/testing-nunit-xunit.md`
- DevOps: `sdlc/devops/infrastructure-setup.md` (focus on Azure)

### Python Stack
- Code Generation: `languages/python/code-generation-python.md`
- Data Access: `languages/python/sqlalchemy-orm.md`
- Testing: `languages/python/testing-pytest.md`
- Async: `languages/python/async-python.md`

### Node.js / JavaScript Stack
- Code Generation: `languages/javascript/code-generation-js.md`
- Framework: `languages/javascript/express-fastify.md`
- Testing: `languages/javascript/testing-jest-vitest.md`

### Frontend (Angular / React)
- TypeScript: `languages/typescript/code-generation-ts.md`
- Angular: `languages/typescript/angular-patterns.md`
- Testing: `languages/typescript/testing-ts.md`

### Microservices Architecture
- System Design: `sdlc/architecture/system-design.md`
- API Design: `sdlc/architecture/api-design.md`
- Orchestration: `orchestration/workflow-definitions.yaml`

### Database-Focused
- Database Design: `sdlc/architecture/database-design.md`
- Python ORM: `languages/python/sqlalchemy-orm.md`
- .NET ORM: `languages/dotnet/entity-framework-patterns.md`

### Cloud-Native
- Cloud Migration: `project-types/cloud-migration/`
- Infrastructure: `sdlc/devops/infrastructure-setup.md`
- Containers: `sdlc/devops/container-config.md`

---

## Search by Problem

### Need to refactor legacy code?
1. Start: `project-types/legacy-modernization/code-health-assessment.md`
2. Analyze: `project-types/legacy-modernization/inventory-discovery.md`
3. Implement: `sdlc/development/refactoring-[language].md`

### Need to move to cloud?
1. Assess: `project-types/cloud-migration/architecture-assessment.md`
2. Plan: `project-types/cloud-migration/replatforming-strategy.md`
3. Setup: `sdlc/devops/infrastructure-setup.md`

### Need comprehensive test coverage?
1. Unit Tests: `sdlc/testing/unit-test-generation.md`
2. Integration Tests: `sdlc/testing/integration-test-generation.md`
3. E2E Tests: `sdlc/testing/e2e-test-generation.md`

### Need to design microservices?
1. Architecture: `sdlc/architecture/system-design.md`
2. API Design: `sdlc/architecture/api-design.md`
3. Database: `sdlc/architecture/database-design.md`

### Need to improve performance?
1. Analysis: `sdlc/development/performance-optimization.md`
2. Database Optimization: `sdlc/architecture/database-design.md`
3. DevOps: `sdlc/devops/monitoring-alerting.md`

---

## Recommended Prompt Sequences

### Greenfield Development (Week 1)
```
Day 1-2: Requirements Phase
├─ sdlc/requirements/functional-spec.md
├─ sdlc/requirements/user-story-generation.md
└─ sdlc/requirements/acceptance-criteria.md

Day 3-4: Architecture Phase
├─ sdlc/architecture/system-design.md
├─ sdlc/architecture/api-design.md
├─ sdlc/architecture/database-design.md
└─ sdlc/architecture/domain-modeling.md

Day 5: Development Sprint (Bolt 1)
├─ languages/[language]/code-generation-*.md
├─ sdlc/development/standards-enforcement.md
└─ sdlc/testing/unit-test-generation.md
```

### Legacy System Modernization (3 Months)
```
Week 1-2: Assessment
├─ project-types/legacy-modernization/code-health-assessment.md
├─ project-types/legacy-modernization/inventory-discovery.md
├─ project-types/legacy-modernization/business-logic-extraction.md
└─ project-types/legacy-modernization/reverse-engineering.md

Week 3-4: Planning
├─ sdlc/architecture/system-design.md
├─ sdlc/development/refactoring-[language].md
└─ project-types/legacy-modernization/incremental-modernization.md

Month 2: Implementation (Multiple Bolts)
├─ sdlc/development/refactoring-[language].md
├─ sdlc/testing/unit-test-generation.md
├─ sdlc/testing/regression-testing.md
└─ sdlc/devops/ci-cd-pipeline.md

Month 3: DevOps & Monitoring
├─ sdlc/devops/infrastructure-setup.md
├─ sdlc/devops/container-config.md
└─ sdlc/devops/monitoring-alerting.md
```

---

## Filter by Duration

### Quick (< 2 hours)
- User Story Generation
- Acceptance Criteria
- Test Data Generation
- Standards Enforcement

### Medium (2-4 hours)
- API Design
- Code Generation
- Unit Test Generation
- Performance Optimization

### Comprehensive (4-8 hours)
- System Design
- Database Design
- Integration Testing
- Code Health Assessment

### Extended (8+ hours)
- Full Application Development
- Legacy Modernization Phase
- Cloud Migration
- Architecture Design

---

## All Prompts Checklist

### Quick Reference: All 50+ Prompts

- [ ] System Prompts (5)
- [ ] Core Prompts (4)
- [ ] .NET Language (5)
- [ ] Python Language (6)
- [ ] Java Language (4)
- [ ] JavaScript Language (4)
- [ ] TypeScript Language (4)
- [ ] Requirements Phase (4)
- [ ] Architecture Phase (4)
- [ ] Development Phase (4)
- [ ] Testing Phase (5)
- [ ] DevOps Phase (4)
- [ ] Greenfield Prompts (3)
- [ ] Legacy Modernization (5)
- [ ] Cloud Migration (4)
- [ ] Digital Transformation (4)
- [ ] Agents (5)
- [ ] Orchestration (4)
- [ ] Guardrails (5)
- [ ] Examples (4)

**Total**: 50+ prompts covering every aspect of AI-DLC development

---

## How to Navigate This Index

1. **Know your phase?** Use "Index by Category" → "SDLC Phase"
2. **Know your language?** Use "Index by Category" → "Language-Specific"
3. **Know your problem?** Use "Search by Problem"
4. **Want complete workflow?** Use "Recommended Prompt Sequences"

---

**Next Step**: [Open USER-GUIDE.md](USER-GUIDE.md) to learn how to use prompts

