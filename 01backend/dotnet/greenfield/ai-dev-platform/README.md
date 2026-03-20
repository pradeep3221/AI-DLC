# 🚀 .NET AI Development Platform

A production-ready, enterprise-grade AI-powered development platform built with ASP.NET Core. This system demonstrates advanced patterns for integrating AI (LLMs) into software development workflows using Saga pattern orchestration and Model Context Protocol (MCP) architecture.

## 🎯 What This Platform Does

This is a **software development platform powered by AI agents**. It automates:

- ✅ **Feature Generation** - From specification to tested code
- ✅ **Code Review** - Security, performance, and quality analysis
- ✅ **Bug Fixing** - Diagnosis and automated fixes with validation
- ✅ **DevOps/Migration** - Infrastructure and deployment planning

## 🏛️ Architecture Overview

```
User Request
    │
    ▼
┌──────────────────────┐
│  Context Builder     │  ← MCP: Builds rich context
└─────────┬────────────┘
          │
    ┌─────▼──────────────────────────────┐
    │ CONTEXT ASSEMBLY                   │
    ├────────────────────────────────────┤
    │ ✓ Code Context (current files)     │
    │ ✓ Standards Context (guidelines)   │
    │ ✓ Knowledge Context (RAG/Vector)   │
    │ ✓ Memory Context (history)         │
    └─────┬──────────────────────────────┘
          │
          ▼
    ┌──────────────────────┐
    │  Agent (Saga Step)   │  ← Orchestates workflow
    │  - Feature Agent     │
    │  - Review Agent      │
    │  - BugFix Agent      │
    │  - Migration Agent   │
    └──────────┬───────────┘
               │
    ┌──────────▼──────────┐
    │  LLM Execution      │  ← Claude, GPT-4, etc
    │  (with context)     │
    └──────────┬──────────┘
               │
    ┌──────────▼──────────┐
    │  Generated Code     │  ← Entity, API, Tests
    │  (tested & ready)   │
    └─────────────────────┘
```

## 📁 Project Structure

```
ai-dev-platform/
├── src/
│   ├── Api/                          # Entry point
│   │   ├── Controllers/              # REST endpoints
│   │   │   ├── AgentController.cs    # Workflow triggers
│   │   │   ├── PromptController.cs   # Prompt management
│   │   │   └── ContextController.cs  # Context building
│   │   ├── Middleware/               # Request processing
│   │   └── Extensions/               # DI setup
│   │
│   ├── Application/                  # Orchestration
│   │   ├── Agents/                   # AI Agents (Saga steps)
│   │   │   ├── FeatureAgent.cs       # Generate Entity→API→Tests
│   │   │   ├── ReviewAgent.cs        # Code analysis
│   │   │   ├── BugFixAgent.cs        # Issue diagnosis & fix
│   │   │   └── MigrationAgent.cs     # DevOps & deployment
│   │   │
│   │   └── Workflows/                # Workflow orchestration
│   │       ├── FeatureWorkflow.cs    # Full feature SDLC
│   │       ├── CodeReviewWorkflow.cs # Quality analysis
│   │       ├── DebugWorkflow.cs      # Bug fixing
│   │       └── MigrationWorkflow.cs  # Infrastructure
│   │
│   ├── Core/                         # Brain of system
│   │   ├── Prompts/                  # AI Prompts (templates)
│   │   │   ├── CodeGeneration/
│   │   │   │   ├── generate-api.yaml
│   │   │   │   ├── generate-entity.yaml
│   │   │   │   └── generate-worker.yaml
│   │   │   ├── Review/               # Code review prompts
│   │   │   ├── Debug/                # Debugging prompts
│   │   │   └── DevOps/               # Infrastructure prompts
│   │   │
│   │   ├── Context/                  # MCP Implementation
│   │   │   ├── ContextBuilder.cs     # Builds enriched context
│   │   │   ├── ContextEnricher.cs    # Adds relevancy scoring
│   │   │   └── MemoryManager.cs      # Memory layers
│   │   │
│   │   ├── Models/                   # Data models
│   │   │   └── AiContext.cs          # Core context object
│   │   │
│   │   └── Instructions/             # .NET standards
│   │       └── dotnet-standards.json
│   │
│   ├── Infrastructure/               # External integrations
│   │   ├── LLM/
│   │   │   ├── OpenAIClient.cs       # OpenAI integration
│   │   │   ├── AzureOpenAIClient.cs  # Azure OpenAI
│   │   │   └── PromptExecutor.cs     # Executes prompts
│   │   │
│   │   ├── VectorDB/                 # RAG system
│   │   │   ├── EmbeddingService.cs
│   │   │   ├── VectorSearchService.cs
│   │   │   └── IndexManager.cs
│   │   │
│   │   ├── Storage/                  # File & blob storage
│   │   │   ├── BlobStorageService.cs
│   │   │   └── FileStore.cs
│   │   │
│   │   └── Logging/                  # Observability
│   │
│   └── Skills/                       # Reusable AI Capabilities
│       ├── Code/
│       │   ├── GenerateApiSkill.cs
│       │   ├── GenerateEntitySkill.cs
│       │   └── GenerateTestsSkill.cs
│       ├── Analysis/
│       │   ├── CodeReviewSkill.cs
│       │   └── SecurityScanSkill.cs
│       └── Debug/
│           └── LogAnalysisSkill.cs
│
├── tests/
│   ├── UnitTests/
│   └── IntegrationTests/
│
└── scripts/
    ├── seed-prompts.ps1
    └── setup-vector-db.ps1
```

