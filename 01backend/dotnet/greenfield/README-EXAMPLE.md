# [Project Name] - Greenfield Backend (.NET)

## Overview
[Brief description of the project]

**Business Objective**: [Why we're building this]
**Target Users**: [Who uses it]
**Success Metrics**: [How we measure success]

---

## Project Setup

### Prerequisites
- .NET 8+ SDK
- Visual Studio 2022 or VS Code
- SQL Server (local or Azure)
- Git

### Development Environment Setup

```bash
# Clone repository
git clone [repository-url]
cd [project-name]

# Restore dependencies
dotnet restore

# Create local database
dotnet ef database update

# Run application
dotnet run --project src/[ProjectName].API

# Run tests
dotnet test

# Run with watch mode
dotnet watch run --project src/[ProjectName].API
```

### Configuration

Create `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=[ProjectName]Db;Integrated Security=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

---

## Project Structure

```
src/
├── [ProjectName].API/              # ASP.NET Core API
│   ├── Controllers/
│   ├── Middleware/
│   ├── Startup.cs
│   └── appsettings.json
├── [ProjectName].Core/             # Business logic
│   ├── Services/
│   └── Interfaces/
├── [ProjectName].Domain/           # Domain models
│   ├── Entities/
│   └── ValueObjects/
├── [ProjectName].Infrastructure/   # Data access & external services
│   ├── Data/
│   ├── Migrations/
│   └── Repositories/
└── [ProjectName].Shared/           # Shared utilities

tests/
├── [ProjectName].Tests.Unit/
├── [ProjectName].Tests.Integration/
└── [ProjectName].Tests.E2E/
```

---

## Architecture

### Layered Architecture
- **API Layer**: HTTP endpoints and request/response handling
- **Application Layer**: Services and workflows
- **Domain Layer**: Business logic and models
- **Infrastructure Layer**: Data access and external services

### Key Patterns
- **Repository Pattern**: Data access abstraction
- **Dependency Injection**: Built-in ASP.NET Core DI
- **SOLID Principles**: Especially Dependency Inversion
- **Async/Await**: Throughout the codebase

---

## Development Workflow

### Creating a New Feature

1. **Create Domain Model**
   ```bash
   # In Domain folder
   # Example: Feature.cs (entity), FeatureStatus.cs (value object)
   ```

2. **Create Repository Interface**
   ```bash
   # In Infrastructure/Data
   # IFeatureRepository.cs
   ```

3. **Implement Repository**
   ```bash
   # FeatureRepository.cs using EF Core
   ```

4. **Create Service/Handler**
   ```bash
   # In Core/Services
   # FeatureService.cs with business logic
   ```

5. **Create Controller Endpoint**
   ```bash
   # In API/Controllers
   # FeatureController.cs with HTTP endpoint
   ```

6. **Write Tests**
   ```bash
   # Unit tests for service
   # Integration tests for API endpoint
   ```

### Code Style
- **Naming**: PascalCase for classes, camelCase for methods/properties
- **Async**: All I/O operations must be async
- **Logging**: Use ILogger from dependency injection
- **Validation**: Use FluentValidation

---

## Database

### Entity Framework Core
- **Migrations**: `dotnet ef migrations add [MigrationName]`
- **Update**: `dotnet ef database update`

### Adding a New Entity
1. Create entity class in Domain/Entities
2. Add DbSet to DbContext
3. Create migration
4. Update database

---

## Testing

### Unit Tests
**Location**: `tests/[ProjectName].Tests.Unit/`

```csharp
[Fact]
public void Method_GivenCondition_ShouldReturnExpectedResult()
{
    // Arrange
    var service = new FeatureService();
    
    // Act
    var result = service.Method();
    
    // Assert
    Assert.NotNull(result);
}
```

### Integration Tests
**Location**: `tests/[ProjectName].Tests.Integration/`

Test actual API endpoints with a test database.

### Test Coverage
- Target: 80%+ coverage
- Run: `dotnet test /p:CollectCoverage=true`

---

## API Endpoints

### Example Endpoints

```
GET    /api/features              - List all features
GET    /api/features/{id}         - Get feature by ID
POST   /api/features              - Create new feature
PUT    /api/features/{id}         - Update feature
DELETE /api/features/{id}         - Delete feature
```

### Request/Response Format
```json
// Request
POST /api/features
{
  "name": "Feature Name",
  "description": "Feature description"
}

// Response (201 Created)
{
  "id": "uuid-here",
  "name": "Feature Name",
  "description": "Feature description",
  "createdAt": "2024-03-20T10:00:00Z"
}
```

---

## Performance

### Targets
- API response time: < 200ms
- Database query time: < 100ms
- Throughput: 1000+ requests/second

### Optimization
- Query optimization with EF Core
- Connection pooling: Enabled by default
- Caching: Use Redis for frequently accessed data
- Compression: HTTP compression enabled

---

## Deployment

### Build
```bash
dotnet publish -c Release -o release/
```

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
EXPOSE 80
ENTRYPOINT ["dotnet", "[ProjectName].API.dll"]
```

### Environment Variables
- `ConnectionStrings__DefaultConnection`: Database connection
- `ASPNETCORE_ENVIRONMENT`: Development/Staging/Production
- `Logging__LogLevel__Default`: Log level

---

## Monitoring & Logging

### Structured Logging
Using Serilog:
```csharp
_logger.LogInformation("Feature {FeatureId} created", featureId);
```

### Health Checks
Endpoint: `/health`

---

## Security

### Authentication
[Describe authentication method - JWT, API Key, etc.]

### Authorization
[Describe authorization strategy - Claims-based, Role-based, etc.]

### Secrets Management
- Use User Secrets for development: `dotnet user-secrets set "[secretName]" "[value]"`
- Use Azure Key Vault for production

---

## Contributing

1. Create feature branch: `git checkout -b feature/feature-name`
2. Make changes and commit with conventional commits
3. Push to origin: `git push origin feature/feature-name`
4. Create Pull Request
5. Address review feedback
6. Merge to main

### Code Review Checklist
See [Code Review Checklist](../../../../docs/guides/code-review-checklist.md)

---

## Troubleshooting

### Connection String Issues
- Verify SQL Server is running
- Check connection string in appsettings.json
- For Azure: Use Azure Portal connection string

### Migration Issues
- `dotnet ef database drop` and recreate (development only)
- Check for pending migrations: `dotnet ef migrations list`

### Port Already in Use
- Change port in launchSettings.json
- Or use: `dotnet run --urls "http://localhost:5001"`

---

## Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [Best Practices](https://docs.microsoft.com/aspnet/core/fundamentals/best-practices)

---

## Team Contacts

- **Project Lead**: [Name]
- **Architect**: [Name]
- **QA Lead**: [Name]

---

**Last Updated**: [DATE]

See also:
- [Architecture Decision Records](docs/architecture.md)
- [API Documentation](docs/api.md)
- [Database Schema](docs/database.md)
