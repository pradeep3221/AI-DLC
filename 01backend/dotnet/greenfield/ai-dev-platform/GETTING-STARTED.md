# 🚀 Getting Started: .NET AI Development Platform

This guide walks you through setting up and running the AI Development Platform.

## Prerequisites

- .NET 8 SDK or later
- Visual Studio 2022 or VS Code
- Docker (for vector DB and Redis)
- Azure OpenAI subscription OR OpenAI API key
- SQL Server 2019+ or use LocalDB

## 1️⃣ Project Setup

### Clone and Navigate
```bash
cd ai-dev-platform
```

### Create Project Files

```bash
# Create solution
dotnet new sln -n AiDevPlatform

# Create projects
dotnet new web -n AiDevPlatform.Api
dotnet new classlib -n AiDevPlatform.Application
dotnet new classlib -n AiDevPlatform.Core
dotnet new classlib -n AiDevPlatform.Infrastructure
dotnet new xunit -n AiDevPlatform.Tests

# Add to solution
dotnet sln add AiDevPlatform.Api/
dotnet sln add AiDevPlatform.Application/
dotnet sln add AiDevPlatform.Core/
dotnet sln add AiDevPlatform.Infrastructure/
dotnet sln add AiDevPlatform.Tests/
```

### Add Dependencies

```bash
# Navigate to Api project
cd AiDevPlatform.Api

# Add NuGet packages
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.File
dotnet add package OpenAI
dotnet add package StackExchange.Redis
dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis

cd ../AiDevPlatform.Core
dotnet add package Microsoft.Extensions.Logging.Abstractions

cd ../AiDevPlatform.Application
dotnet add package Microsoft.Extensions.Logging.Abstractions

cd ../AiDevPlatform.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore
```

## 2️⃣ Configuration

### Create appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AiDevPlatform;Trusted_Connection=true;",
    "Redis": "localhost:6379"
  },
  "OpenAi": {
    "ApiKey": "your-api-key-here",
    "Endpoint": "https://api.openai.com/v1",
    "ModelName": "gpt-4",
    "MaxTokens": 4000
  },
  "AzureOpenAi": {
    "Endpoint": "https://your-resource.openai.azure.com/",
    "ApiKey": "your-api-key-here",
    "DeploymentName": "gpt-4"
  },
  "VectorDb": {
    "Type": "Qdrant",
    "Endpoint": "http://localhost:6333",
    "CollectionName": "ai-dev-platform"
  }
}
```

### Set User Secrets (For API Keys)

```bash
cd AiDevPlatform.Api

# Set secrets
dotnet user-secrets init
dotnet user-secrets set "OpenAi:ApiKey" "sk-..."
dotnet user-secrets set "AzureOpenAi:ApiKey" "your-key"
```

## 3️⃣ Database Setup

### Create and Seed Database

```bash
# From AiDevPlatform.Api directory

# Create initial migration
dotnet ef migrations add InitialCreate --project ../AiDevPlatform.Infrastructure

# Apply migration
dotnet ef database update

# Seed prompts (optional)
dotnet run -- --seed-prompts
```

### Create Database Manually (if EF issues)

```sql
-- SQL Server/LocalDB

CREATE DATABASE AiDevPlatform;

USE AiDevPlatform;

CREATE TABLE PromptHistory (
    Id INT PRIMARY KEY IDENTITY(1,1),
    PromptName NVARCHAR(255),
    UserQuery NVARCHAR(MAX),
    Response NVARCHAR(MAX),
    TokensUsed INT,
    ExecutedAt DATETIME
);

CREATE TABLE WorkflowExecutions (
    Id NVARCHAR(36) PRIMARY KEY,
    WorkflowName NVARCHAR(255),
    Status NVARCHAR(50),
    StepsCompleted INT,
    Duration BIGINT,
    StartedAt DATETIME,
    CompletedAt DATETIME NULL
);

CREATE TABLE MemoryEntries (
    Id INT PRIMARY KEY IDENTITY(1,1),
    MemoryType NVARCHAR(50),
    Key NVARCHAR(255),
    Value NVARCHAR(MAX),
    CreatedAt DATETIME,
    ExpiresAt DATETIME NULL
);
```

## 4️⃣ Vector Database Setup

### Option A: Docker (Recommended)

```bash
# Run Qdrant vector database
docker run -p 6333:6333 -p 6334:6334 qdrant/qdrant:latest

# Run Redis for caching
docker run -p 6379:6379 redis:latest
```

### Option B: Local Installation

**Qdrant:**
```bash
# Download from https://github.com/qdrant/qdrant/releases
# Or use package managers:

# macOS
brew install qdrant

# Windows
chocolatey install qdrant
```

## 5️⃣ Run the Application

### Development Mode

```bash
cd AiDevPlatform.Api

# Build
dotnet build

# Run
dotnet run

# Application will be at https://localhost:7000
```

### With VS Code

1. Install C# extension
2. Open folder
3. Press F5 to debug
4. Set breakpoints as needed

### With Visual Studio 2022

1. Open solution
2. Set AiDevPlatform.Api as startup project
3. Press F5

## 6️⃣ Test the API

### Health Check

```bash
curl https://localhost:7000/health
```

**Response:**
```json
{
  "status": "healthy",
  "timestamp": "2024-03-20T12:34:56.789Z"
}
```

### List Workflows

```bash
curl https://localhost:7000/workflows
```

### Generate a Feature

```bash
curl -X POST https://localhost:7000/api/agent/feature/generate \
  -H "Content-Type: application/json" \
  -d '{
    "description": "Create a User service with CRUD operations and validation",
    "currentFile": "src/Services/UserService.cs"
  }'
