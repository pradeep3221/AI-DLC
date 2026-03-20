# .NET Backend Projects

## Overview
This directory contains .NET backend projects under the AI-DLC framework. Projects are organized by type: Greenfield, Legacy Modernization, Digital Transformation, and Cloud Migration.

## Project Types

### 1. Greenfield / New Development
**Location**: `greenfield/`

Starting fresh with .NET best practices:
- Modern async/await patterns
- Dependency injection from the start
- Comprehensive unit testing
- Clean architecture principles
- API design best practices

**Common Use Cases:**
- New cloud-native APIs
- Microservices
- Real-time applications

**Tech Stack Recommendations:**
- .NET 8+
- ASP.NET Core 8+
- Entity Framework Core
- xUnit or NUnit
- Docker containerization

---

### 2. Legacy Modernization & Maintenance
**Location**: `legacy-modernization/`

Incrementally improving existing systems:
- Gradual codebase modernization
- API wrapping and exposure
- Performance optimization
- Reducing technical debt
- Framework upgrades

**Common Use Cases:**
- Upgrading .NET Framework to .NET Core
- Modernizing old web forms applications
- API-enabling legacy systems

**Considerations:**
- Backward compatibility
- Minimizing breaking changes
- Incremental testing strategies
- Performance monitoring during transition

---

### 3. Digital Transformation Projects
**Location**: `digital-transformation/`

Enabling new business capabilities:
- Process automation backends
- Integration platforms
- Advanced data processing
- Event-driven architectures
- Workflow engines

**Common Use Cases:**
- Process orchestration
- Multi-system integration
- Real-time data pipelines
- Business automation

**Tech Stack Recommendations:**
- Message brokers (RabbitMQ, Azure Service Bus)
- Event sourcing patterns
- CQRS architectures
- Background job processors (Hangfire, Azure Functions)

---

### 4. Cloud Migration & Optimization
**Location**: `cloud-migration/`

Moving to and optimizing for Azure:
- Refactoring for cloud patterns
- Scalability improvements
- Cost optimization
- Infrastructure as Code (Bicep/Terraform)
- Auto-scaling configurations

**Common Use Cases:**
- On-premises to Azure migration
- Performance tuning for cloud
- Cost optimization
- Disaster recovery setup

**Tech Stack Recommendations:**
- Azure App Service / Container Apps
- Azure SQL Database / Cosmos DB
- Azure Functions
- Azure Service Bus
- Bicep / Terraform for IaC

---

## Getting Started

### For New Projects (Greenfield)

1. **Navigate** to `greenfield/` folder
2. **Follow** the project-specific README
3. **Start** with a Mob Elaboration session
4. **Begin** implementing Bolts

```bash
cd greenfield
# Follow README in that directory
```

### For Existing Projects (Legacy/Modernization)

1. **Assess** current codebase
2. **Document** existing patterns
3. **Plan** modernization phases
4. **Execute** incremental improvements via Bolts

---

## .NET AI-DLC Best Practices

### Code Standards
- **Async by default**: Use `async/await` for all I/O
- **Dependency Injection**: Constructor injection for all dependencies
- **Logging**: Structured logging with ILogger
- **Testing**: Arrange-Act-Assert pattern
- **Documentation**: XML comments for public APIs

### Architecture Patterns
- **Clean Architecture**: Dependencies point inward
- **Repository Pattern**: Data access abstraction
- **Dependency Injection**: ASP.NET Core built-in DI container
- **Middleware**: Custom middleware for cross-cutting concerns

### Testing Strategy
- **Unit Tests**: Core business logic, 80%+ coverage
- **Integration Tests**: Database and API interactions
- **E2E Tests**: Full workflow scenarios
- **Performance Tests**: Critical paths and load scenarios

### Performance Considerations
- **Caching**: Redis for distributed caching
- **Connection Pooling**: Proper database connection management
- **Async All The Way**: No blocking operations
- **Query Optimization**: Entity Framework profiling and optimization

---

## Folder Structure Template

```
backend/dotnet/[project-type]/[project-name]/
├── src/
│   ├── [ProjectName].API/          # ASP.NET Core API
│   ├── [ProjectName].Core/         # Business logic
│   ├── [ProjectName].Domain/       # Domain models
│   ├── [ProjectName].Infrastructure/ # Data access, external services
│   └── [ProjectName].Shared/       # Shared utilities
├── tests/
│   ├── [ProjectName].Tests.Unit/   # Unit tests
│   ├── [ProjectName].Tests.Integration/ # Integration tests
│   └── [ProjectName].Tests.E2E/    # End-to-end tests
├── docs/
│   ├── api-design.md               # API specifications
│   ├── architecture.md             # System architecture
│   └── setup.md                    # Development setup
├── .github/
│   └── workflows/                  # CI/CD configurations
├── docker-compose.yml              # Local development environment
├── README.md                        # Project overview
└── Directory.Build.props            # Common project settings
```

---

## AI-DLC Workflow in .NET Projects

### Mob Elaboration Focus
- Database schema design
- API endpoint definitions
- Integration patterns
- Error handling strategy
- Performance targets

### Bolt Sprint Deliverables
- Feature-complete code
- Comprehensive unit tests
- Integration tests
- API documentation
- Performance optimized

### Code Review Focus
- Async patterns properly used
- DI configured correctly
- Test coverage adequate
- Performance acceptable
- Secure coding practices

---

## Tools & Technologies

| Purpose | Tool | Notes |
|---------|------|-------|
| **Framework** | ASP.NET Core 8+ | Latest stable version |
| **Testing** | xUnit | Industry standard |
| **Mocking** | Moq | For unit tests |
| **Logging** | Serilog | Structured logging |
| **ORM** | Entity Framework Core | Data access |
| **Validation** | FluentValidation | Data validation |
| **Caching** | StackExchange.Redis | Distributed caching |
| **Background Jobs** | Hangfire | Background task processing |

---

## Resources

- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [ASP.NET Core Best Practices](https://docs.microsoft.com/aspnet/core/fundamentals/best-practices)
- [Entity Framework Core Docs](https://docs.microsoft.com/ef/core/)
- [Azure for .NET Developers](https://docs.microsoft.com/dotnet/azure/)

---

## Quick Links

- [Mob Elaboration Template](../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../templates/bolt-sprint-template.md)
- [Framework Principles](../../docs/framework/ai-dlc-principles.md)

---

**Ready to start?** Choose your project type above and begin with a Mob Elaboration session!



## References for prompts, skills and mcp for .net development
https://devblogs.microsoft.com/dotnet/extend-your-coding-agent-with-dotnet-skills/
https://github.com/microsoft/skills
    /plugin marketplace add dotnet/skills
    
https://github.com/github/awesome-copilot/tree/main/instructions
    https://github.com/SebastienDegodez/copilot-instructions
MCP connector:
    Microsoft Learn - https://learn.microsoft.com/api/mcp 

Cursor Rules, Skills, ubagents, Hooks, MCP: https://cursor.directory/plugins/dotnet