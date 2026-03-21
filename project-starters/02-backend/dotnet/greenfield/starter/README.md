# .NET 8 API Starter

Minimal ASP.NET Core 8 Web API with health checks, Swagger, and global error handling.

## Quick Start

```bash
dotnet run --project src/AiDlc.Starter.API
```

Open [http://localhost:8080/swagger](http://localhost:8080/swagger) for the OpenAPI explorer.

## Project Structure

```
├── AiDlc.Starter.sln
├── Dockerfile
├── src/AiDlc.Starter.API/
│   ├── Program.cs                 # App bootstrap & middleware
│   ├── Controllers/
│   │   └── FeaturesController.cs  # Sample CRUD controller
│   └── Middleware/
│       └── GlobalExceptionHandler.cs
└── tests/AiDlc.Starter.Tests/
    └── FeaturesControllerTests.cs # Integration tests (WebApplicationFactory)
```

## Key Features

- **Health check** at `/health`
- **Swagger/OpenAPI** documentation
- **Global exception handler** returning RFC 7807 Problem Details
- **Integration tests** using `WebApplicationFactory<Program>` + xUnit + FluentAssertions

## Running Tests

```bash
dotnet test
```

## Docker

```bash
docker build -t aidlc-dotnet-api .
docker run -p 8080:8080 aidlc-dotnet-api
```

## Conventions

This starter follows the [AI-DLC .NET Guide](../../README.md) and the [patterns-and-practices](../../../../docs/framework/patterns-and-practices.md) document.
