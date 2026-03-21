# Prompt Library — Complete Structure

> Auto-generated structure reference. Regenerated to reflect current state of the repository.

```
prompt-library/
├── README.md
├── SYSTEM-OVERVIEW.md
├── WORKFLOW-EXECUTION-GUIDE.md
├── STRUCTURE.md                           # ← this file
├── CHANGELOG.md
├── prompt-index.md
├── prompt-library-config.yaml
│
├── schemas/                               # Metadata schemas
│   └── prompt-metadata-schema.yaml        #   Frontmatter validation schema
│
├── scripts/                               # Tooling scripts
│   └── validate_frontmatter.py            #   CI-ready frontmatter validator
│
├── agents/
│   └── AGENT-DEFINITIONS.md               #   6 agents: Planner, Coder, Reviewer,
│                                          #   Tester, DevOps, Architect
│
├── core-prompts/                          # 4 core prompts
│   ├── context-injection.md
│   ├── error-handling.md
│   ├── quality-standards.md
│   └── system-prompts.md
│
├── docs/
│   ├── CONTRIBUTION-GUIDE.md
│   ├── USER-GUIDE.md
│   └── VERSIONING-STRATEGY.md
│
├── examples/
│   └── taskflow-walkthrough.md
│
├── guardrails/                            # 6 guardrails (5 YAML + 1 Markdown)
│   ├── coding-standards.yaml
│   ├── compliance-rules.yaml
│   ├── hallucination-prevention.yaml
│   ├── output-validation.md
│   ├── performance-rules.yaml
│   └── security-rules.yaml
│
├── integrations/                          # Tool integration layer
│   ├── README.md
│   ├── adapter-spec.yaml                  #   Adapter interface contract
│   ├── adapters/
│   │   ├── __init__.py
│   │   ├── base.py                        #   Abstract base adapter
│   │   ├── anthropic_adapter.py           #   Claude / Anthropic
│   │   └── openai_adapter.py              #   GPT / OpenAI / Azure OpenAI
│   ├── cli/
│   │   └── prompt_runner.py               #   CLI execution tool
│   └── ci/
│       └── github-actions.yaml            #   GitHub Actions workflow
│
├── languages/                             # 6 language prompts
│   ├── dotnet/
│   │   └── code-generation-dotnet.md
│   ├── go/
│   │   └── code-generation-go.md
│   ├── java/
│   │   └── code-generation-java.md
│   ├── javascript/
│   │   └── code-generation-js.md
│   ├── python/
│   │   └── code-generation-python.md
│   └── typescript/
│       └── code-generation-ts.md
│
├── meta-prompts/                          # 3 meta-prompts
│   ├── prompt-generator.md
│   ├── prompt-improver.md
│   └── super-prompt.md
│
├── orchestration/
│   ├── WORKFLOW-FRAMEWORK.md
│   ├── chain-spec.yaml                    #   Formal DAG chain definitions
│   ├── chain_executor.py                  #   Chain execution engine
│   └── workflows/                         # 9 workflow definitions
│       ├── README.md
│       ├── 01-general/
│       │   └── README.md
│       ├── 02-backend/
│       │   ├── microservice-development.md
│       │   ├── modular-monolith.md
│       │   └── monorepo-architecture.md
│       ├── 03-frontend/
│       │   ├── mfe-architecture.md
│       │   └── spa-development.md
│       ├── 04-mobile/
│       │   └── README.md
│       ├── 05-integration-platform/
│       │   └── README.md
│       ├── 06-data-platform/
│       │   └── README.md
│       ├── 07-operations/
│       │   ├── cloud-migration.md
│       │   └── legacy-modernization.md
│       └── 08-strategic/
│           ├── ddd-system-design.md
│           └── tdd-workflow.md
│
├── project-types/                         # 6 project-type prompts across 5 categories
│   ├── cloud-migration/
│   │   └── migration-assessment.md
│   ├── digital-transformation/
│   │   └── process-reimagine.md
│   ├── enhancement/
│   │   └── feature-enhancement.md
│   ├── greenfield/
│   │   └── project-bootstrap.md
│   └── legacy-modernization/
│       ├── code-health-assessment.md
│       └── todo.md
│
├── sdlc/                                  # 41 SDLC prompts across 9 phases
│   ├── 01-planning/                       # 4 prompts
│   │   ├── effort-estimation.md           #   Story sizing & estimation
│   │   ├── sprint-planning.md             #   Sprint planning & Bolt mapping
│   │   ├── roadmap-generation.md          #   Strategic roadmap generation
│   │   └── risk-assessment.md             #   Technical risk assessment
│   ├── 02-requirements/                   # 4 prompts
│   │   ├── requirements-gathering.md      #   Requirements elicitation
│   │   ├── user-story-generation.md       #   User story decomposition (INVEST)
│   │   ├── acceptance-criteria.md         #   Gherkin acceptance criteria
│   │   └── functional-spec.md             #   Functional specification
│   ├── 03-architecture/                   # 6 prompts
│   │   ├── architecture-decision.md       #   Architecture Decision Records
│   │   ├── system-design.md               #   System design (scalability, reliability)
│   │   ├── api-design.md                  #   API contract design (REST, GraphQL, gRPC)
│   │   ├── c4-diagrams.md                 #   C4 model diagrams (Context → Code)
│   │   ├── data-modeling.md               #   ER diagrams, schema, migrations, indexing
│   │   └── uml-diagrams.md               #   Sequence, Class, Activity, State diagrams
│   ├── 04-development/                    # 6 prompts
│   │   ├── bolt-sprint.md                 #   Bolt sprint implementation
│   │   ├── code-generation.md             #   Code generation (language-agnostic)
│   │   ├── code-standards-review.md       #   Code standards review
│   │   ├── debugging.md                   #   Debugging strategies
│   │   ├── refactoring.md                 #   Refactoring strategies
│   │   └── standards-enforcement.md       #   Coding standards enforcement
│   ├── 05-testing/                        # 4 prompts
│   │   ├── unit-test-generation.md        #   Unit test generation (AAA pattern)
│   │   ├── integration-test-generation.md #   Integration tests (API, DB, contract)
│   │   ├── e2e-test-generation.md         #   End-to-end tests (Playwright/Cypress)
│   │   └── test-data-generation.md        #   Test data factories & seed scripts
│   ├── 06-review/                         # 5 prompts
│   │   ├── code-review.md                 #   Automated code review
│   │   ├── pr-review.md                   #   Pull request review
│   │   ├── security-review.md             #   Security audit (OWASP, CWE)
│   │   ├── style-guide-review.md          #   Style guide compliance
│   │   └── performance-review.md          #   Performance review
│   ├── 07-devops/                         # 5 prompts
│   │   ├── cicd-pipeline.md               #   CI/CD pipeline generation
│   │   ├── dockerfile-generation.md       #   Multi-stage Dockerfile generation
│   │   ├── k8s-manifests.md               #   Kubernetes manifests & Kustomize
│   │   ├── terraform-iac.md               #   Terraform infrastructure as code
│   │   └── monitoring-observability.md    #   Monitoring, logging, tracing, alerting
│   ├── 08-documentation/                  # 4 prompts
│   │   ├── api-documentation.md           #   API docs generator
│   │   ├── adr-generation.md              #   ADR generator
│   │   ├── runbook-generation.md          #   Operational runbooks (SRE)
│   │   └── changelog-generation.md        #   Changelog & release notes
│   └── 09-operations/                     # 3 prompts
│       ├── incident-analysis.md           #   Incident RCA & 5-Whys
│       ├── post-mortem-template.md        #   Blameless post-mortem
│       └── sla-monitoring.md              #   SLA/SLO/SLI monitoring framework
│
├── tests/                                 # Prompt testing framework
│   ├── README.md
│   ├── conftest.py                        #   Shared pytest fixtures
│   ├── config.yaml                        #   Test configuration
│   ├── test_code_generation.py            #   Code gen prompt tests
│   ├── test_guardrails.py                 #   Guardrail validation tests
│   ├── evaluators/
│   │   ├── __init__.py
│   │   ├── code_quality.py                #   Code quality scorer
│   │   ├── format_compliance.py           #   Format validation
│   │   ├── safety_check.py                #   Security/safety checker
│   │   └── semantic_similarity.py         #   Golden output comparison
│   └── golden/
│       └── code-gen-python-001.yaml       #   Reference outputs
│
└── tool-configs/                          # AI tool-specific config files
    ├── README.md
    ├── .ai-instructions.md
    ├── .cursorrules
    ├── .windsurfrules
    ├── CLAUDE.md
    ├── copilot-instructions.md
    └── gravity-config.yaml
```

