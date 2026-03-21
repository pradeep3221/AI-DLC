# Shared Health Check Module

Reusable health-check endpoint patterns for all AI-DLC backend starters.

---

## Purpose

Every production API needs a health-check endpoint for load balancers, container orchestrators, and monitoring tools. This module provides copy-paste-ready implementations.

---

## .NET (ASP.NET Core)

```csharp
// Program.cs — add health checks
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Default")!)
    .AddRedis(builder.Configuration.GetConnectionString("Redis")!);

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = WriteHealthCheckResponse
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = WriteHealthCheckResponse
});

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false  // Just confirms the process is running
});

// Custom JSON response writer
static Task WriteHealthCheckResponse(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json";
    var result = new
    {
        status = report.Status.ToString(),
        checks = report.Entries.Select(e => new
        {
            name = e.Key,
            status = e.Value.Status.ToString(),
            duration = e.Value.Duration.TotalMilliseconds
        }),
        totalDuration = report.TotalDuration.TotalMilliseconds
    };
    return context.Response.WriteAsJsonAsync(result);
}
```

**NuGet packages**: `AspNetCore.HealthChecks.NpgSql`, `AspNetCore.HealthChecks.Redis`

---

## Python (FastAPI)

```python
# src/shared/health.py
from fastapi import APIRouter, Depends
from sqlalchemy.ext.asyncio import AsyncSession
from datetime import datetime

router = APIRouter(tags=["Health"])


@router.get("/health")
async def health_check(db: AsyncSession = Depends(get_session)):
    checks = {}

    # Database check
    try:
        await db.execute(text("SELECT 1"))
        checks["database"] = {"status": "healthy"}
    except Exception as e:
        checks["database"] = {"status": "unhealthy", "error": str(e)}

    overall = "healthy" if all(
        c["status"] == "healthy" for c in checks.values()
    ) else "unhealthy"

    return {
        "status": overall,
        "checks": checks,
        "timestamp": datetime.utcnow().isoformat(),
    }


@router.get("/health/live")
async def liveness():
    return {"status": "alive"}
```

---

## TypeScript (Express / NestJS)

```typescript
// health.controller.ts
import { Controller, Get } from "@nestjs/common";
import {
  HealthCheck,
  HealthCheckService,
  TypeOrmHealthIndicator,
} from "@nestjs/terminus";

@Controller("health")
export class HealthController {
  constructor(
    private health: HealthCheckService,
    private db: TypeOrmHealthIndicator,
  ) {}

  @Get()
  @HealthCheck()
  check() {
    return this.health.check([() => this.db.pingCheck("database")]);
  }

  @Get("live")
  live() {
    return { status: "alive" };
  }
}
```

---

## Response Format (all languages)

```json
{
  "status": "healthy",
  "checks": {
    "database": { "status": "healthy", "duration": 12.5 },
    "redis":    { "status": "healthy", "duration": 3.2 }
  },
  "totalDuration": 15.7
}
```

## Endpoints

| Path           | Purpose                        | Used By                |
|----------------|--------------------------------|------------------------|
| `/health`      | Full dependency check          | Monitoring dashboards  |
| `/health/ready`| Readiness probe                | Kubernetes readinessProbe |
| `/health/live` | Liveness probe (no deps)       | Kubernetes livenessProbe  |
