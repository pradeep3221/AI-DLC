# Backend Projects

## Overview
This directory contains backend projects under the AI-DLC framework. Projects are organized by technology (.NET, Python) and project type: Greenfield, Legacy Modernization, Digital Transformation, and Cloud Migration.

## Technology Stacks

### .NET (ASP.NET Core)
**Location**: `dotnet/`

Enterprise-grade backend development:
- Modern async/await patterns
- Dependency injection from the start
- Strong type system
- Comprehensive testing framework
- Clean architecture principles
- Perfect for large-scale systems

**Best For:**
- Enterprise applications
- Microservices
- Large teams
- Performance-critical systems

**Tech Stack:**
- .NET 8+
- ASP.NET Core 8+
- Entity Framework Core
- xUnit or NUnit
- Docker containerization

[See .NET Guide →](dotnet/README.md)

---

### Python (FastAPI/Django)
**Location**: `python/`

Flexible, modern backend development:
- Type hints and strict typing
- Async/await for high concurrency
- Rich debugging and testing tools
- Excellent for rapid development
- Great for data-intensive applications

**Best For:**
- RESTful APIs
- Microservices
- Rapid prototyping
- Data processing backends
- ML model serving

**Tech Stack:**
- Python 3.11+
- FastAPI or Django
- SQLAlchemy with async
- pytest for testing
- Pydantic for validation

[See Python Guide →](python/README.md)

---

## Project Types

### 1. Greenfield / New Development
**Location**: `[technology]/greenfield/`

Starting fresh with modern best practices:
- Optimal tech stack selection
- Clean architecture from day one
- Best practices implemented
- Comprehensive testing from start
- Performance optimized

---

### 2. Legacy Modernization & Maintenance
**Location**: `[technology]/legacy-modernization/`

Incrementally improving existing systems:
- Framework version upgrades
- Code modernization
- Performance optimization
- Technical debt reduction
- Backward compatibility maintained

---

### 3. Digital Transformation Projects
**Location**: `[technology]/digital-transformation/`

Enabling new business capabilities:
- Process automation
- System integration
- Real-time capabilities
- Advanced features
- Business process support

---

### 4. Cloud Migration & Optimization
**Location**: `[technology]/cloud-migration/`

Moving to cloud platforms:
- Cloud-native patterns
- Auto-scaling setup
- Cost optimization
- Infrastructure as Code
- Managed services adoption

---

## Comparing .NET and Python

| Aspect | .NET (C#) | Python |
|--------|-----------|--------|
| **Performance** | Very fast (compiled) | Good (interpreted) |
| **Type Safety** | Strong (built-in) | Optional (with hints) |
| **Learning Curve** | Moderate | Gentle |
| **Ecosystem** | Enterprise-focused | Data/ML/API rich |
| **Deployment** | Windows/Linux/Mac | Linux/Mac/Cloud native |
| **Concurrency** | async/await | async/await |
| **Database** | SQL Server, EF Core | PostgreSQL, SQLAlchemy |
| **Best For** | Large systems | APIs, data, flexibility |

---

## Getting Started

### Choose Your Technology

**Choose .NET if you:**
- Need maximum performance
- Have a Windows infrastructure
- Building large-scale enterprise systems
- Want strong compile-time type checking
- Have C# developers on the team

**Choose Python if you:**
- Prioritize development speed
- Need flexibility and rapid iteration
- Have data processing needs
- Want to serve ML models
- Prefer dynamic languages

---

## Framework-Specific Setup

### .NET Backend
```bash
cd dotnet/greenfield
dotnet new webapp -n ProjectName
dotnet restore
dotnet run
```

### Python Backend
```bash
cd python/greenfield
python -m venv venv
source venv/bin/activate
pip install -r requirements.txt
uvicorn src.main:app --reload
```

---

## Example Projects

### .NET Example
See [.NET Greenfield Example](dotnet/greenfield/README-EXAMPLE.md)

### Python Example
See [Python Greenfield Example](python/greenfield/README-EXAMPLE.md)

---

## Architecture Patterns (Both Stacks)

### Layered Architecture
- **API Layer**: HTTP endpoints
- **Service Layer**: Business logic
- **Repository Layer**: Data access
- **Domain Layer**: Core entities

### Shared Patterns
- Dependency Injection
- Repository Pattern
- Service Layer Pattern
- Async I/O operations
- Type safety

---

## Best Practices (Both Stacks)

### Code Quality
- Enforce linting and formatting
- Maintain 80%+ test coverage
- API documentation
- Code review discipline

### Performance
- Connection pooling
- Query optimization
- Caching strategies
- Async operations

### Security
- Input validation
- Authentication/Authorization
- Encrypted sensitive data
- No hardcoded secrets

### Monitoring
- Structured logging
- Health check endpoints
- Performance metrics
- Error tracking

---

## Testing Strategy (Both Stacks)

### Test Pyramid
```
        E2E Tests (10%)
       ╱              ╲
    Integration Tests (30%)
   ╱                      ╲
Unit Tests (60%)
```

### Minimum Coverage
- **Overall**: 80%+ coverage
- **Critical paths**: 100% coverage
- **Utilities**: 70%+ coverage

---

## Tools & Technologies Comparison

| Purpose | .NET | Python |
|---------|------|--------|
| **Framework** | ASP.NET Core | FastAPI/Django |
| **Testing** | xUnit/NUnit | pytest |
| **ORM** | EF Core | SQLAlchemy |
| **Validation** | Data Annotations | Pydantic |
| **Logging** | Serilog | Logging/Structlog |
| **DI** | Built-in | Manual/Dependency Injector |
| **Linting** | StyleCop | Ruff |
| **Formatting** | StyleCop | Black |

---

## Quick Links

### .NET Resources
- [.NET Guide](dotnet/README.md) - Complete .NET setup guide
- [.NET Example Project](dotnet/greenfield/README-EXAMPLE.md)
- [ASP.NET Core Docs](https://docs.microsoft.com/aspnet/core/)

### Python Resources
- [Python Guide](python/README.md) - Complete Python setup guide
- [Python Example Project](python/greenfield/README-EXAMPLE.md)
- [FastAPI Docs](https://fastapi.tiangolo.com/)

### General Resources
- [Mob Elaboration Template](../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../templates/bolt-sprint-template.md)
- [Code Review Checklist](../../docs/guides/code-review-checklist.md)
- [Framework Principles](../../docs/framework/ai-dlc-principles.md)

---

## Decision Matrix

**Use .NET when you have:**
- [ ] Need for maximum performance
- [ ] Windows-based infrastructure
- [ ] Enterprise security requirements
- [ ] Large-scale distributed systems
- [ ] C# expertise on team
- [ ] Complex business logic

**Use Python when you have:**
- [ ] Data processing requirements
- [ ] Need for rapid development
- [ ] ML/AI integration
- [ ] Cross-platform deployment
- [ ] API-focused architecture
- [ ] Python/Data science expertise

---

## Migration Path

**If starting with Python Green field:**
→ Can migrate to .NET if performance becomes critical
→ Keep data models and business logic
→ Rewrite API layer

**If starting with .NET Green field:**
→ Can add Python service for data processing
→ .NET for business logic, Python for data science
→ Use microservices architecture

---

**Ready to start a new project?**

1. Choose your technology (.NET or Python)
2. Choose your project type (Greenfield, Legacy, etc.)
3. Navigate to the appropriate folder
4. Follow the setup guide
5. Begin with a Mob Elaboration session

[Start here →](../../docs/guides/project-setup.md)
