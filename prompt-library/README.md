# AI-DLC Prompt Library

## Overview

The **AI-DLC Prompt Library** is a production-ready, modular system of prompt templates designed to accelerate software development across the entire SDLC. It supports multiple programming languages, project types, and AI coding tools while maintaining versioning, governance, and reusability through Prompt-as-Code.

### Key Statistics
- **50+** production-grade prompt templates
- **5** major programming languages
- **7** SDLC phases
- **4** project types
- **6+** AI tool compatibility
- **100%** Git-based version control

---

## Quick Start

### 1. Choose Your SDLC Phase
```bash
cd sdlc/
├── requirements/      # Ideation, requirements analysis, user stories
├── architecture/      # Design, system architecture, technical decisions
├── development/       # Code generation, refactoring, optimization
├── testing/          # Unit tests, integration tests, E2E testing
└── devops/           # Deployment, infrastructure, monitoring
```

### 2. Choose Your Project Type
```bash
cd project-types/
├── greenfield/                  # New development, modern best practices
├── legacy-modernization/        # Refactoring, modernization strategies
├── cloud-migration/             # Cloud transformation and optimization
└── digital-transformation/      # Business capability enablement
```

### 3. Choose Your Language/Framework
```bash
cd languages/
├── dotnet/      # C#, ASP.NET Core, Entity Framework
├── python/      # FastAPI, Django, async patterns
├── java/        # Spring Boot, enterprise patterns
├── javascript/  # Node.js, full-stack development
└── typescript/  # Type-safe JavaScript, Angular, React
```

### 4. Execute Prompt
Use your AI tool to load the prompt:
```markdown
# GitHub Copilot / Cursor / Claude
Load: prompt-library/sdlc/development/code-generation-dotnet.md

# Or use Prompt-as-Code
Load config: prompt-library-config.yaml
Execute: dotnet.code-generation.v1
```

---

## Repository Structure

```
/prompt-library
│
├── /core-prompts                    # Essential prompts used across all phases
│   ├── system-prompts.md           # Base system instructions
│   ├── context-injection.md        # Context management
│   ├── error-handling.md           # Error resolution strategies
│   └── quality-standards.md        # Code quality enforcement
│
├── /templates                       # Reusable prompt components
│   ├── base-template.md            # Template structure
│   ├── chain-of-thought.md         # Multi-step reasoning
│   ├── domain-prompt-block.md      # Domain-specific modular blocks
│   └── context-extension.md        # Context enrichment
│
├── /sdlc                           # SDLC Phase-specific prompts
│   ├── /requirements               # Phase 1: Ideation & Requirements
│   │   ├── functional-spec.md
│   │   ├── user-story-generation.md
│   │   ├── acceptance-criteria.md
│   │   └── requirements-validation.md
│   │
│   ├── /architecture               # Phase 2: Architecture & Design
│   │   ├── system-design.md
│   │   ├── api-design.md
│   │   ├── database-design.md
│   │   └── domain-modeling.md
│   │
│   ├── /development                # Phase 3: Development (Bolts)
│   │   ├── code-generation-*.md
│   │   ├── refactoring-*.md
│   │   ├── performance-optimization.md
│   │   └── standards-enforcement.md
│   │
│   ├── /testing                    # Phase 4: Testing & QA
│   │   ├── unit-test-generation.md
│   │   ├── integration-test.md
│   │   ├── e2e-test.md
│   │   ├── test-data-generation.md
│   │   └── code-review-checklist.md
│   │
│   └── /devops                     # Phase 5: DevOps & Deployment
│       ├── infrastructure-setup.md
│       ├── container-config.md
│       ├── ci-cd-pipeline.md
│       └── monitoring-alerting.md
│
├── /project-types                  # Project-specific prompt variations
│   ├── /greenfield
│   │   ├── new-project-setup.md
│   │   ├── domain-driven-design.md
│   │   └── api-first-development.md
│   │
│   ├── /legacy-modernization
│   │   ├── code-health-assessment.md
│   │   ├── inventory-discovery.md
│   │   ├── reverse-engineering.md
│   │   ├── business-logic-extraction.md
│   │   └── incremental-modernization.md
│   │
│   ├── /cloud-migration
│   │   ├── architecture-assessment.md
│   │   ├── cloud-readiness-checklist.md
│   │   ├── replatforming-strategy.md
│   │   └── cost-optimization.md
│   │
│   └── /digital-transformation
│       ├── domain-decomposition.md
│       ├── event-driven-architecture.md
│       ├── api-strategy.md
│       └── data-governance.md
│
├── /languages                      # Language/Framework-specific prompts
│   ├── /dotnet
│   │   ├── code-generation-dotnet.md
│   │   ├── entity-framework-patterns.md
│   │   ├── async-patterns-dotnet.md
│   │   ├── testing-nunit-xunit.md
│   │   └── dependency-injection.md
│   │
│   ├── /python
│   │   ├── code-generation-python.md
│   │   ├── fastapi-patterns.md
│   │   ├── async-python.md
│   │   ├── testing-pytest.md
│   │   ├── type-hints-mypy.md
│   │   └── sqlalchemy-orm.md
│   │
│   ├── /java
│   │   ├── code-generation-java.md
│   │   ├── spring-boot-patterns.md
│   │   ├── testing-junit-mockito.md
│   │   └── reactive-java.md
│   │
│   ├── /javascript
│   │   ├── code-generation-js.md
│   │   ├── node-patterns.md
│   │   ├── express-fastify.md
│   │   └── testing-jest-vitest.md
│   │
│   └── /typescript
│       ├── code-generation-ts.md
│       ├── angular-patterns.md
│       ├── type-safety-advanced.md
│       └── testing-ts.md
│
├── /agents                         # Multi-agent orchestration
│   ├── planner-agent.md            # Task decomposition
│   ├── developer-agent.md          # Code generation
│   ├── reviewer-agent.md           # Code review
│   ├── tester-agent.md             # Test strategy
│   └── devops-agent.md             # Infrastructure
│
├── /orchestration                  # Workflow orchestration
│   ├── workflow-definitions.yaml   # Workflow composition
│   ├── task-chains.md              # Multi-step orchestration
│   ├── conditional-execution.md    # Branching logic
│   └── feedback-loops.md           # Iteration patterns
│
├── /guardrails                     # Governance & safety
│   ├── coding-standards.yaml       # Language standards
│   ├── security-rules.yaml         # Security constraints
│   ├── performance-rules.yaml      # Performance guidelines
│   ├── compliance-rules.yaml       # Compliance requirements
│   └── output-validation.md        # Quality gates
│
├── /examples                       # Real-world examples
│   ├── ecommerce-platform/
│   ├── microservices-api/
│   ├── data-pipeline/
│   └── legacy-migration/
│
├── /docs                           # Documentation
│   ├── README.md                   # This file
│   ├── USER-GUIDE.md               # How to use prompts
│   ├── CONTRIBUTION-GUIDE.md       # How to add new prompts
│   ├── PROMPT-VERSIONING.md        # Version management
│   ├── AI-TOOL-COMPATIBILITY.md    # Tool-specific configs
│   └── FAQ.md                      # Common questions
│
├── /engine                         # Optional .NET Prompt Engine
│   ├── PromptLibraryEngine.csproj
│   ├── PromptTemplate.cs
│   ├── PromptExecutor.cs
│   ├── LLMIntegration.cs
│   └── WorkflowOrchestrator.cs
│
├── prompt-library-config.yaml      # Main configuration
├── prompt-index.json              # Searchable index of all prompts
└── VERSION                         # Current version (1.0.0)
```