## 🧠 Three Core Concepts

### 1. **Saga Pattern (Agent Orchestration)**

Each agent executes a series of steps. If a step fails, compensation logic rolls back.

```
Feature Agent Execution:
  Step 1: Generate Entity Model
    │ ✓ Success
    ▼
  Step 2: Generate API Endpoints
    │ ✓ Success
    ▼
  Step 3: Generate Unit Tests
    │ ✗ FAILS
    │
    ├─→ Compensation: Retry with better context
    ├─→ Or: Rollback previous steps
    └─→ Or: Skip and continue with best-effort
```

### 2. **MCP (Model Context Protocol)**

Instead of sending raw queries to LLMs, we send **rich context**:

```
❌ Bad (Generic):
  LLM: "Generate an API endpoint"

✅ Good (With MCP):
  LLM: "Generate an API endpoint with this:
  - Current project structure
  - Similar implementations (from vector DB)
  - Your company's coding standards
  - Known issues with this pattern
  - Previous implementations"
```

This makes AI behave like a senior engineer who knows your system.

### 3. **Multi-Agent Collaboration**

Agents work sequentially, passing context between steps:

```
Architecture Agent
    ↓
Developer Agent (knows what architect decided)
    ↓
Reviewer Agent (knows what dev built)
    ↓
DevOps Agent (knows what reviewer approved)
```

## 🔥 The MCP Implementation

The real power is in `ContextBuilder.cs`:

```csharp
public async Task<AiContext> BuildAsync(string userQuery)
{
    // Layer 1: Static Context (standards)
    context.Standards = await _standards.GetAsync();

    // Layer 2: Dynamic Context (current code)
    context.Code = await _codeRepo.GetCodeContextAsync(userQuery);

    // Layer 3: Semantic Context (RAG)
    context.Knowledge = await _vectorDb.SearchAsync(userQuery);

    // Layer 4: Memory Context
    context.Memory = await _memory.GetContextAsync(userQuery);

    return context;
}
```

Each layer **adds intelligence** to what the LLM sees.

## 🎯 Agents Explained (Saga Pattern)

### Feature Agent
```
Entity Model → API Endpoints → Unit Tests → Code Review → Optimization
      ✓               ✓              ✓            ✓             ✓
```

### Review Agent
```
Code Analysis → Security Check → Performance → Best Practices → Report
```