## File Counts by Category

| Category | Files | Detail |
|----------|------:|--------|
| Core Prompts | 4 | context-injection, error-handling, quality-standards, system-prompts |
| Language Prompts | 6 | .NET, Go, Java, JavaScript, Python, TypeScript |
| SDLC Prompts | 41 | Planning (4), Requirements (4), Architecture (6), Development (6), Testing (4), Review (5), DevOps (5), Documentation (4), Operations (3) |
| Project-Type Prompts | 6 | Greenfield (1), Legacy-Mod (2), Cloud-Mig (1), Digital-Trans (1), Enhancement (1) |
| Meta-Prompts | 3 | prompt-generator, prompt-improver, super-prompt |
| Guardrails | 6 | 5 YAML + 1 Markdown |
| Agents | 6 | Planner, Coder, Reviewer, Tester, DevOps, Architect |
| Workflows | 9 | Backend (3), Frontend (2), Operations (2), Strategic (2) |
| Schemas | 1 | prompt-metadata-schema.yaml |
| Scripts | 1 | validate_frontmatter.py |
| Integrations | 7 | Adapters (4), CLI (1), CI (1), adapter-spec (1) |
| Tests | 9 | Framework (5), Evaluators (5 incl. __init__), Golden (1) |
| Tool Configs | 7 | AI tool configuration files |
| Examples | 1 | taskflow-walkthrough.md |
| Docs | 3 | USER-GUIDE, CONTRIBUTION-GUIDE, VERSIONING-STRATEGY |
| **Total Prompt Files** | **60** | Core (4) + Language (6) + SDLC (41) + Project-Type (6) + Meta (3) |