---

## Core Capabilities

### 1. Multi-Language & Engineering Use Case Support
Prompts for all major engineering workflows:

| Category | Coverage |
|----------|----------|
| **Code Generation** | Greenfield, refactoring, boilerplate |
| **Coding Standards** | Language conventions, best practices |
| **Code Review** | Review patterns, refactoring strategies |
| **Debugging** | Root cause analysis, error patterns |
| **Performance** | Optimization, benchmarking |
| **Testing** | Unit, integration, E2E, data generation |

### 2. Full SDLC Coverage
Every phase of the development lifecycle:
- ✅ Ideation & Requirements Analysis
- ✅ Business Analysis & Functional Specs
- ✅ Architecture & Design
- ✅ Development (Bolts)
- ✅ Testing & QA
- ✅ Deployment & DevOps
- ✅ Maintenance & Support
- ✅ Documentation & Knowledge Transfer

### 3. Project Type Coverage

#### 🆕 Greenfield / New Development
- Requirements-to-code workflows
- Domain-driven design prompts
- API-first and microservices design
- Modern best practices

#### 🔧 Legacy Modernization & Maintenance
- **Code Health Assessment**: Scan solutions, analyze dependencies
- **Inventory Discovery**: Catalog all SQL objects, identify patterns
- **Reverse Engineering**: Reconstruct business logic
- **Incremental Modernization**: Step-by-step upgrade strategies

#### ☁️ Cloud Migration & Optimization
- On-prem → Cloud transformation
- Re-platforming / Re-architecting strategies
- Cost optimization recommendations
- Cloud-native design (serverless, containers, event-driven)

#### 🔄 Digital Transformation Projects
- Domain decomposition
- Event-driven architecture (EDA)
- API strategy & integration patterns
- Data modernization & governance

### 4. AI Tool Compatibility
Works with all major AI coding tools:
- ✅ GitHub Copilot
- ✅ Cursor
- ✅ Claude Code
- ✅ Amazon Bedrock
- ✅ OpenAI APIs
- ✅ Other LLM-based developer tools

Includes:
- System prompts
- Instruction files (.instructions.md)
- Skills & custom agents
- Streaming-compatible prompts
- Tool-specific optimization layers

---

## Prompt Engineering Features

### Modular Prompting Architecture
- Multi-step / chain-of-thought workflows
- Reusable prompt components (blocks)
- Context injection strategies
- Composable prompt modules