### Bug Fix Agent
```
Diagnosis → Root Cause Analysis → Fix Generation → Validation → Tests
```

### Migration Agent
```
Current State → Target State → Migration Plan → Dockerfile → K8s configs
```

## 🚀 Getting Started

### Prerequisites
- .NET 8+
- Azure OpenAI or OpenAI API key
- Vector database (Qdrant, Pinecone, or similar)
- SQL Server or PostgreSQL

### Setup

```bash
# 1. Create project
dotnet new web -n AiDevPlatform

# 2. Install packages
dotnet add package OpenAI
dotnet add package MediatR
dotnet add package Serilog
dotnet add package EntityFrameworkCore

# 3. Configure settings (appsettings.json)
# - LLM endpoints
# - Vector DB connection
# - Database connection

# 4. Run migrations
dotnet ef database update

# 5. Seed prompts
dotnet run -c Seed
```

### API Usage

```bash
# Generate a new feature
curl -X POST http://localhost:5000/api/agent/feature/generate \
  -H "Content-Type: application/json" \
  -d '{
    "description": "Create a User management API with CRUD operations",
    "currentFile": "src/Domain/User.cs"
  }'

# Review code
curl -X POST http://localhost:5000/api/agent/review \
  -H "Content-Type: application/json" \
  -d '{"filePath": "src/Services/UserService.cs"}'

# Debug an issue
curl -X POST http://localhost:5000/api/agent/debug \
  -H "Content-Type: application/json" \
  -d '{
    "issueDescription": "NullReferenceException when user not found",
    "logFile": "/logs/app.log"
  }'
```

## 📊 Context Layers Deep Dive

| Layer | Purpose | Examples |
|-------|---------|----------|
| **Static Context** | Coding standards & guidelines | Design patterns, naming conventions, architecture rules |
| **Dynamic Context** | Current code state | Current file, related services, dependencies, project structure |
| **Semantic Context** | Knowledge & experience | Similar implementations, historical fixes, best practices |
| **Memory Context** | Short/session/long-term | Previous prompts, project decisions, team guidelines |

## 🔌 Extension Points

### Add New Agent
1. Create `YourAgent.cs` implementing `IAgent`
2. Implement `ExecuteAsync` and `CompensateAsync`
3. Register in DI container

### Add New Workflow
1. Create `YourWorkflow.cs` implementing `IWorkflow`
2. Register in workflow orchestrator
3. Create API endpoint

### Add New Prompt Template
1. Create `your-prompt.yaml` in `src/Core/Prompts/`
2. Add to prompt repository
3. Reference in agents

## 📈 Observability

All operations are logged with structured logging:

```csharp
_logger.LogInformation(
    "Starting workflow: {WorkflowName} with intent: {Intent}",
    workflowName,
    context.Request.Intent
);
```

Monitor:
- Workflow execution times
- Agent success/failure rates
- LLM token usage
- Context building performance

## 🚦 Next Steps

1. **Implement AIContext Enrichment** - Add relevancy scoring
2. **Vector DB Integration** - Set up RAG with your codebase
3. **Prompt Optimization** - Fine-tune prompts for your use case
4. **VS Code Extension** - Real-time ai assistance
5. **GitHub Integration** - Auto-review PRs, generate CHANGELOG

## 💡 Key Insights

- **Context is Everything** - Better context = better AI output
- **Saga Pattern Works** - Step-by-step with compensation
- **Memory Matters** - Short/session/long-term memory helps
- **Agents are Steps** - Each agent is a step in a larger workflow
- **Composition Over Configuration** - Build complex workflows from simple agents

## 📚 Further Reading

- [Saga Pattern](https://microservices.io/patterns/data/saga.html)
- [Model Context Protocol](https://modelcontextprotocol.io/)
- [Prompt Engineering](https://platform.openai.com/docs/guides/prompt-engineering)
- [Clean Architecture C#](https://github.com/jasontaylordev/CleanArchitecture)

## 📝 License

This project is part of AI-DLC Framework. See LICENSE file for details.