```

**Response:**
```json
{
  "workflowId": "550e8400-e29b-41d4-a716-446655440000",
  "workflowName": "FeatureDevelopment",
  "steps": [
    {
      "success": true,
      "output": "// Generated User.cs entity...",
      "executionTime": "PT3.5S"
    }
    // ... more steps
  ],
  "isComplete": true,
  "finalOutput": "// Complete feature ready for commit...",
  "totalExecutionTime": "PT18.7S"
}
```

## 7️⃣ Explore Architecture

### Review Core Files

```
src/
├── Core/
│   ├── Models/AiContext.cs          ← Data structures
│   └── Context/ContextBuilder.cs    ← MCP implementation
├── Application/
│   ├── Agents/Agents.cs             ← Agent definitions
│   └── Workflows/Workflows.cs       ← Workflow orchestration
└── Api/
    ├── Controllers/                  ← REST endpoints
    └── Program.cs                    ← DI setup
```

### Read Documentation

1. **README.md** - Overview
2. **ARCHITECTURE-MCP.md** - Context protocol deep dive
3. **ARCHITECTURE-SAGA.md** - Agent orchestration patterns

## 8️⃣ Customize for Your Project

### Add Your Coding Standards

Edit `StandardsProvider.cs`:

```csharp
public class StandardsProvider : IStandardsProvider
{
    public async Task<StandardsContext> GetStandardsAsync()
    {
        return await Task.FromResult(new StandardsContext
        {
            CodingStandards = new List<string>
            {
                "All methods must be async",
                "Use dependency injection",
                "Follow SOLID principles",
                "Custom rule: No hardcoded strings"  // ← Add yours
            }
        });
    }
}
```

### Create Custom Prompts

Create `src/Core/Prompts/YourCategory/your-prompt.yaml`:

```yaml
# Generate Service Class

## Context
- Project: {{Project}}
- Entity: {{EntityName}}
- Patterns: {{ArchitecturePatterns}}

## Task
Generate a service class for {{EntityName}} following our patterns.

## Requirements
1. Async/await throughout
2. Dependency injection
3. Logging at entry/exit
4. Error handling

## Output
Provide:
1. Service class
2. Unit tests
3. Interface definitions
```

### Register Custom Workflow

In `Program.cs`:

```csharp
builder.Services.AddScoped<YourCustomWorkflow>();

builder.Services.AddScoped<IWorkflowOrchestrator>(services =>
{
    // ... existing code

    orchestrator.RegisterWorkflow("YourWorkflow", 
        services.GetRequiredService<YourCustomWorkflow>());

    return orchestrator;
});
```

## 🧪 Running Tests

```bash
dotnet test

# With coverage
dotnet test /p:CollectCoverage=true /p:CoverageFormat=lcov
```

## 🐛 Troubleshooting

### LLM Connection Issues

```csharp
// Test in PromptExecutor
try
{
    var client = new OpenAIClient(apiKey);
    var result = await client.ChatCompletions.CreateAsync(...);
    _logger.LogInformation("✓ OpenAI connection working");
}
catch (Exception ex)
{
    _logger.LogError(ex, "✗ OpenAI connection failed");
}
```

### Vector DB Connection

```csharp
// Test in VectorDbService
try
{
    var client = new QdrantClient("localhost:6333");
    await client.HealthAsync();
    _logger.LogInformation("✓ Qdrant connection working");
}
catch (Exception ex)
{
    _logger.LogError(ex, "✗ Qdrant connection failed");
}
```

### Database Connection

```bash
# Check connection string
dotnet ef dbcontext info

# Verify database exists
sqlcmd -S localhost -E -Q "SELECT name FROM sys.databases"
```

## 📚 Next Steps

1. **Review MCP Architecture** - Read ARCHITECTURE-MCP.md for context protocol
2. **Study Saga Patterns** - Read ARCHITECTURE-SAGA.md for agent patterns
3. **Create Custom Prompts** - Add your domain-specific prompts
4. **Integrate with VS Code** - Build extension for real-time assistance
5. **Set Up RAG** - Index your codebase in vector DB
6. **Monitor Performance** - Track metrics in production
7. **Optimize Context** - Fine-tune context building for your domain

## 🎯 Common Tasks

### Add a New Agent
1. Create `src/Application/Agents/YourAgent.cs`
2. Implement `IAgent` interface
3. Register in Program.cs
4. Create API endpoint

### Add a New Workflow
1. Create `src/Application/Workflows/YourWorkflow.cs`
2. Implement `IWorkflow` interface
3. Register in orchestrator
4. Create API endpoint

### Improve Context Building
1. Edit `ContextBuilder.cs`
2. Add new context layers
3. Implement scoring logic
4. Test with real prompts

### Add Vector DB Integration
1. Index your codebase
2. Create embeddings
3. Implement `IVectorDbService`
4. Use in context enrichment

## 📞 Support

- **Issues**: Create GitHub issue
- **Questions**: Check discussions
- **Contribute**: See CONTRIBUTING.md

## 📄 License

Part of AI-DLC Framework. See LICENSE file.

---

**Happy AI-powered coding! 🚀**