### Prompt-as-Code Framework
```yaml
# Example: prompt-library-config.yaml
prompts:
  dotnet:
    code-generation:
      version: 1.0
      model: gpt-4
      phases:
        - architecture
        - development
        - testing
      guardrails:
        - coding-standards
        - security-rules
```

### Prompt Versioning Strategy
Each prompt includes metadata:
- **Version**: Semantic versioning (1.0.0)
- **Owner**: Team/individual responsible
- **Use Case**: Specific application context
- **Model Compatibility**: GPT-4, Claude, etc.
- **Performance Notes**: Tested configurations
- **Last Updated**: Date and changelog

### Super Prompt / Orchestration Layer
- High-level orchestration prompts
- Task decomposition
- Agent-driven SDLC workflows
- Multi-step prompting chains

### Guardrails & Governance
- Output validation rules
- Security constraints
- Coding standards enforcement
- Compliance-aware prompts
- Performance requirements
- Testing coverage minimums

---

## Usage Examples

### Example 1: Generate Greenfield Python API
```bash
# Load the configuration
source prompt-library-config.yaml

# Execute greenfield Python setup
Execute-Prompt:
  project-type: greenfield
  language: python
  framework: fastapi
  phase: development
  output-format: markdown
```

### Example 2: Modernize Legacy .NET Application
```bash
# Step 1: Assess code health
Load: project-types/legacy-modernization/code-health-assessment.md

# Step 2: Discover components
Load: project-types/legacy-modernization/inventory-discovery.md

# Step 3: Extract business logic
Load: project-types/legacy-modernization/business-logic-extraction.md

# Step 4: Plan modernization
Load: project-types/legacy-modernization/incremental-modernization.md
```

### Example 3: Multi-Agent Development Workflow
```bash
# 1. Planner Agent: Decompose task
Load: agents/planner-agent.md

# 2. Developer Agent: Generate code
Load: agents/developer-agent.md
Use: sdlc/development/code-generation-*.md

# 3. Reviewer Agent: Code review
Load: agents/reviewer-agent.md

# 4. Tester Agent: Generate tests
Load: agents/tester-agent.md

# 5. DevOps Agent: Deploy
Load: agents/devops-agent.md
```

---

## Versioning & Governance

### Version Format
Each prompt uses semantic versioning: `MAJOR.MINOR.PATCH`
- **MAJOR**: Breaking changes in structure
- **MINOR**: New capabilities
- **PATCH**: Bug fixes, optimizations

### Change Tracking
```yaml
# Example metadata in prompt file
---
name: Code Generation - Python FastAPI
version: 1.2.0
owner: Platform Team
created: 2026-01-15
updated: 2026-03-20
compatibility:
  - gpt-4
  - claude-3
  - bedrock
tags:
  - code-generation
  - python
  - fastapi
  - web-api
performance_notes: Optimized for streaming responses
---
```

---

## Performance & Optimization

### Streaming Support
Prompts are optimized for streaming LLM responses:
- Chunked output handling
- Progress tracking
- Incremental compilation

### Caching Strategy
- Prompt templates cached locally
- Context embeddings stored
- Fast prompt composition

### Cost Optimization
- Token-efficient prompting
- Reusable context blocks
- Batch execution support

---

## Deliverables Checklist

- ✅ 50+ production-grade prompt templates
- ✅ Fully structured GitHub repository
- ✅ Prompt-as-Code framework (YAML/JSON)
- ✅ SDLC-aligned prompt collections
- ✅ Agent workflow definitions
- ✅ README + User Guide
- ✅ Contribution Guide
- ✅ Prompt Versioning System
- ✅ AI Tool Compatibility Matrix
- ✅ Optional .NET Prompt Engine
- ✅ Guardrails & Governance Rules
- ✅ Example Projects
- ⏳ Prompt UI (Internal Developer Copilot)

---

## Getting Started

1. **[Read the User Guide](docs/USER-GUIDE.md)** - How to use the prompts
2. **[Choose Your SDLC Phase](sdlc/)** - Start with your current phase
3. **[Select Your Language](languages/)** - Language-specific optimizations
4. **[Review Examples](examples/)** - Real-world usage patterns
5. **[Setup Configuration](prompt-library-config.yaml)** - Customize environment

---

## Contributing

See [CONTRIBUTION-GUIDE.md](docs/CONTRIBUTION-GUIDE.md) for:
- How to add new prompts
- Naming conventions
- Quality standards
- Review process
- Testing requirements

---

## Support & Resources

- 📖 **Documentation**: [docs/](docs/)
- 🎯 **Examples**: [examples/](examples/)
- 🔧 **Configuration**: [prompt-library-config.yaml](prompt-library-config.yaml)
- 🔍 **Searchable Index**: [prompt-index.json](prompt-index.json)
- 💬 **FAQ**: [docs/FAQ.md](docs/FAQ.md)

---

## License

This prompt library is designed for internal organizational use. Customize and adapt prompts for your team's specific needs.

---

## Status

**Version**: 1.0.0  
**Last Updated**: March 20, 2026  
**Status**: ✅ Production Ready

---

**Next Steps**: [Read the User Guide](docs/USER-GUIDE.md) | [Explore Examples](examples/)
